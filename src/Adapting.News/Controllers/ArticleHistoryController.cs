namespace Adapting.News.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Attributes;
    using Common.Interfaces;
    using Common.Util;
    using Core.Application;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Workflow;
    using Domain;
    using Models;
    using Services;
    using Workflow;

    [ManagesEntity("Article")]
    [Area("News")]
    public class ArticleHistoryController : CommonController<Article, Guid, ArticleHistoryListViewModel, ArticleHistoryFormViewModel>
    {
        public INewsService NewsService { get; set; }
        public IContentService ContentsService { get; set; }
        public IUserService UserService { get; set; }
        public IAuditService AuditService { get; set; }
        public INewsSettings NewsSettings { get; set; }
        public IWorkflowService WorkflowService { get; set; }

        protected override void OnList(ArticleHistoryListViewModel model)
        {

        }

        protected override IViewFilter<Article> BindFilter()
        {
            throw new NotImplementedException();
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>();
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(ArticleHistoryListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override IList<RelatedAction> GetListRightTabs(ArticleHistoryListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(ArticleHistoryListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override Article LoadItem(ArticleHistoryFormViewModel model)
        {
            Article article;

            if (!string.IsNullOrEmpty(model.Code))
            {
                article = NewsService.GetArticle(model.Code);
                model.Id = article.Id;
            }
            else
            {
                article = NewsService.GetArticle(model.Id);
            }

            return article;
        }

        protected override void LoadFormModelData(ArticleHistoryFormViewModel model)
        {
            model.Events = AuditService.FindAllEventLogEntries().Where(x => x.TargetId == model.Id).ToList();
        }

        protected override void OnNew(ArticleHistoryFormViewModel model)
        {

        }

        protected override void OnEdit(ArticleHistoryFormViewModel model)
        {

        }

        protected override void OnSave(ArticleHistoryFormViewModel model, Article item)
        {

        }

        protected override void OnDelete(ArticleHistoryFormViewModel model, Article item)
        {

        }

        protected override void OnShow(ArticleHistoryFormViewModel model)
        {
            model.UsersNumber = AuditService.GetUsersHaveVisitStaticContent(model.Item).Count;

            model.VisitsNumber = AuditService.GetStaticContentTimesVisited(model.Item);

            // Si el workflow esta habilitado            
            var result = this.ValueProvider.GetValue("transition");

            if (NewsSettings.HasArticleWorkflow && result != null)
            {
                // Si ha fallado la ejecución de una transición por no cumplir una guarda, muestro el mensaje
                var workflowContext = new NewsWorkflowContext(model.Item, HttpContext.User);

                var transitionInfo = WorkflowService.GetTransitionWithCheckedGuard(result.AttemptedValue, model.Item, workflowContext);

                if (transitionInfo != null && transitionInfo.GuardFails)
                {
                    TempData[MessageType.Info] = transitionInfo.GuardFailMessage;
                }
            }
        }

        protected override IList<ListAction> GetFormActions(ArticleHistoryFormViewModel model)
        {
            return new List<ListAction>();
        }

        protected override ListAction GetCancelAction(ArticleHistoryFormViewModel model)
        {
            return new ListAction(string.Empty, string.Empty);
        }

        protected override IList<RelatedAction> GetFormRightTabs(ArticleHistoryFormViewModel model)
        {
            var relatedActions = new List<RelatedAction>();

            foreach (var action in ArticlesController.GetArticleFormRightTabs(this, model.Item, ArticleTabs.History, AuthorizationService))
            {
                relatedActions.Add(action);
            }

            return relatedActions;
        }

        protected override IList<RelatedAction> GetFormLeftTabs(ArticleHistoryFormViewModel model)
        {

            var relatedActions = new List<RelatedAction>
                                     {
                                         new RelatedAction(this.Resource("Core, BasicData"),this.Url.Action("Show","Articles",new {Id= model.Item.Code}),string.Empty)
                                     };

            if (CustomFieldService.SomeSchemaAvailable(model.Item.EntityType))
            {
                relatedActions.Add(

                    new RelatedAction(this.Resource("Core, Metadatas"),
                                      this.Url.Action("Show", "Articles",
                                                      new
                                                      {
                                                          Id = model.Item.Code,
                                                          SelectedTab = "tabMetadata"
                                                      }), string.Empty));

            }

            var seoaction = new RelatedAction(this.Resource("Core, Seo"), this.Url.Action("Show", "Articles",
                                                                                          new
                                                                                              {
                                                                                                  Id = model.Item.Code,
                                                                                                  SelectedTab =
                                                                                              "tabSeoData"
                                                                                              }), string.Empty);


            relatedActions.Add(seoaction);

            return relatedActions;
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(ArticleHistoryFormViewModel model)
        {
            return ArticlesController.GetArticlesCommonOperations(this, model.Item, this.HttpContext.User.Identity.Name);
        }


        protected override PageInfo GetPageInfo(ArticleHistoryFormViewModel model)
        {
            var pageInfo = new PageInfo
            {
                Title = this.Resource("News, Article") + "," + model.Item.Title.ToString(),
            };

            return pageInfo;
        }
    }
}