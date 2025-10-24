namespace Adapting.Document.Controllers
{
    using System;
    using System.Collections.Generic;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Contents;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Domain;
    using Network.Models;
    using Network.Models.Contents;
    using Network.Web.Models.Contents;
    using Services;
    using System.Web.Mvc;
    using Adapting.Common.Util;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Network.Web.Controllers;
    using Microsoft.Practices.ServiceLocation;

    [ManagesEntity("Folder")]
    [Area("Document")]
    public class FolderPermissionController : CommonController<StaticContentPermission, string, StaticContentPermissionsListViewModel, StaticContentPermissionsFormViewModel>
    {
        public IDocumentService DocumentService { get; set; }
        public IContentService ContentService { get; set; }
        public IAuthorizationService authorizationService { get; set; }
        public IUserService userService { get; set; }
        private static ICustomFieldService customFieldService;
        private static ICustomFieldService CustomFieldService { get { return customFieldService ?? (customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>()); } }
        #region NotImplemented

        protected override void OnList(StaticContentPermissionsListViewModel model)
        {
            throw new System.NotImplementedException();
        }

        protected override IViewFilter<StaticContentPermission> BindFilter()
        {
            throw new System.NotImplementedException();
        }

        protected override IList<ListAction> GetButtonActions()
        {
            throw new System.NotImplementedException();
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            throw new System.NotImplementedException();
        }

        protected override IList<RelatedAction> GetListRightTabs(StaticContentPermissionsListViewModel model)
        {
            throw new System.NotImplementedException();
        }

        protected override IList<RelatedAction> GetListLeftTabs(StaticContentPermissionsListViewModel model)
        {
            throw new System.NotImplementedException();
        }

        protected override void OnNew(StaticContentPermissionsFormViewModel model)
        {
            throw new System.NotImplementedException();
        }

        protected override void OnEdit(StaticContentPermissionsFormViewModel model)
        {
            throw new System.NotImplementedException();
        }

        protected override void OnSave(StaticContentPermissionsFormViewModel model, StaticContentPermission item)
        {
            throw new System.NotImplementedException();
        }

        protected override void OnDelete(StaticContentPermissionsFormViewModel model, StaticContentPermission item)
        {
            throw new System.NotImplementedException();
        }
        #endregion

        protected override void OnShow(StaticContentPermissionsFormViewModel model)
        {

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
            if (!model.CanAssignPermissions)
            {
                return new List<ListAction>();
            }

            var actions = new List<ListAction>
                              {
                                  model.Item.StaticContent.NoInheritPermissions
                                      ?  new ListAction("InheritPermissions",
                                                       this.Resource("Document, InheritPermissions"),
                                                       new {Id = model.Item.StaticContent.Id, Controller="StaticPermissions", Area="Network"})
                                      :  new ListAction("NotInheritPermissions",
                                                       this.Resource("Document, NotInheritPermissions"),
                                                       new {Id = model.Item.StaticContent.Id, Controller="StaticPermissions", Area="Network"})
                              };


            return actions;
        }

        protected override ListAction GetCancelAction(StaticContentPermissionsFormViewModel model)
        {
            if (model.Item.StaticContent != null)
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

            return new ListAction("List", this.Resource("Core, Cancel"), new { controller = "Folders" });
        }

        protected override IList<RelatedAction> GetFormRightTabs(StaticContentPermissionsFormViewModel model)
        {
            var actions = new List<RelatedAction>
                {
                    new RelatedAction(this.Resource("Document, History"),this.Url.Action("Show", "FolderHistory", new {Id = model.Item.StaticContent.Id}),new {Class = "tabgrande"}, string.Empty)
                };
            if (model.Item.StaticContent.NoInheritPermissions)
            {
                actions.Add(new RelatedAction(this.Resource("Document, StaticPermissions"), this.Url.Action("Show", "FolderPermission", new { entity = "folder", Id = model.Item.StaticContent.Id }), new { Class = "tabgrande selected", Id = this.Resource("Core, StaticPermissions") }, "NoInherit.png"));
            }
            else
            {
                actions.Add(new RelatedAction(this.Resource("Document, StaticPermissions"), this.Url.Action("Show", "FolderPermission", new { entity = "folder", Id = model.Item.StaticContent.Id }), new { Class = "tabgrande selected", Id = this.Resource("Core, StaticPermissions") }, string.Empty));
            }
            return actions;
        }

        protected override IList<RelatedAction> GetFormLeftTabs(StaticContentPermissionsFormViewModel model)
        {
            var relatedActions = new List<RelatedAction>
                                     {
                                         new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Folders",new {Id=model.Item.StaticContent.Code}),string.Empty)
                                     };

            if (CustomFieldService.SomeSchemaAvailable(((Folder)model.Item.StaticContent).EntityType))
            {
                relatedActions.Add(
                    new RelatedAction(this.Resource("Core, Metadatas"), this.Url.Action("Show", "Folders", new { Id = model.Item.StaticContent.Code, selectedTab = "tabMetadata" }), string.Empty)
                                                     );
            }


            return relatedActions;
        }


        protected override IList<RelatedActionsGroup> GetFormRelatedActions(StaticContentPermissionsFormViewModel model)
        {
            return FoldersController.GetFoldersCommonOperations(this, (Folder)model.Item.StaticContent);
        }

        protected override PageInfo GetPageInfo(StaticContentPermissionsFormViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("Document, Folder") + "," + model.Item.StaticContent.Name
            };
        }
        

        
    }
}
