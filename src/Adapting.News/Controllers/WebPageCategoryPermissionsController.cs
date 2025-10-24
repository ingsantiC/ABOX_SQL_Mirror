namespace Adapting.News.Controllers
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

    [ManagesEntity("WebPageCategory")]
    [Area("News")]
    public class WebPageCategoryPermissionsController : CommonController<StaticContentPermission, string, StaticContentPermissionsListViewModel, StaticContentPermissionsFormViewModel>
    {
        public IWebManagerService WebManagerService { get; set; }
        public IContentService ContentService { get; set; }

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
           
        }

        protected override StaticContentPermission LoadItem(StaticContentPermissionsFormViewModel model)
        {
            return model.Item;
        }

        protected override void LoadFormModelData(StaticContentPermissionsFormViewModel model)
        {
            model.CanAssignPermissions = AuthorizationService.CheckAccess(HttpContext.User, new[] { "Permission_Edit" });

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
            return new ListAction("List", this.Resource("Core, Cancel"), new { controller = "WebPageCategories" });
        }

        protected override IList<RelatedAction> GetFormRightTabs(StaticContentPermissionsFormViewModel model)
        {
            return new List<RelatedAction>
                                     {
                                         new RelatedAction(this.Resource("Document, StaticPermissions"), this.Url.Action("Show","WebPageCategoryPermissions",new {entity="webPageCategory", Id=model.Id}), new {Class="tabgrande selected"},string.Empty)
                                     };
        }

        protected override IList<RelatedAction> GetFormLeftTabs(StaticContentPermissionsFormViewModel model)
        {
            var relatedActions = new List<RelatedAction>
                                     {
                                         new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","WebPageCategories",new {Id=model.Item.StaticContent.Code}),string.Empty)
                                     };

            return relatedActions;
        }


        protected override IList<RelatedActionsGroup> GetFormRelatedActions(StaticContentPermissionsFormViewModel model)
        {
            return WebPageCategoriesController.GetWebPagesCategoriesCommonOperations(this, (StaticContentCategory)model.Item.StaticContent);
        }

        protected override PageInfo GetPageInfo(StaticContentPermissionsFormViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("News, WebPageCategory") + "," + model.Item.StaticContent.Name
            };
        }
    }
}
