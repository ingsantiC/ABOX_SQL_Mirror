namespace Adapting.News.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Core.Web.Events;
    using Common.Culture;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Util;
    using Core.Contents;
    using Core.Web.ActionResults;
    using Core.Web.Helpers;
    using Core.Web.Settings;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using MvcContrib.Pagination;
    using NHibernate;
    using Network.Controllers;
    using Network.Services.PdfGenerators;
    using Services;
    using Common.Attributes;
    using Core.Application;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Workflow;
    using Workflow;
    using Core.Portal;

    [Area("News")]
    [ManagesEntity("Article")]
    public class ArticlesController : CommonController<Article, Guid, ArticleListViewModel, ArticleFormViewModel>
    {
        public INewsService NewsService { get; set; }
        public ICategoryService CategoryService { get; set; }
        public IUserService UserService { get; set; }
        public IAuditService AuditService { get; set; }
        public INewsSettings NewsSettings { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public ISessionContainer SessionContainer { get; set; }
        public IContentService ContentService { get; set; }
        public IRepositoryService RepositoryService { get; set; }
        public ISiteService SiteService { get; set; }

        [RequiresPermission("View")]
        [IsVisible]
        [AcceptVerbs("GET", "POST")]
        public ActionResult RenderList(ListInfo listInfo)
        {
            var model = new RenderListViewModel<Article>
                            {
                                ListInfo = listInfo,
                                QueryItems = this.NewsService.FindAllAllowedArticles(this.User, "View"),
                                Filter = this.BindFilter(),
                                BaseUrl = BaseUrlHelper.GetBaseUrl(HttpContext),
                                User = HttpContext.User,
                                PageInfo = new PageInfo { Title = this.Resource("Core, Articles") }
                            };


            if (model.Filter != null)
            {
                model.Filter.Validate();

                if (ModelState.IsValid)
                {
                    if (model.Filter.IsActive)
                    {
                        model.QueryItems = ApplyFilterToQueryOver(model.Filter, model.QueryItems);
                    }
                }
                else
                {
                    TempData[MessageType.Error] = this.Resource("Messages, FilterError");
                }
            }

            model.ListInfo.SetDefaults("DateCreated", true);

            model.PagedItems = OrderAndPaginationQueryOver(model.QueryItems, model.ListInfo);

            model.List = NewsService.RenderListArticle(model, this);

            return View("RenderList", model);
        }



        [RequiresPermission("View")]
        [IsVisible]
        public ActionResult Render(RenderViewModel model)
        {
            model.RenderedItem = model.Id == Guid.Empty ? this.NewsService.GetArticle(model.Code) : this.NewsService.GetArticle(model.Id);

            if (model.RenderedItem == null)
            {
                throw new ResourceNotFoundException(typeof(Article), model.Id);
            }

            var article = model.RenderedItem as Article;

            this.CheckPermission(article, ContentPermissionType.View);

            model.Body = NewsService.RenderArticle(article, BaseUrlHelper.GetBaseUrl(HttpContext), this, this.User);

            model.PageInfo = new PageInfo { Title = article.Title.SingleString };

            // Actualizamos estadísticas
            AuditService.SaveOrUpdateStaticContentStatistic(model.RenderedItem,
                                                            HttpContext.User.Identity.IsAuthenticated
                                                                ? this.User.Identity.Name
                                                                : "Anonymous");


            return View("Render", model);
        }


        [RequiresPermission("View")]
        public ActionResult LastArticles(Guid? category, int? pageSize)
        {
            var model = new ArticleListViewModel
            {
                ListInfo = new ListInfo { PageSize = 3, Page = 1 }
            };

            model.ListInfo.SetDefaults("DatePublished", true);

            model.ListInfo.PageSize = pageSize ?? 3;

            model.Filter = new ArticleFilter { FilterString = "" };

            model.Items = NewsService.FindAllArticles();

            return View("LastArticles", model);
        }

        [RequiresPermission("View")]
        public ActionResult Feed()
        {
            var model = new ArticleListViewModel
                            {
                                ListInfo = new ListInfo { PageSize = 3, Page = 1 },
                                Categories = CategoryService.FindAllCategories<Category>().ToList()
                            };

            ((ArticleFilter)model.Filter).FilterString = string.Empty;

            model.Items = model.Filter.Apply(NewsService.GetArticles(false));

            return View("Feed", model);
        }




        protected override PageInfo GetPageInfo(ArticleFormViewModel model)
        {
            return new PageInfo
                       {
                           Title = model.Id == Guid.Empty ? string.Format("{0} : {1}", this.Resource("News, Article"), this.Resource("Core, New")) : this.Resource("News, Articles") + "," + model.Item.Title.SingleString,
                           Header = this.Resource("News, Article"),
                           SubHeader = this.Resource("News, Article")
                       };
        }

        [RequiresPermission("View")]
        public ActionResult HomeList()
        {
            var states = new Dictionary<string, string> { { "Pending", "Pendiente" }, { "Published", "Publicado" }, { "Archived", "Archivado" } };

            var model = new ArticleListViewModel
                            {
                                ListInfo = new ListInfo
                                               {
                                                   PageSize = 3
                                               },
                                Filter = new ArticleFilter
                                    {
                                        AllTypes = NewsService.FindAllArticleType(),
                                        States = new SelectList(states, "key", "value"),
                                        Categories = new SelectList(CategoryService.FindAllCategories<Category>(), "id", "Name")
                                    },
                                QueryItems = this.NewsService.FindAllAllowedArticles(this.User, "View"),
                                PageInfo = new PageInfo { Title = "Home" }
                            };

            var request = this.HttpContext.Request;

            int page;

            model.ListInfo.Page = int.TryParse(request.QueryString["page"], out page)
                                                ? page
                                                : 1;



            model.ListInfo.SetDefaults("DateCreated", true);

            var orderedItems = model.QueryItems.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending);

            model.PagedItems = orderedItems.AsPagination(model.ListInfo.Page, model.ListInfo.PageSize);

            return View("List", model);
        }

        public override void OrderAndPaginationItems(ArticleListViewModel model)
        {
            if (model.QueryItems != null)
            {
                model.PagedItems = OrderAndPaginationQueryOver(model.QueryItems, model.ListInfo);
            }
        }

        private IPagination<Article> OrderAndPaginationQueryOver(IQueryOver<Article, Article> items, ListInfo listInfo)
        {
            if (items != null)
            {
                var total = items.TotalCount();

                items = this.NewsService.OrderArticlesQuery(items, listInfo.SortColumn, listInfo.SortAscending);

                return items.AsPagination(listInfo.Page, listInfo.PageSize, total);
            }

            return null;
        }

        protected override void OnList(ArticleListViewModel model)
        {
            model.ListInfo.SetDefaults("DateCreated", true);

            model.QueryItems = this.NewsService.FindAllAllowedArticles(this.User, "View");

            model.BaseUrl = BaseUrlHelper.GetBaseUrl(HttpContext);

            model.CanEditArticles = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Article_Edit" });

            model.CanNewArticle = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Article_New" });
        }

        public override void ApplyFilter(ArticleListViewModel model)
        {
            model.QueryItems = ApplyFilterToQueryOver(model.Filter, model.QueryItems);
        }

        private static IQueryOver<Article, Article> ApplyFilterToQueryOver(IViewFilter<Article> filter, IQueryOver<Article, Article> items)
        {
            var articleFilter = filter as INhViewFilter<Article>;

            if (articleFilter != null)
            {
                return articleFilter.Apply(items);
            }

            return items;
        }

        protected override IViewFilter<Article> BindFilter()
        {
            var filter = new ArticleFilter();

            this.UpdateModel(filter);

            var states = new Dictionary<string, string> { { "Pending", "Pendiente" }, { "Published", "Publicado" }, { "Archived", "Archivado" } };
            filter.States = new SelectList(states, "key", "value", filter.State);

            var categories = CategoryService.FindAllCategories<Category>();
            filter.Categories = new SelectList(categories, "id", "Name", filter.Category == null ? Guid.Empty : filter.Category.Id);
            
            filter.AllTypes = NewsService.FindAllArticleType();

            var expiredValues = new Dictionary<string, string>()
                                    {
                                        {"", this.Resource("Core, All")},
                                        {"true", this.Resource("Core, Yes")},
                                        {"false", this.Resource("Core, No")}
                                    };

            filter.ExpiredValues = filter.Expired.HasValue
                                       ? new SelectList(expiredValues,"Key","Value", filter.Expired.Value ? "true" : "false")
                                       : new SelectList(expiredValues, "Key", "Value", string.Empty);

           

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
            var listAction = new List<ListAction>();

            // Registro a evento para acciones personalizadas
            ContentService.BeforeShowListDropDownActionsEvent(typeof(Article), new ListActionsEventArgs { Actions = listAction, Controller = this });

            var contentsCollector = this.SessionContainer.GetValue<ContentsCollector>(ContentsCollectorController.CollectorName);

            if (contentsCollector != null)
            {
                var targerUrl = HttpContext.Request.RawUrl;
                listAction.Add(new ListAction("AddContents", this.Resource("Core, AddToContentSelector"), new { Controller = "ContentsCollector", Area = "Network", TargetUrl = targerUrl }));
                listAction.Add(new ListAction("RemoveContents", this.Resource("Core, RemoveFromContentSelector"), new { Controller = "ContentsCollector", Area = "Network", TargetUrl = targerUrl }));
            }

            return listAction;
        }


        protected override IList<RelatedAction> GetListRightTabs(ArticleListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(ArticleListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override Article LoadItem(ArticleFormViewModel model)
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

            if (article != null)
            {
                CustomFieldHelper.LoadFriendlyUrl(article);
            }

            return article;
        }

        protected override void LoadFormModelData(ArticleFormViewModel model)
        {
            model.ArticleTypes = NewsService.FindAllNoLockedArticleType();
            model.Categories = CategoryService.FindAllCategories<Category>().OrderBy(x => x.Name).ToList();
            model.Cultures = GlobalSettings.Current.AvailableCultures;
            model.InitialStates = this.GetInitialArticleStates(model.Item);
            model.SiteViews = PreviewActionExtensions.GetAllowSiteViews(this.HttpContext.User.Identity.Name, "News", "WebPages", model.Item);

            if (model.SiteView != null && model.Item != null)
            {
                model.SiteViewUrl = PreviewActionExtensions.GetRenderUrlFromSite(model.SiteView,
                                                                                 this.HttpContext.User.Identity.Name,
                                                                                 model.Item, "News", "Articles", false);
            }
        }

        protected override void OnNew(ArticleFormViewModel model)
        {
            if (!NewsSettings.HasArticleTypes)
            {
                model.Item.EntityType = NewsService.SetDefaultArticleType();
            }

            model.Item.PublishDate = DateTime.Now;
            // TODO :: por defecto expira en 1 año
            model.Item.ExpirationDate = DateTime.Now.AddYears(1);

            var result = ValueProvider.GetValue("articleType");

            if (result != null)
            {
                var articleTypeId = new Guid(result.AttemptedValue);

                model.Item.EntityType = NewsService.GetArticleType(articleTypeId);

                model.InitialStates = this.GetInitialArticleStates(model.Item);
            }
        }

        /// <summary>
        /// Obtiene los posibles estados iniciales de una noticia
        /// </summary>        
        private SelectList GetInitialArticleStates(Article article)
        {
            var initialStates = new Dictionary<string, string>();

            foreach (var state in WorkflowService.GetAllPossibleInitialStates(article))
            {
                initialStates.Add(state.StateName, this.Resource(state.GetStateName()).SanitizeWorkflow());
            }

            return new SelectList(initialStates, "Key", "Value", article.WorkflowState);
        }

        protected override void OnEdit(ArticleFormViewModel model)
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
        private void CheckGuards(Article article)
        {
            // Si el workflow esta habilitado             
            var result = ValueProvider.GetValue("transition");

            if (NewsSettings.HasArticleWorkflow && result != null)
            {
                // Si no permite cambiar de estado por no cumplir una guarda, muestro el mensaje de la guarda
                var workflowContext = new NewsWorkflowContext(article, HttpContext.User);

                var transitionInfo = WorkflowService.GetTransitionWithCheckedGuard(result.AttemptedValue, article, workflowContext);

                if (transitionInfo != null && transitionInfo.GuardFails)
                {
                    TempData[MessageType.Info] = transitionInfo.GuardFailMessage;
                }
            }
        }

        protected override void OnSave(ArticleFormViewModel model, Article item)
        {
            item.DateModified = DateTime.Now.ToUniversalTime();

            if (model.IsNew())
            {
                item.DateCreated = DateTime.Now.ToUniversalTime();
                item.Code = NewsService.GenerateArticleCode(item);
                item.Parent.AddChildren(item);
            }

            if (model.Item.EntityType == null)
            {
                model.Item.EntityType = NewsService.SetDefaultArticleType();
            }

            this.NewsService.SaveArticle(item, model.HasChangeParent);

            if (item.FriendlyUrl.IsEmpty())
            {
                item.FriendlyUrl = new CultureString(Thread.CurrentThread.CurrentUICulture.Name, item.Code);
            }

            //Guarda las rutas amigables
            SiteService.SaveFriendlyUrls(item);

            if (model.Image != null)
            {
                // Borramos foto antigua
                if (item.Image != null && item.Image.Id != Guid.Empty)
                {
                    ImageHelper.DeleteImage(item.Image.Id, NewsModule.ArticleImagesRepository);
                    item.Image = null;
                }

                var ext = Path.GetExtension(model.Image.FileName);
                var file = new Core.Contents.File
                {
                    Code = item.Code + "_file",
                    Name = item.Code,
                    Path = item.Code + ext,
                    Size = model.Image.ContentLength,
                    MimeType = model.Image.ContentType,
                    RepositoryName = NewsModule.ArticleImagesRepository,
                    Parent = item
                };

                RepositoryService.GetRepository(NewsModule.ArticleImagesRepository).SaveContent(model.Image.InputStream, file);

                ContentService.SaveFile(file);

                item.Image = file;
            }

            CustomFieldHelper.SaveCustomFields(item, Request, model.Files, CustomFieldService);

            this.NewsService.SaveArticle(item, false);



            if (model.IsNew())
            {
                // Si hay workflow compruebo acciones a ejecutar            
                if (!string.IsNullOrEmpty(model.Item.WorkflowState))
                {
                    var context = new NewsWorkflowContext(item, HttpContext.User)
                    {
                        Comments =
                            new CultureString(
                            "<string default=\"es\"><value lang=\"es\">Nueva noticia</value></string>")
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

        }

        protected override void OnDelete(ArticleFormViewModel model, Article item)
        {
            NewsService.DeleteArticle(item);
        }

        protected override void OnShow(ArticleFormViewModel model)
        {
        }

        protected override IList<ListAction> GetFormActions(ArticleFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Article_Edit" }) && AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), HttpContext.User, model.Item))
            {
                actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Code }));
            }

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Article_Delete" }) && AuthorizationService.CheckStaticAccess(ContentPermissionType.Delete.ToString(), HttpContext.User, model.Item))
            {
                actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
            }

            return actions;
        }

        protected override ListAction GetCancelAction(ArticleFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(ArticleFormViewModel model)
        {
            if (!model.IsNew())
            {
                var article = this.NewsService.GetArticle(model.Id);

                return GetArticleFormRightTabs(this, article, string.Empty, AuthorizationService);
            }

            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(ArticleFormViewModel model)
        {
            var formLeftTabs = new List<RelatedAction>
                                                   {
                                                       new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Articles",new {}), new {Class="tabgrande selected"},string.Empty)
                                                   };

            return formLeftTabs;
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(ArticleFormViewModel model)
        {
            return GetArticlesCommonOperations(this, model.Item, this.HttpContext.User.Identity.Name);
        }



        protected override ActionResult GetListResult(ArticleListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                var excludedCsvProperties = new List<string> { "Id", "Reference", "Reason", "AclCacheHierarchies" };

                return model.QueryItems == null
                    ? new CsvResult(model.Items, excludedCsvProperties)
                    : new CsvResult(model.QueryItems.List<Article>(), excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                var excludedXmlProperties = new List<string> { "Id", "Reference", "Reason", "AclCacheHierarchies" };

                return model.QueryItems == null ? new XmlResult<Article>(model.Items, excludedXmlProperties) : new XmlResult<Article>(model.QueryItems.List<Article>(), excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {
                var properties = new Dictionary<string, string>
                                         {
                                             {"Title", this.Resource("News, Title")},
                                             {"Code", this.Resource("News, Code")},
                                             {"Summary", this.Resource("News, Summary")},
                                             {"Category", this.Resource("News, Category")},
                                             {"PublishDate", this.Resource("News, PublishDate")},
                                         };

                return model.QueryItems == null ? new PdfResult(model.Items, "Listado de noticias", properties) : new PdfResult(model.QueryItems.List<Article>(), "Listado de noticias", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Title", this.Resource("News, Title")},
                                                {"Code", this.Resource("News, Code")},
                                                {"PublishDate", this.Resource("News, PublishDate")},
                                                {"Summary", this.Resource("News, Summary")},
                                                {"Category", this.Resource("News, Category")}
                                            };

                return model.QueryItems == null
                            ? new PrintPreviewResult(model.Items, this.Resource("News, articles"), printProperties)
                            : new PrintPreviewResult(model.QueryItems.List<Article>(), "Listado de noticias", printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        protected override bool OnMultipleDelete(ArticleListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    this.NewsService.DeleteArticle(item, this.HttpContext.User);
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }

        /// <summary>
        /// Comprueba si el código existe en la BD y no es el de la carpeta que se esta editando
        /// </summary>
        /// <param name="code">Código a comprobar</param>
        /// <param name="oldCode">Código de la carpeta que se esta editando</param>
        /// <returns></returns>  
        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, string oldCode)
        {
            var folder = ContentService.GetContentByCode(code);

            if (!string.IsNullOrEmpty(oldCode))
            {
                if (code == oldCode)
                {
                    return Json(false);
                }
            }

            return Json(folder == null);
        }

        private static RelatedActionsGroup GetWorkflowTransitions(Controller controller, Article article)
        {
            var newsSettings = News.NewsSettings.Current;

            if (newsSettings.HasArticleWorkflow)
            {
                var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();

                var workflowContext = new NewsWorkflowContext(article, controller.User);

                var workflowTransitions = workflowService.GetWorkflowTransitions(controller.User, article, workflowContext);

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
                                new { Class = "deshabilitada" },
                                transitionInfo.TransitionName) { CssClass = "deshabilitada" };

                        actions.Add(action);
                        continue;
                    }

                    action = new RelatedAction(controller.Resource(transitionInfo.GetTransitionName()).SanitizeWorkflow(),
                                                   controller.Url.Action("Confirmation", "ArticleWorkflow",
                                                                         new
                                                                         {
                                                                             area = "News",
                                                                             itemId = article.Id,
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


        public static IList<RelatedActionsGroup> GetArticlesCommonOperations(Controller controller, Article article, string userToLogIn)
        {
            var groups = new List<RelatedActionsGroup>();

            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            var workflowTransitions = GetWorkflowTransitions(controller, article);

            if (workflowTransitions != null)
            {
                groups.Add(workflowTransitions);
            }

            var relatedActions = new List<RelatedAction>
                                     {                                         
                                         new RelatedAction(controller.Resource("Core, Print"), "javascript:print();", "print")
                                     };

            if (authorizationService.CheckAccess(controller.User, new[] { "Permission_Edit" }))
            {
                relatedActions.Add(new RelatedAction(controller.Resource("Core, AssignPermissions"), controller.Url.Action("Step1", "StaticPermissions", new { area = "Network", staticId = article.Id }), "assign"));
            }

            var hasArchivePermission = authorizationService.CheckAccess(controller.HttpContext.User, new[] { "Article_Archive" });

            if (!article.IsArchived && hasArchivePermission)
            {
                relatedActions.Add(new RelatedAction(controller.Resource("News, Archive"), controller.Url.Action("Archive", "Articles", new { area = "News", Id = article.Id }), new { }, "archive"));
            }

            if (article.IsArchived && hasArchivePermission)
            {
                relatedActions.Add(new RelatedAction(controller.Resource("News, Unarchive"), controller.Url.Action("Unarchive", "Articles", new { area = "News", Id = article.Id }), new { }, "unarchive"));
            }

            // Punto de extensión para añadir nuevas acciones
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            var eventArgs = new FormActionsEventArgs { Actions = relatedActions, Controller = controller };

            contentService.BeforeShowFormRelatedActionsEvent(article, eventArgs);

            groups.Add(new RelatedActionsGroup { RelatedActions = relatedActions, Title = controller.Resource("Core, Actions") });

            var previewActions = PreviewActionExtensions.GetPreviewGroupActions(userToLogIn,
                                                                              controller.Resource("Core, PreviewIn"),
                                                                              "News", "Articles", article, false);

            if (previewActions.Count() > 0)
            {
                groups.Add(new RelatedActionsGroup { RelatedActions = previewActions, Title = controller.Resource("Core, Previews") });
            }


            return groups;
        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(ArticleListViewModel model)
        {
            var groups = new List<RelatedActionsGroup>();

            var relatedActions = base.GetCommonListAction(new List<string>());


            groups.Add(new RelatedActionsGroup { RelatedActions = relatedActions, Title = this.Resource("Core, Actions") });


            var previewActions = PreviewActionExtensions.GetPreviewGroupActions(this.HttpContext.User.Identity.Name,
                                                                             this.Resource("Core, PreviewIn"),
                                                                             "News", "Articles", null, true);
            if (previewActions.Count() > 0)
            {
                groups.Add(new RelatedActionsGroup { RelatedActions = previewActions, Title = this.Resource("Core, Previews") });
            }

            return groups;
        }


        public static IList<RelatedAction> GetArticleFormRightTabs(Controller controller, Article article, string selectedTab, IAuthorizationService authorizationService)
        {
            var routeValues = new RouteValueDictionary { { "itemId", article.Code } };

            var eventTabName = article.Events.Count > 0
                                   ? string.Format("{0} ({1})", controller.Resource("News, Events"), article.Events.Count) : controller.Resource("News, Events");


            var relatedActions = new List<RelatedAction>
                         {
                             new RelatedAction(eventTabName, controller.Url.Action("List", "Events", routeValues), new { Class = selectedTab == ArticleTabs.Events ? "selected" : string.Empty }, string.Empty)
                             
                         };


            var annexesTabName = article.Annexes.Count > 0
                                    ? string.Format("{0} ({1})", controller.Resource("Document, Annexes"), article.Annexes.Count) : controller.Resource("Document, Annexes");

            relatedActions.Add(new RelatedAction(annexesTabName, controller.Url.Action("List", "ArticleAnnexes", routeValues), new { Class = selectedTab == ArticleTabs.Annexes ? "selected" : string.Empty }, string.Empty));

            if (News.NewsSettings.Current.HasArticleRelations)
            {
                var newsService = ServiceLocator.Current.GetInstance<INewsService>();
                var relatedArticles = newsService.GetRelatedArticles(article);

                var relatedTabName = relatedArticles.Count > 0
                                         ? string.Format("{0} ({1})", controller.Resource("News, Relations"), relatedArticles.Count) : controller.Resource("News, Relations");

                relatedActions.Add(
                        new RelatedAction(relatedTabName, controller.Url.Action("List", "ArticleRelations", routeValues), new { Class = selectedTab == ArticleTabs.Relations ? "selected" : string.Empty }, string.Empty)
                    );
            }

            if (News.NewsSettings.Current.HasArticleWorkflow && article.EntityType != null && (article.EntityType).AssociatedWorkflow != null)
            {
                relatedActions.Add(new RelatedAction(controller.Resource("Document, Workflow"), controller.Url.Action("Show", "ArticleWorkflow", new { Id = article.Code }), new { Class = selectedTab == ArticleTabs.Workflow ? "selected" : string.Empty }, string.Empty));
            }

            relatedActions.Add(
              new RelatedAction(controller.Resource("Document, History"), controller.Url.Action("Show", "ArticleHistory", new { Id = article.Code }), new { Class = selectedTab == ArticleTabs.History ? "selected" : string.Empty }, string.Empty)
              );

            if (authorizationService.CheckAccess(controller.User, new[] { "Permission_View" }))
            {
                if (article.NoInheritPermissions)
                {
                    relatedActions.Add(new RelatedAction(controller.Resource("Document, StaticPermissions"), controller.Url.Action("Show", "ArticlePermission", new { Id = article.Code }), new { Class = selectedTab == ArticleTabs.Permissions ? "selected" : string.Empty }, "NoInherit.png"));
                }
                else
                {
                    relatedActions.Add(new RelatedAction(controller.Resource("Document, StaticPermissions"), controller.Url.Action("Show", "ArticlePermission", new { Id = article.Code }), new { Class = selectedTab == ArticleTabs.Permissions ? "selected" : string.Empty }, string.Empty));
                }
            }

            return relatedActions;

        }


        [RequiresPermission("Edit")]
        public ActionResult SelectArticleType(ArticleFormViewModel model)
        {
            return RedirectToAction("New", new RouteValueDictionary { { "ArticleType", model.Item.EntityType.Id } });
        }

        [RequiresPermission("Edit")]
        public ActionResult DeleteArticleImage(Guid id)
        {
            var article = NewsService.GetArticle(id);

            if (article.Image != null && article.Image.Id != Guid.Empty)
            {
                ImageHelper.DeleteImage(article.Image.Id, NewsModule.ArticleImagesRepository);
                article.Image = null;
                NewsService.SaveArticle(article, false);
            }

            return Json(true);
        }

        [RequiresPermission("Archive")]
        public ActionResult Archive(ArticleFormViewModel model)
        {
            model.Item = LoadItem(model);

            CheckPermission(model.Item, ContentPermissionType.Edit);

            model.Item.IsArchived = true;

            NewsService.SaveArticle(model.Item, false);

            TempData[MessageType.Success] = this.Resource("News, ArchivedArticle");

            return RedirectToAction("Show", "Articles", new { Id = model.Item.Code });
        }

        [RequiresPermission("Archive")]
        public ActionResult Unarchive(ArticleFormViewModel model)
        {
            model.Item = LoadItem(model);

            model.Item.IsArchived = false;

            NewsService.SaveArticle(model.Item, false);

            TempData[MessageType.Success] = this.Resource("News, UnarchivedArticle");

            return RedirectToAction("Show", "Articles", new { Id = model.Item.Code });
        }



        /// <summary>
        /// Muestra un popup con un listado de noticias
        /// </summary>
        /// <returns></returns>
        [RequiresPermission("View")]
        public ActionResult ShowPopupArticles(ArticlePopupViewModel model, ListInfo listInfo)
        {
            model.All = NewsService.FindAllArticles().Except(new[] { model.CurrentArticle });

            model.All = model.All.Except(NewsService.GetRelatedArticles(model.CurrentArticle));

            model.Selected = new List<Article>();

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

            foreach (var articleId in model.SelectedIds.Split(','))
            {
                foreach (var article in model.All)
                {
                    if (articleId == article.Id.ToString())
                    {
                        model.Selected.Add(article);
                        break;
                    }
                }
            }

            return View("PopupArticles", model);
        }

        [RequiresPermission("View")]
        public virtual ActionResult ExportHistoryToPdf(string id)
        {
            if (id.IsGuid())
            {
                var article = NewsService.GetArticle(new Guid(id));

                if (article != null)
                {
                    return new PdfStaticContentGenerator(AuditService, ContentService, article, this);
                }
            }

            return RedirectToAction("Show", "Articles", new { Id = id, area = "News" });
        }
    }
}
