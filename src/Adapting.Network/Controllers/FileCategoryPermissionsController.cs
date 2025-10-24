namespace Adapting.Network.Controllers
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
    using Models;
    using Models.Contents;
    using Web.Models.Contents;

    [Area("Core")]
    [ManagesEntity("FileCategories")]
    public class FileCategoryPermissionsController : CommonController<StaticContentPermission, string, StaticContentPermissionsListViewModel, StaticContentPermissionsFormViewModel>
    {
        public ICategoryService CategoryService { get; set; }
        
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
            return new ListAction("List", this.Resource("Core, Cancel"), new { controller = "FileCategories", Id = model.Id });
        }

        protected override IList<RelatedAction> GetFormRightTabs(StaticContentPermissionsFormViewModel model)
        {
            if (model.Item.StaticContent.NoInheritPermissions)
            {
                return new List<RelatedAction>
                {
                    new RelatedAction(this.Resource("Document, StaticPermissions"), this.Url.Action("Show","FileCategoryPermission",new {entity="category", Id=model.Id}), new {Class="tabgrande selected"},"NoInherit.png")
                };
            }
            else
            {
                return new List<RelatedAction>
                {
                    new RelatedAction(this.Resource("Document, StaticPermissions"), this.Url.Action("Show","FileCategoryPermission",new {entity="category", Id=model.Id}), new {Class="tabgrande selected"},string.Empty)
                };
            }
           
        }

        protected override IList<RelatedAction> GetFormLeftTabs(StaticContentPermissionsFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, BasicData"),
                                             Url.Action("Show", "FileCategories", new {area = "Network", Id = model.Item.StaticContent.Id,}),
                                             new {Class = "tabgrande"}, string.Empty)
                       };
        }


        protected override IList<RelatedActionsGroup> GetFormRelatedActions(StaticContentPermissionsFormViewModel model)
        {
            return FileCategoriesController.GetCategoriesCommonOperations(this,(StaticContentCategory)model.Item.StaticContent);
        }

        protected override PageInfo GetPageInfo(StaticContentPermissionsFormViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("News, Category") + "," + model.Item.StaticContent.Name
            };
        }
    }
}
