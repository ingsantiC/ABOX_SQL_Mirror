namespace Adapting.Document.Controllers
{
    using System;
    using System.Collections.Generic;
    using Common.Attributes;
    using Common.Interfaces;
    using Common.Util;
    using Core.Contents;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Workflow;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Network.Web.Models.Contents;
    using Services;
    using Adapting.Core.Membership;
    using System.Web.Mvc;
    using Adapting.Core.Metadata;
    using System.Configuration;
    using System.IO;
    using System.Xml;
    using System.Text;
    using Adapting.Network.Models;

    [ManagesEntity("Document")]
    [Area("Document")]
    public class DocumentPermissionsController : CommonController<Document, Guid, DocumentPermissionsListViewModel, DocumentPermissionsFormViewModel>
    {
        public IDocumentService DocumentService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public IContentService ContentService { get; set; }
        public IAuthorizationService authorizationService { get; set; }
        public IUserService userService { get; set; }
        private ICustomFieldService customFieldService;
        private ICustomFieldService CustomFieldService { get { return this.customFieldService ?? (this.customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>()); } }
        private static ICustomFieldService staticustomFieldService;
        private static ICustomFieldService StaticCustomFieldService { get { return staticustomFieldService ?? (staticustomFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>()); } }
        protected override Document LoadItem(DocumentPermissionsFormViewModel model)
        {
            Document document;

            if (!string.IsNullOrEmpty(model.DocumentCode))
            {
                document = string.IsNullOrEmpty(model.DocumentVersion) ? DocumentService.GetActiveDocumentVersionByCode(model.DocumentCode) : DocumentService.GetDocumentByCodeAndVersion(model.DocumentCode, model.DocumentVersion);
                model.Id = document.Id;
            }
            else
            {
                document = DocumentService.GetDocument(model.Id);
            }

            return document;
        }
        protected override void LoadFormModelData(DocumentPermissionsFormViewModel model)
        {
            model.CanAssignPermissions = AuthorizationService.CheckAccess(HttpContext.User, new[] { "Permission_Edit" });
            
            
            if (model.CanAssignPermissions)
            {
                if (model.Item != null && model.Item.Folder != null)
                {
                    model.CanAssignPermissions = !model.Item.Folder.IsClosed;
                }
            }
            var StaticContent = ContentService.GetContent(model.Item.Id);
            if (StaticContent != null)
            {
                model.LevelRiskPermissionViewModel = new LevelRiskPermissionViewModel();
                model.LevelRiskPermissionViewModel.Id = model.Item.Id;
                model.LevelRiskPermissionViewModel.CanPermission_Edit = AuthorizationService.CheckAccess(HttpContext.User, new[] { "LevelRiskPermission_Edit" });
                model.LevelRiskPermissionViewModel.CanPermission_View = AuthorizationService.CheckAccess(HttpContext.User, new[] { "LevelRiskPermission_View" });
                model.LevelRiskPermissionViewModel.CanPermission_New = AuthorizationService.CheckAccess(HttpContext.User, new[] { "LevelRiskPermission_New" });
                model.LevelRiskPermissionViewModel.CanPermission_Delete = AuthorizationService.CheckAccess(HttpContext.User, new[] { "LevelRiskPermission_Delete" });
                model.LevelRiskPermissionViewModel.CanPermission_All = (model.CanAssignPermissions && model.LevelRiskPermissionViewModel.CanPermission_Delete && model.LevelRiskPermissionViewModel.CanPermission_New);
                model.LevelRiskPermissionViewModel.RiskLevelInformation = (StaticContent.RiskLevelInformation ?? "0");
                try
                {
                    model.LevelRiskPermissionViewModel.expirydaterisk_reserved = StaticContent.MotiveRiskInformation?.Split('ß')[0];
                    model.LevelRiskPermissionViewModel.MotiveRiskInformation = StaticContent.MotiveRiskInformation?.Split('ß')[1];
                }
                catch (Exception)
                {
                    model.LevelRiskPermissionViewModel.expirydaterisk_reserved = "";
                    model.LevelRiskPermissionViewModel.MotiveRiskInformation = "";
                }
                
                try
                {
                    if (StaticContent.ExpiryDateRiskInformation != null)
                    {
                        model.LevelRiskPermissionViewModel.ExpiryDateRiskInformation = StaticContent.ExpiryDateRiskInformation;
                    }
                    else
                    {
                        model.LevelRiskPermissionViewModel.ExpiryDateRiskInformation = "";
                    }
                    model.LevelRiskPermissionViewModel.IsAssignPermission = StaticContent.IsAssingPermission.ToString();
                    model.LevelRiskPermissionViewModel.IsExecutePermission = StaticContent.IsExecutePermission.ToString();
                }
                catch (Exception)
                {
                    model.LevelRiskPermissionViewModel.IsAssignPermission = "";
                }
            }
            model.PermissionsViewModel = new StaticPermissionsViewModel(model.Item);
        }

        protected override void OnNew(DocumentPermissionsFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnEdit(DocumentPermissionsFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnSave(DocumentPermissionsFormViewModel model, Document item)
        {
            throw new NotImplementedException();
        }

        protected override void OnDelete(DocumentPermissionsFormViewModel model, Document item)
        {
            throw new NotImplementedException();
        }

        protected override void OnShow(DocumentPermissionsFormViewModel model)
        {
            // Si el workflow esta habilitado            
            var result = this.ValueProvider.GetValue("transition");

            if (DocumentSettings.Current.HasDocumentWorkflow && result != null)
            {
                // Si ha fallado la ejecución de una transición por no cumplir una guarda, muestro el mensaje
                var workflowContext = new WorkflowContextBase
                {
                    User = HttpContext.User,
                    Content = model.Item
                };

                var transitionInfo = WorkflowService.GetTransitionWithCheckedGuard(result.AttemptedValue, model.Item, workflowContext);

                if (transitionInfo != null && transitionInfo.GuardFails)
                {
                    TempData[MessageType.Info] = transitionInfo.GuardFailMessage;
                }
            }

            var documentSettings = ServiceLocator.Current.GetInstance<IDocumentSettings>();
            model.CanChangeDocumentTypeOnHolder = documentSettings.ChangeDocTypeOnHolder;
        }

        protected override PageInfo GetPageInfo(DocumentPermissionsFormViewModel model)
        {
            var pageInfo = new PageInfo
            {
                Title = this.Resource("Document, Document") + "," + model.Item.Title.ToString(),
                Crumbs = new List<ListAction>
                                {
                                    new ListAction(this.Resource("Document, Documents"), "Explore",
                                                   new {Controller = "Browser",Id=model.Item.Parent.Id})
                                }
            };

            return pageInfo;
        }

        protected override IList<ListAction> GetFormActions(DocumentPermissionsFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (model.CanAssignPermissions)
            {
                actions.Add
                              (
                                  model.Item.NoInheritPermissions
                                      ?  new ListAction("InheritPermissions",
                                                       this.Resource("Document, InheritPermissions"),
                                                       new {Id = model.Item.Id, Controller="StaticPermissions", Area="Network"})
                                      : new ListAction("NotInheritPermissions",
                                                       this.Resource("Document, NotInheritPermissions"),
                                                       new {Id = model.Item.Id, Controller="StaticPermissions", Area="Network"})
                              );
            }

            // Si el documento no esta bloqueado, o el que lo ha bloqueado es el usuario actual Y tiene permiso para editar
            if ((!model.Item.IsLocked || model.Item.LockedBy == HttpContext.User.Identity.Name || (HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.SuperUser)))
                && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Edit" }) && AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), HttpContext.User, model.Item)
                && (model.Item.Parent != null && model.Item.Parent as Folder != null && !(model.Item.Parent as Folder).IsClosed)) // No pertenece a un expediente o carpeta cerrada
            {
                actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Code, version = model.Item.VersionLabel, Controller = "Documents", area = "Document" }));

                AddViewAndEditAction(model.Item, actions);
            }

            if (/*!model.Item.IsRecord &&*/ !model.Item.Folder.IsClosed)
            {
                if (model.Item.IsLocked && ((AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Unlock" }) || model.Item.LockedBy == HttpContext.User.Identity.Name || HttpContext.User.IsInRole(Role.Admin)) || (HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.SuperUser))))
                {
                    actions.Add(new ListAction("UnLock", this.Resource("Document, UnLock"), new { Id = model.Item.Code, Controller = "Documents", area = "Document" }));
                }
                else
                {
                    if (!model.Item.IsLocked && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Lock" }) && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Edit" }))
                    {
                        actions.Add(new ListAction("Lock", this.Resource("Document, Lock"), new { Id = model.Item.Code, Controller = "Documents", area = "Document" }));
                    }
                }
            }

            if (DocumentSettings.Current.HasRecords)
            {
                if (!model.Item.IsRecord && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_ConvertToRecord" }))
                {
                    if (((DocumentType)model.Item.EntityType).Record && !model.Item.IsDraft)
                    {
                        actions.Add(new ListAction("DocumentToRecord", this.Resource("Document, ConvertToRercord"), this.Resource("Document, ConvertToRecordAlert"), new { Id = model.Item.Code, Controller = "Documents", area = "Document" }));
                    }
                }
                else
                {
                    if (model.Item.IsRecord && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Edit", "Document_AvoidRecord" }, AccessCheckOperators.And) && !model.Item.Folder.IsClosed)
                    {
                        actions.Add(new ListAction("RecordToDocument", this.Resource("Document, AvoidRecord"), new { Id = model.Item.Code, Controller = "Documents", area = "Document" }));
                    }
                }
            }

            if (!model.Item.IsDraft && !model.Item.IsRecord && !model.Item.IsArchived && !model.Item.Folder.IsClosed &&
                (!model.Item.IsLocked || (model.Item.IsLocked && model.Item.LockedBy == HttpContext.User.Identity.Name))  // Y no esta bloqueado
                && (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner)
                    || HttpContext.User.Identity.Name == model.Item.Author || AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Edit"})))
            //&& AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_ConvertToDraft" }))  // Y tengo permiso                
            {
                actions.Add(new ListAction("ConvertToDraft", this.Resource("Document, ConvertToDraft"), this.Resource("Document, ConvertToDraftAlert"), new { Id = model.Item.Code, Controller = "Documents", area = "Document" }));
            }

            if (HttpContext.User.IsInRole(Role.SuperUser) || (!model.Item.Folder.IsClosed && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Delete" }) && AuthorizationService.CheckStaticAccess("Delete", HttpContext.User, model.Item)))
            {
                actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), string.Format("{0} {1} {2}", this.Resource("Core, AlertDelete"), this.Resource("Document, AlertReferences"), this.Resource("Core, AlertTasks")), new { Id = model.Item.Code, Controller = "Documents", area = "Document" }));
            }

            return actions;
        }
        private void AddViewAndEditAction(Document document, List<ListAction> actions)
        {
            var mainFileType = DocumentService.ShowViewAndEditButton(document);
            var actionToPerfom = string.Empty;

            switch (mainFileType)
            {
                case DocumentMainFileType.Swf:
                    actionToPerfom = "ViewAndEditFlash";
                    break;
                case DocumentMainFileType.Tif:
                case DocumentMainFileType.Mht:
                case DocumentMainFileType.Mail:
                case DocumentMainFileType.Pdf:
                    actionToPerfom = "ViewAndEditPdf";
                    break;
                case DocumentMainFileType.Image:
                    actionToPerfom = "ViewAndEditImage";
                    break;
                case DocumentMainFileType.PlainText:
                    actionToPerfom = "ViewAndEditPlainText";
                    break;
                case DocumentMainFileType.Multimedia:
                    actionToPerfom = "ViewAndEditMultimedia";
                    break;
                case DocumentMainFileType.Document:
                    actionToPerfom = "ViewAndEditDocument";
                    break;
                default:
                    actionToPerfom = "ViewAndEditImage";
                    break;
            }
            if (actionToPerfom != string.Empty)
            {
                actions.Add(new ListAction(actionToPerfom, this.Resource("Core, ViewAndEdit"), new { Id = document.Code, Controller = "Documents", area = "Document" }));
            }

        }

        protected override ListAction GetCancelAction(DocumentPermissionsFormViewModel model)
        {
            if (model.Item != null && model.Item.Parent != null)
            {
                if (typeof(CaseFolder).IsAssignableFrom(model.Item.Parent.GetType()))
                {
                    return new ListAction("Contents", this.Resource("Core, BackTo", this.Resource("Document, Browser").ToLower()), new { controller = "CaseFolders", Id = model.Item.Parent != null ? model.Item.Parent.Id : Guid.Empty });
                }
            }

            return new ListAction("Explore", this.Resource("Core, BackTo", this.Resource("Document, Browser").ToLower()), new { controller = "Browser", Id = model.Item.Parent != null ? model.Item.Parent.Id : Guid.Empty });

        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(DocumentPermissionsFormViewModel model)
        {
            return DocumentsController.GetDocumentCommonOperations(this, model.Item, this.HttpContext.User.Identity.Name);
        }

        protected override IList<RelatedAction> GetFormLeftTabs(DocumentPermissionsFormViewModel model)
        {
            var showTabMetadata = CustomFieldService.SomeSchemaAvailable(model.Item.EntityType);

            return DocumentsController.GetLeftTabs(this, model.Item, showTabMetadata);
        }

        protected override IList<RelatedAction> GetFormRightTabs(DocumentPermissionsFormViewModel model)
        {
            var relatedActions = new List<RelatedAction>();

            foreach (var action in DocumentsController.GetDocumentFormRightTabs(this,model.Item, DocumentTabs.Permissions))
            {
                relatedActions.Add(action);
            }

            return relatedActions;
        }

        protected override void OnList(DocumentPermissionsListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override IViewFilter<Document> BindFilter()
        {
            throw new NotImplementedException();
        }

        protected override IList<ListAction> GetButtonActions()
        {
            throw new NotImplementedException();
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            throw new NotImplementedException();
        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(DocumentPermissionsListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override IList<RelatedAction> GetListRightTabs(DocumentPermissionsListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override IList<RelatedAction> GetListLeftTabs(DocumentPermissionsListViewModel model)
        {
            throw new NotImplementedException();
        }
        

    }
}
