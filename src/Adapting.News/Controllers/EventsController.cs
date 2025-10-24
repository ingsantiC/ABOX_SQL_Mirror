namespace Adapting.News.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Util;
    using Core.Contents;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Domain;
    using Models;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Services;

    [Area("News")]
    [ManagesEntity("Event")]
    public class EventsController : CommonController<Event, Guid, EventListViewModel, EventFormViewModel>
    {
        public INewsService NewsService { get; set; }

        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult MoveUp(EventListViewModel model)
        {
            var item = NewsService.GetEvent(model.id);

            var previusElement = NewsService.GetPreviusEvent(item);

            NewsService.ToogleEventElementPosition(item, previusElement);

            model.Items = NewsService.FindAllEventsByArticle(item.Article).OrderBy("Position", false);

            TempData[MessageType.Success] = "Orden modificado correctamente.";

            return View("Grid", model);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult MoveDown(EventListViewModel model)
        {
            var item = NewsService.GetEvent(model.id);

            var nextElement = NewsService.GetNextEvent(item);

            NewsService.ToogleEventElementPosition(item, nextElement);

            model.Items = NewsService.FindAllEventsByArticle(item.Article).OrderBy("Position", false);

            TempData[MessageType.Success] = "Orden modificado correctamente.";

            return View("Grid", model);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult MoveTop(EventListViewModel model)
        {
            var item = NewsService.GetEvent(model.id);

            var firstElement = NewsService.GetFirstEvent(item);

            NewsService.ToogleEventElementPosition(item, firstElement);

            model.Items = NewsService.FindAllEventsByArticle(item.Article).OrderBy("Position", false);

            TempData[MessageType.Success] = "Orden modificado correctamente.";

            return View("Grid", model);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult MoveBottom(EventListViewModel model)
        {
            var item = NewsService.GetEvent(model.id);

            var lastElement = NewsService.GetLastEvent(item);

            NewsService.ToogleEventElementPosition(item, lastElement);

            model.Items = NewsService.FindAllEventsByArticle(item.Article).OrderBy("Position", false);

            TempData[MessageType.Success] = "Orden modificado correctamente.";

            return View("Grid", model);
        }


        protected override void OnList(EventListViewModel model)
        {
            UpdateModel(model);

            model.ListInfo.SetDefaults("Position", false);

            model.Items = NewsService.FindAllEventsByArticle(model.Article);
        }

        protected override IViewFilter<Event> BindFilter()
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

        protected override IList<RelatedActionsGroup> GetListRelatedActions(EventListViewModel model)
        {
            return ArticlesController.GetArticlesCommonOperations(this, model.Article, this.HttpContext.User.Identity.Name);
        }

        protected override IList<RelatedAction> GetListRightTabs(EventListViewModel model)
        {
            return ArticlesController.GetArticleFormRightTabs(this, model.Article, ArticleTabs.Events, AuthorizationService);
        }

        protected override IList<RelatedAction> GetListLeftTabs(EventListViewModel model)
        {
            var relatedActions = new List<RelatedAction>
                                     {
                                         new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Articles",new {Id=model.Article.Code}),string.Empty)
                                     };


            if (CustomFieldService.SomeSchemaAvailable(model.Article.EntityType))
            {
                relatedActions.Add(new RelatedAction(this.Resource("Core, Metadatas"), this.Url.Action("Show","Articles",new {Id=model.Article.Code, selectedTab="tabMetadata"}),string.Empty)
                                                     );
            }


            var seoaction = new RelatedAction(this.Resource("Core, Seo"), this.Url.Action("Show", "Articles",
                                                                              new
                                                                              {
                                                                                  Id = model.Article.Code,
                                                                                  SelectedTab =
                                                                              "tabSeoData"
                                                                              }), string.Empty);


            relatedActions.Add(seoaction);

            return relatedActions;
        }

        protected override Event LoadItem(EventFormViewModel model)
        {
            return NewsService.GetEvent(model.Id);
        }

        protected override void LoadFormModelData(EventFormViewModel model)
        {
            model.Cultures = GlobalSettings.Current.AvailableCultures;

            var articleId = model.Item.Article == null ? Request.Params["itemId"] : model.Item.Article.Id.ToString();

            model.Item.Article = NewsService.GetArticle(new Guid(articleId));
        }

        protected override void OnNew(EventFormViewModel model)
        {
            UpdateModel(model);
            model.Item.Code = NewsService.GenerateEventCode(model.Item.Article);
        }

        protected override void OnEdit(EventFormViewModel model)
        {
            model.Item = LoadItem(model);
        }

        protected override void OnSave(EventFormViewModel model, Event item)
        {
            if (model.IsNew())
            {
                item.Position = NewsService.FindAllEventsByArticle(item.Article).Count + 1;
            }

            NewsService.SaveEvent(item);
        }

        protected override void OnDelete(EventFormViewModel model, Event item)
        {
            NewsService.DeleteEvent(item);
        }

        protected override void OnShow(EventFormViewModel model)
        {

        }

        protected override IList<ListAction> GetFormActions(EventFormViewModel model)
        {
            model.Item = LoadItem(model);

            var formActions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Event_Edit" }))
            {
                formActions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
                formActions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id, itemId = model.Item.Article.Id }));
            }

            return formActions;
        }

        protected override ListAction GetCancelAction(EventFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"), new { itemId = model.Item.Article.Id });
        }

        protected override IList<RelatedAction> GetFormRightTabs(EventFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(EventFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(EventFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public virtual ActionResult Grid(EventListViewModel model)
        {
            OnList(model);

            return View("Grid", model);
        }

        protected override PageInfo GetListPageInfo(EventListViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("News, Article") + "," + model.Article.Title.SingleString,
            };
        }

        protected override PageInfo GetPageInfo(EventFormViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("News, Article") + "," + model.Item.Article.Title.SingleString,
            };
        }

       
        protected override ActionResult GetListResult(EventListViewModel model)
        {
            model.CancelAction = new ListAction("List", this.Resource("Core, Cancel"), new { Controller = "Articles" });
            return View("List", model);
        }


        protected override bool OnMultipleDelete(EventListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    this.NewsService.DeleteEvent(item);
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }

        [RequiresPermission("View")]
        [IsVisible]
        public ActionResult Render(RenderViewModel model)
        {
            model.RenderedItem = model.Id == Guid.Empty ? this.NewsService.GetEvent(model.Code) : this.NewsService.GetEvent(model.Id);

            if (model.RenderedItem == null)
            {
                throw new ResourceNotFoundException(typeof(Event), model.Id);
            }

            var articleEvent = model.RenderedItem as Event;
            
            this.CheckPermission(articleEvent, ContentPermissionType.View);

            model.Body = NewsService.RenderEvent(articleEvent, BaseUrlHelper.GetBaseUrl(HttpContext), this, this.User);

            model.PageInfo = new PageInfo { Title = articleEvent.Title.SingleString };

            return View("Render", model);
        }
    }
}
