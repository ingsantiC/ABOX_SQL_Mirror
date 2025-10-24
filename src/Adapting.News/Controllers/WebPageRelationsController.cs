namespace Adapting.News.Controllers
{
    using System.Collections.Generic;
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
    using System.Linq;
    using Workflow;

    [ManagesEntity("WebPage")]
    [Area("News")]
    public class WebPageRelationsController : CommonController<ContentRelation, int, WebPageRelationListViewModel>
    {
        public IContentService ContentService { get; set; }
        public IWebManagerService WebManagerService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public INewsSettings NewsSettings { get; set; }


        protected override void OnList(WebPageRelationListViewModel model)
        {
            UpdateModel(model);

            model.ListInfo.SetDefaults("Name", false);

            // Compruebo si tengo permiso para ver el documento que contiene el listado de relaciones
            if (!AuthorizationService.CheckStaticAccess(ContentPermissionType.View.ToString(), User, model.Item))
            {
                AuditService.RegisterAccessDenied(this.User, model.Item, this.Resource("messages,UnauthorizedContentAudit", this.User.Identity.Name));
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
            }

            model.RelatedWebPages = WebManagerService.GetRelatedWebPages(model.Item);

            model.RelatedWebPages = model.RelatedWebPages.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending).ToList();

            model.GridItems = new List<WebPageRelationGridItem>();

            foreach (var webPage in model.RelatedWebPages)
            {
                var documentrelation = new WebPageRelationGridItem
                {
                    WebPage = webPage,
                    IsBidirecctional =
                        ContentService.HasBidirectionalRelation(webPage, model.Item)
                };
                model.GridItems.Add(documentrelation);
            }
            //TODO: Esto se hace para que no falle y se pueda mostrar un listado de documentos relacionados.
            model.Items = ContentService.FindAllContentRelations(model.Item);
            model.ListInfo.SortColumn = "Position";

            // Si el workflow esta habilitado            
            var result = ValueProvider.GetValue("transition");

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

        protected override IList<RelatedActionsGroup> GetListRelatedActions(WebPageRelationListViewModel model)
        {
            return WebPagesController.GetWebPageCommonOperations(this, model.Item, this.HttpContext.User.Identity.Name);

        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public new ActionResult MultipleDelete(WebPageRelationListViewModel model)
        {
            var relations = new List<WebPage>();

            relations.BindCheckBoxList("ids_check", ValueProvider, x => WebManagerService.GetWebPage(x), this);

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
        public ActionResult Save(WebPageRelationFormViewModel model)
        {
            model.Validate(this);

            // Controlamos que un documento no se pueda relacionar con él mismo
            if (model.Targets.Contains((WebPage)model.Item.Source))
            {
                model.Targets.Remove((WebPage)model.Item.Source);
            }

            if (ModelState.IsValid)
            {
                foreach (var target in model.Targets)
                {
                    var relation = new ContentRelation { Target = target, Source = model.Item.Source };

                    OnSave(model, relation);
                }

                TempData[MessageType.Success] = this.Resource("Document, NewRelationMessage", this.Resource("News, WebPages").ToLower());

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

        private void OnSave(WebPageRelationFormViewModel model, ContentRelation item)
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
        protected override IList<RelatedAction> GetListLeftTabs(WebPageRelationListViewModel model)
        {
            var relatedActions = new List<RelatedAction>
                                     {
                                         new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","WebPages",new {Id=model.Item.Code}),string.Empty)
                                     };

            if (CustomFieldService.SomeSchemaAvailable(model.Item.EntityType))
            {
                relatedActions.Add(new RelatedAction(this.Resource("Core, Metadatas"),
                                                     this.Url.Action("Show", "WebPages",
                                                                     new
                                                                         {
                                                                             Id = model.Item.Code,
                                                                             selectedTab = "tabMetadata"
                                                                         }), string.Empty)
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

        protected override IList<RelatedAction> GetListRightTabs(WebPageRelationListViewModel model)
        {
            return WebPagesController.GetWebPageFormRightTabs(this, model.Item, WebPageTabs.Relations, AuthorizationService);
        }

        protected override PageInfo GetListPageInfo(WebPageRelationListViewModel model)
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
    }
}
