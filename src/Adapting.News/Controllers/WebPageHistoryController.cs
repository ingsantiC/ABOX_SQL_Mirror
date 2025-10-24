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

    [ManagesEntity("WebPage")]
    [Area("News")]
    public class WebPageHistoryController : CommonController<WebPage, Guid, WebPageHistoryListViewModel, WebPageHistoryFormViewModel>
    {
        public IWebManagerService WebManagerService { get; set; }
        public IContentService ContentsService { get; set; }
        public IUserService UserService { get; set; }
        public IAuditService AuditService { get; set; }
        public INewsSettings NewsSettings { get; set; }
        public IWorkflowService WorkflowService { get; set; }


        protected override void OnList(WebPageHistoryListViewModel model)
        {

        }

        protected override IViewFilter<WebPage> BindFilter()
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

        protected override IList<RelatedActionsGroup> GetListRelatedActions(WebPageHistoryListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override IList<RelatedAction> GetListRightTabs(WebPageHistoryListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(WebPageHistoryListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override WebPage LoadItem(WebPageHistoryFormViewModel model)
        {
            var webPage = new WebPage();

            if (!string.IsNullOrEmpty(model.Code))
            {
                webPage = WebManagerService.GetWebPage(model.Code);
                model.Id = webPage.Id;
            }
            else
            {
                webPage = WebManagerService.GetWebPage(model.Id);
            }

            return webPage;
        }

        protected override void LoadFormModelData(WebPageHistoryFormViewModel model)
        {
            model.Events = AuditService.FindAllEventLogEntries().Where(x => x.TargetId == model.Id).ToList();
        }

        protected override void OnNew(WebPageHistoryFormViewModel model)
        {

        }

        protected override void OnEdit(WebPageHistoryFormViewModel model)
        {

        }

        protected override void OnSave(WebPageHistoryFormViewModel model, WebPage item)
        {

        }

        protected override void OnDelete(WebPageHistoryFormViewModel model, WebPage item)
        {

        }

        protected override void OnShow(WebPageHistoryFormViewModel model)
        {
            model.UsersNumber = AuditService.GetUsersHaveVisitStaticContent(model.Item).Count;

            model.VisitsNumber = AuditService.GetStaticContentTimesVisited(model.Item);

            // Si el workflow esta habilitado            
            var result = this.ValueProvider.GetValue("transition");

            if (NewsSettings.HasWebPageWorkflow && result != null)
            {
                // Si ha fallado la ejecución de una transición por no cumplir una guarda, muestro el mensaje
                var workflowContext = new WebPageWorkflowContext(model.Item, HttpContext.User);

                var transitionInfo = WorkflowService.GetTransitionWithCheckedGuard(result.AttemptedValue, model.Item, workflowContext);

                if (transitionInfo != null && transitionInfo.GuardFails)
                {
                    TempData[MessageType.Info] = transitionInfo.GuardFailMessage;
                }
            }
        }

        protected override IList<ListAction> GetFormActions(WebPageHistoryFormViewModel model)
        {
            return new List<ListAction>();
        }

        protected override ListAction GetCancelAction(WebPageHistoryFormViewModel model)
        {
            return new ListAction(string.Empty, string.Empty);
        }

        protected override IList<RelatedAction> GetFormRightTabs(WebPageHistoryFormViewModel model)
        {
            var relatedActions = new List<RelatedAction>();

            foreach (var action in WebPagesController.GetWebPageFormRightTabs(this, model.Item, WebPageTabs.History, AuthorizationService))
            {
                relatedActions.Add(action);
            }

            return relatedActions;
        }

        protected override IList<RelatedAction> GetFormLeftTabs(WebPageHistoryFormViewModel model)
        {
            var relatedActions = new List<RelatedAction>
                                     {
                                         new RelatedAction(this.Resource("Core, BasicData"),this.Url.Action("Show","WebPages",new {Id=model.Item.Code}),string.Empty)
                                     };

            if (CustomFieldService.SomeSchemaAvailable(model.Item.EntityType))
            {
                relatedActions.Add(

                    new RelatedAction(this.Resource("Core, Metadatas"),
                                      this.Url.Action("Show", "WebPages",
                                                      new
                                                      {
                                                          Id = model.Item.Code,
                                                          SelectedTab = "tabMetadata"
                                                      }), string.Empty));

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

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(WebPageHistoryFormViewModel model)
        {
            return WebPagesController.GetWebPageCommonOperations(this, model.Item, this.HttpContext.User.Identity.Name);
        }


        protected override PageInfo GetPageInfo(WebPageHistoryFormViewModel model)
        {
            var pageInfo = new PageInfo
            {
                Title = this.Resource("News, WebPage") + "," + model.Item.Title.ToString(),
            };

            return pageInfo;
        }
    }
}

