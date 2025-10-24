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
    using System.Threading;
    using Common.Util;
    using Helpers;
    using Network.Web.Helpers;
    using Microsoft.Web.Mvc;


    [FieldImpl("Document", Description = "Campo que permite asignar un documento como valor de un metadato")]
    public class DocumentField : Field
    {
        public virtual IDocumentService DocumentService
        {
            get { return ServiceLocator.Current.GetInstance<IDocumentService>(); }
        }
        public override string Type
        {
            get { return FieldType.Document; }
        }

        public virtual DocumentType DocumentType
        {
            get
            {
                Guid id;

                if (Guid.TryParse(this.MaxValue, out id))
                {

                    var documentType = this.DocumentService.GetDocumentType(id);

                    return documentType;
                }

                return null;
            }


        }

        public override string StringValue(HtmlHelper helper, string value, StaticContent content)
        {
            if (string.IsNullOrEmpty(value)) return helper.Resource("Core, None");
            var clearValue = value.TrimEnd(',');
            Guid documentId;
            if (Guid.TryParse(clearValue, out  documentId))
            {
                var document = this.DocumentService.GetDocument(documentId);
                if (document != null)
                {
                    return string.Format("{0}({1})", document.Name, document.Code);
                }
            }
            return helper.Resource("Core, None");
        }

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value,StaticContent content)
        {
            if (!string.IsNullOrEmpty(value))
            {
                var clearValue = value.TrimEnd(',');
                Guid documentId;
                if (Guid.TryParse(clearValue, out  documentId))
                {
                    var selectedDocument = this.DocumentService.GetDocument(documentId);
                    
                    if (selectedDocument != null)
                    {
                        var folder = helper.DrawFolderInheritance(selectedDocument, "Browser",false);
                        var image = selectedDocument.IsLocked
                                    ? helper.Image(MimeHelper.MimeTypeImageSource(selectedDocument.MainFile != null ? selectedDocument.MainFile.MimeType : string.Empty, true), selectedDocument.MainFile != null ? selectedDocument.MainFile.Name : string.Empty)
                                    : helper.FileImageActionLink(selectedDocument.MainFile, "GetFile", "Documents", new { area = "Document", id = selectedDocument.Code, version = selectedDocument.VersionLabel });
                        string name;
                            if( selectedDocument.IsLocked || selectedDocument.Folder.IsClosed)
                            {
                                name = string.Format("{0} {1}", helper.ActionLink(selectedDocument.Title.SingleString, "Show", "Documents", new { Id = selectedDocument.Code, version = selectedDocument.VersionLabel, area = "Document" }, null).ToHtmlString(),
                                              selectedDocument.IsLocked
                                                  ? string.Format("({0})", helper.Resource("Document, Locked"))
                                                  : string.Empty);
                            }
                            else
                            {
                                name = helper.EditViewLink(selectedDocument.Title.ToString(Thread.CurrentThread.CurrentCulture.Name), "Show", "Edit", "Documents", new { Id = selectedDocument.Code, version = selectedDocument.VersionLabel, area = "Document" }, false);  
                            }

                        return new MvcHtmlString(image.ToHtmlString() + " "+folder.ToHtmlString()+" > "+name);
                    }
                }
            }
            return new MvcHtmlString(helper.Resource("Core, None"));
        }

        public override MvcHtmlString ViewMinMaxValues(HtmlHelper helper, Field field)
        {
            var sb = new StringBuilder();


            if (!string.IsNullOrEmpty(this.MaxValue) && this.DocumentType != null)
            {

                sb.AppendFormat("Tipo de documento es: {0}", this.DocumentType.Name.SingleString);
            }

            return MvcHtmlString.Create(sb.ToString());
        }

        /// <summary>
        /// Listado de tipos documentales raiz para pintar el combo para seleccionar el tipo
        /// </summary>
        public static IList<EntityTypeBase> RootDocumentTypes
        {
            get
            {
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

                var alltypes = documentService.FindAllRootDocumentTypes();

                var list = new List<EntityTypeBase>();

                foreach (var tp in alltypes.ToList())
                {
                    list.Add(tp);
                }

                return list;

            }

        }

        public static MvcHtmlString DropDownDocumentTypes(HtmlHelper helper, string selectedValue)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var allDocumentTypes = documentService.FindAllDocumentTypes().ToList().OrderBy(x => x.Name.SingleString);

            return helper.DropDownList("DocumentMaxValue", new SelectList(allDocumentTypes, "Id", "Name.SingleString", selectedValue), "Seleccione un valor");
        }

        public static MvcHtmlString DefaultValuePopup(HtmlHelper helper, UrlHelper url, string defaultValue, string documentType)
        {
            Document defaultDocument = null;
            var docType = new DocumentType();
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            if (!string.IsNullOrEmpty(defaultValue))
            {
                Guid documentId;
                if (Guid.TryParse(defaultValue, out documentId))
                {
                    defaultDocument = documentService.GetDocument(documentId);
                }
            }
            if (!string.IsNullOrEmpty(documentType))
            {
                Guid documentTypeId;
                if (Guid.TryParse(documentType, out documentTypeId))
                {
                    docType = documentService.GetDocumentType(documentTypeId);

                }
            }

            var popup = CreateHtmlPopup("DocumentDefaultValue", helper, url, docType, defaultDocument);

            return popup;
        }

        private static MvcHtmlString CreateHtmlPopup(string name, HtmlHelper helper, UrlHelper url, DocumentType documentTypeValue, Document defaultDocument)
        {

            var urlPopup = url.Action("Explore", "Browser", new
            {
                area = "Document",
                popupResult = true,
                relationsPopup = false,
                selectedDocument = defaultDocument ?? new Document(),
                hDocumentTypeId = documentTypeValue != null ? documentTypeValue.Id : Guid.Empty,
                prefix = name


            });

            var popup = helper.ModalPopup<Document, Guid>(name,
               urlPopup, "Selección de Documento",
                defaultDocument != null ? new List<Document>() { defaultDocument } : new List<Document>(), DialogTypeResult.Label, true);

            return MvcHtmlString.Create(popup.ToString());
        }

        public override IDictionary<string, string> ValidateDefinition()
        {
            var result = new Dictionary<string, string>();

            Guid defaulValue;
            var hasDefault = Guid.TryParse(this.DefaultValue.TrimEnd(','), out defaulValue);

            if (hasDefault)
            {
                var doc = this.DocumentService.GetDocument(defaulValue);
                if (doc == null)
                {
                    result.Add("DefaultValue", "El documento no existe en la base de datos");

                    return result;
                }

                if (DocumentType != null && doc.EntityType != DocumentType)
                {
                    result.Add("DefaultValue",
                               string.Format(
                                   "El documento seleccionada no es del tipo {0}, del cual debe ser este metadato",
                                   DocumentType));
                }
            }
            return result;
        }

        public override string ValidateValue(string attemptedValue)
        {
            attemptedValue = attemptedValue.TrimEnd(',');

            if (this.Compulsory && string.IsNullOrEmpty(attemptedValue))
            {
                return "El campo es obligatorio";
            }

            if (string.IsNullOrEmpty(attemptedValue))
            {
                return string.Empty;
            }


            Guid documentId;
            if (!Guid.TryParse(attemptedValue, out documentId))
            {
                return "El valor no se puede convertir a un Guid";
            }

            var doc = this.DocumentService.GetDocument(documentId);

            if (doc == null)
            {
                return "El documento no existe en la base de datos";
            }

            if (this.DocumentType != null)
            {

                if (!doc.EntityType.IsEqualsOrIsChildType(this.DocumentType))
                {
                    return
                        string.Format(
                            "El documento seleccionada no es del tipo {0}, del cual debe ser este metadato.",
                            this.DocumentType.Name.SingleString);
                }
                
            }
            return string.Empty;
        }

        public override object Clone()
        {
            var copy = new DocumentField();

            return this.CloneValues(copy);
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            Document selectedDocument = null;



            if (fieldValue != null)
            {

                if (!string.IsNullOrEmpty(fieldValue.Value))
                {
                    fieldValue.Value = fieldValue.Value.TrimEnd(',');
                    Guid documentId;

                    if (Guid.TryParse(fieldValue.Value, out  documentId))
                    {
                        selectedDocument = this.DocumentService.GetDocument(documentId);

                    }
                }
            }

            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);




            var popup = CreateHtmlPopup("field" + field.Id + "_" + field.Schema.Id, helper, urlhelper, this.DocumentType,
                                        selectedDocument);

            return MvcHtmlString.Create(popup.ToString());

        }
    }
}
