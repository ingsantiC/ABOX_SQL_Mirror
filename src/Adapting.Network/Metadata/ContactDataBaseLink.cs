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
    using Adapting.Network.Providers;  
    using System.ComponentModel.Composition.Hosting;
    using Adapting.Common.Lucene;

    [FieldImpl("ContactDataBaseLink", Description = "Campo para crear y editar contactos.", Searchable = true)]
    public class ContactDataBaseLinkField : Field
    {


        public override string Type
        {
            get { return "ContactDataBaseLink"; }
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

            if(string.IsNullOrEmpty(MinValue))
            {
                result.Add("MinValue", "Seleccione al menos un tipo de contacto.");
            }        

           
            return result;
        }

        public override string ValidateValue(string attemptedValue)
        {
            if (Compulsory && string.IsNullOrEmpty(attemptedValue))
            {
                return HttpContext.Current.Resource("Core, NotEmpty");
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
            var allowEdit = false;
            var allowCreate = false;
            var fvContactType = "";
            var fieldName = string.Format("{0}_{1}", field.Id, field.Schema.Id);
            string completePath = GetPath();
            string value = string.Empty;
            string id = string.Empty;
            MvcHtmlString contactViewLink = null;
            string code = string.Empty;

            if (fieldValue != null && !string.IsNullOrEmpty(fieldValue.Value))
            {
                value = fieldValue.Value;
            }

            // Incluir css, scripts, etc
            scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/adapting.common.js"));        
            scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/adapting.extensions.fields.contactDataBaseLink.js"));
            scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/jquery.fileDownload.js"));
            
            if (!string.IsNullOrEmpty(field.MaxValue))
            {
                var allowEditOrCreate = field.MaxValue.Split(',');

                allowCreate = allowEditOrCreate.Any(x => x == "allowCreate");

                allowEdit = allowEditOrCreate.Any(x => x == "allowEdit");              

            }                       
                   

            if (!string.IsNullOrEmpty(field.MinValue) && !string.IsNullOrEmpty(value))
            {
                var typesSelected = field.MinValue.Split(',');
                var provider = ServiceLocator.Current.GetInstance<BaseContactProvider>();

                foreach (var typeSelected in typesSelected)
                {
                    var type = provider.GetContactType(typeSelected);

                    if (type != null)
                    {
                        var catalog = new AssemblyCatalog(type.Assembly);
                        var container = new CompositionContainer(catalog);

                        var baseContactService = container.GetExportedValues<IBaseContactService>().FirstOrDefault();

                        BaseContact baseContact = null;

                        Guid guid;

                        if (baseContactService != null)
                        {
                            baseContact = Guid.TryParse(value, out guid) ? baseContactService.GetBaseContact(guid) : baseContactService.GetBaseContact(value);
                        }

                        if (baseContact != null)
                        {
                            value = baseContact.Name +" "+baseContact.LastName;
                            code = baseContact.Code;
                            id = baseContact.Id.ToString();
                            contactViewLink = helper.ActionLink("Ver", "Show", typeSelected, new { area = typeSelected, id = id }, new { });
                            fvContactType = typeSelected;
                            break;
                        }
                    }
                }
            }

            scripts += "<script type=\"text/javascript\">" +
                           "var contactDataBaseLinkField = contactDataBaseLinkField || adapting.extensions.fields.contactDataBaseLink;" +
                           "$(document).ready(function () {" +
                                "contactDataBaseLinkField.onReady('" + fieldName + "', '" + completePath + "', '" + field.MinValue + "', '" + allowEdit + "', '" + fvContactType + "');" +
                                "$('#ajax-indicator').ajaxStop(function () { $('#" + fieldName + "contactForm').show(); });" +
                           "});" +
                       "</script>";

            // Creación del metadato 
            var htmlResult = string.Empty;
            htmlResult += ContactDataBaseLinkHelper.TextBox(fieldName, value, "60", "");

            var linkNew = "";

            if (allowCreate)
            {
                linkNew = AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Contact_New" }) ?
                    "<span id='" + fieldName + "new'><a href=\"javaScript:newContact('" + fieldName + "', '" + field.MinValue + "', '" + allowEdit + "');\">Nuevo</a></span>&nbsp;" : "";
            }            

            // Si no existe el contacto
            if (string.IsNullOrEmpty(id))
            {
                
                htmlResult += "<span id='" + fieldName + "Actions'>" + linkNew +
                "<span id='" + fieldName + "edit' style='display:none'><a href=\"javaScript:editContact('" + fieldName + "', '" + fvContactType + "', '" + allowEdit + "');\">Editar</a></span>&nbsp;" +
                "<span id='" + fieldName + "view' style='display:none'></span>&nbsp;" +
                            "</span>";
            }
            // Si existe el contacto
            else
            {
                if (code.ToLower() == "cronos_noasignado" || code == "999999999")
                {
                    htmlResult += "<span id='" + fieldName + "Actions'>" + linkNew +
                              "<span id='" + fieldName + "edit' style='display:none' ><a href=\"javaScript:editContact('" + fieldName + "', '" + fvContactType + "', '" + false + "');\">Editar</a></span>&nbsp;" +
                              "<span id='" + fieldName + "view' style='display:none' >" + contactViewLink + "</span>&nbsp;" +
                              "</span>";
                }
                else
                {
                    htmlResult += "<span id='" + fieldName + "Actions'>" + linkNew +
                              "<span id='" + fieldName + "edit'><a href=\"javaScript:editContact('" + fieldName + "', '" + fvContactType + "', '" + allowEdit + "');\">Editar</a></span>&nbsp;" +
                              "<span id='" + fieldName + "view'>" + contactViewLink + "</span>&nbsp;" +
                              "</span>";
                }
                    
            }

            htmlResult += helper.Hidden(string.Format("field{0}", fieldName), id);
            htmlResult += helper.Hidden(string.Format("{0}typeSelected", fieldName), fvContactType);
            htmlResult += helper.Hidden("hdocumentCode", content != null ? content.Code : string.Empty);   
            
            return MvcHtmlString.Create(scripts + htmlResult);

        }

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value)
        {

            if (!string.IsNullOrEmpty(this.MinValue) && !string.IsNullOrEmpty(value))
            {
                var typesSelected = this.MinValue.Split(',');
                var provider = ServiceLocator.Current.GetInstance<BaseContactProvider>();
                MvcHtmlString result = null;

                foreach (var typeSelected in typesSelected)
                {
                    var type = provider.GetContactType(typeSelected);

                    if (type != null)
                    {
                        var catalog = new AssemblyCatalog(type.Assembly);
                        var container = new CompositionContainer(catalog);

                        var baseContactService = container.GetExportedValues<IBaseContactService>().FirstOrDefault();

                        BaseContact baseContact = null;

                        Guid guid;

                        if (baseContactService != null)
                        {
                            baseContact = Guid.TryParse(value, out guid) ? baseContactService.GetBaseContact(guid) : baseContactService.GetBaseContact(value);
                        }

                        if (baseContact != null)
                        {
                            result = baseContactService.GetMetadataView(baseContact, helper);
                            break;
                        }
                    }                                
                }

                if (result != null)
                {
                    return result;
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
            const bool allowEdit = false;
            const string fvContactType = "";
            var fieldName = string.Format("{0}_{1}", field.Id, field.Schema.Id);
            string completePath = GetPath();
            string value = string.Empty;
            string id = string.Empty;

            // Incluir css, scripts, etc
            scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/adapting.common.js"));
            scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/adapting.extensions.fields.contactDataBaseLink.js"));
            scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/jquery.fileDownload.js"));

            criteria.SelectedOperator = criteria.SelectedOperator == OperatorSearchType.None ? OperatorSearchType.Someone : criteria.SelectedOperator;

            scripts += criteria != null && criteria.SelectedOperator == OperatorSearchType.Someone ? "<script type=\"text/javascript\">" +
                           "var contactDataBaseLinkField = contactDataBaseLinkField || adapting.extensions.fields.contactDataBaseLink;" +
                           "$(document).ready(function () {" +
                                "contactDataBaseLinkField.onReady('" + fieldName + "', '" + completePath + "', '" + field.MinValue + "', '" + allowEdit + "', '" + fvContactType + "true');" +
                                "$('#ajax-indicator').ajaxStop(function () { $('#" + fieldName + "contactForm').show(); }); }); </script>" : 
                                
                        "<script type=\"text/javascript\">" +
                           "var contactDataBaseLinkField = contactDataBaseLinkField || adapting.extensions.fields.contactDataBaseLink;" +
                           "$(document).ready(function () {" +
                                "contactDataBaseLinkField.onReady('" + fieldName + "', '" + completePath + "', '" + field.MinValue + "', '" + allowEdit + "', '" + fvContactType + "');" +
                                "$('#ajax-indicator').ajaxStop(function () { $('#" + fieldName + "contactForm').show(); }); }); </script>";

            // Creación del metadato 
            var htmlResult = string.Empty;
            htmlResult += ContactDataBaseLinkHelper.TextBox(fieldName, value, "20", "");

            // Si no existe el contacto
            if (string.IsNullOrEmpty(id))
            {
                htmlResult += "<span id='" + fieldName + "Actions'>" + "<span id='" + fieldName + "view' style='display:none'></span>&nbsp;" + "</span>";
            }

            htmlResult += helper.Hidden(string.Format("field{0}", fieldName), id);
            htmlResult += helper.Hidden(string.Format("{0}typeSelected", fieldName), fvContactType);
            htmlResult += helper.Hidden("value_0_SpecificMetadata");

            if (criteria != null && criteria.SelectedOperator == OperatorSearchType.Someone)
            {
                htmlResult += criteria != null && criteria.SelectedOperator == OperatorSearchType.Someone ? "<a href='#1' onclick= $(\'#" + fieldName + "\').val(''); \">" + helper.Resource("Core, Clear") + "</a>" : string.Empty;
                htmlResult += "<div id=\"mainContainer" + "mainContainervalue_0_SpecificMetadata" + "\">" +
                    "<b>" + helper.Resource("Core, Selected") + "</b>" +
                    "<div id=\"Permisosseleccionados\">" +
                        "<div id=\"picker-target-holder-" + "value_0_SpecificMetadata" + "\" class=\"picker-target-list\" style=\"min-height: 50px;min-width: 100px;\">" +
                        "</div>" +
                    "</div>" +
                "</div>";
            }

            return MvcHtmlString.Create(scripts + htmlResult);
        }

        public override string StringValue(HtmlHelper helper, string value, StaticContent content)
        {
            
            if (content == null)
            {
                //Cuando content es null, se muestra el nombre del contacto (para el valor por defecto en la definición del metadato).
                var baseContact = GetBaseContact(value);

                if (baseContact != null)
                {
                    
                    return baseContact.Name;
                }       
               
            }

            var result = "";

            if (!string.IsNullOrEmpty(this.MinValue) && !string.IsNullOrEmpty(value))
            {
                var typesSelected = this.MinValue.Split(',');
                var provider = ServiceLocator.Current.GetInstance<BaseContactProvider>();               

                foreach (var typeSelected in typesSelected)
                {
                    var type = provider.GetContactType(typeSelected);

                    if (type != null)
                    {
                        var catalog = new AssemblyCatalog(type.Assembly);
                        var container = new CompositionContainer(catalog);

                        var baseContactService = container.GetExportedValues<IBaseContactService>().FirstOrDefault();

                        BaseContact baseContact = null;

                        Guid guid;

                        if (baseContactService != null)
                        {
                            baseContact = Guid.TryParse(value, out guid) ? baseContactService.GetBaseContact(guid) : baseContactService.GetBaseContact(value);
                        }
                        
                        if (baseContact != null)
                        {
                            
                            result = baseContactService.GetMetadataString(baseContact, helper);
                            break;
                        }
                    }

                    if (result != null)
                    {
                        return result;
                    }                  
                }
            }
            
            return string.Empty;           
            
        }

        private BaseContact GetBaseContact(string value)
        {

            BaseContact baseContact = null;

            if (!string.IsNullOrEmpty(this.MinValue) && !string.IsNullOrEmpty(value))
            {
                var typesSelected = this.MinValue.Split(',');
                var provider = ServiceLocator.Current.GetInstance<BaseContactProvider>();                

                foreach (var typeSelected in typesSelected)
                {
                    var type = provider.GetContactType(typeSelected);

                    if (type != null)
                    {
                        var catalog = new AssemblyCatalog(type.Assembly);
                        var container = new CompositionContainer(catalog);

                        var baseContactService = container.GetExportedValues<IBaseContactService>().FirstOrDefault();

                        Guid guid;

                        if (baseContactService != null)
                        {
                            baseContact = Guid.TryParse(value, out guid) ? baseContactService.GetBaseContact(guid) : baseContactService.GetBaseContact(value);
                        }

                        if (baseContact != null)
                        {                         
                            break;
                        }
                    }
                }
            }

            return baseContact;

        }


        public static Dictionary<string, string> GetContactTypes
        {
            get
            {
                BaseContactProvider BaseContactProvider = new BaseContactProvider();

                var dictTypes = new Dictionary<string, string>();

                if (BaseContactProvider != null)
                {
                    foreach (var type in BaseContactProvider.FindAllContactTypes())
                    {
                        dictTypes.Add(type, HttpContext.Current.Resource("Core, " + type));
                    }
                }      
           
                return dictTypes;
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
            string showPath = siteViewMode.ToLower() == "domain" ? "/Core/BaseContact/GetBaseContacts" : string.Format("/{0}/Core/BaseContact/GetBaseContacts", path);

            return string.Format("{0}//{1}{2}", protocol, host, showPath);
        }

    }

    public class ContactDataBaseLinkFieldMap : SubclassMap<ContactDataBaseLinkField>
    {
        public ContactDataBaseLinkFieldMap()
        {
            DiscriminatorValue("ContactDataBaseLink");
        }
    }
}