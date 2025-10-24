namespace Adapting.News.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Util;
    using Core.Application;
    using Core.Models.Workflow;
    using Core.Tasks;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Models;
    using Core.Web.Extensions;
    using Core.Web.Settings;
    using Core.Workflow;
    using Domain;
    using Models;
    using Services;
    using Workflow;

    [ManagesEntity("Article")]
    [Area("News")]
    public class ArticleWorkflowController : CommonController<Article, Guid, ArticleWorkflowListViewModel, ArticleWorkflowFormViewModel>
    {
        public INewsService NewsService { get; set; }
        public INewsService DocumentSettings { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public ITaskService TaskService { get; set; }

        protected override void OnList(ArticleWorkflowListViewModel model)
        {

        }

        protected override IViewFilter<Article> BindFilter()
        {
            return null;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>();
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(ArticleWorkflowListViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        protected override IList<RelatedAction> GetListRightTabs(ArticleWorkflowListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(ArticleWorkflowListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override Article LoadItem(ArticleWorkflowFormViewModel model)
        {
            Article article;

            if (!string.IsNullOrEmpty(model.ArticleCode))
            {
                article = NewsService.GetArticle(model.ArticleCode);
                model.Id = article.Id;
            }
            else
            {
                article = NewsService.GetArticle(model.Id);
            }

            return article;
        }

        protected override void LoadFormModelData(ArticleWorkflowFormViewModel model)
        {
            model.WorkflowLogs = WorkflowService.FindWorkflowLogs(model.Item).ToList();

            var workflowContext = new NewsWorkflowContext(model.Item, HttpContext.User);

            var workflowTransitions = WorkflowService.GetWorkflowTransitions(HttpContext.User, model.Item,
                                                                             workflowContext);

            var actions = new List<RelatedAction>();

            foreach (var transitionInfo in workflowTransitions)
            {
                actions.Add(transitionInfo.GetWorkflowRelatedAction(model.Item, "News, New",
                                                                     "ArticleWorkflow", "Show", string.Empty));
            }

            model.AvailableWorkflowActions = actions;
        }

        protected override void OnNew(ArticleWorkflowFormViewModel model)
        {

        }

        protected override void OnEdit(ArticleWorkflowFormViewModel model)
        {

        }

        protected override void OnSave(ArticleWorkflowFormViewModel model, Article item)
        {

        }

        protected override void OnDelete(ArticleWorkflowFormViewModel model, Article item)
        {

        }


        protected override void OnShow(ArticleWorkflowFormViewModel model)
        {
            if (NewsSettings.Current.HasArticleWorkflow && model.Transition != null)
            {
                // Si ha fallado la ejecución de una transición por no cumplir una guarda, muestro el mensaje
                var workflowContext = new NewsWorkflowContext(model.Item, HttpContext.User);

                var transitionInfo = WorkflowService.GetTransitionWithCheckedGuard(model.Transition, model.Item, workflowContext);

                if (transitionInfo != null && transitionInfo.GuardFails)
                {
                    TempData[MessageType.Info] = transitionInfo.GuardFailMessage;
                }
            }

            var workflow = WorkflowService.LoadWorkflow(model.Item);
            string workflowName;

            model.Workflow = NewsService.GetArticleWorkflow(model.Item, out workflowName);
            model.WorkflowName = workflowName;

            if (workflow == null)
            {
                TempData[MessageType.Info] = model.WorkflowName;
            }
            else
            {
                if (!WorkflowService.IsValidState(model.Item, workflow))
                {
                    TempData[MessageType.Error] = this.Resource("Workflow, NotValidState");
                }
            }
        }

        protected override IList<ListAction> GetFormActions(ArticleWorkflowFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Article_ResetWorkflow" }))
            {
                actions.Add(new ListAction("ResetWorkflow", this.Resource("Workflow, ResetWorkflow"), this.Resource("Workflow, ResetWorkflowAlert"), new { Id = model.Item.Id }));
            }

            return actions;
        }

        protected override ListAction GetCancelAction(ArticleWorkflowFormViewModel model)
        {
            var route = new {controller="Articles" };

            return new ListAction("List", this.Resource("Core, Cancel"), route);
        }

        protected override IList<RelatedAction> GetFormRightTabs(ArticleWorkflowFormViewModel model)
        {
            return ArticlesController.GetArticleFormRightTabs(this, model.Item, ArticleTabs.Workflow, AuthorizationService);
        }

        protected override IList<RelatedAction> GetFormLeftTabs(ArticleWorkflowFormViewModel model)
        {
            string version = string.Empty;

            var relatedActions = new List<RelatedAction>
                                     {
                                         new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Articles",new {Id=string.Format("{0}{1}",model.Item.Code,version)}),string.Empty)
                                     };

            if (CustomFieldService.SomeSchemaAvailable(model.Item.EntityType))
            {
                relatedActions.Add(
                    new RelatedAction(this.Resource("Core, Metadatas"), this.Url.Action("Show","Articles",new {Id=string.Format("{0}{1}",model.Item.Code,version),selectedTab="tabMetadata"}),string.Empty)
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

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(ArticleWorkflowFormViewModel model)
        {
            return ArticlesController.GetArticlesCommonOperations(this, model.Item, this.HttpContext.User.Identity.Name);
        }

        protected override PageInfo GetPageInfo(ArticleWorkflowFormViewModel model)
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

        /// <summary>
        /// Acción previa al cambio de estado del workflow (Lleva a página de confirmación / solicitud datos para ejecución)
        /// </summary>
        /// <param name="itemId"></param>
        /// <param name="transition"></param>
        /// <param name="nextState"></param>
        /// <returns></returns>
        [RequiresPermission("Edit")]
        public ActionResult Confirmation(string itemId, string transition, string nextState)
        {
            var article = NewsService.GetArticle(new Guid(itemId));

            var urlReferer = string.Empty;
            if (this.HttpContext != null && this.HttpContext.Request.UrlReferrer != null)
            {
                urlReferer = this.HttpContext.Request.UrlReferrer.PathAndQuery;
            }

            var model = new WorkflowConfirmationModel
                            {
                                ItemId = new Guid(itemId),
                                ItemName = article.Title.SingleString,
                                ItemCode = article.Code,
                                TransitionName = transition,
                                CurrentState = article.WorkflowState,
                                NextState = nextState,
                                UrlReferer = urlReferer,
                                Cultures = GlobalSettings.Current.AvailableCultures,
                                PageInfo = new PageInfo { Title = article.Title.SingleString }
                            };

            return View("Confirmation", model);
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs("POST")]
        public ActionResult ExecuteWorkflow(Guid itemId, string transition, string state, string comments, string urlReferer)
        {
            var article = NewsService.GetArticle(itemId);


            article.DateModified = DateTime.Now.ToUniversalTime();

            var context = new NewsWorkflowContext(state, transition, article, HttpContext.User)
                              {
                                  Comments = new CultureString(CultureInfo.CurrentUICulture.Name, comments)
                              };

            var oldState = article.WorkflowState;

            var result = WorkflowService.ExecuteWorkflow(article, context);

            string messageType;
            string message;

            if (result.IsSuccess)
            {
                message = !string.IsNullOrEmpty(result.Message) ? result.Message : this.Resource("Document, UpdatedState", article.Title.SingleString, this.Resource("Workflow, " + oldState), this.Resource("Workflow, " + article.WorkflowState).SanitizeWorkflow());
                messageType = MessageType.Success;
            }
            else
            {
                messageType = MessageType.Error;
                message = !string.IsNullOrEmpty(result.Message) ? result.Message : this.Resource("Document, UpdatedStateError");
            }

            TempData[messageType] = message;

            return Redirect(urlReferer);

        }

        /// <summary>
        /// Obtiene un estado inicial según un tipo documental
        /// </summary>
        [RequiresPermission("View")]
        public ActionResult GetInitialState(Guid documentTypeId)
        {
            var articleType = NewsService.GetArticleType(documentTypeId);

            if (articleType != null)
            {
                var article = new Article
                                   {
                                       EntityType = articleType
                                   };

                var statesInfo = WorkflowService.GetAllPossibleInitialStates(article);

                if (statesInfo != null && statesInfo.Count > 0)
                {
                    return Json(string.Format("{0},{1}", this.Resource(statesInfo[0].GetStateName()).SanitizeWorkflow(), statesInfo[0].StateName));
                }
            }

            return Json(",");
        }

        /// <summary>
        /// Camiba el estado del documento a un estado inicial del workflow
        /// </summary>        
        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("ResetWorkflow")]
        public ActionResult ResetWorkflow(ArticleWorkflowFormViewModel model)
        {
            if (model.Id != Guid.Empty)
            {
                model.Item = LoadItem(model);

                var statesInfo = WorkflowService.GetAllPossibleInitialStates(model.Item);

                if (statesInfo != null && statesInfo.Count > 0)
                {
                    // Eliminamos los logs anteriores sobre cambios de estado
                    foreach (var log in WorkflowService.FindWorkflowLogs(model.Item))
                    {
                        WorkflowService.DeleteWorkflowLog(log);
                    }

                    // Eliminamos tareas asociadas al documento
                    foreach (var task in TaskService.FindAllTasks().Where(x => x.SourceId == model.Item.Id))
                    {
                        TaskService.DeleteTask(task);
                    }

                    // Actualizamos documento
                    model.Item.WorkflowState = statesInfo[0].StateName;
                    model.Item.WorkflowStateDate = DateTime.Now;

                    NewsService.SaveArticle(model.Item,false);

                    // Guardamos log del cambio del nuevo estado
                    var workflowLog = new WorkflowLog
                    {
                        DateState = DateTime.Now.ToUniversalTime(),
                        PreviousState = null,
                        CurrentState = statesInfo[0].StateName,
                        TargetId = model.Id,
                        TransitionName = string.Empty,
                        UserName = HttpContext.User.Identity.Name,
                        Comments = new CultureString("es-ES", "Estado inicial")
                    };

                    WorkflowService.SaveWorkflowLog(workflowLog);

                    // Compruebo si hay acciones a ejecutar del workflow
                    var context = new WorkflowContextBase()
                    {
                        Content = model.Item,
                        User = HttpContext.User,
                        Comments = new CultureString("es-ES", "Estado inicial"),
                        HttpContext = HttpContext
                    };

                    WorkflowService.OnCreateItemWithWorkflow(model.Item, context);
                }
            }

            return RedirectToAction("Show", "ArticleWorkflow", new { Id = model.Id, area = "News" });
        }
    }

}
