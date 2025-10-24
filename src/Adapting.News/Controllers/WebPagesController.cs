namespace Adapting.News.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Core.Web.Events;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Util;
    using Core.Application;
    using Core.Contents;
    using Core.Membership;
    using Core.Portal;
    using Core.Template;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Core.Web.Models;
    using Core.Workflow;
    using Domain;
    using Models;
    using Network.Services;
    using Network.Services.PdfGenerators;
    using Services;
    using Core.Web.Providers;
    using Core.Web.Settings;
    using Core.Web.Util;
    using Microsoft.Practices.ServiceLocation;
    using Network.Controllers;
    using Workflow;
    using Common.Culture;

    [Area("News")]
    [ManagesEntity("WebPage")]
    public class WebPagesController : CommonController<WebPage, Guid, WebPageListViewModel, WebPageFormViewModel>
    {
        public IWebManagerService WebManagerService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public ITemplateService TemplateService { get; set; }
        public ISessionContainer SessionContainer { get; set; }
        public IContentService ContentService { get; set; }
        public IRepositoryService RepositoryService { get; set; }
        public ICategoryService CategoryService { get; set; }
        public ISiteService SiteService { get; set; }
        public IAuditService AuditService { get; set; }
        public IUserService UserService { get; set; }
        public IAuthenticationService AuthenticationService { get; set; }


        [RequiresPermission("View")]
        [IsVisible]
        public ActionResult Render(RenderViewModel model)
        {
            model.RenderedItem = model.Id == Guid.Empty ? this.WebManagerService.GetWebPage(model.Code) : this.WebManagerService.GetWebPage(model.Id);

            if (model.RenderedItem == null)
            {
                throw new ResourceNotFoundException(typeof(WebPage), model.Id);
            }

            var webPage = model.RenderedItem as WebPage;

            this.CheckPermission(webPage, ContentPermissionType.View);

            model.Body = WebManagerService.RenderWebPage(model.RenderedItem as WebPage,
                                                         BaseUrlHelper.GetBaseUrl(HttpContext), this, this.User);

            model.PageInfo = new PageInfo { Title = webPage.Title.SingleString };

            // Actualizamos estadísticas
            AuditService.SaveOrUpdateStaticContentStatistic(model.RenderedItem,
                                                            HttpContext.User.Identity.IsAuthenticated
                                                                ? this.User.Identity.Name
                                                                : "Anonymous");

            var split = model.Body.ToString().Split('#').Where(x => !x.Contains(" ") && !x.IsNullOrEmpty());
            foreach (var metadataUser in split)
            {
                var userService = ServiceLocator.Current.GetInstance<IUserService>();
                var user = userService.GetUser(HttpContext.User.Identity.Name);
                foreach (var field in user.Content.FieldValues)
                {
                    if (field.Field.Code == metadataUser)
                    {
                        model.Body = new MvcHtmlString(model.Body.ToString().Replace(string.Concat("#", metadataUser, "#"), field.Value));
                        break;
                    }
                }

            }

            if (!string.IsNullOrWhiteSpace(model.RenderType))
            {
                return View(model.RenderType + "Render", model);
            }

            return View("Render", model);

        }

        [RequiresPermission("")]
        public ActionResult RenderPage(RenderViewModel model)
        {
            model.RenderedItem = model.Id == Guid.Empty ? this.WebManagerService.GetWebPage(model.Code) : this.WebManagerService.GetWebPage(model.Id);

            if (model.RenderedItem == null)
            {
                throw new ResourceNotFoundException(typeof(WebPage), model.Id);
            }

            var webPage = model.RenderedItem as WebPage;

            model.Body = WebManagerService.RenderWebPage(model.RenderedItem as WebPage,
                                                         BaseUrlHelper.GetBaseUrl(HttpContext), this, this.User);

            model.PageInfo = new PageInfo { Title = webPage.Title.SingleString };

            // Actualizamos estadísticas
            AuditService.SaveOrUpdateStaticContentStatistic(model.RenderedItem,
                                                            HttpContext.User.Identity.IsAuthenticated
                                                                ? this.User.Identity.Name
                                                                : "Anonymous");
          
            if (!string.IsNullOrWhiteSpace(model.RenderType))
            {
                return View(model.RenderType + "Render", model);
            }

            return View("Render", model);

        }

        [RequiresPermission("Edit")]
        public ActionResult ConfirmContentsCollector(WebPageFormViewModel model)
        {
            var contentsCollector = this.SessionContainer.GetValue<ContentsCollector>(ContentsCollectorController.CollectorName);

            if (contentsCollector == null)
            {
                TempData[MessageType.Error] = this.Resource("Core, NoContentCollectorCreated");

                return View("Error", model);
            }

            var item = this.LoadItem(model);

            if (item == null)
            {
                TempData[MessageType.Error] = this.Resource("News, WebPageNotFound");

                return RedirectToAction("List");
            }

            var contents = contentsCollector.GetContents();

            if (contents != null)
            {
                this.WebManagerService.AddRelatedContents(item, contents);
            }

            this.SessionContainer.SetValue(ContentsCollectorController.CollectorName, null);

            TempData[MessageType.Success] = this.Resource("News, ContentsAddedSuccessfull");

            return RedirectToAction("ListRelatedContents", new { Id = model.Id });
        }

        [RequiresPermission("Edit")]
        public ActionResult SaveContents(WebPageContentsListViewModel model)
        {

            if (model.Item == null)
            {
                TempData[MessageType.Error] = this.Resource("Mailing, MailingNotFound");

                return RedirectToAction("List");
            }

            if (model.ContentRelations != null)
            {
                model.Item = this.WebManagerService.UpdateRelatedContents(model.Item, model.ContentRelations);

                TempData[MessageType.Success] = this.Resource("Mailing, ContentsRemovedSuccessfull");
            }


            return RedirectToAction("ListRelatedContents", new { Id = model.Item.Id, Preview = model.Preview });
        }

        [RequiresPermission("Edit")]
        public ActionResult DeleteContents(WebPageContentsListViewModel model)
        {
            if (model.Item == null)
            {
                TempData[MessageType.Error] = this.Resource("Mailing, MailingNotFound");

                return RedirectToAction("List");
            }

            if (model.Contents != null)
            {
                model.Item = this.WebManagerService.RemoveRelatedContents(model.Item, model.Contents);

                TempData[MessageType.Success] = this.Resource("Mailing, ContentsRemovedSuccessfull");
            }

            return RedirectToAction("ListRelatedContents", new { Id = model.Item.Id });
        }

        protected override void OnList(WebPageListViewModel model)
        {
            model.ListInfo.SetDefaults("DateModified", true);

            model.Items = HttpContext.User.IsInRole(Role.SuperUser) ? WebManagerService.FindAllWebPage() : WebManagerService.FindAllWebPage().Where(x => x.Code != WebPage.RootCode);

            model.CanNewWebPage = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "WebPage_New" });
        }

        protected override IViewFilter<WebPage> BindFilter()
        {
            var filter = new WebPageFilter
                             {
                                 Categories = CategoryService.FindAllCategories<WebPageCategory>().ToList()
                             };


            UpdateModel(filter);

            return filter;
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
            var actions = new List<ListAction>();

            // Registro a evento para acciones personalizadas
            ContentService.BeforeShowListDropDownActionsEvent(typeof(WebPage), new ListActionsEventArgs { Actions = actions, Controller = this });

            return actions;
        }

        protected override IList<RelatedAction> GetListRightTabs(WebPageListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(WebPageListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override WebPage LoadItem(WebPageFormViewModel model)
        {
            WebPage webPage;

            if (!string.IsNullOrEmpty(model.Code))
            {
                webPage = WebManagerService.GetWebPage(model.Code);
                model.Id = webPage.Id;
            }
            else
            {
                webPage = WebManagerService.GetWebPage(model.Id);
            }

            if (webPage != null)
            {
                CustomFieldHelper.LoadFriendlyUrl(webPage);
            }

            return webPage;
        }

        protected override void LoadFormModelData(WebPageFormViewModel model)
        {
            model.AllWebPageTypes = WebManagerService.FindAllNotBlockedWebPageType().ToList();

            model.Categories = CategoryService.FindAllCategories<WebPageCategory>().OrderBy(x => x.Name).ToList();

            model.IsCodeEditable = WebManagerService.IsWebPageCodeEditable();

            model.Url = BaseUrlHelper.GetBaseUrl(HttpContext);

            model.InitialStates = this.GetInitialWebPageStates(model.Item);

            model.SiteViews = PreviewActionExtensions.GetAllowSiteViews(this.HttpContext.User.Identity.Name,"News", "WebPages", model.Item);


            if (model.SiteView != null && model.Item != null)
            {
                model.SiteViewUrl = PreviewActionExtensions.GetRenderUrlFromSite(model.SiteView,
                                                                                 this.HttpContext.User.Identity.Name,
                                                                                 model.Item, "News", "WebPages", false);
            }
        }
        
        /// <summary>
        /// Obtiene los posibles estados iniciales de una página web
        /// </summary>        
        private SelectList GetInitialWebPageStates(WebPage webPage)
        {
            var initialStates = new Dictionary<string, string>();

            foreach (var state in WorkflowService.GetAllPossibleInitialStates(webPage))
            {
                initialStates.Add(state.StateName, this.Resource(state.GetStateName()).SanitizeWorkflow());
            }

            return new SelectList(initialStates, "Key", "Value", webPage.WorkflowState);
        }

        protected override void OnNew(WebPageFormViewModel model)
        {
            if (!NewsSettings.Current.HasWebPageTypes)
            {
                model.Item.EntityType = WebManagerService.SetDefaultWebPageType();
            }

            var result = ValueProvider.GetValue("webPageType");

            if (result != null)
            {
                var webPageTypeId = new Guid(result.AttemptedValue);

                model.Item.EntityType = WebManagerService.GetWebPageType(webPageTypeId);

                model.InitialStates = this.GetInitialWebPageStates(model.Item);
            }
        }

        protected override void OnEdit(WebPageFormViewModel model)
        {
            var transitions = GetWorkflowTransitions(this, model.Item);

            if (transitions != null)
            {
                model.RelatedActions = new List<RelatedActionsGroup> { transitions };
            }

            CheckGuards(model.Item);
        }

        /// <summary>
        /// Valida si alguna guarda no se cumple para mostrar el mensaje informativo 
        /// </summary>
        private void CheckGuards(WebPage webPage)
        {
            // Si el workflow esta habilitado             
            var result = ValueProvider.GetValue("transition");

            if (NewsSettings.Current.HasWebPageWorkflow && result != null)
            {
                // Si no permite cambiar de estado por no cumplir una guarda, muestro el mensaje de la guarda
                var workflowContext = new WebPageWorkflowContext(webPage, HttpContext.User);

                var transitionInfo = WorkflowService.GetTransitionWithCheckedGuard(result.AttemptedValue, webPage, workflowContext);

                if (transitionInfo != null && transitionInfo.GuardFails)
                {
                    TempData[MessageType.Info] = transitionInfo.GuardFailMessage;
                }
            }
        }

        protected override void OnSave(WebPageFormViewModel model, WebPage item)
        {
            if (model.IsNew())
            {
                item.Code = WebManagerService.GenerateWebPageCode(item);
                item.Parent.AddChildren(item);
            }

            WebManagerService.SaveWebPage(item, model.HasChangeParent);

            if (model.Banner != null)
            {
                // Borramos foto antigua
                if (item.Banner != null && item.Banner.Id != Guid.Empty)
                {
                    ImageHelper.DeleteImage(item.Banner.Id, NewsModule.WebPageBannersRepository);
                    item.RemoveChildren(item.Banner);
                    item.Banner = null;
                }

                var ext = Path.GetExtension(model.Banner.FileName);
                var file = new Core.Contents.File
                {
                    Code = item.Code + "_file",
                    Name = item.Code,
                    Path = item.Code + ext,
                    Size = model.Banner.ContentLength,
                    MimeType = model.Banner.ContentType,
                    RepositoryName = NewsModule.WebPageBannersRepository,
                    Parent = item
                };

                //Para mantener la jeraquia de contenidos
                item.AddChildren(file);
                ContentService.SaveFile(file, true);

                RepositoryService.GetRepository(NewsModule.WebPageBannersRepository).SaveContent(model.Banner.InputStream, file);


                item.Banner = file;
                WebManagerService.SaveWebPage(item, false);
            }

            CustomFieldHelper.SaveCustomFields(item, Request, model.Files, CustomFieldService);

            if (item.FriendlyUrl == null || item.FriendlyUrl.IsEmpty())
            {
                item.FriendlyUrl = new CultureString(Thread.CurrentThread.CurrentUICulture.Name, item.Code);
            }

            //Guarda las rutas amigables
            SiteService.SaveFriendlyUrls(item);

            if (model.IsNew())
            {
                // Si hay workflow compruebo acciones a ejecutar            
                if (!string.IsNullOrEmpty(model.Item.WorkflowState))
                {
                    var context = new WebPageWorkflowContext(item, HttpContext.User)
                    {
                        Comments =
                            new CultureString(
                            "<string default=\"es\"><value lang=\"es\">Nueva página web</value></string>")
                    };

                    var contextResult = WorkflowService.OnCreateItemWithWorkflow(item, context);

                    if (contextResult.IsExceptionThrown)
                    {
                        TempData[MessageType.Error] =
                            "Ha habido un error al ejecutar alguna acción o guarda del worklfow: " +
                            contextResult.Exception;
                    }
                    else
                    {
                        if (contextResult.IsSuccess && !string.IsNullOrEmpty(contextResult.Message))
                        {
                            TempData[MessageType.Success] = contextResult.Message;
                        }
                    }
                }
            }

            this.WebManagerService.SaveWebPage(item, false);
        }

        protected override void OnDelete(WebPageFormViewModel model, WebPage item)
        {
            try
            {
                WebManagerService.DeleteWebPage(item);

                TempData[MessageType.Success] = this.Resource("News, WebPageDeleteSuccess");
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }
        }

        protected override void OnShow(WebPageFormViewModel model)
        {
        }

        protected override IList<ListAction> GetFormActions(WebPageFormViewModel model)
        {
            var actions = new List<ListAction>();


            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "WebPage_Edit" }))
            {
                actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Code }));
                actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
            }


            return actions;
        }

        protected override ListAction GetCancelAction(WebPageFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"), new { });
        }

        protected override IList<RelatedAction> GetFormRightTabs(WebPageFormViewModel model)
        {
            if (!model.IsNew())
            {
                var webPage = this.WebManagerService.GetWebPage(model.Id);

                if (webPage == null)
                {
                    return new List<RelatedAction>();
                }

                return GetWebPageFormRightTabs(this, webPage, model.SelectedTab, AuthorizationService);
            }

            return new List<RelatedAction>();
        }


        protected override IList<RelatedAction> GetFormLeftTabs(WebPageFormViewModel model)
        {
            return new List<RelatedAction>
                                      {
                                          new RelatedAction(this.Resource("Core, BasicData"),this.Url.Action("Show", "WebPages",new {Id=model.Item.Id}),new {Class="class=tabgrande selected"},string.Empty)
                                      };
        }


        protected override IList<RelatedActionsGroup> GetFormRelatedActions(WebPageFormViewModel model)
        {
            return GetWebPageCommonOperations(this, model.Item, this.HttpContext.User.Identity.Name);
        }

        protected override PageInfo GetPageInfo(WebPageFormViewModel model)
        {
            var title = model.Item.Name ?? string.Empty;

            return new PageInfo
            {
                Title = model.IsNew()
                                   ? string.Format("{0} : {1}", this.Resource("News, WebPage"), this.Resource("Core, New"))
                                   : this.Resource("News, WebPage") + "," + model.Item.Name,
                Header = this.Resource("News, WebPage") + ": ",
                SubHeader = title
            };
        }


        protected override bool OnMultipleDelete(WebPageListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    WebManagerService.DeleteWebPage(item);
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }



        protected override ActionResult GetListResult(WebPageListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {

                var excludedCsvProperties = new List<string> { "Id", "Reference", "Reason", "AclCacheHierarchies" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                var excludedXmlProperties = new List<string> { "Id", "Reference", "Reason", "AclCacheHierarchies" };

                return new XmlResult<WebPage>(model.Items, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {
                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Code", this.Resource("Core, Code")},
                                             {"DateCreated", this.Resource("Core, DateCreated")}
                                         };

                return new PdfResult(model.Items, "Listado de tipos de páginas web", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };

                return new PrintPreviewResult(model.Items, this.Resource("News, WebPages"), printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        /// <summary>
        /// Comprueba si el código existe en la BD y no es el de la entidad q se esta editando
        /// </summary>
        /// <param name="code">Código a comprobar</param>
        /// <param name="oldCode">Código de la entidad que se esta editando</param>
        /// <returns>Resultado de la acción.</returns>
        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, string oldCode)
        {
            // Si la entidad editada ya tenía ese código, no hay problema.
            if (!string.IsNullOrEmpty(oldCode))
            {
                if (code == oldCode)
                {
                    return Json(true);
                }
            }

            var webPage = WebManagerService.FindAllWebPageByCode(code);

            return Json(webPage.Count() == 0);
        }

        [RequiresPermission("Edit")]
        public ActionResult SelectWebPageType(WebPageFormViewModel model)
        {
            return RedirectToAction("New", new RouteValueDictionary { { "WebPageType", model.Item.EntityType.Id } });
        }

        [RequiresPermission("View")]
        public ActionResult ListRelatedContents(WebPageContentsListViewModel model, ListInfo listInfo)
        {
            model.Item = this.WebManagerService.GetWebPage(model.Id);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(WebPage), model.Id);
            }

            CheckPermission(model.Item, ContentPermissionType.View);

            model.ContentsPresentation = new List<ContentPresentation>();

            var contentPresentationProvider = ServiceLocator.Current.GetInstance<ContentPresentationProvider>();

            if (contentPresentationProvider != null)
            {
                if (model.Item.ContentRelations.Count == 0)
                {
                    TempData[MessageType.Info] = this.Resource("News, HasntRelatedContentsInfo");
                }

                var contentRelationsOrdered = model.Item.ContentRelations.GroupBy(x => x.Area);

                model.GroupedContents = new Dictionary<WebPageArea, IList<ContentPresentation>>();


                foreach (var contentRelationGroup in contentRelationsOrdered)
                {
                    var presentationList = new List<ContentPresentation>();

                    foreach (var contentRelation in contentRelationGroup.OrderBy(x => x.Position))
                    {
                        var contentPresentation = contentPresentationProvider.GetContentPresentation(contentRelation.Target);

                        if (contentPresentation != null)
                        {
                            var typeStaticContent = contentRelation.Target.GetType().Name;

                            var template = TemplateService.GetDefaultTemplateByEntityAndType((TemplateEntity)Enum.Parse(typeof(TemplateEntity), typeStaticContent, true),
                                                                                             TemplateType.ListSummary);

                            var contentListHtml = contentPresentation.GetPresentation(this, contentRelation.Target, BaseUrlHelper.GetBaseUrl(HttpContext), template, this.User);

                            var contentPresentationItem = new ContentPresentation
                            {
                                ContentRelation = contentRelation,

                                PresentationString = contentListHtml
                            };

                            presentationList.Add(contentPresentationItem);
                        }

                    }
                    if (contentRelationGroup.Key != WebPageArea.None)
                    {
                        model.GroupedContents.Add(contentRelationGroup.Key, presentationList);
                    }
                    else
                    {
                        model.NoneAreaContents = presentationList;
                    }

                }
                if (!model.GroupedContents.ContainsKey(WebPageArea.Highlights))
                {
                    model.GroupedContents.Add(WebPageArea.Highlights, new List<ContentPresentation>());
                }

                if (!model.GroupedContents.ContainsKey(WebPageArea.Contents1))
                {
                    model.GroupedContents.Add(WebPageArea.Contents1, new List<ContentPresentation>());
                }

                if (!model.GroupedContents.ContainsKey(WebPageArea.Contents2))
                {
                    model.GroupedContents.Add(WebPageArea.Contents2, new List<ContentPresentation>());
                }
                if (model.NoneAreaContents == null)
                {
                    model.NoneAreaContents = new List<ContentPresentation>();
                }


                model.GroupedContents = model.GroupedContents.OrderBy(x => x.Key).ToDictionary(x => x.Key, y => y.Value);


            }

            var formModel = new WebPageFormViewModel { Item = model.Item, Id = model.Id };

            model.ButtonActions = this.GetRelatedContentsButtonActions(model.Item.Id.ToString());
            model.RelatedActions = this.GetFormRelatedActions(formModel);
            model.LeftTabsActions = this.GetRelatedContentsFormLeftTabs(formModel);
            model.RigthTabsActions = this.GetRelatedContentsFormRightTabs(formModel);
            model.PageInfo = this.GetPageInfo(formModel);

            return View("RelatedContents", model);
        }

        protected IList<ListAction> GetRelatedContentsButtonActions(string folderTypeId)
        {
            return new List<ListAction>();

        }

        protected IList<RelatedAction> GetRelatedContentsFormLeftTabs(WebPageFormViewModel model)
        {
            return new List<RelatedAction>
                                      {
                                          new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","WebPages",new {Id=model.Item.Id}),string.Empty)
                                      };
        }

        protected IList<RelatedAction> GetRelatedContentsFormRightTabs(WebPageFormViewModel model)
        {
            if (!model.IsNew())
            {
                return GetWebPageFormRightTabs(this, model.Item, WebPageTabs.RelatedContents, AuthorizationService);

            }
            return new List<RelatedAction>();
        }


        public static IList<RelatedActionsGroup> GetWebPageCommonOperations(Controller controller, WebPage webPage, string userToLogIn)
        {
            var groups = new List<RelatedActionsGroup>();

            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
           
            var workflowTransitions = GetWorkflowTransitions(controller, webPage);

            if (workflowTransitions != null)
            {
                groups.Add(workflowTransitions);
            }

            var relatedActions = new List<RelatedAction>
                                     {
                                         new RelatedAction(controller.Resource("Core, Print"), "javascript:print();",
                                                           "print")
                                     };

            if (authorizationService.CheckAccess(controller.User, new[] { "Permission_Edit" }))
            {
                relatedActions.Add(new RelatedAction(controller.Resource("Core, AssignPermissions"), controller.Url.Action("Step1", "StaticPermissions", new { area = "Network", staticId = webPage.Id }), "assign"));
            }

            var hasArchivePermission = authorizationService.CheckAccess(controller.HttpContext.User, new[] { "WebPage_Archive" });

            if (!webPage.IsArchived && hasArchivePermission)
            {
                relatedActions.Add(new RelatedAction(controller.Resource("News, Archive"), controller.Url.Action("Archive", "WebPages", new { area = "News", Id = webPage.Id }), new { }, "archive"));
            }

            if (webPage.IsArchived && hasArchivePermission)
            {
                relatedActions.Add(new RelatedAction(controller.Resource("News, Unarchive"), controller.Url.Action("Unarchive", "WebPages", new { area = "News", Id = webPage.Id }), new { }, "unarchive"));
            }
            
            // Punto de extensión para añadir nuevas acciones
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            var eventArgs = new FormActionsEventArgs { Actions = relatedActions, Controller = controller };

            contentService.BeforeShowFormRelatedActionsEvent(webPage, eventArgs);

            groups.Add(new RelatedActionsGroup { RelatedActions = relatedActions, Title = controller.Resource("Core, Actions") });


            var previewActions = PreviewActionExtensions.GetPreviewGroupActions(userToLogIn,
                                                                               controller.Resource("Core, PreviewIn"),
                                                                               "News", "WebPages", webPage, false);

            if (previewActions.Count() > 0)
            {
                groups.Add(new RelatedActionsGroup
                               {RelatedActions = previewActions, Title = controller.Resource("Core, Previews")});
            }
            return groups;
        }


        public static IList<RelatedAction> GetWebPageFormRightTabs(Controller controller, WebPage webPage, string selectedTab, IAuthorizationService authorizationService)
        {
            var routeValues = new RouteValueDictionary { { "itemId", webPage.Code } };

            var relatedActions = new List<RelatedAction>();

            var annexesTabName = webPage.Annexes.Count > 0
                                    ? string.Format("{0} ({1})", controller.Resource("Document, Annexes"), webPage.Annexes.Count) : controller.Resource("Document, Annexes");

            relatedActions.Add(
                            new RelatedAction(annexesTabName, controller.Url.Action("List", "WebPageAnnexes", routeValues), new { Class = selectedTab == WebPageTabs.Annexes ? "selected" : string.Empty }, string.Empty)
                         );

            if (NewsSettings.Current.HasWebPageRelations)
            {
                var webManagerService = ServiceLocator.Current.GetInstance<IWebManagerService>();
                var relatedWebPages = webManagerService.GetRelatedWebPages(webPage);

                var relatedTabName = relatedWebPages.ToList().Count > 0
                                         ? string.Format("{0} ({1})", controller.Resource("Document, Relations"), relatedWebPages.Count) : controller.Resource("Document, Relations");

                relatedActions.Add(
                        new RelatedAction(relatedTabName, controller.Url.Action("List", "WebPageRelations", routeValues), new { Class = selectedTab == WebPageTabs.Relations ? "selected" : string.Empty }, string.Empty)
                    );
            }

            if (NewsSettings.Current.HasWebPageWorkflow && webPage.EntityType != null && (webPage.EntityType).AssociatedWorkflow != null)
            {
                relatedActions.Add(new RelatedAction(controller.Resource("Document, Workflow"), controller.Url.Action("Show", "WebPageWorkflow", new { Id = webPage.Code }), new { Class = selectedTab == WebPageTabs.Workflow ? "selected" : string.Empty }, string.Empty));
            }

            relatedActions.Add(
              new RelatedAction(controller.Resource("Document, History"), controller.Url.Action("Show", "WebPageHistory", new { Id = webPage.Code }), new { Class = selectedTab == ArticleTabs.History ? "selected" : string.Empty }, string.Empty)
              );

            if (authorizationService.CheckAccess(controller.User, new[] { "Permission_View" }))
            {
                if (webPage.NoInheritPermissions)
                {
                    relatedActions.Add(new RelatedAction(controller.Resource("Document, StaticPermissions"), controller.Url.Action("Show", "WebPagePermissions", new { Id = webPage.Code }), new { Class = selectedTab == WebPageTabs.Permissions ? "selected" : string.Empty }, "NoInherit.png"));
                }
                else
                {
                    relatedActions.Add(new RelatedAction(controller.Resource("Document, StaticPermissions"), controller.Url.Action("Show", "WebPagePermissions", new { Id = webPage.Code }), new { Class = selectedTab == WebPageTabs.Permissions ? "selected" : string.Empty }, string.Empty));
                }
            }

            return relatedActions;
        }

        private static RelatedActionsGroup GetWorkflowTransitions(Controller controller, WebPage webPage)
        {
            var newsSettings = NewsSettings.Current;

            if (newsSettings.HasWebPageWorkflow)
            {
                var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();

                var workflowContext = new WebPageWorkflowContext(webPage, controller.User);

                var workflowTransitions = workflowService.GetWorkflowTransitions(controller.User, webPage, workflowContext);

                var actions = new List<RelatedAction>();

                foreach (var transitionInfo in workflowTransitions)
                {
                    RelatedAction action;

                    if (transitionInfo.GuardFails)
                    {

                        var routeValues = new RouteValueDictionary();

                        foreach (string qs in controller.Request.QueryString)
                        {
                            if (controller.Request.QueryString[qs] != null)
                            {
                                routeValues.Add(qs, controller.Request.QueryString[qs]);
                            }

                        }

                        // Parámetro necesario para las guardas
                        if (!routeValues.ContainsKey("transition"))
                        {
                            routeValues.Add("transition", transitionInfo.TransitionName);
                        }

                        action =
                            new RelatedAction(
                                controller.Resource(transitionInfo.GetTransitionName()).SanitizeWorkflow(),
                                controller.Url.Action(controller.RouteData.Values["action"].ToString(),
                                                      controller.RouteData.Values["controller"].ToString(), routeValues),
                                new {Class = "deshabilitada"},
                                transitionInfo.TransitionName) {CssClass = "deshabilitada"};

                        actions.Add(action);
                        continue;
                    }

                    action = new RelatedAction(controller.Resource(transitionInfo.GetTransitionName()).SanitizeWorkflow(),
                                                   controller.Url.Action("Confirmation", "WebPageWorkflow",
                                                                         new
                                                                         {
                                                                             area = "News",
                                                                             itemId = webPage.Id,
                                                                             transition = transitionInfo.TransitionName,
                                                                             nextState = transitionInfo.FinalStateName
                                                                         }),
                                                   transitionInfo.TransitionName);
                    actions.Add(action);
                }
                                
                return new RelatedActionsGroup { RelatedActions = actions, Title = controller.Resource("Document, WorkflowBoxTitle") };
        
            }

            return null;
        }

        [RequiresPermission("Archive")]
        public ActionResult Archive(WebPageFormViewModel model)
        {
            model.Item = LoadItem(model);

            CheckPermission(model.Item, ContentPermissionType.Edit);

            model.Item.IsArchived = true;

            WebManagerService.SaveWebPage(model.Item, false);

            TempData[MessageType.Success] = this.Resource("News, ArchivedWebPage");

            return RedirectToAction("Show", "WebPages", new { Id = model.Item.Id });
        }

        [RequiresPermission("Archive")]
        public ActionResult Unarchive(WebPageFormViewModel model)
        {
            model.Item = LoadItem(model);

            model.Item.IsArchived = false;

            WebManagerService.SaveWebPage(model.Item, false);

            TempData[MessageType.Success] = this.Resource("News, UnarchivedWebPage");

            return RedirectToAction("Show", "WebPages", new { Id = model.Item.Id });
        }

        /// <summary>
        /// Muestra un popup con un listado de páginas web
        /// </summary>
        /// <returns></returns>
        [RequiresPermission("View")]
        public ActionResult ShowPopupWebPages(WebPagePopupViewModel model, ListInfo listInfo)
        {
            model.All = HttpContext.User.IsInRole(Role.SuperUser) ? WebManagerService.FindAllWebPageExceptActual(model.WebPage.Id) : WebManagerService.FindAllWebPageExceptActual(model.WebPage.Id).Where(x => x.Code != WebPage.RootCode);

            model.All = model.All.Except(WebManagerService.GetRelatedWebPages(model.WebPage));

            model.Selected = new List<WebPage>();

            model.ListInfo = listInfo;

            model.ListInfo.SetDefaults("Name", false);

            model.Filter = BindFilter();


            if (model.Filter != null)
            {
                model.Filter.Validate();

                if (ModelState.IsValid)
                {
                    if (model.Filter.IsActive)
                    {
                        model.All = model.Filter.Apply(model.All).ToList();
                    }
                }
                else
                {
                    TempData["error"] = this.Resource("Messages, FilterError");
                }
            }

            foreach (var webPageId in model.SelectedIds.Split(','))
            {
                foreach (var webPage in model.All)
                {
                    if (webPageId == webPage.Id.ToString())
                    {
                        model.Selected.Add(webPage);
                        break;
                    }
                }
            }

            return View("PopupWebPages", model);
        }

        /// <summary>
        /// Muestra un popup con un listado de páginas web
        /// </summary>
        /// <returns></returns>
        [RequiresPermission("View")]
        public ActionResult ShowPopupMenuWebPages(WebPagePopupViewModel model, ListInfo listInfo)
        {
            model.All = HttpContext.User.IsInRole(Role.SuperUser) ? WebManagerService.FindAllWebPage() : WebManagerService.FindAllWebPage().Where(x => x.Code != WebPage.RootCode);

            model.Selected = new List<WebPage>();

            model.ListInfo = listInfo;

            model.ListInfo.SetDefaults("Name", false);

            model.Filter = BindFilter();


            if (model.Filter != null)
            {
                model.Filter.Validate();

                if (ModelState.IsValid)
                {
                    if (model.Filter.IsActive)
                    {
                        model.All = model.Filter.Apply(model.All).ToList();
                    }
                }
                else
                {
                    TempData["error"] = this.Resource("Messages, FilterError");
                }
            }

            foreach (var webPageId in model.SelectedIds.Split(','))
            {
                if (webPageId == null) continue;

                foreach (var webPage in model.All.Where(webPage => webPageId == webPage.Id.ToString()))
                {
                    model.Selected.Add(webPage);
                    model.WebPage = webPage;
                    break;
                }
            }

            return View("PopupMenuWebPages", model);
        }

        [RequiresPermission("Edit")]
        public ActionResult DeleteWebPageBanner(Guid id)
        {
            var webPage = WebManagerService.GetWebPage(id);

            if (webPage.Banner != null && webPage.Banner.Id != Guid.Empty)
            {
                ImageHelper.DeleteImage(webPage.Banner.Id, NewsModule.WebPageBannersRepository);
                webPage.Banner = null;
                WebManagerService.SaveWebPage(webPage, false);
            }

            return Json(true);
        }

        [RequiresPermission("Edit")]
        public ActionResult Restore(WebPageFormViewModel model)
        {
            model.Item = LoadItem(model);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(WebPage), model.Id);
            }

            WebManagerService.RestoreWebPage(model.Item);

            TempData[MessageType.Success] = this.Resource("News, SuccessRestore");

            return RedirectToAction("Edit", model.GetFormRouteValues());
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("")]
        public JsonResult GetWebPageName(string entryId)
        {
            Guid id;

            if (Guid.TryParse(entryId, out id) && id != Guid.Empty)
            {
                var webPage = WebManagerService.GetWebPage(id);

                return Json(webPage.Name);
            }

            return Json(string.Empty);
        }

        [RequiresPermission("View")]
        public virtual ActionResult ExportHistoryToPdf(string id)
        {
            if (id.IsGuid())
            {
                var webPage = WebManagerService.GetWebPage(new Guid(id));

                if (webPage != null)
                {
                    return new PdfStaticContentGenerator(AuditService, ContentService, webPage, this);
                }
            }

            return RedirectToAction("Show", "WebPages", new { Id = id, area = "News" });
        }
    }
}
