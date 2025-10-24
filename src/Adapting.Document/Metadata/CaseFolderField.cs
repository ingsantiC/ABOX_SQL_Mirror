namespace Adapting.Document.Metadata
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Attributes;
    using Core.Contents;
    using Core.Metadata;
    using Core.Web.Extensions;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Services;
    using Common.Interfaces;
    using Helpers;
    using Adapting.Core.Web.Helpers;
    using Adapting.Core.Web.Settings;
    using Adapting.Common.Util;

    [FieldImpl("CaseFolder", Description = "Campo que permite asignar un expediente como valor de un metadato")]
    public class CaseFolderField : Field
    {
        public virtual IDocumentService DocumentService
        {
            get { return ServiceLocator.Current.GetInstance<IDocumentService>(); }
        }

        public virtual CaseFolderType CaseFolderType
        {
            get
            {
                Guid id;
                if (Guid.TryParse(this.MaxValue, out id))
                {

                    var caseFolderType = this.DocumentService.GetCaseFolderType(id);

                    return caseFolderType;
                }

                return null;
            }


        }

        public override MvcHtmlString ViewMinMaxValues(HtmlHelper helper, Field field)
        {
            var sb = new StringBuilder();


            if (!string.IsNullOrEmpty(this.MaxValue) && this.CaseFolderType != null)
            {

                sb.AppendFormat("Serie documental es: {0}", this.CaseFolderType.Name.SingleString);
            }

            return MvcHtmlString.Create(sb.ToString());

        }

        /// <summary>
        /// Listado de tipos de expediente raiz para pintar el combo para seleccionar el tipo
        /// </summary>
        public static IList<EntityTypeBase> RootCaseFolderTypes
        {
            get
            {
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

                var alltypes = documentService.FindAllRootCaseFolderTypes();

                var list = new List<EntityTypeBase>();

                foreach (var tp in alltypes.ToList())
                {
                    list.Add(tp);
                }

                return list;

            }

        }



        public override string Type
        {
            get { return FieldType.CaseFolder; }
        }
        public override IDictionary<string, string> ValidateDefinition()
        {
            var result = new Dictionary<string, string>();

            Guid defaulValue;
            var hasDefault = Guid.TryParse(this.DefaultValue.TrimEnd(','), out defaulValue);

            if (hasDefault)
            {
                var folder = this.DocumentService.GetCaseFolder(defaulValue);
                if (folder == null)
                {
                    result.Add("DefaultValue", "El expediente no existe en la base de datos");
                }
                if (CaseFolderType != null && folder.EntityType != CaseFolderType)
                {
                    result.Add("DefaultValue",
                               string.Format(
                                   "El expediente seleccionada no es del tipo {0}, del cual debe ser este metadato",
                                   CaseFolderType));
                }
            }
            return result;
        }

        public override string ValidateValue(string attemptedValue)
        {
            if (this.Compulsory && string.IsNullOrEmpty(attemptedValue))
            {
                return "El campo es obligatorio";
            }
            attemptedValue = attemptedValue.TrimEnd(',');

            if (string.IsNullOrEmpty(attemptedValue))
            {
                return string.Empty;
            }


            Guid caseFolderId;
            if (!Guid.TryParse(attemptedValue, out caseFolderId))
            {
                return "El valor no se puede convertir a un Guid";
            }

            var caseFolder = this.DocumentService.GetCaseFolder(caseFolderId);

            if (caseFolder == null)
            {
                return "El Expediente  no existe en la base de datos";
            }

            if (this.CaseFolderType != null)
            {
                if (!caseFolder.EntityType.IsEqualsOrIsChildType(this.CaseFolderType))
                {
                    return
                      string.Format(
                          "El expediente seleccionada no es del tipo {0}, del cual debe ser este metadato.",
                          this.CaseFolderType.Name.SingleString);
                }

            }
            return string.Empty;
        }

        public override object Clone()
        {
            var copy = new CaseFolderField();

            return this.CloneValues(copy);
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            CaseFolder selectedCaseFolder = null;
            var script = string.Empty;
            var sb = new StringBuilder();
            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);
            string completePath = GetPath();
            var fieldName = string.Format("{0}_{1}", field.Id, field.Schema.Id);

                script += helper.AddScript(urlhelper.Content("~/Content/Javascript/adapting.extensions.fields.CaseFolderLink.js"));
                script += helper.AddScript(urlhelper.Content("~/Content/Javascript/adapting.common.js"));
                script += helper.AddScript(urlhelper.Content("~/Content/Javascript/jquery.fileDownload.js"));


                script += "<script type=\"text/javascript\">" +
                            "var casefolderField = casefolderField || adapting.extensions.fields.CaseFolderLink;" +
                            "$(document).ready(function () {" +
                                 "casefolderField.onReady('" + fieldName + "', '" + completePath + "', '" + field.MaxValue + "', '" + field.MinValue + "');" +
                            "});" +
                        "</script>";

                string value = string.Empty;
                string id = string.Empty;

            if (fieldValue != null)
            {
                if (!string.IsNullOrEmpty(fieldValue.Value))
                {
                    fieldValue.Value = fieldValue.Value.TrimEnd(',');
                    Guid caseFolderId;
                    if (Guid.TryParse(fieldValue.Value, out  caseFolderId))
                    {
                        selectedCaseFolder = this.DocumentService.GetCaseFolder(caseFolderId);
                    }
                    else
                    {
                        selectedCaseFolder = this.DocumentService.GetCaseFolder(fieldValue.Value);
                    }
                    if (selectedCaseFolder != null)
                    {
                        value = selectedCaseFolder.Name;
                        id = selectedCaseFolder.Id.ToString();
                    }
                }
            }

            var htmlResult = string.Empty;
            htmlResult += OrganizationDataBaseLinkHelper.TextBox(fieldName, value, "60", "");
            htmlResult += helper.Hidden(string.Format("field{0}", fieldName), id);
            htmlResult += helper.Hidden("hdocumentCode", content.Code);
           
            return MvcHtmlString.Create(/*image + " " +*/ script + "\n" + htmlResult);
        }

        private static string GetPath()
        {
            var uri = HttpContext.Current.Request.Url;
            var url = uri.AbsoluteUri;

            string protocol = url.Split('/')[0];
            string host = url.Split('/')[2];
            string path = url.Split('/')[3];

            string siteViewMode = GlobalSettings.Current.SiteViewMode;
            string showPath = siteViewMode.ToLower() == "domain" ? "/document/CaseFolders/GetCasefoldersWithFilterType" : string.Format("/{0}/document/CaseFolders/GetCasefoldersWithFilterType", path);

            return string.Format("{0}//{1}{2}", protocol, host, showPath);
        }

        public override string StringValue(HtmlHelper helper, string value, StaticContent content)
        {
            if (string.IsNullOrEmpty(value)) return helper.Resource("Core, None");
            var clearValue = value.TrimEnd(',');
            Guid casefolderId;
            if (Guid.TryParse(clearValue, out  casefolderId))
            {
                var casefolder = this.DocumentService.GetCaseFolder(casefolderId);
                if (casefolder != null)
                {
                    return string.Format("{0}({1})", casefolder.Name, casefolder.Code);
                }
            }
            return helper.Resource("Core, None");
        }

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value,StaticContent content)
        {
            if (!string.IsNullOrEmpty(value))
            {
                var clearValue = value.TrimEnd(',');
                Guid caseFolderId;
                if (Guid.TryParse(clearValue, out  caseFolderId))
                {
                    var selectedCaseFolder = this.DocumentService.GetCaseFolder(caseFolderId);

                    if (selectedCaseFolder != null)
                    {
                        return GetMinFolderInfo(helper, selectedCaseFolder);
                    }
                }
            }

            return new MvcHtmlString(helper.Resource("Core, None"));
        }

        public static MvcHtmlString GetMinFolderInfo(HtmlHelper helper, CaseFolder caseFolder)
        {
            var holderInfo = MvcHtmlString.Empty;
            var state = string.Empty;
            if (caseFolder != null)
            {
                holderInfo = DocumentExtensions.CaseFolderInformation(null, caseFolder);
                if (!string.IsNullOrEmpty(caseFolder.WorkflowState))
                {
                    state = helper.Resource(string.Format("Workflow, {0}", caseFolder.WorkflowState)).SanitizeWorkflow();
                }
            }

            return CreateMinInfoFolder(helper, caseFolder, holderInfo, state);

        }

        private static MvcHtmlString CreateMinInfoFolder(HtmlHelper helper, CaseFolder casefolder, MvcHtmlString caseFolderInfo, string state)
        {
            var result = "";
            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);
            if (casefolder != null)
            {
                //Diferencia de valores entre expedientes y carpetas
                var documentCount = caseFolderInfo.ToString();

                result = "";
                const string formatdivs = "{0}: {1}</br>";
                result += string.Format(formatdivs, helper.Resource("Document, Code"), casefolder.Code);
                result += string.Format(formatdivs + "</br>", helper.Resource("Core, Name"), helper.ActionLink(casefolder.Name, "Contents", "CaseFolders", new {Id = casefolder.Id.ToString(), Area = "Document"}, null));
                result += string.Format(formatdivs, helper.Resource("Core, State"), state);
                result += string.Format(formatdivs, helper.Resource("Document, CaseFolderType"), helper.CaseFolderTypeLink(casefolder.EntityType));
                result += string.Format(formatdivs, helper.Resource("Document, ParentFolder"), helper.FolderLink(casefolder.Parent));
                result += string.Format(formatdivs, helper.Resource("Document, Folders"), casefolder.Folders.Count(x => !x.IsArchived) + " Activas / " + casefolder.Folders.Count(x => x.IsArchived) + " Inactivas");
                result += string.Format(formatdivs, helper.Resource("Document, Documents"), documentCount);
                result += string.Format(formatdivs, helper.Resource("Document, Author"), casefolder.Author);
                result += string.Format(formatdivs, helper.Resource("Document, DateCreated"), casefolder.DateCreated.ToLocalTime());
                result += string.Format(formatdivs, helper.Resource("Document, DateModified"), casefolder.DateModified.ToLocalTime());
            }
            return new MvcHtmlString(result);
        }


        /// <summary>
        /// Dibuja el popup para seleccionar el expediente por defecto.
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="url"></param>
        /// <param name="defaultValue"></param>
        /// <param name="caseFolderType"></param>
        /// <returns></returns>
        public static MvcHtmlString DefaultValuePopup(HtmlHelper helper, UrlHelper url, string defaultValue, string caseFolderType)
        {
            CaseFolder defaultCaseFolder = null;
            CaseFolderType caseFoldType = null;
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            //Buscamos el expediente por defecto
            if (!string.IsNullOrEmpty(defaultValue))
            {

                Guid caseFolderId;
                if (Guid.TryParse(defaultValue, out caseFolderId))
                {
                    defaultCaseFolder = documentService.GetCaseFolder(caseFolderId);
                }
            }

            //Buscamos el tipo de expediente por defecto
            if (!string.IsNullOrEmpty(caseFolderType))
            {
                Guid caseFolderTypeId;
                if (Guid.TryParse(caseFolderType, out caseFolderTypeId))
                {
                    caseFoldType = documentService.GetCaseFolderType(caseFolderTypeId);

                }
            }

            var popup = CreateHtmlPopup("CaseFolderDefaultValue", helper, url, caseFoldType, defaultCaseFolder);

            var image = helper.FolderImage("file.gif");

            return MvcHtmlString.Create(image.ToHtmlString()+" "+popup.ToHtmlString());
        }


        private static MvcHtmlString CreateHtmlPopup(string name, HtmlHelper helper, UrlHelper url, CaseFolderType caseFolderType, CaseFolder defaultCaseFolder)
        {

            var urlPopup = url.Action("ShowPopupFolderSelectionWithFilter", "Folders",
                                          new
                                          {
                                              id = defaultCaseFolder == null ? Guid.Empty : defaultCaseFolder.Id,
                                              area = "Document",
                                              singleResult = true,
                                              labelName = name,
                                              popupHolderSelector = false,
                                              SimpleCaseFolderResult = true,
                                              prefix = name,
                                              popupName = name,
                                              allowSelectOnlyCaseFolders=true,
                                              CaseFolderType = caseFolderType != null ? caseFolderType.Id : Guid.Empty
                                          });
            var popup = helper.ModalPopup<CaseFolder, Guid>(name,
                                                              urlPopup,
                                                              "Selección de Expediente.",
                                                              defaultCaseFolder != null
                                                                  ? new List<CaseFolder> { defaultCaseFolder }
                                                                  : new List<CaseFolder>(), true);


            return MvcHtmlString.Create(popup.ToString());
        }
    }
}
