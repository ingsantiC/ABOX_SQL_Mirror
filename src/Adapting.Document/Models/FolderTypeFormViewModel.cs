namespace Adapting.Document.Models
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Adapting.Document.Domain;
    using Adapting.Document.Services;
    using Adapting.Network.Web.Models.Contents;
    using Microsoft.Practices.ServiceLocation;
    using System.Web;

    public class FolderTypeFormViewModel : FormViewModel<FolderType, Guid>
    {
        public SelectList AllTypes { get; internal set; }

        public SelectList Workflows { get; set; }

        public SchemaViewModel SchemaViewModel { get; set; }

        public string[] Cultures { get; set; }

        /// <summary>
        /// Imagen que representa una carpeta pequeña y vacia.
        /// </summary>
        public HttpPostedFileBase SmallEmptyFolderImage { get; set; }

        /// <summary>
        /// Imagen que representa una carpet pequeño y llena.
        /// </summary>
        public HttpPostedFileBase SmallFilledFolderImage { get; set; }

        /// <summary>
        /// Imagen que representa una carpeta grande y vacia.
        /// </summary>
        public HttpPostedFileBase LargeEmptyFolderImage { get; set; }

        /// <summary>
        /// Imagen que representa una carpeta grande y llena.
        /// </summary>
        public HttpPostedFileBase LargeFilledFolderImage { get; set; }
      

        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(FolderType item)
        {
            item.Code = this.Item.Code;
            item.Description = this.Item.Description;
            item.Name = this.Item.Name;
            item.IsProtected = this.Item.IsProtected;
            item.FolderAutomatismDocuments = this.Item.FolderAutomatismDocuments;
            item.FolderAutomatismCasefolders = this.Item.FolderAutomatismCasefolders;

            item.Workflow = this.Item.Workflow;
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            if (documentService.FindFolderTypeByCodeExceptActual(Item.Code, this.Id).Count > 0)
            {
                controller.ModelState.AddModelError("code", controller.S("CodeEntity", "Messages", controller.S("FolderType", "Document").ToLower()));
            }
        }
    }
}
