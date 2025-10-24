namespace Adapting.News.Controllers
{
    using System.Globalization;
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
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Core.Workflow;
    using Domain;
    using Models;
    using Services;
    using Workflow;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    [ManagesEntity("WebPage")]
    [Area("News")]
    public class WebPageWorkflowController : CommonController<WebPage, Guid, WebPageWorkflowListViewModel, WebPageWorkflowFormViewModel>
    {
        public IWebManagerService WebManagerService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public ITaskService TaskService { get; set; }

        protected override void OnList(WebPageWorkflowListViewModel model)
        {

        }

        protected override IViewFilter<WebPage> BindFilter()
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

        protected override IList<RelatedActionsGroup> GetListRelatedActions(WebPageWorkflowListViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        protected override IList<RelatedAction> GetListRightTabs(WebPageWorkflowListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(WebPageWorkflowListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override WebPage LoadItem(WebPageWorkflowFormViewModel model)
        {
            var webPage = new WebPage();

            if (!string.IsNullOrEmpty(model.WebPageCode))
            {
                webPage = WebManagerService.GetWebPage(model.WebPageCode);
                model.Id = webPage.Id;
            }
            else
            {
                webPage = WebManagerService.GetWebPage(model.Id);
            }

            return webPage;
        }

        protected override void LoadFormModelData(WebPageWorkflowFormViewModel model)
        {
            model.WorkflowLogs = WorkflowService.FindWorkflowLogs(model.Item).ToList();

            var workflowContext = new WebPageWorkflowContext(model.Item, HttpContext.User);

            var workflowTransitions = WorkflowService.GetWorkflowTransitions(HttpContext.User, model.Item,
                                                                             workflowContext);

            var actions = new List<RelatedAction>();

            foreach (var transitionInfo in workflowTransitions)
            {
                actions.Add(transitionInfo.GetWorkflowRelatedAction(model.Item, "News, New",
                                                                     "WebPageWorkflow", "Show", string.Empty));
            }

            model.AvailableWorkflowActions = actions;
        }

        protected override void OnNew(WebPageWorkflowFormViewModel model)
        {

        }

        protected override void OnEdit(WebPageWorkflowFormViewModel model)
        {

        }

        protected override void OnSave(WebPageWorkflowFormViewModel model, WebPage item)
        {

        }

        protected override void OnDelete(WebPageWorkflowFormViewModel model, WebPage item)
        {

        }


        protected override void OnShow(WebPageWorkflowFormViewModel model)
        {
            if (NewsSettings.Current.HasWebPageWorkflow && model.Transition != null)
            {
                // Si ha fallado la ejecución de una transición por no cumplir una guarda, muestro el mensaje
                var workflowContext = new WebPageWorkflowContext(model.Item, HttpContext.User);

                var transitionInfo = WorkflowService.GetTransitionWithCheckedGuard(model.Transition, model.Item, workflowContext);

                if (transitionInfo != null && transitionInfo.GuardFails)
                {
                    TempData[MessageType.Info] = transitionInfo.GuardFailMessage;
                }
            }

            var workflow = WorkflowService.LoadWorkflow(model.Item);
            var workflowName = string.Empty;

            model.Workflow = WebManagerService.GetWebPageWorkflow(model.Item, out workflowName);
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

        protected override IList<ListAction> GetFormActions(WebPageWorkflowFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "WebPage_ResetWorkflow" }))
            {
                actions.Add(new ListAction("ResetWorkflow", this.Resource("Workflow, ResetWorkflow"), this.Resource("Workflow, ResetWorkflowAlert"), new { Id = model.Item.Id }));
            }

            return actions;
        }

        protected override ListAction GetCancelAction(WebPageWorkflowFormViewModel model)
        {
            var route = new { controller = "WebPages" };

            return new ListAction("List", this.Resource("Core, Cancel"), route);
        }

        protected override IList<RelatedAction> GetFormRightTabs(WebPageWorkflowFormViewModel model)
        {
            return WebPagesController.GetWebPageFormRightTabs(this, model.Item, WebPageTabs.Workflow, AuthorizationService);
        }

        protected override IList<RelatedAction> GetFormLeftTabs(WebPageWorkflowFormViewModel model)
        {
            string version = string.Empty;

            var relatedActions = new List<RelatedAction>
                                     {
                                         new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","WebPages",new {Id=string.Format("{0}{1}",model.Item.Code, version)}),string.Empty)
                                     };

            if (CustomFieldService.SomeSchemaAvailable(model.Item.EntityType))
            {
                relatedActions.Add(
                    new RelatedAction(this.Resource("Core, Metadatas"), this.Url.Action("Show","WebPages",new {Id=string.Format("{0}{1}",model.Item.Code, version),selectedTab="tabMetadata"}),string.Empty)
                    );
            }

            var seoaction = new RelatedAction(this.Resource("Core, Seo"), this.Url.Action("Show", "WebPages",
                                                      new
                                                      {
                                                          Id = model.Item.Code,
                                                          SelectedTab =
                                                      "tabSeoData"
                                                      }), string.Empty);


            relatedActions.Add(seoaction);

            return relatedActions;
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(WebPageWorkflowFormViewModel model)
        {
            return WebPagesController.GetWebPageCommonOperations(this, model.Item, this.HttpContext.User.Identity.Name);
        }

        protected override PageInfo GetPageInfo(WebPageWorkflowFormViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("News, WebPage") + "," + this.Resource("Core, Show") + model.Item.Title.SingleString,
                Crumbs = new List<ListAction>
                                        {
                                            new ListAction(this.Resource("News, WebPages"), "List",
                                                           new {Controller = "WebPages", Id = model.Item.Parent.Id})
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
            var webPage = WebManagerService.GetWebPage(new Guid(itemId));

            var urlReferer = string.Empty;
            if (this.HttpContext != null && this.HttpContext.Request.UrlReferrer != null)
            {
                urlReferer = this.HttpContext.Request.UrlReferrer.PathAndQuery;
            }

            var model = new WorkflowConfirmationModel
            {
                ItemId = new Guid(itemId),
                ItemName = webPage.Title.SingleString,
                ItemCode = webPage.Code,
                TransitionName = transition,
                CurrentState = webPage.WorkflowState,
                NextState = nextState,
                UrlReferer = urlReferer,
                Cultures = GlobalSettings.Current.AvailableCultures,
                PageInfo = new PageInfo { Title = webPage.Title.SingleString }
            };

            return View("Confirmation", model);
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs("POST")]
        public ActionResult ExecuteWorkflow(Guid itemId, string transition, string state, string comments, string urlReferer)
        {
            var webPage = WebManagerService.GetWebPage(itemId);

            webPage.DateModified = DateTime.Now.ToUniversalTime();

            var context = new WebPageWorkflowContext(state, transition, webPage, HttpContext.User)
            {
                Comments = new CultureString(CultureInfo.CurrentUICulture.Name, comments)
            };

            var oldState = webPage.WorkflowState;

            var result = WorkflowService.ExecuteWorkflow(webPage, context);

            string messageType;
            string message;

            if (result.IsSuccess)
            {
                message = !string.IsNullOrEmpty(result.Message) ? result.Message : this.Resource("Document, UpdatedState", webPage.Title.SingleString, this.Resource("Workflow, " + oldState), this.Resource("Workflow, " + webPage.WorkflowState).SanitizeWorkflow());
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
            var webPageType = WebManagerService.GetWebPageType(documentTypeId);

            if (webPageType != null)
            {
                var webPage = new WebPage
                {
                    EntityType = webPageType
                };

                var statesInfo = WorkflowService.GetAllPossibleInitialStates(webPage);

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
        public ActionResult ResetWorkflow(WebPageWorkflowFormViewModel model)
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

                    WebManagerService.SaveWebPage(model.Item,false);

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
                }
            }

            return RedirectToAction("Show", "WebPageWorkflow", new { Id = model.Id, area = "News" });
        }
    }
}
