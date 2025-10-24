namespace Adapting.News.Controllers
{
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

    [ManagesEntity("Article")]
    [Area("News")]
    public class ArticlePermissionController : CommonController<StaticContentPermission,string, StaticContentPermissionsListViewModel, StaticContentPermissionsFormViewModel>
    {
        public INewsService NewsService { get; set; }
        public IContentService ContentService { get; set; }
      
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

            model.PermissionsViewModel = new StaticPermissionsViewModel(model.Item.StaticContent);
        }
        

        protected override IList<ListAction> GetFormActions(StaticContentPermissionsFormViewModel model)
        {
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
            return new ListAction("List", this.Resource("Core, Cancel"), new { controller = "Articles" });
        }

        protected override IList<RelatedAction> GetFormRightTabs(StaticContentPermissionsFormViewModel model)
        {
            return ArticlesController.GetArticleFormRightTabs(this, (Article)model.Item.StaticContent, WebPageTabs.Permissions, AuthorizationService);
        }

        protected override IList<RelatedAction> GetFormLeftTabs(StaticContentPermissionsFormViewModel model)
        {
            var relatedActions = new List<RelatedAction>
                                     {
                                         new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Articles",new {Id=model.Item.StaticContent.Code}),string.Empty)
                                     };


            if (CustomFieldService.SomeSchemaAvailable(((Article)model.Item.StaticContent).EntityType))
            {
                relatedActions.Add(
                    new RelatedAction(this.Resource("Core, Metadatas"), this.Url.Action("Show", "Articles", new { Id = model.Item.StaticContent.Code, selectedTab = "tabMetadata" }), string.Empty)
                                                     );
            }

            var seoaction = new RelatedAction(this.Resource("Core, Seo"), this.Url.Action("Show", "Articles",
                                                                              new
                                                                              {
                                                                                  Id = model.Item.StaticContent.Code,
                                                                                  SelectedTab =
                                                                              "tabSeoData"
                                                                              }), string.Empty);


            relatedActions.Add(seoaction);

            return relatedActions;
        }

        
        protected override IList<RelatedActionsGroup> GetFormRelatedActions(StaticContentPermissionsFormViewModel model)
        {
            return ArticlesController.GetArticlesCommonOperations(this, (Article)model.Item.StaticContent, this.HttpContext.User.Identity.Name);
        }

        protected override PageInfo GetPageInfo(StaticContentPermissionsFormViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("News, Article") + "," + model.Item.StaticContent.Name
            };
        }
    }
}
