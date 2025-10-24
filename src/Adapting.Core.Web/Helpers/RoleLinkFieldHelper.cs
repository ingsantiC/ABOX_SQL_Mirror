using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Web.Mvc.Html;
using Adapting.Common;
using Adapting.Common.Interfaces;
using Adapting.Common.Util;
using Adapting.Core.Membership;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Settings;
using Microsoft.Practices.ServiceLocation;
using NHibernate.Criterion;

namespace Adapting.Core.Web.Helpers
{
    public static class RoleLinkFieldHelper
    {

        public static MvcHtmlString DropDownUserTypes(this HtmlHelper helper, string selectedValue)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            var allUserTypes = userService.FindAllUserTypes();
            var splits = selectedValue.Split(';').ToList();
            foreach (var split in splits)
            {
                if (!string.IsNullOrEmpty(split) && !split.StartsWith("r"))
                {
                    return helper.DropDownList("RoleLinkMinValueUserType", new SelectList(allUserTypes, "Id", "Name.SingleString", split), helper.Resource("Core,SelectAType"));
                }
            }
            
            return helper.DropDownList("RoleLinkMinValueUserType", new SelectList(allUserTypes, "Id", "Name.SingleString", selectedValue), helper.Resource("Core,SelectAType"));
        }

        public static MvcHtmlString DropDownOrganizationTypes(this HtmlHelper helper, string selectedValue)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            var allorganizationTypes = userService.FindAllOrganizationTypes();

            List<SelectListItem> items = new SelectList(allorganizationTypes, "Id", "Name.SingleString", selectedValue).ToList();

            if (selectedValue == "hideRolAndOrgLinks")
            {
                items.Insert(0, (new SelectListItem { Text = "Ninguno", Value = "hideRolAndOrgLinks", Selected = true }));
            }
            else
            {
                items.Insert(0, (new SelectListItem { Text = "Ninguno", Value = "hideRolAndOrgLinks", Selected = false }));
            }
            
            return helper.DropDownList("RoleLinkMaxValueOrgType", items, helper.Resource("Core,SelectAType"));
        }

        public static MvcHtmlString ModalPopupRolesInMetadata<T, TId>(this HtmlHelper helper, string name, string urlToLoad, string title,string selectedItems) where T : IEntity<TId>
        {
            var roles = new List<Role>();
            if (!string.IsNullOrEmpty(selectedItems))
            {
                var userService = ServiceLocator.Current.GetInstance<IUserService>();
                var splits = selectedItems.Split(';').ToList();
                foreach (var split in splits)
                {
                    if (split.ToLower().StartsWith("r_"))
                    {
                        if (Guid.TryParse(split.Remove(0,2), out var id)){ 
                        
                            roles.Add(userService.GetRole(id));
                        }
                    }
                }
            }
            return helper.ModalPopup<Role, Guid>(name, urlToLoad, title, roles);
        }


        public static MvcHtmlString DrawRolePopUp(this HtmlHelper helper, string mainFieldName, string popupId,
            string url, string label, string entityName, string filterElementRefId, string filterId)
        {
            return DrawRolePopUp(helper, mainFieldName, popupId, url, label, entityName, filterElementRefId, filterId,
                "");
        }
        public static MvcHtmlString DrawRolePopUp(this HtmlHelper helper, string mainFieldName, string popupId, string url, string label,string entityName,string filterElementRefId,string filterId,string roles)
        {
            var title = string.Empty;

            switch (label)
            {
                case "role":
                    title = helper.Resource("Core, Roles");
                    break;

                case "user":
                    title = helper.Resource("Core, Users");
                    break;

                case "organization":
                    title = helper.Resource("Core, Organizations");
                    break;
            }
            
            var htmlResult = string.Empty;
            htmlResult += "<span>" +
                          "<a href=\"#\" onclick=\"openDialogPopup_RoleLinkField('" + popupId + "','" + mainFieldName +
                          "','" + url + "','" + label + "','" + title + "','"+filterElementRefId+"','"+filterId+ "','" + roles + "'); return false;\">" +
                          helper.Resource("Core, Select") + " " + entityName + "</a>" +
                          "</span>";
            return MvcHtmlString.Create(htmlResult);
        }

        private static string DeleteLastChar(string value,string finalValue)
        {
            if (value!=null && value.EndsWith(finalValue))
            {
                value = value.Substring(0, value.Length - finalValue.Length);
            }
            return value;
        }

        public static string GetRolesNames(this HtmlHelper helper, string value)
        {
            const string separator = " | ";
            const string tooltipController = "Document/Documents/GetMinUserInfo";
            var result = string.Empty;
            if (!value.IsNullOrEmpty())
            {
                var rolesString = value.Split(',');
                var isAnyFound = false;
                result += CreatViewValueByEntityQO<Role>(rolesString, "r", separator, role => role.Name, ref isAnyFound, helper.Resource("Core,Roles"), (x, y) => x.Code == y);
                result += CreatViewValueByEntityQO<User>(rolesString, "u", separator, role => role.FullName + GetMinUserInfo(helper, role), ref isAnyFound, helper.Resource("Core,Users"), (x, y) => x.UserName == y);
                result += CreatViewValueByEntityQO<Organization>(rolesString, "o", separator, role => role.Name, ref isAnyFound, helper.Resource("Core,Organizations"), (x, y) => x.Code == y);
                return "<div moredetails='" + tooltipController + "'>" + result + "</div>";
            }
            return result;
        }

        private static string CreatViewValueByEntityQO<T>(IEnumerable<string> rolesString, string labelId, string separator, Func<T, string> defineName, ref bool isAnyFound, string label, Func<T, string, bool> criteria)
        {
            var result = string.Empty;
            string tmpValue = CreateRolNameByRoles(rolesString, labelId, separator, defineName, criteria);
            
            if (!string.IsNullOrEmpty(tmpValue))
            {
                if (isAnyFound)
                {
                    result += "</br>";
                }
                result += "<b>" + label + "</b></br>";
                result += DeleteLastChar(tmpValue, separator);
                isAnyFound = true;
            }
            return result;
        }

        private static string CreateRolNameByRoles<T>(IEnumerable<string> rolesString, string labelId, string separator, Func<T, string> defineName, Func<T, string, bool> criteria)
        {
            var result = string.Empty;
            var roleEntities = rolesString.Where(x => x.StartsWith(labelId + "_"));
            if (roleEntities.Count() != 0)
            {
                List<string> codes = new List<string>();
                List<Guid> guids = new List<Guid>();

                foreach (var role in roleEntities)
                {
                    var id = Regex.Replace(role, "^" + labelId + "_", "");
                    Guid guid;
                    if (Guid.TryParse(id, out guid))
                    {
                        guids.Add(guid);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(id) && id.StartsWith("__"))
                        {
                            codes.Add(id);
                        }

                    }
                }

                var userService = ServiceLocator.Current.GetInstance<IUserService>();
                var retrievedEntities = new List<T>();

                if (typeof(T) == typeof(Role))
                {
                    retrievedEntities = GetRoleList(guids, codes, userService) as List<T>;
                }
                else if (typeof(T) == typeof(User))
                {
                    retrievedEntities = GetUserList(guids, codes, userService) as List<T>;
                }
                else {if (typeof(T) == typeof(Organization))
                {
                    retrievedEntities = GetOrganizationList(guids, codes, userService) as List<T>;
                }}

                foreach (var role in roleEntities)
                {
                    var id = Regex.Replace(role, "^" + labelId + "_", "");
                    Guid guid;
                    var entityRetrieved = default(T);
                    if (Guid.TryParse(id, out guid))
                    {
                        entityRetrieved =
                            retrievedEntities.FirstOrDefault(
                                x => ((PersistentObjectWithTypedId<Guid>)((object)x)).Id == new Guid(id));
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(id) && id.StartsWith("__"))
                        {
                            entityRetrieved = retrievedEntities.FirstOrDefault(x => criteria(x, id));
                        }
                    }

                    if (entityRetrieved != null)
                    {
                        result += defineName(entityRetrieved) + separator; 
                    }
                }
            }
            return result;
        }

        private static string GetMinUserInfo(HtmlHelper helper, User user)
        {
            var urlHelper = new UrlHelper(helper.ViewContext.HttpContext.Request.RequestContext);
            return " <img id='" + user.Name + "' src='"+ urlHelper.Content("~/Content/Images/help.png") +"' >";
        }

        private static IList<Role> GetRoleList(List<Guid> guids, List<string> codes, IUserService userService)
        {
            var query = userService.FindAllQueryRoles();
            if (guids.Any() && codes.Any())
            {
                query = query.Where(x => x.Id.IsIn(guids) || x.Code.IsIn(codes));
            }
            else if (guids.Any())
            {
                query = query.Where(x => x.Id.IsIn(guids));
            }
            else if (codes.Any())
            {
                query = query.Where(x => x.Code.IsIn(codes));
            }
            else
            {
                return new List<Role>();
            }
            return query.List();
        }

        private static IList<User> GetUserList(List<Guid> guids, List<string> codes, IUserService userService)
        {
            var query = userService.FindAllQueryUsers();
            if (guids.Any() && codes.Any())
            {
                query = query.Where(x => x.Id.IsIn(guids) || x.UserName.IsIn(codes));
            }
            else if (guids.Any())
            {
                query = query.Where(x => x.Id.IsIn(guids));
            }
            else if (codes.Any())
            {
                query = query.Where(x => x.UserName.IsIn(codes));
            }
            else
            {
                return new List<User>();
            }
            return query.List();
        }

        private static IList<Organization> GetOrganizationList(List<Guid> guids, List<string> codes, IUserService userService)
        {
            var query = userService.FindAllQueryOrganizations();
            if (guids.Any() && codes.Any())
            {
                query = query.Where(x => x.Id.IsIn(guids) || x.Code.IsIn(codes));
            }
            else if (guids.Any())
            {
                query = query.Where(x => x.Id.IsIn(guids));
            }
            else if (codes.Any())
            {
                query = query.Where(x => x.Code.IsIn(codes));
            }
            else
            {
                return new List<Organization>();
            }
            return query.List();
        }

        public static MvcHtmlString GetRoles(this HtmlHelper helper, string value, string mainFieldName)
        {
            var result = string.Empty;

            if (value != null)
            {
                var rolesString = value.Split(',');
                CreateRolesByEntity<Role>(mainFieldName, rolesString, "role", "r", helper.Resource("Core, Role") + " desconocido", ref result, role => role.Name, (x, y) => x.Code == y);

                CreateRolesByEntity<User>(mainFieldName, rolesString, "user", "u", helper.Resource("Core, User") + " desconocido", ref result, role => role.FullName, (x, y) => x.UserName == y);

                CreateRolesByEntity<Organization>(mainFieldName, rolesString, "organization", "o", helper.Resource("Core, Organization") + " desconocida", ref result, role => role.Name, (x, y) => x.Code == y);
            }
            return MvcHtmlString.Create(result);
        }

        public static MvcHtmlString GetRoles(this HtmlHelper helper, string value, string mainFieldName, string resultName = "")
        {
            var result = string.Empty;

            if (value != null)
            {
                var rolesString = value.Split(',');
                CreateRolesByEntity<Role>(mainFieldName, rolesString, "role", "r", helper.Resource("Core, Role") + " desconocido", ref result, role => role.Name, (x, y) => x.Code == y, resultName);

                CreateRolesByEntity<User>(mainFieldName, rolesString, "user", "u", helper.Resource("Core, User") + " desconocido", ref result, role => role.FullName, (x, y) => x.UserName == y, resultName);

                CreateRolesByEntity<Organization>(mainFieldName, rolesString, "organization", "o", helper.Resource("Core, Organization") + " desconocida", ref result, role => role.Name, (x, y) => x.Code == y, resultName);
            }
            return MvcHtmlString.Create(result);
        }

        private static void CreateRolesByEntity<T>(string mainFieldName, IEnumerable<string> rolesString, string label, string labelId, string unknownLabel, ref string result, Func<T, string> defineName, Func<T, string, bool> criteria, string resultName = "")
        {
            var rolesEntity = rolesString.Where(x => x.StartsWith(labelId + "_"));
            if (rolesEntity.Count() == 0) return;

            List<string> codes = new List<string>();
            List<Guid> guids = new List<Guid>();

            foreach (var role in rolesEntity)
            {
                var id = Regex.Replace(role, "^" + labelId + "_", "");
                Guid guid;
                if (Guid.TryParse(id, out guid))
                {
                    guids.Add(guid);
                }
                else
                {
                    if (!string.IsNullOrEmpty(id) && id.StartsWith("__"))
                    {
                        codes.Add(id);
                    }
                }
            }

            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            var retrievedEntities = new List<T>();

            if (typeof(T) == typeof(Role))
            {
                retrievedEntities = GetRoleList(guids, codes, userService) as List<T>;
            }
            else if (typeof(T) == typeof(User))
            {
                retrievedEntities = GetUserList(guids, codes, userService) as List<T>;
            }
            else
            {
                if (typeof(T) == typeof(Organization))
                {
                    retrievedEntities = GetOrganizationList(guids, codes, userService) as List<T>;
                }
            }


            foreach (var role in rolesEntity)
            {
                var id = Regex.Replace(role, "^" + labelId + "_", "");
                Guid guid;
                var entityRetrieved = default(T);
                if (Guid.TryParse(id, out guid))
                {
                    entityRetrieved = retrievedEntities.FirstOrDefault(x => ((PersistentObjectWithTypedId<Guid>)((object)x)).Id == new Guid(id));
                }
                else
                {
                    if (!string.IsNullOrEmpty(id) && id.StartsWith("__"))
                    {
                        entityRetrieved = retrievedEntities.FirstOrDefault(x => criteria(x, id));
                    }
                }

                var entityName = entityRetrieved != null ? defineName(entityRetrieved) : unknownLabel;
                result += "<span onclick=\"deleteRoleElement_RoleLinkField('" + id + "','" + label + mainFieldName + "','" + resultName + "');\"" +
                          " class=\"row\" id=\"target-" + label + mainFieldName + "_" + id + "\">" + entityName + " </span>";
            }
        }
        //TODO: ESTE METODO SE DEBERIA SACAR A OTRO HELPER YA QUE ESTO SE ESTA UTILIZANDO EN ABOX Y DEBE SER INDEPENDIENTE AL ROLELINK
        public static MvcHtmlString DrawRolsOnRoleLinkView(this HtmlHelper helper, string value, string mainFieldName)
        {
            var result = string.Empty;
            if (value == null){value = "";}
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            var rolesString = value.Split(',');
            var allroles = userService.FindAllRoles();
            foreach( var rolId in value.Split(','))
            {
                Role role;
                Guid guid;
                if(Guid.TryParse(rolId, out guid))
                {
                    role = allroles.FirstOrDefault(x => x.Id == guid);
                }
                else
                {
                    role = allroles.FirstOrDefault(x => x.Code == rolId);
                }

                if(role != null)
                {
                    var entityId = role.Id.ToString();
                    var entity = "role";
                    if (role.Hidden)
                    {
                        // Si es un rol oculto se tratará de un permiso de usuario u organización
                        if (role.Code.StartsWith("u"))
                        {
                            entity = "user";
                            entityId = role.Code.TrimStart('u');

                            if (!entityId.IsGuid())
                            {
                                // Puede que se esté utilizando el código en lugar del id
                                var user = userService.GetUser(entityId);
                                if (user != null)
                                {
                                    entityId = user.Id.ToString();
                                }
                            }
                        }
                        else
                        {
                            if (role.Code.StartsWith("o"))
                            {
                                entity = "organization";
                                entityId = role.Code.TrimStart('o');

                                if (!entityId.IsGuid())
                                {
                                    var organization = userService.GetOrganization(entityId);
                                    if (organization != null)
                                    {
                                        entityId = organization.Id.ToString();
                                    }
                                }
                            }
                        }
                    }

                    result += "<span onclick=\"deleteRoleElement_RoleLinkField('" + entityId + "','" + entity + mainFieldName + "');\"" +
                          " class=\"row\" id=\"target-" + entity + mainFieldName + "_" + entityId + "\">" + role.Name + " </span>";
                }
            }
            return MvcHtmlString.Create(result);
        }

        public static MvcHtmlString DrawRolsOnRoleLinkViewConfiguration(this HtmlHelper helper, string value, string mainFieldName)
        {
            var result = string.Empty;
            if (value == null) { value = ""; }
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            var rolesString = value.Split(',');
            var allroles = userService.FindAllRoles();
            foreach (var rolId in value.Split(','))
            {
                
                Role role = allroles.FirstOrDefault(x => x.Code == rolId);
        
                if (role != null)
                {
                    const string imageName = "roles_16x16.png";
                    var entityId = role.Id.ToString();
                    var url = GetPath();

                    result += "<span id=\"target-" + mainFieldName + "_" + entityId + "\" class=\"row\"  onclick=\"deleteElement('" + entityId + "','" + mainFieldName + "' ,'" +  mainFieldName + "');\"" +
                          ">" + "<img src='" + url + "Content/Images/" + imageName + "' alt='" +  mainFieldName + "' />"  + role.Name + " </span>";
                }
            }
            return MvcHtmlString.Create(result);
        }

        public static string GetPath()
        {
            var url = HttpContext.Current.Request.Url.AbsoluteUri.Split('/')[3];
            string siteViewMode = GlobalSettings.Current.SiteViewMode;
            string showPath = siteViewMode.ToLower() == "domain" ? "/" : string.Format("/{0}/", url);

            return showPath;
        }

        public static MvcHtmlString DrawScript(this HtmlHelper helper,string mainFieldName,string valueResultId)
        {
            return
                MvcHtmlString.Create("\n<script type=\"text/javascript\">" +
                                     "\n$(document).ready(function () {" +
                                        "\n$('[name^=\"save\"][name$=\"Button\"]').mouseenter(function(){createValueToSave_RoleLinkField('" +
                                        mainFieldName + "','" + valueResultId + "');});" +
                                     "});" +

                                     DrawCommonScript(helper)+          
                                    "\n</script>");
        }

        public static MvcHtmlString DrawScriptForSearch(this HtmlHelper helper, string mainFieldName, string valueResultId)
        {
            return
                MvcHtmlString.Create("\n<script type=\"text/javascript\">" +

                                     /*"$(document).ready(function () {" +

                                         "$('[name^=\"Buscar\"]').submit(function(){" +
                                         "createValueToSave_RoleLinkField('" + mainFieldName + "','" + valueResultId + "');" +
                                         "});" +
                                         
                                     "});" +*/

                                     DrawCommonScriptForSearch(helper) +

                                    "\n</script>");
        }

        public static MvcHtmlString DrawCommonScript(this HtmlHelper helper)
        {
            return
                MvcHtmlString.Create(
                    "\nfunction createValueToSave_RoleLinkField(mainFieldName,valueResultId) {" +
                        "\nvar roleIdsResult = createValuesPerEntity_RoleLinkField(mainFieldName, \"role\", \"r_\") + createValuesPerEntity_RoleLinkField(mainFieldName, \"user\", \"u_\") +" +
                        "\ncreateValuesPerEntity_RoleLinkField(mainFieldName, \"organization\", \"o_\");" +
                        "\nroleIdsResult = deleteLastChar(roleIdsResult);" +
                        "\n$('#'+valueResultId).val(roleIdsResult);" +
                    "\n}" +

                    "\nfunction deleteLastChar(string) {" +
                        "\nvar lastChar = string.charAt(string.length - 1);" +
                        "\nif (lastChar == ',') {" +
                            "\nstring = string.substring(0, string.length - 1);" +
                        "\n}" +
                        "\nreturn string;" +
                    "\n}" +

                    "\nfunction createValuesPerEntity_RoleLinkField(mainFieldName, label, prefix) {" +
                        "\nvar idsResult = \"\";" +
                        "\n$('#picker-target-holder-' + mainFieldName + '>[id^=\"target-' + label + '\"]').each(function (i, value) {" +
                            "\nvar regexExp = new RegExp(\"^target-\" + label + mainFieldName + \"_\");" +
                            "\nidsResult += prefix + value.id.replace(regexExp, \"\") + \",\";" +
                        "\n});" +
                        "\nreturn idsResult;" +
                    "\n}" +

                    "\nfunction openDialogPopup_RoleLinkField(popup, mainFieldName, loadFunction, label, title,filterElementRefId,filterId,idRoles) {" +
                        "\ncreatePopup_RoleLinkField(popup, mainFieldName, loadFunction, label, title,filterElementRefId,filterId,idRoles);" +
                        "\n$(\"#\" + popup + mainFieldName).dialog(\"open\");" +
                    "\n}" +

                    "\nfunction createPopup_RoleLinkField(popup, mainFieldName, path, label, title,filterElementRefId,filterId,idRoles) {" +
                        "\nvar popupName = popup + mainFieldName;" +
                        "\n$('#mainContainer' + mainFieldName).append('<div id=\"' + popupName + '\" title=\"' + title + '\"></div>');" +
                        "\n$(\"#\" + popup + mainFieldName).dialog({" +
                            "bgiframe: true," +
                            "modal: true," +
                            "open: function () { openPopupDialog_RoleLinkField(AppConfig.baseUrl + path, popup + mainFieldName, label, mainFieldName,filterElementRefId,filterId,idRoles); }," +
                            "autoOpen: false," +
                            "height: 666," +
                            "width: 913," +
                            "close: function () { deletePopup_RoleLinkField(this); }," +
                            "buttons: {" +
                                "Cancel: function () { $(this).dialog('close'); }," +
                                "Ok: function () { updatePopupDialog_RoleLinkField(label + mainFieldName, mainFieldName, label, idRoles); $(this).dialog('close'); }" +
                            "}" +
                        "\n});" +
                    "\n}" +

                    "\nfunction openPopupDialog_RoleLinkField(url, dialog, label, mainFieldName,filterElementRefId,filterId,idRoles) {" +
                        "\n$('.ui-dialog-buttonpane button:contains(Ok)').html($(\"#accept\").val());" +
                        "\n$('.ui-dialog-buttonpane button:contains(Cancel)').html($(\"#cancel\").val());" +
                    "\nvar valueFilter = $(\"#\"+filterElementRefId).val();" +
                    "\nvar completeUrl = \"\";" +
                    "\nif(url.indexOf('?') == -1){" +
                    "\ncompleteUrl = url+ \"?selectedIds=\" + createValuesPerEntity_RoleLinkField(mainFieldName,label,\"\") + \"&popupName=\" + label + mainFieldName+\"&labelName=\" + label + mainFieldName+\"&idRoles=\" + idRoles +\"&\" + filterId + \"=\" + valueFilter;" +
                    "\n}else{" +
                    "\ncompleteUrl = url+ \"&selectedIds=\" + createValuesPerEntity_RoleLinkField(mainFieldName,label,\"\") + \"&popupName=\" + label + mainFieldName+\"&labelName=\" + label + mainFieldName+\"&idRoles=\" + idRoles +\"&\" + filterId + \"=\" + valueFilter;}" +
                        "\n$(\"#\" + dialog).load(completeUrl, function () { updatePopupSelectedItems_RoleLinkField(dialog, label, mainFieldName, filterElementRefId, filterId) });" +
                    "\n}" +

                    "\nfunction updatePopupSelectedItems_RoleLinkField(dialog, label, mainFieldName, filterElementRefId, filterId) {" +
                        "\nvar result, filterContainer,cad," +
                        "\nfilter = $('#' + dialog).find('[name=\"ApplyFilter\"]')," +
                        "\nids = createValuesPerEntity_RoleLinkField(mainFieldName, label, \"\")," +
                        "\nuserType = $('#' + filterElementRefId).val()," +
                        "\nuserTypeSelect = $('#filterTable').find('#' + filterId);" +
                        "\ncad = filter.attr('onclick');" +
                    "\nif (typeof cad !== 'undefined') {" +
                        "\nresult = cad.replace(/^Search\\('[\\s\\S]*','[\\s\\S]*',/, \"Search_RoleLinkField('\" + ids + \"','\" + label + mainFieldName + \"',\");" +
                        "\nresult = result.replace(/\\)$/, \",function(){onFiltersReady_RoleLinkField('\" + filterId + \"','\"+dialog+\"');},'\"+dialog+\"')\");" +
                        "\nfilter.attr('onclick', result);" +
                        "\nif (userType != \"\" && userTypeSelect.find('option[value=\"' + userType + '\"]').length) {" +
                            "userTypeSelect.val(userType);" +
                            "filter.trigger('click');" +
                        "\n}}}" +

                    "\nfunction onFiltersReady_RoleLinkField(filterId, dialog) {" +
                        "\nvar result,cad," +
                        "\nfilter = $('#' + dialog).find('[name=\"ApplyFilter\"]');" +
                        "\ncad = filter.attr('onclick');" +
                        "\nif (typeof cad !== 'undefined') {" +
                        "\nresult = cad.replace(/^Search/, \"Search_RoleLinkField\");" +
                        "\nresult = result.replace(/\\)$/, \",function(){onFiltersReady_RoleLinkField('\" + filterId + \"','\" + dialog + \"');},'\"+dialog+\"')\");" +
                        "\nfilter.attr('onclick', result);}" +
                    "\n}" +

                    "\nfunction hideFilter_RoleLinkField(filterId,dialog) {" +
                        "\nvar filter;" +
                        "\nfilter = $('#'+dialog).find('#' + filterId);" +
                        "\nfilter.attr('disabled', 'disabled');" +
                    "\n}" +

                    "\nfunction deletePopup_RoleLinkField(popup) {" +
                        "\n$(popup).dialog(\"destroy\");" +
                        "\n$(popup).remove();" +
                    "\n}" +

                    "\nfunction updatePopupDialog_RoleLinkField(dialogId, mainFieldName, label) {" +
                        "\nvar obj = $(\"#\" + dialogId + \"-picker-target-list > .row\");" +
                        "\n$.each(obj, function (i, val) {" +
                            "\nvar id = val.id.substr(val.id.lastIndexOf('_') + 1, val.id.length - val.id.lastIndexOf('_') - 1);" +
                            "if (val.id.indexOf(\"field\") != -1) {" +
                                "\nif(i == 0) $(\"#picker-target-holder-\" + mainFieldName).find(\"[id^=\" + val.id.substring(0, val.id.indexOf(\"field\"))+\"]\").remove();" +
                                "\n$(\"#picker-target-holder-\" + mainFieldName).append(\"<span id='target-\" +label +mainFieldName +\"_\"+id+ \"' class='row' onclick=\\\"deleteRoleElement_RoleLinkField('\" + id + \"','\" + label + mainFieldName + \"');\\\">\" + val.innerHTML + \"</span> \");" +
                            "}else {" +
                                "if ($(\"#picker-target-holder-\" + mainFieldName).find(\"#\" + val.id).length == 0) {" +
                                "$(\"#picker-target-holder-\" + mainFieldName).append(\"<span id='target-\" +label +mainFieldName +\"_\"+id+ \"' class='row' onclick=\\\"deleteRoleElement_RoleLinkField('\" + id + \"','\" + label + mainFieldName + \"');\\\">\" + val.innerHTML + \"</span> \");" +
                                "}" +
                            "}" +
                        "\n});" +
                    "\n}" +

                    "\nfunction deleteRoleElement_RoleLinkField(id, container) {" +
                        "\n$(\"#target-\" + container + \"_\" + id).remove();" +
                    "\n}" +

                    "\nfunction Search_RoleLinkField(selectedIds, prefix, url, onFilterReady,dialog) {" +
                        "\nvar filters = $('#' + dialog).find('#filterTable').parent().find('input,select');" +
                        "\nvar params = jQuery.param(filters);" +
                        "\nvar divFilters = $('#' + dialog).find('div.Filtros');" +
                        "\nvar divContent = $('#' + dialog).find('div[id$=\"PopupListContent\"]');" +
                        "\nvar completeUrl;" +
                        "\nif (url.indexOf('?') == -1) {" +
                            "\ncompleteUrl = url + \"?\" + params + \"&selectedIds=\" + selectedIds + \"&labelName=\" + prefix;" +
                        "\n}else {" +
                            "\ncompleteUrl = url + \"&\" + params + \"&selectedIds=\" + selectedIds + \"&labelName=\" + prefix;" +
                        "\n}" +
                        "\ndivFilters.load(completeUrl + \" #\" + divFilters.attr('id'), function () {" +
                            "\n$(\".listContentTemp\").show();" +
                            "\nonFilterReady();" +
                        "\n});" +
                        "\ndivContent.load(completeUrl + \" #\" + divContent.attr('id'), function () {" +
                            "\n$(\".listContentTemp\").show();" +
                        "\n});" +
                    "\n}");
        }

        public static MvcHtmlString DrawCommonScriptForSearch(this HtmlHelper helper)
        {
            return
                MvcHtmlString.Create(
                    "\nfunction createValueToSave_RoleLinkField(mainFieldName,valueResultId) {" +
                        "var roleIdsResult = createValuesPerEntity_RoleLinkField(mainFieldName, \"role\", \"r_\") + createValuesPerEntity_RoleLinkField(mainFieldName, \"user\", \"u_\") +" +
                        "createValuesPerEntity_RoleLinkField(mainFieldName, \"organization\", \"o_\");" +
                        "roleIdsResult = deleteLastChar(roleIdsResult);" +
                        "$('#'+valueResultId).val(roleIdsResult);" +
                    "}" +

                    "\nfunction deleteLastChar(string) {" +
                        "var lastChar = string.charAt(string.length - 1);" +
                        "if (lastChar == ',') {" +
                            "string = string.substring(0, string.length - 1);" +
                        "}" +
                        "return string;" +
                    "}" +

                    "\nfunction createValuesPerEntity_RoleLinkField(mainFieldName, label, prefix) {" +
                        "var idsResult = \"\";" +
                        "$('#picker-target-holder-' + mainFieldName + '>[id^=\"target-' + label + '\"]').each(function (i, value) {" +
                            "var regexExp = new RegExp(\"^target-\" + label + mainFieldName + \"_\");" +
                            "idsResult += prefix + value.id.replace(regexExp, \"\") + \",\";" +
                        "});" +
                        "return idsResult;" +
                    "}" +

                    "\nfunction openDialogPopup_RoleLinkField(popup, mainFieldName, loadFunction, label, title,filterElementRefId,filterId) {" +
                        "createPopup_RoleLinkField(popup, mainFieldName, loadFunction, label, title,filterElementRefId,filterId);" +
                        "$(\"#\" + popup + mainFieldName).dialog(\"open\");" +
                    "}" +

                    "\nfunction createPopup_RoleLinkField(popup, mainFieldName, path, label, title,filterElementRefId,filterId) {" +
                        "var popupName = popup + mainFieldName;" +
                        "$('#mainContainer' + mainFieldName).append('<div id=\"' + popupName + '\" title=\"' + title + '\"></div>');" +
                        "$(\"#\" + popup + mainFieldName).dialog({" +
                            "bgiframe: true," +
                            "modal: true," +
                            "open: function () { openPopupDialog_RoleLinkField(AppConfig.baseUrl + path, popup + mainFieldName, label, mainFieldName,filterElementRefId,filterId); }," +
                            "autoOpen: false," +
                            "height: 666," +
                            "width: 913," +
                            "close: function () { deletePopup_RoleLinkField(this); }," +
                            "buttons: {" +
                                "Cancel: function () { $(this).dialog('close'); }," +
                                "Ok: function () { updatePopupDialog_RoleLinkField(label + mainFieldName, mainFieldName, label); $(this).dialog('close'); }" +
                            "}" +
                        "});" +
                    "}" +

                    "\nfunction openPopupDialog_RoleLinkField(url, dialog, label, mainFieldName,filterElementRefId,filterId) {" +
                        "$('.ui-dialog-buttonpane button:contains(Ok)').html($(\"#accept\").val());" +
                        "$('.ui-dialog-buttonpane button:contains(Cancel)').html($(\"#cancel\").val());" +
                        "$(\"#\" + dialog).load(url+ \"?selectedIds=\" + createValuesPerEntity_RoleLinkField(mainFieldName,label,\"\") + \"&popupName=\" + label + mainFieldName+\"&labelName=\" + label + mainFieldName, function () { updatePopupSelectedItems_RoleLinkField(dialog, label, mainFieldName, filterElementRefId, filterId) });" +
                    "}" +

                    "\nfunction updatePopupSelectedItems_RoleLinkField(dialog, label, mainFieldName, filterElementRefId, filterId) {" +
                        "var result, filterContainer,cad," +
                        "filter = $('#' + dialog).find('[name=\"ApplyFilter\"]')," +
                        "ids = createValuesPerEntity_RoleLinkField(mainFieldName, label, \"\")," +
                        "userType = $('#' + filterElementRefId).val()," +
                        "userTypeSelect = $('#filterTable').find('#' + filterId);" +
                        "cad = filter.attr('onclick');" +
                        "result = cad.replace(/^Search\\('[\\s\\S]*','[\\s\\S]*',/, \"Search_RoleLinkField('\" + ids + \"','\" + label + mainFieldName + \"',\");" +
                        "result = result.replace(/\\)$/, \",function(){onFiltersReady_RoleLinkField('\" + filterId + \"','\"+dialog+\"');},'\"+dialog+\"')\");" +
                        "filter.attr('onclick', result);" +
                        "if (userType != \"\" && userTypeSelect.find('option[value=\"' + userType + '\"]').length) {" +
                            "userTypeSelect.val(userType);" +
                            "filter.trigger('click');" +
                        "}" +
                    "}" +

                    "\nfunction onFiltersReady_RoleLinkField(filterId, dialog) {" +
                        "var result,cad," +
                        "filter = $('#' + dialog).find('[name=\"ApplyFilter\"]');" +
                        "cad = filter.attr('onclick');" +
                        "result = cad.replace(/^Search/, \"Search_RoleLinkField\");" +
                        "result = result.replace(/\\)$/, \",function(){onFiltersReady_RoleLinkField('\" + filterId + \"','\" + dialog + \"');},'\"+dialog+\"')\");" +
                        "filter.attr('onclick', result);" +
                    "}" +

                    "\nfunction hideFilter_RoleLinkField(filterId,dialog) {" +
                        "var filter;" +
                        "filter = $('#'+dialog).find('#' + filterId);" +
                        "filter.attr('disabled', 'disabled');" +
                    "}" +

                    "\nfunction deletePopup_RoleLinkField(popup) {" +
                        "$(popup).dialog(\"destroy\");" +
                        "$(popup).remove();" +
                    "}" +

                    "\nfunction updatePopupDialog_RoleLinkField(dialogId, mainFieldName, label) {" +
                        "var obj = $(\"#\" + dialogId + \"-picker-target-list > .row\");" +
                        "$.each(obj, function (i, val) {" +
                            "var id = val.id.substr(val.id.lastIndexOf('_') + 1, val.id.length - val.id.lastIndexOf('_') - 1);" +
                            "if(i == 0) $(\"#picker-target-holder-\" + mainFieldName).find(\"[id^=\" + val.id.substring(0, val.id.indexOf(\"field\"))+\"]\").remove();" +
                            "$(\"#picker-target-holder-\" + mainFieldName).append(\"<span id='target-\" +label +mainFieldName +\"_\"+id+ \"' class='row' onclick=\\\"deleteRoleElement_RoleLinkField('\" + id + \"','\" + label + mainFieldName + \"');\\\">\" + val.innerHTML + \"</span> \");" +
                        "});" +
                        "var name = $('#' + mainFieldName + 'ForSearch').val();" +
                        "createValueToSave_RoleLinkField(mainFieldName, name)" +
                    "}" +

                    "\nfunction deleteRoleElement_RoleLinkField(id, container, fieldname ) {" +
                            "\ndebugger" +
                          "\nvar inputElement = document.getElementById(fieldname);" +
                     "\nif (inputElement) {" +
                    "\n    var value = inputElement.value;" +
                    "\n    var valueArray = value.split(',');" +
                    "\n    valueArray = valueArray.filter(function(valueItem) {" +
                    "\n    return !valueItem.includes(id);" +
                    "\n        });" +
                    "\n    inputElement.value = valueArray.join(',');" +
                    "\n    }else{" +
                    "\n const index = container.indexOf('Id');" +
                    "\n if (index !== -1) {"+
                    "\n const result = container.slice(index);"+
                    "\nvar name = $('#' + result + 'ForSearch').val();" +
                    "\nvar inputElement = document.getElementById(name);" +
                     "\nif (inputElement) {" +
                    "\n    var value = inputElement.value;" +
                    "\n    var valueArray = value.split(',');" +
                    "\n    valueArray = valueArray.filter(function(valueItem) {" +
                    "\n    return !valueItem.includes(id);" +
                      "\n        });" +
                      "\n }"+
                    "\n        }" +
                    "\n    inputElement.value = valueArray.join(',');" +
                    "\n    }" +
                    "\n$('#target-' + container + '_' + id).remove();" +
                    "\n}" +

                    "\nfunction Search_RoleLinkField(selectedIds, prefix, url, onFilterReady,dialog) {" +
                        "var filters = $('#' + dialog).find('#filterTable').parent().find('input,select');" +
                        "var params = jQuery.param(filters);" +
                        "var divFilters = $('#' + dialog).find('div.Filtros');" +
                        "var divContent = $('#' + dialog).find('div[id$=\"PopupListContent\"]');" +
                        "var completeUrl;" +
                        "if (url.indexOf('?') == -1) {" +
                            "completeUrl = url + \"?\" + params + \"&selectedIds=\" + selectedIds + \"&labelName=\" + prefix;" +
                        "}else {" +
                            "completeUrl = url + \"&\" + params + \"&selectedIds=\" + selectedIds + \"&labelName=\" + prefix;" +
                        "}" +
                        "divFilters.load(completeUrl + \" #\" + divFilters.attr('id'), function () {" +
                            "$(\".listContentTemp\").show();" +
                            "onFilterReady();" +
                        "});" +
                        "divContent.load(completeUrl + \" #\" + divContent.attr('id'), function () {" +
                            "$(\".listContentTemp\").show();" +
                        "});" +
                    "}");
        }
    }
}
