

namespace Adapting.Document.Models
{
    using System.Collections.Generic;
    using Domain;
    using Helpers;
    using NHibernate;
    using System;
    using Adapting.Document.Services;
    using Microsoft.Practices.ServiceLocation;
    using System.Web.Mvc;
    using Adapting.Core.Web.Extensions;
    using Microsoft.Web.Mvc;
    using Adapting.Core.Application;
    using System.Linq;
    using Adapting.Core.Metadata;
    using System.Web.Mvc.Html;

    public class CaseFolderBrowserViewModel : BrowserViewModelBase
    {
        private IConfigurationService _ConfigurationService;
        private IConfigurationService ConfigurationService
        {
            get { return _ConfigurationService ?? (_ConfigurationService = ServiceLocator.Current.GetInstance<IConfigurationService>()); }
        }

        private IDocumentService _documentService;
        private IDocumentService DocumentService { get { return this._documentService ?? (this._documentService = ServiceLocator.Current.GetInstance<IDocumentService>()); } }

        private ICustomFieldService _customFieldService;
        private ICustomFieldService CustomFieldService { get { return this._customFieldService ?? (this._customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>()); } }
        /// <summary>
        /// Obtiene/Establece el tipo documental relacionado al folder actual.
        /// </summary>
        /// <value>
        /// Tipo documental relacionado al folder actual.
        /// </value>
        public DocumentType ParentFolderCurrentRelatedDocumentType { get; set; }
        
        /// <summary>
        /// Obtiene/Establece si el tipo documental realcionado es fijo(no puede ser modificado).
        /// </summary>
        /// <value>
        /// 	<c>true</c> si el tipo documental relacionado es fijo; de lo contrario, <c>false</c>.
        /// </value>
        public bool IsParentFolderCurrentRelatedDocumentTypeFixed { get; set; }

        /// <summary>
        /// Obtiene/Establece Tipo de expediente relacionado al folder actual.
        /// </summary>
        /// <value>
        /// Tipo de expediente relacionado al folder actual.
        /// </value>
        public CaseFolderType ParentFolderCurrentRelatedCaseFolderType { get; set; }

        /// <summary>
        /// Obtiene/Establece si la serie documental realcionada es fija(no puede ser modificado).
        /// </summary>
        /// <value>
        /// 	<c>true</c> si la serie documental relacionada es fija; de lo contrario, <c>false</c>.
        /// </value>
        public bool IsParentFolderCurrentRelatedCasefolderTypeFixed { get; set; }

        public string Code { get; set; }

        public string Prefix { get; set; }
        
        public virtual CaseFolder Item { get; set; }

        public virtual IList<ExpectedDocumentGridItem> GridItems { get; set; }

        public virtual IList<ExpectedDocumentGridItem> GridCaseFolderElements { get; set; }

        public CaseFolderBrowserFilter Filter { get; set; }

        public bool PopupMultiDocumentResult { get; set;}

        /// <summary>
        /// Si es true muestra el selector multiple de expedientes en popup
        /// </summary>
        public bool PopupMultiCaseFolderResult { get; set; }

        /// <summary>
        /// Si es true muestra un selector de documentos esperados de expedientes (Huecos)
        /// </summary>
        public bool PopupHolderSelector { get; set; }


        public bool RelationsPopup { get; set; }

        public Document SelectedDocument { get; set; }

        public Folder SelectedFolder { get; set; }

        public IQueryOver<Folder, Folder> SubFoldersQuery { get; set; }

        /// <summary>
        /// Indica si puede editar el contenido actual
        /// </summary>
        public bool CanEditContent { get; set; }

        /// <summary>
        /// Indica si puede añadir hijos al contenido actual (se requiere Control Total)
        /// </summary>
        public bool CanAddChildren { get; set; }

        public bool CanNewCaseFolder { get; set; }

        public bool CanNewFolder { get; set; }

        public bool CanNewDocument { get; set; }

        public bool CanCopyDocument { get; set; }

        /// <summary>
        /// Indica si hay que ocultar el explorador para el usuario actual
        /// </summary>
        public bool HideBrowser { get; set; }

        public virtual Dictionary<Guid, string> CaseFoldersDocumentTypesHolders { get; set; }

        public IQueryOver<Document, Document> AllowedDocuments { get; set; }

        public bool CanChangeDocumentTypeOnHolder { get; set; }

        /// <summary>
        /// Indica si se va a mostrar o no la división de las subcarpetas y expedientes
        /// </summary>
        public bool ShowSubFoldersList { get; set; }

        public IList<CaseFolderHolder> GetDocumentsInHolders()
        {
            if (this.Item == null)
                return new List<CaseFolderHolder>();

            return DocumentService.FindAllCaseFoldeHolders().Where(x => x.CaseFolder == this.Item && x.IsRemove == false).ToList();
        }

        public int CountDocumentInHolder(IList<CaseFolderHolder> documentsInHolders, CaseFolderElement holder)
        {
            if (documentsInHolders == null || holder == null)
                return 0;

            return documentsInHolders.Where(x => x.CaseFolderElement == holder).Count();
        }

        public bool IsReference(IList<CaseFolderHolder> documentsInHolders, Document doc)
        {
            if (documentsInHolders == null || doc == null)
                return false;

            return documentsInHolders.FirstOrDefault(x => x.Document.Id == doc.Id && x.IsReference) != null;
        }

        public MvcHtmlString ShowTittleFormat(IList<CaseFolderHolder> documentsInHolders, Document doc, HtmlHelper helper)
        {
            if(doc == null)
                return MvcHtmlString.Create(string.Empty);
            var caseFolderHolder = documentsInHolders.FirstOrDefault(x => x.Document.Id == doc.Id);

            if(caseFolderHolder == null)
            {
                return helper.ActionLink(doc.Title.SingleString, "Show", "Documents", new { Id = doc.Id, area = "Document" }, null);
            }
            else
            {
                var hueco = $"<span class=\"nombrehueco\">{caseFolderHolder.CaseFolderElement.Name} ({caseFolderHolder.CaseFolderElement.Code}): </span> ";
                return MvcHtmlString.Create(hueco + helper.ActionLink($"{doc.Title.SingleString}", "Show", "Documents", new { Id = doc.Id, area = "Document" }, null).ToString());
            }

        }

        public MvcHtmlString GetFormat(HtmlHelper helper, UrlHelper url, Document doc)
        {
            try
            {
                if (DocumentSettings.Current.ShowDocumentFormatInCasefolderContentsView)
                {
                    if (doc != null)
                    {
                        var paperFormat = CustomFieldService.GetFieldValueContent(doc, "Sop.Defecto.P");

                        if (paperFormat != null && bool.TryParse(paperFormat.Value, out bool _p))
                        {
                            if (_p)
                                return helper.Image(url.Content("~/Content/Images/paper.png"), helper.Resource("FORMATO PAPEL"), new { Class = "file_format", id = "p1" });
                        }
                        var electronicFormat = CustomFieldService.GetFieldValueContent(doc, "Sop.Defecto.El");

                        if (electronicFormat != null && bool.TryParse(electronicFormat.Value, out bool _e))
                        {
                            if (_e)
                                return helper.Image(url.Content("~/Content/Images/electronic.png"), helper.Resource("FORMATO ELECTRONICO"), new { Class = "file_format", id = "p2" });

                        }

                        var otherFormat = CustomFieldService.GetFieldValueContent(doc, "Sop.Defecto.O");
                        if (otherFormat != null && bool.TryParse(otherFormat.Value, out bool _o))
                        {
                            if (_o)
                                return helper.Image(url.Content("~/Content/Images/object.png"), helper.Resource("FORMATO OBJETO"), new { Class = "file_format", id = "p3" });

                        }

                        return helper.Image(url.Content("~/Content/Images/reject.png"), helper.Resource("OTRO FORMATO"), new { Class = "file_format", id = "p4" });
                    }


                }
            }
            catch (Exception)
            {

                return helper.Image(url.Content("~/Content/Images/reject.png"), helper.Resource("OTRO FORMATO"), new { Class = "file_format", id = "p4" });
            }

            return MvcHtmlString.Create(string.Empty);
        }
    }
}
