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
    using Network.Models;
    using Network.Models.Contents;
    using Network.Web.Models.Contents;
    using Services;
    using Workflow;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Network.Web.Controllers;
    using Microsoft.Practices.ServiceLocation;

    [ManagesEntity("CaseFolder")]
    [Area("Document")]
    public class CaseFolderPermissionsController : CommonController<StaticContentPermission, string, StaticContentPermissionsListViewModel, StaticContentPermissionsFormViewModel>
    {
        public IDocumentService DocumentService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public IContentService ContentService { get; set; }
        public IAuthorizationService authorizationService { get; set; }
        public IUserService userService { get; set; }

        private static ICustomFieldService customFieldService;
        private static ICustomFieldService CustomFieldService { get { return customFieldService ?? (customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>()); } }
        #region NotImplemented

        protected override void OnList(StaticContentPermissionsListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override IViewFilter<StaticContentPermission> BindFilter()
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

        protected override IList<RelatedAction> GetListRightTabs(StaticContentPermissionsListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override IList<RelatedAction> GetListLeftTabs(StaticContentPermissionsListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnNew(StaticContentPermissionsFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnEdit(StaticContentPermissionsFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnSave(StaticContentPermissionsFormViewModel model, StaticContentPermission item)
        {
            throw new NotImplementedException();
        }

        protected override void OnDelete(StaticContentPermissionsFormViewModel model, StaticContentPermission item)
        {
            throw new NotImplementedException();
        }
        #endregion

        protected override void OnShow(StaticContentPermissionsFormViewModel model)
        {
            // Si el workflow esta habilitado            
            var result = this.ValueProvider.GetValue("transition");

            if (DocumentSettings.Current.HasCaseFolderWorkflow && result != null)
            {
                // Si ha fallado la ejecución de una transición por no cumplir una guarda, muestro el mensaje
                var workflowContext = new WorkflowContextBase()
                    {
                        Content = (CaseFolder)model.Item.StaticContent,
                        User = HttpContext.User
                    };

                var transitionInfo = WorkflowService.GetTransitionWithCheckedGuard(result.AttemptedValue, (CaseFolder)model.Item.StaticContent, workflowContext);

                if (transitionInfo != null && transitionInfo.GuardFails)
                {
                    TempData[MessageType.Info] = transitionInfo.GuardFailMessage;
                }
            }
        }

        protected override StaticContentPermission LoadItem(StaticContentPermissionsFormViewModel model)
        {
            return model.Item;
        }

        protected override void LoadFormModelData(StaticContentPermissionsFormViewModel model)
        {
            model.CanAssignPermissions = AuthorizationService.CheckAccess(HttpContext.User, new[] { "Permission_Edit" });
           
            if (model.CanAssignPermissions)
            {
                var folder = model.Item.StaticContent as Folder;
                if (folder != null)
                {
                    model.CanAssignPermissions = !folder.IsClosed;
                   
                }
            }
            var StaticContent = ContentService.GetContent(model.Item.StaticContent.Id);
            if (StaticContent != null)
            {
                model.LevelRiskPermissionViewModel = new LevelRiskPermissionViewModel();
                model.LevelRiskPermissionViewModel.Id = model.Item.StaticContent.Id;
                model.LevelRiskPermissionViewModel.CanPermission_Edit = AuthorizationService.CheckAccess(HttpContext.User, new[] { "LevelRiskPermission_Edit" });
                model.LevelRiskPermissionViewModel.CanPermission_View = AuthorizationService.CheckAccess(HttpContext.User, new[] { "LevelRiskPermission_View" });
                model.LevelRiskPermissionViewModel.CanPermission_New = AuthorizationService.CheckAccess(HttpContext.User, new[] { "LevelRiskPermission_New" });
                model.LevelRiskPermissionViewModel.CanPermission_Delete = AuthorizationService.CheckAccess(HttpContext.User, new[] { "LevelRiskPermission_Delete" });
                model.LevelRiskPermissionViewModel.CanPermission_All = (model.CanAssignPermissions && model.LevelRiskPermissionViewModel.CanPermission_Delete && model.LevelRiskPermissionViewModel.CanPermission_New);
                model.LevelRiskPermissionViewModel.RiskLevelInformation = (StaticContent.RiskLevelInformation ?? "0");
                model.LevelRiskPermissionViewModel.MotiveRiskInformation = StaticContent.MotiveRiskInformation;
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
            model.PermissionsViewModel = new StaticPermissionsViewModel(model.Item.StaticContent);
        }


        protected override IList<ListAction> GetFormActions(StaticContentPermissionsFormViewModel model)
        {
            var actions = new List<ListAction>();
            if (model.CanAssignPermissions) {
                actions.Add(
                                  model.Item.StaticContent.NoInheritPermissions
                                      ? new ListAction("InheritPermissions",
                                                       this.Resource("Document, InheritPermissions"),
                                                       new { Id = model.Item.StaticContent.Id, Controller = "StaticPermissions", Area = "Network"})
                                      : new ListAction("NotInheritPermissions",
                                                       this.Resource("Document, NotInheritPermissions"),
                                                       new { Id = model.Item.StaticContent.Id, Controller = "StaticPermissions", Area = "Network" })
                              );

            }

            var caseFolder = model.Item.StaticContent as CaseFolder;
            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "CaseFolder_Edit" }))
            {
                if (!caseFolder.IsClosed)
                {
                    if (AuthorizationService.CheckStaticAccess("Edit", HttpContext.User, caseFolder))
                    {
                        actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = caseFolder.Code, Controller = "CaseFolders", area = "Document" }));
                    }

                    if (AuthorizationService.CheckStaticAccess("Delete", HttpContext.User, caseFolder))
                    {
                        actions.Add(new ListAction("Delete", this.Resource("Core, Delete"),
                                                   this.Resource("Core, AlertDelete"), new { Id = caseFolder.Id, Controller = "CaseFolders", area = "Document" }));
                    }

                    if (caseFolder.IsArchived)
                    {
                        actions.Add(new ListAction("Unarchive", this.Resource("Document, Unarchive"),
                                                   new { Id = caseFolder.Id, Controller = "CaseFolders", area = "Document" }));
                    }

                    // TODO :: implementar entrada de configuración de cerrar carpetas
                    if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "CaseFolder_Close" }))
                    {
                        actions.Add(new ListAction("CloseCaseFolder", this.Resource("Document, CloseCaseFolder"),
                                                   new { Id = caseFolder.Id, Controller = "CaseFolders", area = "Document" }));
                    }
                }
                else
                {
                    if (!caseFolder.IsArchived &&
                        AuthorizationService.CheckAccess(HttpContext.User, new[] { "CaseFolder_Archive" }))
                    {
                        actions.Add(new ListAction("Archive", this.Resource("Document, Archive"),
                                                   this.Resource("Document, AlertArchiveFolder"),
                                                   new { Id = caseFolder.Id, Controller = "CaseFolders", area = "Document" }));
                    }
                    else
                    {
                        if (caseFolder.IsArchived)
                        {
                            actions.Add(new ListAction("Unarchive", this.Resource("Document, Unarchive"),
                                                       new { Id = caseFolder.Id, Controller = "CaseFolders", area = "Document" }));
                        }
                    }
                }

                if (caseFolder.IsClosed && !caseFolder.IsRecord && (caseFolder.Author == HttpContext.User.Identity.Name || AuthorizationService.CheckAccess(HttpContext.User, new[] { "CaseFolder_AvoidClousure" })))
                {
                    actions.Add(new ListAction("OpenCaseFolder", this.Resource("Document, AvoidClousure"), new { Id = caseFolder.Id, Controller = "CaseFolders", area = "Document" }));
                }
            }
            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "FiscalClosure_FiscalClosure" }))
            {
                if (!caseFolder.IsRecord)
                {
                    actions.Add(new ListAction("ConvertToRecord", (caseFolder.IsClosed) ? this.Resource("Document, CreateIndex") : this.Resource("Document, CreateIndexWithClousure"), new { Id = caseFolder.Id, Controller = "Folders", area = "Document" }));
                }
                else
                {
                    actions.Add(new ListAction("AvoidRecord", this.Resource("Document, AvoidIndex"),
                                               new { Id = caseFolder.Id, Controller = "Folders", area = "Document" }));
                }
            }
            if (!((CaseFolderType)caseFolder.EntityType).IsStorageType && (caseFolder.Documents.Count > 0 || caseFolder.CaseFolderHolders.Count > 0))
            {
                actions.Add(new ListAction("ViewAndEditListDocuments", this.Resource("Document, ViewAndEditListDocuments"), new { Id = caseFolder.Id, Controller = "CaseFolders", area = "Document" }));
            }
            return actions;
        }

        protected override ListAction GetCancelAction(StaticContentPermissionsFormViewModel model)
        {
            if (model.Item != null && model.Item.StaticContent.Parent != null)
            {
                if (typeof(CaseFolder).IsAssignableFrom(model.Item.StaticContent.Parent.GetType()))
                {
                    return new ListAction("CaseFolderExplore", this.Resource("Core, BackTo", this.Resource("Document, Browser").ToLower()), new { controller = "Browser", Id = model.Item.StaticContent.Parent != null ? model.Item.StaticContent.Parent.Id : Guid.Empty });
                }
            }
            return new ListAction("Explore", this.Resource("Core, BackTo", this.Resource("Document, Browser").ToLower()), new { controller = "Browser", Id = model.Item.StaticContent.Parent != null ? model.Item.StaticContent.Parent.Id : Guid.Empty });

        }

        protected override IList<RelatedAction> GetFormRightTabs(StaticContentPermissionsFormViewModel model)
        {
            return CaseFoldersController.GetCaseFolderFormRightTabs(this, (CaseFolder)model.Item.StaticContent, DocumentTabs.Permissions);
        }

        protected override IList<RelatedAction> GetFormLeftTabs(StaticContentPermissionsFormViewModel model)
        {
            var caseFolder = model.Item.StaticContent as CaseFolder;
            if (caseFolder != null)
            {
                var showTabMetadata = CustomFieldService.SomeSchemaAvailable(caseFolder.EntityType);

                return CaseFoldersController.GetLeftTabs(this, caseFolder, showTabMetadata);
            }
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(StaticContentPermissionsFormViewModel model)
        {
            return CaseFoldersController.GetCaseFolderCommonOperations(this, (CaseFolder)model.Item.StaticContent);
        }

        protected override PageInfo GetPageInfo(StaticContentPermissionsFormViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("Document, CaseFolder") + "," + model.Item.StaticContent.Name,
            };
        }
        
    }
}
