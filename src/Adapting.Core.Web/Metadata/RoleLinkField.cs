using Adapting.Common.Util;
using Microsoft.Web.Mvc;

namespace Adapting.Core.Web.Metadata
{
    using System.Text;
    using FluentNHibernate.Mapping;
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Attributes;
    using Core.Contents;
    using Core.Metadata;
    using Extensions;
    using Helpers;
    using System.Linq;
    using System.Web;
    using Membership;
    using Microsoft.Practices.ServiceLocation;
    using Common.Lucene;
    using System.Text.RegularExpressions;

    [FieldImpl("RoleLink", Description = "Campo encargado de manejar multiples roles.", Searchable = true)]
    public class RoleLinkField : Field
    {
        public virtual IUserService UserService
        {
            get { return ServiceLocator.Current.GetInstance<IUserService>(); }
        }

        public static string RolesAtTheContentCreationTimeKeyword
        {
            get { return "[RolesAtTheContentCreationTime]"; }
        }
        public override string Type
        {
            get { return FieldType.RoleLink; }
        }

        public override string DefaultValue
        {
            get
            {
                if (base.DefaultValue == RolesAtTheContentCreationTimeKeyword)
                {
                    if (HttpContext.Current != null && HttpContext.Current.User != null)
                    {
                        var user = this.UserService.GetUser(HttpContext.Current.User.Identity.Name);

                        if (user != null && user.UserName != "partner" && user.UserName != "super")
                        {
                            var result = "u_" + user.Id;

                            if (!this.MinValue.IsNullOrEmpty())
                            {
                                //Validamos que el usuario actual cumple con el tipo de usuario
                                var userTypeFilter = MinValue.Split(';').First();
                                if (!userTypeFilter.StartsWith("r_") && user.UserType.Id.ToString() != userTypeFilter)
                                {
                                    return "";
                                }

                                //Validamos que el usuario tenga alguno de los roles permitidos
                                var rolesFilter = MinValue.Split(';').Where(x=> x.StartsWith("r_"));
                                if (rolesFilter.Any())
                                {
                                    foreach (var rolFilter in rolesFilter)
                                    {
                                        var rolFilterId = rolFilter.Substring(2); 
                                        if (user.Roles.FirstOrDefault(x=> x.Id.ToString() == rolFilterId) != null)
                                        {
                                            return result;
                                        }
                                    }

                                    return "";
                                }
                            }

                            return result;
                        }
                    }
                }

                return base.DefaultValue;
            }
            set
            {
                base.DefaultValue = value;
            }
        }

        public virtual string DefaultValueRaw
        {
            get
            {
                return base.DefaultValue;
            }
        }
        public override string FormatValue(HtmlHelper helper, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                string[] roleLink = value.Split(',');

                string[] result = new string[roleLink.Length];
                int n = -1;

                foreach (var role in roleLink)
                {
                    if (!string.IsNullOrEmpty(role))
                    {
                        n++;
                        var startsWith = role.Substring(0, 1);
                        var r_id = role.Substring(2, role.Length - 2);

                        Guid id;
                        if (!Guid.TryParse(r_id, out id))
                        {
                            switch (startsWith)
                            {
                                case "r":
                                    var r = UserService.GetRole(r_id);
                                    if (r != null)
                                    {
                                        result.SetValue("r_" + r.Id, n);
                                    }
                                    else { goto default; }
                                    break;
                                case "u":
                                    var us = UserService.GetUser(r_id);
                                    if (us != null)
                                    {
                                        result.SetValue("u_" + us.Id, n);
                                    }
                                    else { goto default; }
                                    break;
                                case "o":
                                    var org = UserService.GetOrganization(r_id);
                                    if (org != null)
                                    {
                                        result.SetValue("o_" + org.Id, n);
                                    }
                                    else { goto default; }
                                    break;
                                default:
                                    result.SetValue(role, n);
                                    break;
                            }
                        }
                        else
                        {
                            result.SetValue(role, n);
                        }
                    }
                }
                return string.Join(",", result);
            }
            return value ?? string.Empty;
        }

        public override IDictionary<string, string> ValidateDefinition()
        {
            return new Dictionary<string, string>();
        }

        public override string ValidateValue(string attemptedValue)
        {
            if (this.Compulsory && string.IsNullOrEmpty(attemptedValue))
            {
                return "El campo es obligatorio";
            }

            string result = "";

            if (!string.IsNullOrEmpty(attemptedValue))
            {
                string[] roleLink = attemptedValue.Split(',');
                
                int n = -1;

                foreach (var role in roleLink)
                {
                    n++;
                    var startsWith = role.Substring(0, 1);
                    var r_id = role.Substring(2, role.Length - 2);

                    switch (startsWith)
                    {
                        case "r":
                            var r = GetRole(r_id);
                            if (r == null)
                            {
                                result += string.Format(" El valor {0} no corresponde a un código de un Rol.", r_id);
                            }
                            break;
                        case "u":
                            var us = GetUser(r_id);
                            if (us == null)
                            {
                                result += string.Format(" El valor {0} no corresponde a un código de un Usuario.", r_id);
                            }

                            break;
                        case "o":
                            var org = GetOrganization(r_id);
                            if (org == null)
                            {
                                result += string.Format(" El valor {0} no corresponde a un código de una Organización.", r_id);
                            }
                            break;
                        default:
                            result += string.Format(" El valor {0} debe ser un código que comience por u_ /r_ /o_", role);
                            break;
                    }
                }             
            }

            return result;
        
        }

        public override object Clone()
        {
            var roleLink = new RoleLinkField();
            return CloneValues(roleLink);
        }

        public virtual string GetOrganizationNameFilter()
        {
            var result = string.Empty;
            var orgId = GetOrganizationIdFilter();
            if (!string.IsNullOrEmpty(orgId))
            {
                var userService = ServiceLocator.Current.GetInstance<IUserService>();
                var org = userService.GetOrganization(Guid.Parse(orgId));
                result = org.Name;
            }

            return result;
        }

        public virtual string GetOrganizationIdFilter()
        {
            var result = string.Empty;
            if (this.MaxValue.Contains(","))
            {
                var split = this.MaxValue.Split(',');
                foreach (var val in split)
                {
                    if (val.ToLower().StartsWith("o_"))
                    {
                        return val.Substring(2, val.Length - 2);
                    }
                }

            }
            else
            {
                if (this.MaxValue.ToLower().StartsWith("o_"))
                {
                    return this.MaxValue.Substring(2, this.MaxValue.Length - 2);
                }
            }

            return result;
        }

        public virtual string GetOrgTypeIdFilter()
        {
            var result = "";
            if (this.MaxValue.Contains(","))
            {
                var split = this.MaxValue.Split(',');
                foreach (var val in split)
                {
                    if (val.ToLower().StartsWith("t_"))
                    {
                        result = val.Substring(2, val.Length - 2);
                    }
                }

            }
            else
            {
                if (this.MaxValue.ToLower().StartsWith("t_"))
                {
                    result = this.MaxValue.Substring(2, this.MaxValue.Length - 2);
                }
            }

            return result;
        }

        public virtual string GetRoleLinkFilterCode()
        {
            var result = "";
            if (this.MaxValue.Contains(","))
            {
                var split = this.MaxValue.Split(',');
                foreach (var val in split)
                {
                    if (val.ToLower().StartsWith("uro_"))
                    {
                        result = val.Substring(4, val.Length - 4);
                    }
                }

            }
            else
            {
                if (this.MaxValue.ToLower().StartsWith("uro_"))
                {
                    result = this.MaxValue.Substring(4, this.MaxValue.Length - 4);
                }
            }

            return result;
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            var mainFieldName = "Idfield" + field.Id + "_" + field.Schema.Id;
            var name = "field" + field.Id + "_" + field.Schema.Id;
            return MvcHtmlString.Create(helper.DrawScript(mainFieldName, name) + Draw(helper, fieldValue.Value, mainFieldName, name, content));
        }

        public override MvcHtmlString DrawSearchHtml(HtmlHelper helper, Field field, Core.Search.MetadataCriteriaPair criteria, string name)
        {
            if (criteria.SelectedOperator == OperatorSearchType.Current)
            {
                return MvcHtmlString.Empty;
            }
            var mainFieldName = "Idfield" + field.Id + "_" + field.Schema.Id;
            var resultName = "value_" + criteria.Order + "_" + name;
            return MvcHtmlString.Create(helper.DrawScriptForSearch(mainFieldName, resultName) + DrawForSearch(helper, criteria.Value, mainFieldName, resultName, criteria.Order.ToString()));
        }

        private string Draw(HtmlHelper helper, string value, string mainFieldName, string name, StaticContent content)
        {
            var urlShowPopupUser = "Core/Users/ShowPopupUsers";
            Organization organization = null;
            var orgId = this.GetOrganizationIdFilter();
            if (!string.IsNullOrEmpty(orgId))
            {
                if (Guid.TryParse(orgId, out var id))
                {
                    organization = this.UserService.GetOrganization(id);
                    if (organization != null)
                    {
                        urlShowPopupUser =
                            urlShowPopupUser + $"?organization={organization.Id}&defaultOrganization=true";
                    }
                }
            }

            var urlShowPopupRole = "Core/Roles/ShowPopupRolesPermissions";

            var userType = this.GetTypeUserFilter(this.MinValue);
            if (!string.IsNullOrEmpty(userType))
            {
                urlShowPopupUser += urlShowPopupUser.Contains("?") ? "&defaultUserType=true" : "?defaultUserType=true";
                urlShowPopupRole += urlShowPopupRole.Contains("?") ? "&defaultUserType=true" : "?defaultUserType=true";
            }

            var roleLinkFilterCode = this.GetRoleLinkFilterCode();
            if (!string.IsNullOrEmpty(roleLinkFilterCode))
            {
                var roleLinkFilterFV = content.GetFieldValue(roleLinkFilterCode);
                if(roleLinkFilterFV != null && !roleLinkFilterFV.Value.IsNullOrEmpty())
                {
                    urlShowPopupUser += urlShowPopupUser.Contains("?") ? "&roleLinkFilter=" + roleLinkFilterFV.Value : "?roleLinkFilter=" + roleLinkFilterFV.Value;
                }
            }

            var maxNumberUsers = GetElementFilter(this.MaxValue, "nu_");
            if (!string.IsNullOrEmpty(maxNumberUsers))
            {
                urlShowPopupUser += urlShowPopupUser.Contains("?") ? "&maxNumberUsers=" + maxNumberUsers : "?maxNumberUsers=" + maxNumberUsers;                
            }

            var urlShowPopupOrganization = "Core/Organizations/ShowPopupOrganizations";
            var orgTypeFilter = this.GetOrgTypeIdFilter();
            if (!string.IsNullOrEmpty(orgTypeFilter))
            {
                urlShowPopupOrganization = urlShowPopupOrganization + "?defaultOrganizationType=true";
                urlShowPopupUser += urlShowPopupUser.Contains("?") ? "&orgTypeRolelink=" + orgTypeFilter : "?orgTypeRolelink=" + orgTypeFilter;
            }

            var htmlResult = "<div id=\"mainContainer" + mainFieldName + "\">" +
                                 helper.Hidden(name) +
                                 helper.Hidden(mainFieldName + "-" + "userType", GetTypeUserFilter(MinValue)) +
                                 helper.Hidden(mainFieldName + "-" + "organizationType",
                                     MaxValue.Contains("t") ? GetOrgTypeIdFilter() : "") +
                                 "<span id=\"Cselectorpermisos\" style=\"text-align: left;\">";

            if (orgTypeFilter != "hideRolAndOrgLinks" && !GetRoleToFilter(MinValue).IsNullOrEmpty())
            {
                htmlResult += helper.DrawRolePopUp(mainFieldName, "popupRoles", urlShowPopupRole, "role",
                    helper.Resource("Core, Roles").ToLower(), mainFieldName + "-" + "userType", "userType",
                    GetRoleToFilter(MinValue));
            }
            
            if (maxNumberUsers != "0")
            {
                htmlResult += helper.DrawRolePopUp(mainFieldName, "popupUsers", urlShowPopupUser, "user",
                    helper.Resource("Core, Users").ToLower(), mainFieldName + "-" + "userType", "userType",
                    GetRoleToFilter(MinValue));
            }

            if (orgTypeFilter != "hideRolAndOrgLinks")
            {
                htmlResult += helper.DrawRolePopUp(mainFieldName, "Popuporganization", urlShowPopupOrganization,
                    "organization", helper.Resource("Core, Organizations").ToLower(),
                    mainFieldName + "-" + "organizationType", "organizationType", "");
            }

            if (!string.IsNullOrEmpty(roleLinkFilterCode))
            {
                var urlHelper = new UrlHelper(helper.ViewContext.HttpContext.Request.RequestContext);
                htmlResult += helper.Image(urlHelper.Content("~/Content/Images/alert.png"), "Este metadato está siendo filtrado por otro metadato Rolelink con código: " + roleLinkFilterCode, new { style="vertical-align: bottom; margin-left: 5px" });
            }
            htmlResult += "</span>" +
                            "<br /><br />" +
                            "<b>" + helper.Resource("Core, Selected") + "</b>" +
                            "<div id=\"Permisosseleccionados\">" +
                                "<div id=\"picker-target-holder-" + mainFieldName + "\" class=\"picker-target-list\" style=\"min-height: 50px;min-width: 100px;\">" +
                                    helper.GetRoles(value, mainFieldName) +
                                "</div>" +
                            "</div>" +
                        "</div>";

            return htmlResult;
        }

        private string GetElementFilter(string value, string filter)
        {
            var result = string.Empty;
            if (!string.IsNullOrEmpty(value) && value.Contains(filter))
            {
                result = Regex.Match(value, string.Format(@"(?<={0})\d+", filter)).Value;
            }
            return result;
        }

        private string GetTypeUserFilter(string minValue)
        {
            var result = string.Empty;
            if (!string.IsNullOrEmpty(minValue))
            {
                if (!minValue.StartsWith("r") && minValue.LongCount(x=> x.ToString()=="r") >= 1)
                {
                    result = minValue.Split(';')[0];
                }
            }
            return result;
        }

        private string GetRoleToFilter(string minValue)
        {
            var result = new List<string>();
            if (!string.IsNullOrEmpty(minValue))
            {
                result.AddRange(minValue.Split(';').Where(x => x.StartsWith("r")).Select(x=> x.Replace("r_","")));
            }
            return string.Join(";",result);
        }


        private string DrawForSearch(HtmlHelper helper, string value, string mainFieldName, string name, string order)
        {
            mainFieldName = mainFieldName + order;

            var htmlResult = "<div id=\"mainContainer" + mainFieldName + "\">" +
                    helper.Hidden(mainFieldName + "ForSearch", name) +
                    helper.Hidden(name) +
                    helper.Hidden(mainFieldName + "-" + "userType",GetTypeUserFilter(MinValue)) +
                    helper.Hidden(mainFieldName + "-" + "organizationType", MaxValue) +
                    "<span id=\"Cselectorpermisos\" style=\"text-align: left;\">" +
                        helper.DrawRolePopUp(mainFieldName, "popupRoles", "Core/Roles/ShowPopupRolesPermissions", "role", helper.Resource("Core, Roles").ToLower(), mainFieldName + "-" + "userType", "userType", GetRoleToFilter(MinValue)) +
                        helper.DrawRolePopUp(mainFieldName, "popupUsers", "Core/Users/ShowPopupUsers", "user", helper.Resource("Core, Users").ToLower(), mainFieldName + "-" + "userType", "userType", GetRoleToFilter(MinValue)) +
                        helper.DrawRolePopUp(mainFieldName, "Popuporganization", "Core/Organizations/ShowPopupOrganizations", "organization", helper.Resource("Core, Organizations").ToLower(), mainFieldName + "-" + "organizationType", "organizationType","") +
                    "</span>" +
                    "<br /><br />" +
                    "<b>" + helper.Resource("Core, Selected") + "</b>" +
                    "<div id=\"Permisosseleccionados\">" +
                        "<div id=\"picker-target-holder-" + mainFieldName + "\" class=\"picker-target-list\" style=\"min-height: 50px;min-width: 100px;\">" +
                            helper.GetRoles(value, mainFieldName, name) +
                        "</div>" +
                    "</div>" +
                "</div>";

            return htmlResult;
        }

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value)
        {
            if (helper.ViewData.Model != null && helper.ViewData.Model.GetType().Name == "SearchFormViewModel")
            {
                var result = helper.GetRolesNames(value);
                result = result.Replace("</br>", " ");
                return  MvcHtmlString.Create(result);
            }
            
            return MvcHtmlString.Create(helper.GetRolesNames(value));
        }

        public override string StringValue(HtmlHelper helper, string value, StaticContent content)
        {
            if (!string.IsNullOrEmpty(value))
            {
                string[] roleLink = value.Split(',');

                List<Role> roles = new List<Role>();
                List<Role> userRoles = new List<Role>();
                List<Role> orgRoles = new List<Role>();

                var userService = ServiceLocator.Current.GetInstance<IUserService>();

                foreach (var role in roleLink)
                {
                    var startsWith = role.Substring(0, 1);
                    var id = role.Substring(2, role.Length - 2);

                    switch (startsWith)
                    {
                        case "r":
                            var r = userService.GetRole(Guid.Parse(id));
                            roles.Add(r);
                            break;
                        case "u":
                            var us =
                                userService.GetOrCreateHiddenRoleForUser(
                                    userService.GetUser(Guid.Parse(id)));
                            userRoles.Add(us);
                            break;
                        case "o":
                            var org =
                                userService.GetOrCreateHiddenRoleForOrganization(
                                    userService.GetOrganization(Guid.Parse(id)));
                            orgRoles.Add(org);
                            break;
                    }
                }

                var hasOnlyOneRoleType = false;
                var rolesCount = roles.Count + orgRoles.Count + userRoles.Count;

                hasOnlyOneRoleType = (rolesCount == roles.Count || rolesCount == orgRoles.Count ||
                                      rolesCount == userRoles.Count);

                var stringBuilder = new StringBuilder();

                if (roles.Count > 0)
                {
                    if (!hasOnlyOneRoleType)
                        stringBuilder.Append("ROLES:\r\n");

                    for (int index = 0; index < roles.Count; index++)
                    {
                        var r = roles[index];
                        stringBuilder.Append(string.Format("{0}", r.Name));

                        if (index != roles.Count - 1)
                        {
                            stringBuilder.Append(" | ");
                        }
                        else
                        {
                            stringBuilder.Append(".");
                            if ((orgRoles.Count + userRoles.Count) > 0)
                                stringBuilder.Append("\r\n");
                        }
                    }
                }

                if (orgRoles.Count > 0)
                {
                    if (!hasOnlyOneRoleType)
                        stringBuilder.Append("ORGANIZACIONES:\r\n");

                    for (int index = 0; index < orgRoles.Count; index++)
                    {
                        var r = orgRoles[index];
                        stringBuilder.Append(string.Format("{0}", r.Name));

                        if (index != orgRoles.Count - 1)
                        {
                            stringBuilder.Append(" | ");
                        }
                        else
                        {
                            stringBuilder.Append(".");
                            if (userRoles.Count > 0)
                                stringBuilder.Append("\r\n");
                        }
                    }
                }

                if (userRoles.Count > 0)
                {
                    if (!hasOnlyOneRoleType)
                        stringBuilder.Append("USUARIOS:\r\n");

                    for (int index = 0; index < userRoles.Count; index++)
                    {
                        var r = userRoles[index];

                        if (r.Name.Contains(","))
                        {
                            var nameAndLastName = string.Format("{0} {1}", r.Name.Split(',').Last().Trim(), r.Name.Split(',').First());
                            stringBuilder.Append(string.Format("{0}", nameAndLastName));
                        }
                        else
                        {
                            stringBuilder.Append(string.Format("{0}", r.Name));
                        }

                        if (index != userRoles.Count - 1)
                        {
                            stringBuilder.Append(" | ");
                        }
                        else
                        {
                            stringBuilder.Append(".");
                        }
                    }
                }

                return stringBuilder.ToString();
            }
            return base.StringValue(helper, value, content);
        }


        public override MvcHtmlString ViewMinMaxValues(HtmlHelper helper, Field field)
        {
            return MvcHtmlString.Empty;
        }

        private Organization GetOrganization(string value)
        {
            var iden = value;

            if (value.EndsWith(","))
            {
                iden = value.Substring(0, value.Length - 1);
            }

            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            Guid id;
            Organization org;

            org = Guid.TryParse(iden, out id) ? userService.GetOrganization(id) : userService.GetOrganization(iden);

            return org;
        }

        private User GetUser(string value)
        {
            var iden = value;

            if (value.EndsWith(","))
            {
                iden = value.Substring(0, value.Length - 1);
            }

            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            Guid id;
            User user;

            user = Guid.TryParse(iden, out id) ? userService.GetUser(id) : userService.GetUser(iden);

            return user;
        }

        private Role GetRole(string value)
        {
            var iden = value;

            if (value.EndsWith(","))
            {
                iden = value.Substring(0, value.Length - 1);
            }

            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            Guid id;
            Role rolelink;

            rolelink = Guid.TryParse(iden, out id) ? userService.GetRole(id) : userService.GetRole(iden);

            return rolelink;
        }

    }    

    public class RoleLinkFieldMap : SubclassMap<RoleLinkField>
    {
        public RoleLinkFieldMap()
        {
            DiscriminatorValue("RoleLink");
        }
    }
}
