namespace Adapting.Document.Models
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Core.Metadata;
    using Core.Web.Models;
    using Domain;
    using Network.Web.Models.Contents;
    using Services;
    using Microsoft.Practices.ServiceLocation;
    using Core.Web.Extensions;
    using System.Web;

    public class CaseFolderTypeFormViewModel :FormViewModel<CaseFolderType, Guid>
    {
        public SelectList AllTypes { get; internal set; }

        public SelectList Workflows { get; set; }        

        public SchemaViewModel SchemaViewModel { get; set; }

        public string[] Cultures { get; set; }

        public Folder RootFolder { get; set; }

        public CaseFolderType RootCaseFolderType { get; set; }
        public IList<EntityTypeBase> RootCaseFolderTypes { get; set; }
        public IList<EntityTypeBase> LockedCaseFolderTypes { get; set; }
        public IList<EntityTypeBase> Versions { get; set; }
        public bool HasNotLinkedCaseFolderTypes { get; set; }
        public EntityTypeBase SelectedItem { get; set; }

        /// <summary>
        /// Indica si estamos en modo de alta
        /// </summary>
        public bool NewMode { get; set; }

        /// <summary>
        /// Indica si estamos en modo de multiples transiciones
        /// </summary>
        public bool MultipleTransition { get; set; }

        /// <summary>
        /// Indica el modo del workflow para ese tipo: Sin workflow, Heredar workflow o workflow propio
        /// </summary>
        public string WorkflowMode { get; set; }

        /// <summary>
        /// Imagen que representa un expediente pequeño y vacio.
        /// </summary>
        public HttpPostedFileBase SmallEmptyCaseFolderImage { get; set; }

        /// <summary>
        /// Imagen que representa un expediente pequeño y lleno.
        /// </summary>
        public HttpPostedFileBase SmallFilledCaseFolderImage { get; set; }

        /// <summary>
        /// Imagen que representa un expediente grande y vacio.
        /// </summary>
        public HttpPostedFileBase LargeEmptyCaseFolderImage { get; set; }

        /// <summary>
        /// Imagen que representa un expediente grande y lleno.
        /// </summary>
        public HttpPostedFileBase LargeFilledCaseFolderImage { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty && (this.Code == Guid.Empty.ToString() || string.IsNullOrEmpty(this.Code));
        }

        public override void UpdateItem(CaseFolderType item)
        {
            item.Code = this.Item.Code;
            item.Description = this.Item.Description;
            item.Name = this.Item.Name;
            item.IsProtected = this.Item.IsProtected;
            item.Workflow = this.Item.Workflow;
            item.NoInheritWorkflow = this.Item.NoInheritWorkflow;
            item.DefaultFolder = this.Item.DefaultFolder;
            item.Parent = this.Item.Parent;
            item.IsLocked = this.Item.IsLocked;
            item.IsStorageType = this.Item.IsStorageType;
            item.AreHoldersBeforeDocuments = this.Item.AreHoldersBeforeDocuments;
        }        

        public override void Validate(Controller controller)
        {
            base.Validate(controller);

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            if (documentService.FindCaseFolderByCodeExceptActual(Item.Code, this.Id).Count > 0)
            {
                controller.ModelState.AddModelError("code", controller.S("CodeEntity", "Messages", controller.S("CaseFolderType", "Document").ToLower()));
            }
        }

        public static string ViewCfType(Guid idCfType)
        {
            var _documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            var cfType = _documentService.GetCaseFolderType(idCfType);
            if (cfType != null)
            {
                return cfType.Name.SingleString;
            }

            return string.Empty;

        }


    }
}
