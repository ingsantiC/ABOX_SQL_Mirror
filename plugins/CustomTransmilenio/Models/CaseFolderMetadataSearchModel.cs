namespace Adapting.CustomTransmilenio.Models
{
using System;
using System.Web;
using System.Web.Mvc;
using Core.Web.Models;
using NHibernate.Validator.Engine;
using Network.Web.Models;
using Adapting.Core.Metadata;
using System.Collections.Generic;
using MvcContrib.Pagination;
using Adapting.Common.Interfaces;
    using Adapting.Core.Membership;
    using Microsoft.Practices.ServiceLocation;
    using Adapting.Network.Providers;
    using System.ComponentModel.Composition.Hosting;
    using System.Linq;
    using Adapting.Core.Web.Settings;
    using System.Web.Mvc.Html;
    using Adapting.Core.Web.Helpers;
    using Adapting.Core.Web.Extensions;
    using NHibernate;
    using Adapting.Document.Domain;
    using Adapting.Common.Util;
    using System.Text;
    using Adapting.Document.Services;

    public  class CaseFolderMetadataSearchModel : BaseViewModel, IViewModel
    {
        private IUserService userServices;

    

        private IUserService UserServices { get { return this.userServices ?? (this.userServices = ServiceLocator.Current.GetInstance<IUserService>()); } }

        public ICustomFieldService customFieldService { get; set; }

        private ICustomFieldService CustomFieldService { get { return this.customFieldService ?? (this.customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>()); } }

        public string MetaCodeCaseFolder { get; set; }
        public string MetaCodeCaseFolderSub { get; set; }
        public Field Meta_1 { get; set; }
        public Field Meta_2 { get; set; }
        public Field Meta_3 { get; set; }
        public string MetaValue_0 { get; set; }
        public string MetaValue_1 { get; set; }
        public string MetaValue_2 { get; set; }
        public string MetaValue_3 { get; set; }
        public string ProductionOffice { get; set; }
        public bool IsClosed { get; set; }
        public DateTime? MinimumCreationDate { get; set; }
        public DateTime? MaximumCreationDate { get; set; }

        public string NumbersPagination { get; set; }
        public string Objeto { get; set; }

        public TrdVersion TrdVersion { get; set; }

        public string TrdVersionValue { get; set; }

        public IPagination<CaseFolder> PagedItems { get; set; }
        public ListInfo DocumentsListInfo { get; set; }

        public int listCaseFolderCount { get; set; }

        public string Items { get; set; }

        public InvalidValue[] Validate()
        {
            throw new NotImplementedException();
        }

        public void Validate(Controller controller)
        {
            throw new NotImplementedException();
        }

        public ListInfo ListInfo
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }

        public string FormAction
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }

        public string[] Cultures
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }
        public string GetValueMetadata(Document document, string code)
        {
            var fieldValue = CustomFieldService.GetFieldValueContent(document, code);
            if (fieldValue == null)
            {
                return string.Empty;
            }
            switch (fieldValue.Field.Type.ToLower())
            {
                case "contactdatabaselink":
                    if (fieldValue != null && !string.IsNullOrEmpty(fieldValue.RawValue))
                    {
                        var contact = CustomFieldService.GetValueMetadataContactDataBaseLink(fieldValue);
                        if (contact != null)
                        {
                            var result = contact?.Name + contact?.LastName + "(" + contact?.Code + ")";
                            return result;
                        }
                    }
                    break;
                case "customorganizationdatabaselink":
                    if (fieldValue != null && !string.IsNullOrEmpty(fieldValue.RawValue))
                    {
                        Guid resultGuid = Guid.Empty;
                        if (Guid.TryParse(fieldValue.RawValue, out resultGuid))
                        {
                            var ogranization = UserServices.GetOrganization(resultGuid);
                            var result = ogranization?.Name + "(" + ogranization?.Code + ")";
                            return result;
                        }

                    }

                    break;
                default:
                    if (fieldValue != null && !string.IsNullOrEmpty(fieldValue.RawValue))
                    {
                        var result = fieldValue.RawValue;
                        return result;
                    }
                    break;
            }
            return string.Empty;
        }

        public MvcHtmlString DrawSearchHtml(HtmlHelper helper, Field field, CaseFolderMetadataSearchModel model, string metadataName)
        {

            var scripts = string.Empty;
            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);
            var allowEdit = false;
            var fvContactType = "";
            var fieldName = string.Format("{0}_{1}", field.Id, field.Schema.Id);
            string completePath = GetPath();
            string value = string.Empty;
            string id = string.Empty;

            // Incluir css, scripts, etc
            scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/adapting.common.js"));
            scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/adapting.extensions.fields.contactDataBaseLink.js"));
            scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/jquery.fileDownload.js"));



            scripts +=
                        "<script type=\"text/javascript\">" +
                           "var contactDataBaseLinkField = contactDataBaseLinkField || adapting.extensions.fields.contactDataBaseLink;" +
                           "$(document).ready(function () {" +
                                "contactDataBaseLinkField.onReady('" + fieldName + "', '" + completePath + "', '" + field.MinValue + "', '" + allowEdit + "', '" + fvContactType + "');" +
                                "$('#ajax-indicator').ajaxStop(function () { $('#" + fieldName + "contactForm').show(); }); }); </script>";

            // Creación del metadato 
            var htmlResult = string.Empty;
            BaseContact contact = null;
            string nameContact = string.Empty;
            switch (metadataName)
            {
                case "metaValue_1":
                    if (!string.IsNullOrEmpty(model.MetaValue_1))
                    {
                        contact = GetBaseContactFromField(model.Meta_1.MinValue, model.MetaValue_1);
                        nameContact = contact?.Name + contact?.LastName;
                    }
                    htmlResult += ContactDataBaseLinkHelper.TextBox(fieldName, nameContact, "20", "");
                    htmlResult += helper.Hidden(string.Format("field{0}", fieldName), contact?.Id);
                    break;
                case "metaValue_2":
                    if (!string.IsNullOrEmpty(model.MetaValue_2))
                    {
                        contact = GetBaseContactFromField(model.Meta_2.MinValue, model.MetaValue_2);
                        nameContact = contact?.Name + contact?.LastName;
                    }
                    htmlResult += ContactDataBaseLinkHelper.TextBox(fieldName, nameContact, "20", "");
                    htmlResult += helper.Hidden(string.Format("field{0}", fieldName), contact?.Id);
                    break;
                default:
                    if (!string.IsNullOrEmpty(model.MetaValue_3))
                    {
                        contact = GetBaseContactFromField(model.Meta_3.MinValue, model.MetaValue_3);
                        nameContact = contact?.Name + contact?.LastName;
                    }
                    htmlResult += ContactDataBaseLinkHelper.TextBox(fieldName, nameContact, "20", "");
                    htmlResult += helper.Hidden(string.Format("field{0}", fieldName), contact?.Id);
                    break;
            }


            // Si no existe el contacto
            //if (string.IsNullOrEmpty(id))
            //{
            //    htmlResult += "<span id='" + fieldName + "Actions'>" + "<span id='" + fieldName + "view' style='display:none'></span>&nbsp;" + "</span>";
            //}

            htmlResult += helper.Hidden(string.Format("{0}typeSelected", fieldName), fvContactType);
            htmlResult += helper.Hidden("value_0_SpecificMetadata");



            return MvcHtmlString.Create(scripts + htmlResult);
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

        public string GetOrganizationFromFieldName(string idOrganization)
        {
            string result = string.Empty;

            if (Guid.TryParse(idOrganization, out var resultGuid))
            {
                var Organization = UserServices.GetOrganization(resultGuid);
                result = Organization.Name;
            }

            return result;
        }

        public string GetEntityTypeFromFieldName(string idEntityType)
        {
            string result = string.Empty;

            if (Guid.TryParse(idEntityType, out var resultGuid))
            {
                var entityType = CustomFieldService.GetEntityType(resultGuid);
                result = entityType.Name.SingleString + "("+ entityType.Code + ")";
            }

            return result;
        }

        private BaseContact GetBaseContactFromField(string minValue, string value)
        {
            if (string.IsNullOrEmpty(minValue) || string.IsNullOrEmpty(value)) return null;

            var baseContactTypeNames = minValue.Split(',');
            var provider = ServiceLocator.Current.GetInstance<BaseContactProvider>();

            //Esto retorna el primer baseContact que encuentre, si se desea que retorne varios se debe modificar por un listado
            foreach (var baseContactTypeName in baseContactTypeNames)
            {
                var baseContactType = provider.GetContactType(baseContactTypeName);

                if (baseContactType != null)
                {
                    var catalog = new AssemblyCatalog(baseContactType.Assembly);
                    var container = new CompositionContainer(catalog);
                    var baseContactService = container.GetExportedValues<IBaseContactService>().FirstOrDefault();

                    if (baseContactService != null)
                    {
                        BaseContact baseContact;

                        if (Guid.TryParse(value, out var resultGuid))
                        {
                            baseContact = baseContactService.GetBaseContact(resultGuid);
                        }
                        else
                        {
                            baseContact = baseContactService.GetBaseContact(value);
                        }

                        if (baseContact != null) return baseContact;
                    }
                }
            }
            return null;
        }

        public string GetCodeSerie(string guid)
        {
            Guid.TryParse(guid, out var guidEntity);
            string codeSerie = string.Empty;
            var entityTypeforCodeserie = CustomFieldService.GetEntityType(guidEntity);
            var caracteres = entityTypeforCodeserie?.Code.Length;
            if (entityTypeforCodeserie != null)
            {
                try
                {
                    if (caracteres <= 8 || entityTypeforCodeserie.Code == "80201.302")
                    {
                        codeSerie = entityTypeforCodeserie?.Code;
                    }
                    else
                    {
                        if (!entityTypeforCodeserie.Parent.Code.Contains("."))
                        {
                            codeSerie = entityTypeforCodeserie?.Code;
                        }
                        else
                        {
                            codeSerie = entityTypeforCodeserie?.Parent?.Code;
                        }
                    }
                }
                catch (Exception)
                {

                    codeSerie = string.Empty;
                }
            }
            return codeSerie;
        }
        public string GetCodeSubserie(string guid)
        {
            Guid.TryParse(guid, out var guidEntity);
            string codeSubserie = string.Empty;
            var entityTypeforCodeSubserie = CustomFieldService.GetEntityType(guidEntity);
            var caracteres = entityTypeforCodeSubserie?.Code.Length;
            if (entityTypeforCodeSubserie != null)
            {
                try
                {
                    if (caracteres >= 9)
                    {
                        codeSubserie = entityTypeforCodeSubserie.Code;
                    }
                }
                catch (Exception)
                {

                    codeSubserie = string.Empty;
                }
            }
            return codeSubserie;
        }

        public List<SelectListItem> SelectTrdVersion()
        {
            var trdVerisonService = ServiceLocator.Current.GetInstance<ITrdVersionService>();
            List<SelectListItem> options = new List<SelectListItem>();

            foreach (var trd in trdVerisonService.TrdVersions)
            {
                options.Add(new SelectListItem { Value = trd.Id.ToString(), Text = trd.VersionLabel });
            }

            return options;
        }
    }
}
