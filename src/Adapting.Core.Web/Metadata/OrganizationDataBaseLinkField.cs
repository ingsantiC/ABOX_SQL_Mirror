using Adapting.Core.Web.Helpers;
using Adapting.Core.Web.Util;
using MvcContrib.UI.Html;

namespace Adapting.Core.Web.Metadata
{
    using FluentNHibernate.Mapping;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Attributes;
    using Core.Contents;
    using Membership;
    using Core.Metadata;
    using Extensions;
    using Settings;
    using Microsoft.Practices.ServiceLocation;
    using Adapting.Common.Lucene;

    [FieldImpl("OrganizationDataBaseLink", Description = "Campo para crear y editar organizaciones.", Searchable = true)]
    public class OrganizationDataBaseLinkField : Field
    {
        public override string Type
        {
            get { return "OrganizationDataBaseLink"; }
        }

        private IAuthorizationService _authorizationService;

        private IAuthorizationService AuthorizationService
        {
            get { return _authorizationService ?? (_authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>());}
        }

        public virtual IUserService UserService
        {
            get { return ServiceLocator.Current.GetInstance<IUserService>(); }
        }

        public override IDictionary<string, string> ValidateDefinition()
        {
            var result = new Dictionary<string, string>();

            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            if(!string.IsNullOrEmpty(DefaultValue))
            {
                Organization organization = userService.GetOrganization(DefaultValue);

                if (organization == null)
                {
                    result.Add("DefaultValue", string.Format("el valor \"{0}\" no corresponde al código de una organización.", DefaultValue));
                }
            }

            OrganizationType organizationType = userService.GetOrganizationType(MinValue);

            if (organizationType == null)
            {
                result.Add("MinValue", string.Format("el valor \"{0}\" no corresponde al código de un tipo de organización.", MinValue));
            }
            
            Guid guid;
            if (Guid.TryParse(MaxValue, out guid))
            {
                Organization parentOrganization = userService.GetOrganization(guid);

                if (parentOrganization == null)
                {
                    result.Add("MaxValue", string.Format("el valor \"{0}\" no corresponde al Id de una organización.", MaxValue));
                }
            }
            else
            {
                Organization parentOrganization = userService.GetOrganization(MaxValue);

                if (parentOrganization == null)
                {
                    result.Add("MaxValue", string.Format("el valor \"{0}\" no corresponde al Id de una organización.", MaxValue));
                }
            }

            return result;
        }

        public override string ValidateValue(string attemptedValue)
        {
            if (Compulsory && string.IsNullOrEmpty(attemptedValue))
            {
                return HttpContext.Current.Resource("Core, NotEmpty");
            }

            if (!string.IsNullOrEmpty(attemptedValue))
            {
                var org = GetOrganization(attemptedValue);

                if (org == null)
                {
                    return "La organización no existe en la base de datos.";
                }
            }               

            return string.Empty;
        }

        public override object Clone()
        {
            var organizationDataBaseLink = new OrganizationDataBaseLinkField();
            return CloneValues(organizationDataBaseLink);
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            var scripts = string.Empty;
            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);

            var fieldName = string.Format("{0}_{1}", field.Id, field.Schema.Id);

            // Incluir css, scripts, etc
            scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/adapting.common.js"));
            scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/adapting.extensions.fields.organizationDataBaseLink.js"));
            scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/jquery.fileDownload.js"));

            string completePath = GetPath();

            scripts += "<script type=\"text/javascript\">" +
                           "var organizationDataBaseLinkField = organizationDataBaseLinkField || adapting.extensions.fields.organizationDataBaseLink;" +
                           "$(document).ready(function () {" +
                                "organizationDataBaseLinkField.onReady('" + fieldName + "', '" + completePath + "', '" + field.MinValue + "', '" + field.MaxValue +"');" +
                                "$('#ajax-indicator').ajaxStop(function () { $('#" + fieldName + "orgForm').show(); });" + 
                           "});" +
                       "</script>";
            
            // Consulta de organización
            string value = string.Empty;
            string id = string.Empty;

            if(fieldValue != null && !string.IsNullOrEmpty(fieldValue.Value) && fieldValue.Value != Guid.Empty.ToString())
            {
                var userService = ServiceLocator.Current.GetInstance<IUserService>();

                Organization org = null;
                Guid guid;

                if(Guid.TryParse(fieldValue.Value, out guid))
                {
                    org = userService.GetOrganization(guid);
                }
                else
                {
                    org = userService.GetOrganization(fieldValue.Value);
                }

                if(org != null)
                {
                    if (org.Enabled)
                    {
                        value = org.Name;
                    }
                    else
                    {
                        value = string.Format("{0} (Inactivo)", org.Name);
                    }

                    id = org.Id.ToString();
                }
            }

            // Creación del metadato
            var htmlResult = string.Empty;
            htmlResult += OrganizationDataBaseLinkHelper.TextBox(fieldName, value, "60", "");

            var linkNew = AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Organization_New" }) ?
                    "<span id='" + fieldName + "new'><a href=\"javaScript:newOrganization('" + fieldName + "', '" + field.MinValue + "', '" + field.MaxValue + "');\">Nueva</a></span>&nbsp;" : "";

            // Si no existe la organización
            if (string.IsNullOrEmpty(id))
            {
                htmlResult += "<span id='" + fieldName + "Actions'>" +

                              linkNew +
                              "<span id='" + fieldName + "edit' style='display:none'><a href=\"javaScript:editOrganization('" + fieldName + "', '" + field.MinValue + "', '" + field.MaxValue + "');\">Editar</a></span>&nbsp;" +
                              "<span id='" + fieldName + "view' style='display:none'></span>&nbsp;" +
                              "<span id='" + fieldName + "print' style='display:none'></span>" +

                              "</span>";
            }
            // Si existe la organización
            else
            {
                var organizationLink = helper.ActionLink("Ver", "Show", "Organizations", new { area = "Network", id = id }, new { });

                htmlResult += "<span id='" + fieldName + "Actions'>" +

                              linkNew +
                              "<span id='" + fieldName + "edit' style='display:none'><a href=\"javaScript:editOrganization('" + fieldName + "', '" + field.MinValue + "', '" + field.MaxValue + "');\">Editar</a></span>&nbsp;" +
                              "<span id='" + fieldName + "view'>" + organizationLink + "</span>&nbsp;" +
                              "<span id='" + fieldName + "print'><a href=\"javaScript:generateTag('" + fieldName + "');\">Etiquetar</a></span>" +

                              "</span>";
            }

            htmlResult += helper.Hidden(string.Format("field{0}", fieldName), id);
            htmlResult += helper.Hidden("hdocumentCode", content.Code);
            return MvcHtmlString.Create(scripts + htmlResult);
        }

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            Organization organization = null;

            if (helper.ViewData.Model != null  && helper.ViewData.Model.GetType().Name == "SearchFormViewModel")
            {
                if (!string.IsNullOrEmpty(value))
                {
                    Guid guid;
                    if (Guid.TryParse(value, out guid))
                    {
                        organization = userService.GetOrganization(guid);
                    }
                    else
                    {
                        organization = userService.GetOrganization(value);
                    }

                    if (organization != null)
                    {
                        StringBuilder stringBuilder = new StringBuilder();
                        stringBuilder.Append(string.Format("{0} ({1})", organization.Name, organization.Code));
                        return new MvcHtmlString(stringBuilder.ToString());
                    }
                }

                return new MvcHtmlString(helper.Resource("Core, None"));
            }

            if(!string.IsNullOrEmpty(value))
            {
                Guid guid;
                if (Guid.TryParse(value, out guid))
                {
                    organization = userService.GetOrganization(guid);
                }
                else
                {
                    organization = userService.GetOrganization(value);
                }

                if(organization != null)
                {
                    StringBuilder stringBuilder = new StringBuilder();

                    // Code
                    stringBuilder.Append(string.Format("Código: {0}", organization.Code));
                    stringBuilder.Append("<br/>");

                    // Name
                    var organizationLink = helper.ActionLink(organization.Name, "Show", "Organizations",
                                           new { area = "Network", id = organization.Id }, new { });

                    if (organization.Enabled)
                    {
                        stringBuilder.Append(string.Format("Nombre: {0}", organizationLink.ToHtmlString()));
                    }
                    else
                    {
                        var organizationString = organizationLink.ToHtmlString();
                        var indexLabel = organizationString.IndexOf("</a>");

                        if (indexLabel >= 0)
                        {
                            organizationString = organizationString.Insert(indexLabel, " (Inactivo)");
                        }

                        stringBuilder.Append(string.Format("Nombre: {0}", organizationString));
                    }

                    stringBuilder.Append("<br/>");

                    // Metadatos obligatorios
                    var fieldValues = organization.Content.FieldValues;
                    if (fieldValues != null && fieldValues.Count > 0)
                    {
                        stringBuilder.Append("<br/>");

                        var model = helper.ViewData.Model;
                        var typeTmp = model != null ? model.GetType().BaseType : null;
                        var item = (typeTmp != null) ? typeTmp.GetProperty("Item") : null;

                        StaticContent staticContent = null;

                        if (item != null && item.CanRead)
                        {
                            staticContent = item.GetValue(model, null) as StaticContent;
                        }

                        var compulsoryFields = fieldValues.Where(x => x.Field.Compulsory);

                        foreach (var fieldValue in compulsoryFields.OrderBy(x => x.Field.Position))
                        {
                            stringBuilder.Append(string.Format("{0}: {1}", fieldValue.Field.Name.ToString(), fieldValue.Field.ViewValue(helper, fieldValue.Value, staticContent)));
                            stringBuilder.Append("<br/>");
                        }
                    }

                    var scripts = string.Empty;
                    var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);
                    
                    scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/adapting.common.js"));
                    scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/adapting.extensions.fields.organizationDataBaseLink.js"));
                    scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/jquery.fileDownload.js"));

                    var config = FileUtils.LoadPrintConfig();
                    string disablePrintLabelT;
                    var disablePrintLabel = false;
                    if (config.TryGetValue("disablePrintLabel", out disablePrintLabelT))
                    {
                        bool.TryParse(disablePrintLabelT, out disablePrintLabel);
                    }
                    if (!disablePrintLabel)
                    {
                        var generateTag = "<div><a href=\"javaScript:generateTagInViewMode('" + value + "');\" style=\"vertical-align: middle;\"><img style=\"vertical-align: middle;\" src=\"" + helper.ResolveUrl("~/Content/Images/label.png") + "\"></img>&nbsp;Generar Etiqueta destinatario</a></div>";
                        stringBuilder.Append(generateTag);
                    }
                    

                    return new MvcHtmlString(scripts + stringBuilder);
                }

                return new MvcHtmlString(helper.Resource("Core, None"));    
            }

            return new MvcHtmlString(helper.Resource("Core, None"));
        }

        public override MvcHtmlString ViewMinMaxValues(HtmlHelper helper, Field field)
        {
            return MvcHtmlString.Empty;
        }

        public override MvcHtmlString DrawSearchHtml(HtmlHelper helper, Field field, Core.Search.MetadataCriteriaPair criteria, string name)
        {
            var scripts = string.Empty;
            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);

            var fieldName = "value_" + criteria.Order + "_" + name;

            criteria.SelectedOperator = criteria.SelectedOperator == OperatorSearchType.None ? OperatorSearchType.Someone : criteria.SelectedOperator;

            // Incluir css, scripts, etc
            scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/adapting.common.js"));
            scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/adapting.extensions.fields.organizationDataBaseLinkForSearch.js"));

            string completePath = GetPathForSearch();

            scripts += criteria != null && criteria.SelectedOperator == OperatorSearchType.Someone ?
                "<script type=\"text/javascript\">" +
                    "var organizationDataBaseLinkFieldForSearch = organizationDataBaseLinkFieldForSearch || adapting.extensions.fields.organizationDataBaseLinkForSearch;" +
                    "$(document).ready(function () {" +
                        "organizationDataBaseLinkFieldForSearch.onReady('" + fieldName + "', '" + completePath + "', '" + field.MinValue + "', '" + field.MaxValue + "', true);" +
                    "});" +
                    "function prevent(e) { e.preventDefault(); }" +
                "</script>"
                :
                "<script type=\"text/javascript\">" +
                            "var organizationDataBaseLinkFieldForSearch = organizationDataBaseLinkFieldForSearch || adapting.extensions.fields.organizationDataBaseLinkForSearch;" +
                            "$(document).ready(function () {" +
                                "organizationDataBaseLinkFieldForSearch.onReady('" + fieldName + "', '" + completePath + "', '" + field.MinValue + "', '" + field.MaxValue + "');" +
                            "});" +
                            "function prevent(e) { e.preventDefault(); }"+
                        "</script>";

            var drawForSearch = DrawForSearch(helper, criteria.Value, fieldName);


            // Cración del metadato
            var htmlResult = string.Empty;

            if (string.IsNullOrEmpty(criteria.Value))
            {
                htmlResult += criteria != null && criteria.SelectedOperator == OperatorSearchType.Someone ? "<br><b>" + helper.Resource("Core, Organization") + ":</b>" : string.Empty;
                htmlResult += helper.TextBox("visible" + fieldName);
                htmlResult += criteria != null && criteria.SelectedOperator == OperatorSearchType.Someone ? "<a href='#' onclick=\"prevent(event); $(\'#visible" + fieldName+"\').val(''); \">" + helper.Resource("Core, Clear") + "</a>" : string.Empty;
                htmlResult += helper.Hidden(fieldName);

                if (criteria != null && criteria.SelectedOperator == OperatorSearchType.Someone)
                {
                    htmlResult += drawForSearch;
                }
            }
            else
            {
                var orgName = string.Empty;

                Guid guid;
                if (Guid.TryParse(criteria.Value, out guid))
                {
                    var userService = ServiceLocator.Current.GetInstance<IUserService>();
                    Organization organization = userService.GetOrganization(guid);

                    if (organization != null)
                    {
                        orgName = organization.Name;
                    }
                }

                htmlResult += criteria != null && criteria.SelectedOperator == OperatorSearchType.Someone ? "<br><b>" + helper.Resource("Core, Organization") + ":</b>" : string.Empty;
                htmlResult += helper.TextBox("visible" + fieldName, orgName);
                htmlResult += criteria != null && criteria.SelectedOperator == OperatorSearchType.Someone ? "<a href='#' onclick=\"prevent(event); $(\'#visible" + fieldName + "\').val('');\">" + helper.Resource("Core, Clear") + "</a>" : string.Empty;
                htmlResult += helper.Hidden(fieldName, criteria.Value);

                if (criteria != null && criteria.SelectedOperator == OperatorSearchType.Someone)
                {
                    htmlResult += drawForSearch;
                }
            }

            return MvcHtmlString.Create(scripts + htmlResult);
        }

        public override string StringValue(HtmlHelper helper, string value, StaticContent content)
        {
            var org = GetOrganization(value);

            if (org != null)
            {
                var stringBuilder = new StringBuilder();
                stringBuilder.AppendLine(string.Format("{0}", org.Name));

                var orgFieldValues = org.Content.FieldValues;

                if (orgFieldValues != null)
                {
                    IEnumerable<FieldValue> nombreContactoList = orgFieldValues.Where(x => x.Field.Code == "NombreContacto");
                    if (nombreContactoList.Count() > 0)
                    {
                        var nombreContactoFieldValue = nombreContactoList.FirstOrDefault();
                        stringBuilder.AppendLine(string.Format("{0}", nombreContactoFieldValue.Value));
                    }

                    IEnumerable<FieldValue> direccionList = orgFieldValues.Where(x => x.Field.Code == "Direccion");
                    if (direccionList.Count() > 0)
                    {
                        var direccionFieldValue = direccionList.FirstOrDefault();
                        stringBuilder.AppendLine(string.Format("{0}", direccionFieldValue.Value));
                    }

                    IEnumerable<FieldValue> ciudadList = orgFieldValues.Where(x => x.Field.Code == "Ciudad");
                    if (ciudadList.Count() > 0)
                    {
                        var ciudadFieldValue = ciudadList.FirstOrDefault();

                        IEnumerable<FieldValue> departamentoList = orgFieldValues.Where(x => x.Field.Code == "Departamento");
                        var depart = "";
                        if (departamentoList.Count() > 0)
                        {
                            var departamentoFieldValue = departamentoList.FirstOrDefault();
                            depart = string.Format(", {0}", departamentoFieldValue.Value);
                        }
                        stringBuilder.AppendLine(string.Format("{0}{1}", ciudadFieldValue.Value, depart));
                    }

                    IEnumerable<FieldValue> paisList = orgFieldValues.Where(x => x.Field.Code == "Pais");
                    if (paisList.Count() > 0)
                    {
                        var paisFieldValue = paisList.FirstOrDefault();
                        stringBuilder.AppendLine(string.Format("{0}", paisFieldValue.Value));
                    }
                }

                return stringBuilder.ToString();
            }
            
            return helper.Resource("Core, None");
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

        private string DrawForSearch(HtmlHelper helper, string value, string mainFieldName)
        {
            var htmlResult = "<div id=\"mainContainer" + mainFieldName + "\">" +
                    "<b>" + helper.Resource("Core, Selected") + "</b>" +
                    "<div id=\"Permisosseleccionados\">" +
                        "<div id=\"picker-target-holder-" + mainFieldName + "\" class=\"picker-target-list\" style=\"min-height: 50px;min-width: 100px;\">" +
                            helper.GetOrganizations(value, mainFieldName) +
                        "</div>" +
                    "</div>" +
                "</div>";

            return htmlResult;
        }

        public static IList<EntityTypeBase> RootOrganizationTypes
        {
            get
            {
                var userService = ServiceLocator.Current.GetInstance<IUserService>();
                var allOrganizationTypes = userService.FindAllRootOrganizationTypes();
                var list = new List<EntityTypeBase>();

                foreach (var otype in allOrganizationTypes.ToList())
                {
                    list.Add(otype);
                }
                
                return list;

            }
        }

        private static string GetPath()
        {
            var uri = HttpContext.Current.Request.Url;
            var url = uri.AbsoluteUri;

            string protocol = url.Split('/')[0];
            string host = url.Split('/')[2];
            string path = url.Split('/')[3];

            string siteViewMode = GlobalSettings.Current.SiteViewMode;
            string showPath = siteViewMode.ToLower() == "domain" ? "/Core/OrganizationDataBaseLink/GetOrganizations" : string.Format("/{0}/Core/OrganizationDataBaseLink/GetOrganizations", path);

            return string.Format("{0}//{1}{2}", protocol, host, showPath);
        }

        private static string GetPathForSearch()
        {
            var uri = HttpContext.Current.Request.Url;
            var url = uri.AbsoluteUri;

            string protocol = url.Split('/')[0];
            string host = url.Split('/')[2];
            string path = url.Split('/')[3];

            string siteViewMode = GlobalSettings.Current.SiteViewMode;
            string showPath = siteViewMode.ToLower() == "domain" ? "/Core/OrganizationDataBaseLink/GetOrganizationsForSearch" : string.Format("/{0}/Core/OrganizationDataBaseLink/GetOrganizationsForSearch", path);

            return string.Format("{0}//{1}{2}", protocol, host, showPath);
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

    }

    public class OrganizationDataBaseLinkFieldMap : SubclassMap<OrganizationDataBaseLinkField>
    {
        public OrganizationDataBaseLinkFieldMap()
        {
            DiscriminatorValue("OrganizationDataBaseLink");
        }
    }
}