namespace Adapting.Document.Models
{
    using System;
    using System.Collections.Generic;
    using System.Web;
    using System.Web.Mvc;
    using Core.Metadata;
    using Core.Template;
    using Core.Web.Models;
    using Domain;
    using Core.Web.Extensions;
    using Network.Models.Template;
    using Network.Web.Models.Contents;
    using Services;
    using Microsoft.Practices.ServiceLocation;
    using Network.Helpers;
    using Core.Web.Settings;

    public class DocumentTypeFormViewModel : FormViewModel<DocumentType, Guid>
    {
        public HttpPostedFileBase Image { get; set; }
        public string[] Cultures { get; set; }
        public SelectList AllTypes { get; internal set; }
        public IList<EntityTypeBase> RootDocumentTypes { get; set; }
        public IList<EntityTypeBase> LockedDocumentTypes { get; set; }
        public IList<EntityTypeBase> Versions { get; set; }
        public bool HasNotLinkedDocumentTypes { get; set; }
        public SelectList Workflows { get; set; }
        public SchemaViewModel SchemaViewModel { get; set; }
        public EntityTypeBase RootDocumentType { get; set; }
        public EntityTypeBase SelectedItem { get; set; }
        public Folder RootFolder { get; set; }

        /// <summary>
        /// Indica el modo del workflow para ese tipo: Sin workflow, Heredar workflow o workflow propio
        /// </summary>
        public string WorkflowMode { get; set; }

        /// <summary>
        /// Indica si será entrada, salida, normal
        /// </summary>
        public string ModeType { get; set; }

        /// <summary>
        /// Indica si estamos en modo de alta
        /// </summary>
        public bool NewMode { get; set; }

        /// <summary>
        /// Indica si estamos en modo de multiples transiciones
        /// </summary>
        public bool MultipleTransition { get; set; }

        public SelectList AllTemplates { get; set; }
        public Template DefaultTemplate { get; set; }
        public Template ShowTemplate { get; set; }


        public SelectList AllMailingSummaryTemplates { get; set; }
        public Template DefaultMailingSummaryTemplate { get; set; }
        public Template ShowMailingSummaryTemplate { get; set; }

        public SelectList AllListSummaryTemplates { get; set; }
        public Template DefaultListSummaryTemplate { get; set; }
        public Template ShowListSummaryTemplate { get; set; }

        /// <summary>
        /// Indica el modo de la plantilla para ese tipo: Heredar plantilla o plantilla propia
        /// </summary>
        public TemplateMode TemplateMode { get; set; }


        /// <summary>
        /// Indica el modo de la plantilla (resumen de mailing) para ese tipo: Heredar plantilla o plantilla propia
        /// </summary>
        public TemplateMode MailingSummaryTemplateMode { get; set; }

        /// <summary>
        /// Indica el modo de la plantilla (resumen de listado) para ese tipo: 
        /// Heredar plantilla o plantilla propia
        /// </summary>
        public TemplateMode ListSummaryTemplateMode { get; set; }

        /// <summary>
        /// Utilizado para listar las plantillas de tipo formulario en la pestaña de plantillas
        /// </summary>
        public TemplateListViewModel TemplateListViewModel { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(DocumentType item)
        {
            if (!this.IsNew() && Item.Parent == null)
            {
                item.Parent = null;
            }
            else
            {
                item.Parent = this.Item.Parent;    
            }
            
            item.Code = this.Item.Code;
            item.Name = this.Item.Name;
            item.Versionable = this.Item.Versionable;
            item.Description = this.Item.Description;
            item.DefaultFolder = this.Item.DefaultFolder;
            item.IsLocked = this.Item.IsLocked;
            item.Record = Item.Record;
            item.IsProtected = this.Item.IsProtected;

            item.Workflow = this.Item.Workflow;
            item.NoInheritWorkflow = this.Item.NoInheritWorkflow;

            item.NoInheritTemplate = Item.NoInheritTemplate;
            item.Template = Item.Template;
            item.NoInheritMailingSummaryTemplate = Item.NoInheritMailingSummaryTemplate;
            item.MailingSummaryTemplate = Item.MailingSummaryTemplate;
            item.NoInheritListSummaryTemplate = Item.NoInheritListSummaryTemplate;
            item.ListSummaryTemplate = Item.ListSummaryTemplate;

            item.OnlyForms = Item.OnlyForms;
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);
            
            if (Item.Parent==null && Item.Code != DocumentType.RootCode)
            {
                controller.ModelState.AddModelError("hDocumentTypeId", controller.S("DocumentTypeParent", "Document"));
            }
            
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            if (documentService.FindDocumentTypesByCodeExceptActual(Item.Code,this.Id).Count > 0)
            {
                controller.ModelState.AddModelError("code", controller.S("CodeEntity", "Messages",controller.S("DocumentType","Document").ToLower()));
            }

            if (this.Image != null && this.Image.ContentLength > 0 && !Common.Validation.ValidationHelpers.IsSupportedExtension(this.Image.FileName,GlobalSettings.Current.SupportedImageExtensions))
            {
                controller.ModelState.AddModelError("Image", controller.Resource("Core, UnSupportedExtension", ListExtensions.ToString(GlobalSettings.Current.SupportedImageExtensions)));
            }

            if (TemplateMode == TemplateMode.OwnTemplate && Item.Template == null)
            {
                controller.ModelState.AddModelError("Template", controller.S("SelectTemplate", "Mailing"));
            }

            if (ListSummaryTemplateMode == TemplateMode.OwnTemplate && Item.ListSummaryTemplate == null)
            {
                controller.ModelState.AddModelError("SummaryTemplate", controller.S("SelectTemplate", "Mailing"));
            }

            if (MailingSummaryTemplateMode == TemplateMode.OwnTemplate && Item.MailingSummaryTemplate == null)
            {
                controller.ModelState.AddModelError("MailingSummaryTemplate", controller.S("SelectTemplate", "Mailing"));
            }
        }

        public static string ViewDocType(Guid idCodType)
        {
            var _documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            var docType = _documentService.GetDocumentType(idCodType);
            if (docType != null)
            {
                return docType.Name.SingleString;
            }

            return string.Empty;

        }
    }
}
