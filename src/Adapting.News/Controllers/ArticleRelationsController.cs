namespace Adapting.News.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Util;
    using Core.Contents;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Workflow;
    using Domain;
    using Helpers;
    using Models;
    using Services;
    using Workflow;

    [ManagesEntity("Article")]
    [Area("News")]
    public class ArticleRelationsController : CommonController<ContentRelation, int, ArticleRelationListViewModel>
    {
        public IContentService ContentService { get; set; }
        public INewsService NewsService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public INewsSettings NewsSettings { get; set; }


        protected override void OnList(ArticleRelationListViewModel model)
        {
            UpdateModel(model);

            model.ListInfo.SetDefaults("Name", false);

            // Compruebo si tengo permiso para ver el documento que contiene el listado de relaciones
            if (!AuthorizationService.CheckStaticAccess(ContentPermissionType.View.ToString(), User, model.Item))
            {
                AuditService.RegisterAccessDenied(this.User, model.Item, this.Resource("messages,UnauthorizedContentAudit", this.User.Identity.Name));
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
            }

            model.RelatedArticles = NewsService.GetRelatedArticles(model.Item);

            model.RelatedArticles = model.RelatedArticles.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending).ToList();

            model.GridItems = new List<ArticleRelationGridItem>();

            foreach (var article in model.RelatedArticles)
            {
                var documentrelation = new ArticleRelationGridItem
                {
                    Article = article,
                    IsBidirecctional =
                        ContentService.HasBidirectionalRelation(article, model.Item)
                };
                model.GridItems.Add(documentrelation);
            }
            //TODO: Esto se hace para que no falle y se pueda mostrar un listado de documentos relacionados.
            model.Items = ContentService.FindAllContentRelations(model.Item);
            model.ListInfo.SortColumn = "Position";

            // Si el workflow esta habilitado            
            var result = ValueProvider.GetValue("transition");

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

        
        protected override IViewFilter<ContentRelation> BindFilter()
        {
            return null;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {                           
                           new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"))
                       };
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(ArticleRelationListViewModel model)
        {
            return ArticlesController.GetArticlesCommonOperations(this, model.Item, this.HttpContext.User.Identity.Name);

        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public new ActionResult MultipleDelete(ArticleRelationListViewModel model)
        {
            var relations = new List<Article>();

            relations.BindCheckBoxList("ids_check", ValueProvider, x => NewsService.GetArticle(x), this);

            foreach (var relation in relations)
            {

                ContentService.DeleteContentRelation(model.Item.Id, relation.Id);
            }

            TempData["success"] = this.Resource("Messages, RelationsDeleted");

            return RedirectToAction("List", new { itemId = model.Item.Code });
        }


        public ActionResult New()
        {
            return View("");
        }


        [ActionName("Save"), AcceptVerbs("POST")]
        [RequiresPermission("Edit")]
        [IsVisible]
        [ValidateAntiForgeryToken]
        public ActionResult Save(ArticleRelationFormViewModel model)
        {
            model.Validate(this);

            // Controlamos que un documento no se pueda relacionar con él mismo
            if (model.Targets.Contains((Article)model.Item.Source))
            {
                model.Targets.Remove((Article)model.Item.Source);
            }

            if (ModelState.IsValid)
            {
                foreach (var target in model.Targets)
                {
                    var relation = new ContentRelation { Target = target, Source = model.Item.Source };

                    OnSave(model, relation);
                }

                TempData[MessageType.Success] = this.Resource("Document, NewRelationMessage", this.Resource("News, Articles").ToLower());

                if (model.Bidirectional)
                {
                    foreach (var target in model.Targets)
                    {
                        var oppositeRelation = new ContentRelation { Source = target, Target = model.Item.Source };

                        OnSave(model, oppositeRelation);
                    }
                }
            }
            else
            {
                TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");
            }

            return RedirectToAction("List", model.GetFormRouteValues());
        }

        private void OnSave(ArticleRelationFormViewModel model, ContentRelation item)
        {
            // Si la relación ya existía no la duplico
            if (ContentService.FindAllContentRelations(item.Source).Where(x => x.Target == item.Target).Count() == 0)
            {
                ContentService.SaveContentRelation(item);
            }
        }

        /// <summary>
        /// Establece las pestañas de la izquierda de un listado
        /// </summary>
        protected override IList<RelatedAction> GetListLeftTabs(ArticleRelationListViewModel model)
        {
            var relatedActions = new List<RelatedAction>
                                     {
                                         new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Articles",new {Id=model.Item.Code}),string.Empty)
                                     };

            if (CustomFieldService.SomeSchemaAvailable(model.Item.EntityType))
            {
                relatedActions.Add(
                        new RelatedAction(
                            this.Resource("Core, Metadatas"), 
                            this.Url.Action("Show","Articles",new {Id=model.Item.Code, selectedTab="tabMetadata"}),
                            string.Empty)                                 
                    );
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

        protected override IList<RelatedAction> GetListRightTabs(ArticleRelationListViewModel model)
        {
            return ArticlesController.GetArticleFormRightTabs(this, model.Item, ArticleTabs.Relations, AuthorizationService);
        }

        protected override PageInfo GetListPageInfo(ArticleRelationListViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("News, Article") + "," + this.Resource("Core, Show") + model.Item.Title.SingleString,
                Crumbs = new List<ListAction>
                                        {
                                            new ListAction(this.Resource("News, Articles"), "List",
                                                           new {Controller = "Articles", Id = model.Item.Parent.Id})
                                        }
            };
        }
    }
}
