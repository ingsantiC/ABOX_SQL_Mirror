using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using Adapting.Core.Membership;
using Adapting.Core.Web.Settings;
using FluentNHibernate.Conventions;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Core.Web.Metadata
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Attributes;
    using Core.Contents;
    using Core.Metadata;
    using Extensions;
    using FluentNHibernate.Mapping;
    using Models;

    [FieldImpl("MasterList", Description = "Campo de tipo lista maestra", Searchable = true)]
    public class MasterListField : Field
    {
        public override string Type
        {
            get { return FieldType.MasterList; }
        }

        public override bool ShowChildLists { get; set; }

        public override IDictionary<string, string> ValidateDefinition()
        {
            return new Dictionary<string, string>();
        }

        public override string ValidateValue(string attemptedValue)
        {
            if (this.Compulsory && string.IsNullOrEmpty(attemptedValue))
            {
                return string.Format("No se ha indicado un valor de la lista {0}.", MasterList == null ? string.Empty : this.MasterList.Name);
            }

            if (string.IsNullOrEmpty(attemptedValue))
            {
                return string.Empty;
            }

            // TODO :: No se especifica en que sublista hay error
            // Si se trata de una lista anidada, los valores estarán separados por comas
            var values = attemptedValue.Split(',');

            foreach (var v in values)
            {
                if (this.Compulsory && string.IsNullOrEmpty(v))
                {
                    return string.Format("No se ha indicado un valor de la lista.");
                }
            }

            var listLevel = 1;            var result = string.Empty;            var errors = new StringBuilder();            var currentList = this.MasterList;            if (this.MasterList != null)            {                var arrReferences = attemptedValue.Split(',');                foreach (var reference in arrReferences)                {                    if (listLevel == 1)                    {                        MasterListElement rootElement = null;
                        if (int.TryParse(reference, out int refInt))
                        {
                            rootElement = (from e in this.MasterList.ListElements
                                           where e.Id == refInt
                                           select e).FirstOrDefault();
                        }
                        if(rootElement==null)
                        {
                            rootElement = (from e in this.MasterList.ListElements
                             where string.Equals(e.Code, reference, StringComparison.OrdinalIgnoreCase)
                             select e).FirstOrDefault();
                        }
                                                if (rootElement != null)                        {                            result = rootElement.Id.ToString();                            currentList = rootElement.ChildList;                        }                        else                        {                            errors.AppendLine(string.Format("El valor \"{0}\" no se encontró en la lista maestra.", reference));                            break;                        }                    }                    else                    {                        if (!string.IsNullOrEmpty(reference))                        {                            MasterListElement newList = null;                            if (int.TryParse(reference, out int refInt))
                            {
                                newList = currentList.ListElements.SingleOrDefault(x => x.Id == refInt);

                                if (newList == null)
                                {
                                    newList = currentList.ListElements.SingleOrDefault(x => string.Equals(x.Code, reference, StringComparison.OrdinalIgnoreCase));

                                }
                            }
                            else
                            {
                                newList = currentList.ListElements.SingleOrDefault(x => string.Equals(x.Code, reference, StringComparison.OrdinalIgnoreCase));
                            }                            if (newList != null)                            {                                currentList = newList.ChildList;                                result = result + "," + newList.Id;                            }                            else                            {                                errors.AppendLine(string.Format("El valor \"{0}\" no corresponde a un valor dentro del anterior.", reference));                                break;                            }                        }                    }                    listLevel++;                }            }

            return errors.Length >= 1 ?  errors.ToString() : string.Empty;
        }

        public override object Clone()
        {
            var copy = new MasterListField();

            return this.CloneValues(copy);
        }


        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            var sb = new StringBuilder();
            var sbFunctions = new StringBuilder();
            var masterListField = field as MasterListField;

           
            var listValue = !string.IsNullOrEmpty(fieldValue.Value)
                               ? fieldValue.RawValue
                               : (content.Id==Guid.Empty ? (string.IsNullOrEmpty(field.RawDefaultValue) ? "" : field.RawDefaultValue) : "");

            var isNew = content.Id == Guid.Empty;
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
            var isOtherUser = !authorizationService.IsAllAccessUser(HttpContext.Current.User);

            if (masterListField != null && masterListField.MasterList != null)
            {


                var listlevel = 1;
                var currentList = masterListField.MasterList;

                var rootReference = string.Empty;

                var scriptContainer = new ScriptContainer(helper.ViewContext.HttpContext);
                var urlHelper = new UrlHelper(HttpContext.Current.Request.RequestContext);

                
                var regFilterAllList = "";

                //get metadata value
                if (!string.IsNullOrEmpty(this.MinValue))
                {
                    var userService = ServiceLocator.Current.GetInstance<IUserService>();
                    var user = userService.GetUser(HttpContext.Current.User.Identity.Name);
                    var fieldUser = user.Content.GetFieldValue(this.MinValue);
                    if (fieldUser != null && !string.IsNullOrEmpty(fieldUser.Value))
                    {
                        regFilterAllList = fieldUser.Value;
                    }
                }

                sbFunctions.Append("<script src=\""+ urlHelper.Content("~/Content/Javascript/adapting.common.js") + "\"> </script>");
                sbFunctions.Append("<script src=\""+ urlHelper.Content("~/Content/Javascript/adapting.extensions.fields.masterList.js") + "\"> </script>");

                sbFunctions.Append("<script type=\"text/javascript\"> var masterList = adapting.extensions.fields.masterList;");

                var url = GetPath("GetMasterListElementsForDrawHtml");

                var fieldNameBinder = $"field{field.Id}_{field.Schema.Id}";

                sb.Append($"<div id=\"container_f{fieldNameBinder}\">");
                sb.Append(helper.Hidden(fieldNameBinder, listValue));

                sbFunctions.Append("$(document).ready(function() {");
                var hasChild = true;
                var splitValues = listValue.Split(',');
                do
                {
                    var reference = "";

                    if (listlevel <= splitValues.Length)
                    {
                        reference = splitValues[listlevel - 1];
                    }
                    
                    if (listlevel == 1)
                    {
                        var fieldName = string.Format("field{0}_{1}_{2}", field.Id, field.Schema.Id, listlevel);

                        var currentListElement = currentList.ListElements.SingleOrDefault(x => x.Id.ToString() == reference);

                        sbFunctions.Append($"masterList.createAutocomplete(\"f{fieldName}\",\"{url}\",\"{regFilterAllList}\",\"{currentList.Code}\",\"{field.ShowChildLists}\",{isNew.ToString().ToLower()}, {isOtherUser.ToString().ToLower()});");
                        if (currentListElement == null)hasChild = false;
                        if (currentListElement != null && currentListElement.ChildList == null) hasChild = false;

                        if (currentListElement != null && currentListElement.IsInactive)
                        {
                            var elementName = string.Format("{0} (Inactivo)", currentListElement.Value.SingleString); 
                            sb.Append(helper.TextBox("f" + fieldName, currentListElement != null ? elementName : string.Empty, new { placeholder = currentListElement != null ? currentListElement.MasterList.Name : field.MasterList.Name }));
                        }
                        else
                        {
                            sb.Append(helper.TextBox("f" + fieldName, currentListElement != null ? currentListElement.Value.SingleString : string.Empty, new { placeholder = currentListElement != null ? currentListElement.MasterList.Name : field.MasterList.Name }));
                        }
                        
                        sb.Append(helper.Hidden("f" + fieldName + "_Value", currentListElement != null ? currentListElement.Id.ToString() : string.Empty));
                    }
                    else
                    {
                        var result =
                            currentList.ListElements.SingleOrDefault(x => x.Id.ToString() == rootReference && x.ChildList != null);

                        if (result != null)
                        {
                            var fieldName = string.Format("field{0}_{1}_{2}", field.Id, field.Schema.Id, listlevel);

                            currentList = result.ChildList;
                            
                            var defaultValue = currentList.ListElements.FirstOrDefault(x => x.Id.ToString() == reference);

                            sbFunctions.Append($"masterList.createAutocomplete(\"f{fieldName}\",\"{url}\",\"{regFilterAllList}\",\"{currentList.Code}\",\"{field.ShowChildLists}\",{isNew.ToString().ToLower()}, {isOtherUser.ToString().ToLower()});");
                            if (defaultValue != null)
                            {
                                if (defaultValue.IsInactive)
                                {
                                    sb.Append(helper.TextBox("f" + fieldName, defaultValue != null ? string.Format("{0} (Inactivo)", defaultValue.Value.SingleString) : string.Empty, new { placeholder = defaultValue != null ? defaultValue.MasterList.Name : result.MasterList.Name }));
                                }
                                else { sb.Append(helper.TextBox("f" + fieldName, defaultValue != null ? string.Format("{0}", defaultValue.Value.SingleString) : string.Empty, new { placeholder = defaultValue != null ? defaultValue.MasterList.Name : result.MasterList.Name })); }

                            }
                            else { sb.Append(helper.TextBox("f" + fieldName, defaultValue != null ? string.Format("{0}", defaultValue.Value.SingleString) : string.Empty, new { placeholder = defaultValue != null ? defaultValue.MasterList.Name : result.MasterList.Name })); }

                            sb.Append(helper.Hidden("f" + fieldName + "_Value", defaultValue != null ? defaultValue.Id.ToString() : string.Empty));
                            
                        }
                        else
                        {
                            hasChild = false;
                        }
                    }

                    rootReference = reference;

                    listlevel++;
                    if (!field.ShowChildLists)
                    {
                        hasChild = false;
                    }

                } while (hasChild);


                sb.Append("</div>");
                sbFunctions.Append("});");


            }

            return MvcHtmlString.Create(sbFunctions + "</script>" + sb);
        }

        private static string GetPath(string nameMethod)
        {
            var uri = HttpContext.Current.Request.Url;
            var url = uri.AbsoluteUri;

            string protocol = url.Split('/')[0];
            string host = url.Split('/')[2];
            string path = url.Split('/')[3];

            string siteViewMode = GlobalSettings.Current.SiteViewMode;
            string showPath = siteViewMode.ToLower() == "domain" ? $"/Core/MasterListElements/{nameMethod}" : $"/{path}/Core/MasterListElements/{nameMethod}";

            return string.Format("{0}//{1}{2}", protocol, host, showPath);
        }

        public override MvcHtmlString DrawSearchHtml(HtmlHelper helper, Field field, Core.Search.MetadataCriteriaPair criteria, string name)
        {
            var sb = new StringBuilder();
            var sbFunctions = new StringBuilder();
            var masterListField = criteria.SelectedField as MasterListField;

            const string listValue = "";

            const bool isNew = false;
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
            var isOtherUser = !authorizationService.IsAllAccessUser(HttpContext.Current.User);

            if (masterListField != null && masterListField.MasterList != null)
            {
                var listlevel = 1;
                var currentList = masterListField.MasterList;

                var rootReference = string.Empty;

                var scriptContainer = new ScriptContainer(helper.ViewContext.HttpContext);
                var urlHelper = new UrlHelper(HttpContext.Current.Request.RequestContext);

                var regFilterAllList = "";

                //get metadata value
                if (!string.IsNullOrEmpty(this.MinValue))
                {
                    var userService = ServiceLocator.Current.GetInstance<IUserService>();
                    var user = userService.GetUser(HttpContext.Current.User.Identity.Name);
                    var fieldUser = user.Content.GetFieldValue(this.MinValue);
                    if (fieldUser != null && !string.IsNullOrEmpty(fieldUser.Value))
                    {
                        regFilterAllList = fieldUser.Value;
                    }
                }

                sbFunctions.Append("<script src=\"" + urlHelper.Content("~/Content/Javascript/adapting.common.js") + "\"> </script>");
                sbFunctions.Append("<script src=\"" + urlHelper.Content("~/Content/Javascript/adapting.extensions.fields.masterList.js") + "\"> </script>");

                sbFunctions.Append("<script type=\"text/javascript\"> var masterList = adapting.extensions.fields.masterList;");

                var url = GetPath("GetMasterListElementsJson");

                var fieldNameBinder = $"field{field.Id}_{field.Schema.Id}_{criteria.Order}"; 
                var fieldForSearch = "value_" + criteria.Order + "_" + name;

                sb.Append($"<div id=\"container_f{fieldNameBinder}\" style='display: inline'>");
                sb.Append(helper.Hidden(fieldNameBinder, listValue));
                sb.Append(helper.Hidden(fieldForSearch, listValue));

                sbFunctions.Append("$(document).ready(function() {");
                var hasChild = true;
                var splitValues = listValue.Split(',');
                do
                {
                    var reference = "";

                    if (listlevel <= splitValues.Length)
                    {
                        reference = splitValues[listlevel - 1];
                    }

                    if (listlevel == 1)
                    {
                        var fieldName = string.Format("field{0}_{1}_{2}_{3}", field.Id, field.Schema.Id, criteria.Order, listlevel);

                        var currentListElement = currentList.ListElements.SingleOrDefault(x => x.Id.ToString() == reference);

                        sbFunctions.Append($"masterList.createAutocomplete(\"f{fieldName}\",\"{url}\",\"{regFilterAllList}\",\"{currentList.Code}\",\"{field.ShowChildLists}\",{isNew.ToString().ToLower()}, {isOtherUser.ToString().ToLower()},\"{fieldForSearch}\");");
                        if (currentListElement == null) hasChild = false;
                        if (currentListElement != null && currentListElement.ChildList == null) hasChild = false;

                        sb.Append(helper.TextBox("f" + fieldName, currentListElement != null ? currentListElement.Value.SingleString : string.Empty, new { placeholder = currentListElement != null ? currentListElement.MasterList.Name : field.MasterList.Name }));
                        sb.Append(helper.Hidden("f" + fieldName + "_Value", currentListElement != null ? currentListElement.Id.ToString() : string.Empty));
                    }
                    else
                    {
                        var result =
                            currentList.ListElements.SingleOrDefault(x => x.Id.ToString() == rootReference && x.ChildList != null);

                        if (result != null)
                        {
                            var fieldName = string.Format("field{0}_{1}_{2}_{3}", field.Id, field.Schema.Id, criteria.Order, listlevel);

                            currentList = result.ChildList;

                            var defaultValue = currentList.ListElements.FirstOrDefault(x => x.Id.ToString() == reference);

                            sbFunctions.Append($"masterList.createAutocomplete(\"f{fieldName}\",\"{url}\",\"{regFilterAllList}\",\"{currentList.Code}\",\"{field.ShowChildLists}\",{isNew.ToString().ToLower()}, {isOtherUser.ToString().ToLower()},\"{fieldForSearch}\");");
                            sb.Append(helper.TextBox("f" + fieldName, defaultValue != null ? defaultValue.Value.SingleString : string.Empty, new { placeholder = defaultValue != null ? defaultValue.MasterList.Name : result.MasterList.Name }));
                            sb.Append(helper.Hidden("f" + fieldName + "_Value", defaultValue != null ? defaultValue.Id.ToString() : string.Empty));

                        }
                        else
                        {
                            hasChild = false;
                        }
                    }

                    rootReference = reference;

                    listlevel++;
                    if (!field.ShowChildLists)
                    {
                        hasChild = false;
                    }

                } while (hasChild);


                sb.Append("</div>");
                sbFunctions.Append("});");

            }

            return MvcHtmlString.Create(sbFunctions + "</script>" + sb);
        }



        public override MvcHtmlString ViewValue(HtmlHelper helper, string value, StaticContent content)
        {
            var listlevel = 1;
            var nameResult = string.Empty;

            if (string.IsNullOrEmpty(value))
            {
                return MvcHtmlString.Empty;
            }

            var currentList = this.MasterList;

            if (this.MasterList != null)
            {
                foreach (var reference in value.Split(','))
                {
                    if (listlevel == 1)
                    {
                        int id;
                        int.TryParse(reference, out id);
                        var rootElement = (from e in this.MasterList.ListElements
                                   where e.Id == id 
                                   select e).FirstOrDefault();

                        if (rootElement != null)
                        {
                            if (rootElement.IsInactive)
                            {
                                nameResult = string.Format("{0} [{1}] (Inactivo)", rootElement.Value.SingleString, rootElement.Code);
                            }
                            else
                            {
                                nameResult = string.Format("{0} [{1}]", rootElement.Value.SingleString, rootElement.Code);
                            }

                            currentList = rootElement.ChildList;
                        }
                    }
                    else
                    {
                        if (reference != null && !string.IsNullOrEmpty(reference))
                        {
                            var result =
                                currentList.ListElements.SingleOrDefault(x => x.Id == int.Parse(reference));

                            if (result != null)
                            {
                                currentList = result.ChildList;

                                if (result.IsInactive)
                                {
                                    nameResult = nameResult + ", " + string.Format("{0} [{1}] (Inactivo)", result.Value.SingleString, result.Code);
                                }
                                else
                                {
                                    nameResult = nameResult + ", " + string.Format("{0} [{1}]", result.Value.SingleString, result.Code);
                                }
                            }
                        }
                    }
                    listlevel++;
                }
            }
            return MvcHtmlString.Create(nameResult);
        }

        public override string StoreValue(string userValue)        {            if (string.IsNullOrEmpty(userValue))            {                return string.Empty;            }            var listLevel = 1;            var result = string.Empty;            var currentList = this.MasterList;            if (this.MasterList != null)            {                foreach (var reference in userValue.Split(','))                {                    if (listLevel == 1)                    {                        var rootElement = (from e in this.MasterList.ListElements
                                           where string.Equals(e.Code, reference, StringComparison.OrdinalIgnoreCase)
                                           select e).FirstOrDefault();                        if (rootElement != null)                        {                            result = rootElement.Id.ToString();                            currentList = rootElement.ChildList;                        }                        else                        {                            break;                        }                    }                    else                    {                        if (!string.IsNullOrEmpty(reference))                        {                            var newList = currentList.ListElements.SingleOrDefault(x => string.Equals(x.Code, reference, StringComparison.OrdinalIgnoreCase));                            if (newList != null)                            {                                currentList = newList.ChildList;                                result = result +"," + newList.Id;                            }                            else                            {                                break;                            }                        }                    }                    listLevel++;                }            }            return string.IsNullOrWhiteSpace(result) ? userValue : result;        }

        public override MvcHtmlString ViewMinMaxValues(HtmlHelper helper, Field field)
        {
            var sb = new StringBuilder();

            sb.Append("<tr><td class=\"tcolumna1\">Lista:</td>");

            sb.AppendFormat("<td class=\"tcolumna2\">{0}</td></tr>", field.MasterList.Name);

            return MvcHtmlString.Create(sb.ToString());
        }
    }

    public class MasterListFieldMap : SubclassMap<MasterListField>
    {
        public MasterListFieldMap()
        {
            DiscriminatorValue("MasterList");
        }
    }
}