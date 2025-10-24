namespace Adapting.News.Presentations
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Security.Principal;
    using System.Text;
    using System.Threading;
    using System.Web;
    using System.Web.Mvc;
    using Core.Web.Messaging;
    using Core.Web.Settings;
    using Common.Culture;
    using Common.Exceptions;
    using Common.Messaging;
    using Common.Messaging.Impl;
    using Common.Util;
    using Core.Contents;
    using Core.Interfaces;
    using Core.Portal;
    using Core.Membership;
    using Core.Template;
    using Core.Web.Helpers;
    using Core.Web.Models;
    using Core.Web.Presentation;
    using Core.Web.Providers;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Network;
    using Network.Helpers;
    using Network.Presentations;
    using Services;
    using Core.Web.Extensions;
    using Helpers;
    using Core.Events;

    public class ArticlePresentation : IContentPresentation
    {
        private static ITemplateService templateService;
        private static INewsService newsService;
        private static ISiteService siteService;

        private static IRepositoryService repositoryService;
        private static FileRepository templateRepository;

        private const string RenderAction = "Render";
        private const string RenderListAction = "RenderList";
        private const string Controller = "Articles";
        private const string Area = "News";

        private static IUserService userService;

        public static IUserService UserService
        {
            get { return userService ?? (userService = ServiceLocator.Current.GetInstance<IUserService>()); }
            set { userService = value; }
        }

        public static INewsService NewsService
        {
            get { return newsService ?? (newsService = ServiceLocator.Current.GetInstance<INewsService>()); }
            set { newsService = value; }
        }

        public static ISiteService SiteService
        {
            get { return siteService ?? (siteService = ServiceLocator.Current.GetInstance<ISiteService>()); }
            set { siteService = value; }
        }

        public static ITemplateService TemplateService
        {
            get { return templateService ?? (templateService = ServiceLocator.Current.GetInstance<ITemplateService>()); }
            set { templateService = value; }
        }

        private static FileRepository TemplateRepository
        {
            get
            {
                return templateRepository ??
                       (templateRepository = RepositoryService.GetRepository(NetworkModule.TemplateRepository));
            }
        }

        private static IRepositoryService RepositoryService
        {
            get
            {
                return repositoryService ??
                       (repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>());
            }
        }

        /// <summary>
        /// Obtiene el Html a mostrar en un listado.
        /// </summary>
        /// <param name="controller"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public MvcHtmlString GetListPresentation(Controller controller, object model)
        {
            var renderListModel = model as RenderListViewModel<Article>;

            if (renderListModel != null)
            {
                var template = TemplateService.GetDefaultTemplateByEntityAndType(TemplateEntity.Article, TemplateType.List);

                if (template != null)
                {
                    var language = Thread.CurrentThread.CurrentUICulture.Name;
                    var templateFile = template.TemplateFiles.FirstOrDefault(x => x.Language == language);

                    if (templateFile != null)
                    {
                        var templatePath = Path.Combine(TemplateRepository.RootPath, templateFile.Path);

                        templateRepository = repositoryService.GetRepository(NetworkModule.TemplateRepository);

                        if (templateRepository != null)
                        {
                            var values = ListArticleKeywords(controller, templatePath, renderListModel);


                            var e = new PresentationEventArgs { TemplateFieldValues = values, Template = template };

                            OnBeforeRenderList(e);

                            if (e.Cancel)
                            {
                                throw new OperationNotPossibleException(e.Message);
                            }


                            var listArticleRendered = HtmlTemplateEngine.ApplyTemplate(templatePath, values);

                            return new MvcHtmlString(listArticleRendered.ReplaceRenderedKeywords());
                        }
                    }
                }

                throw new TemplateNotFoundException();
            }

            throw new IncorrectModelException();
        }


        /// <summary>
        /// Obtiene el Html a mostrar como resumen del contenido.
        /// </summary>
        /// <param name="controller"></param>
        /// <param name="content"></param>
        /// <param name="appUrl">Url donde esta la aplicación</param>
        /// <param name="template"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public MvcHtmlString GetPresentation(Controller controller, StaticContent content, string appUrl, Template template, IPrincipal user)
        {
            if (content == null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            var article = NewsService.GetArticle(content.Id);

            if (article == null)
            {
                throw new ArgumentOutOfRangeException(nameof(content), controller.Resource("Message, ContentNotArticle"));
            }

            if (template == null)
            {
                throw new TemplateNotFoundException();
            }

            if (template != null)
            {
                var aboxUser = UserService.GetUser(user.Identity.Name);

                string language;
                if (aboxUser == null)
                {
                    var currentSiteView = HttpContext.Current.Items[HttpContextKeys.SiteView] as SiteView ?? SiteViewHelpers.GetSiteViewFromUrl(controller.HttpContext);

                    language = currentSiteView.DefaultLanguage;
                }
                else
                {
                    language = aboxUser.DefaultLanguage;
                }

                var templateFile = template.TemplateFiles.FirstOrDefault(x => x.Language == language);

                if (templateFile != null)
                {
                    var templatePath = Path.Combine(TemplateRepository.RootPath, templateFile.Path);

                    templateRepository = repositoryService.GetRepository(NetworkModule.TemplateRepository);

                    if (templateRepository != null)
                    {
                        var values = ArticleKeywords(controller, appUrl, article, templatePath, user);

                        var e = new PresentationEventArgs { Content = article, TemplateFieldValues = values, Template = template, AppUrl = appUrl };

                        OnBeforeRenderArticle(article, e);

                        if (e.Cancel)
                        {
                            throw new OperationNotPossibleException(e.Message);
                        }

                        var articleRendered = HtmlTemplateEngine.ApplyTemplate(templatePath, values);

                        return new MvcHtmlString(articleRendered.ReplaceRenderedKeywords());
                    }
                }

            }

            return new MvcHtmlString(string.Format("{0}<br/>", article.Title.SingleString));
        }

        public MvcHtmlString GetPresentation(Controller controller, StaticContent content, string appUrl, Template template)
        {
            throw new NotImplementedException();
        }

        public MvcHtmlString GetPresentation(Controller controller, string id, string appUrl, Template template)
        {
            throw new NotImplementedException();
        }

        public MvcHtmlString FilterPresentation<T, TListModel>(HtmlHelper helper, TListModel model)
            where T : StaticContent
            where TListModel : RenderListViewModel<T>
        {
            return helper.RenderArticleFilter((ArticleFilter)model.Filter, model.BaseUrl, true);
        }


        private List<TemplateFieldValue> ListArticleKeywords(Controller controller, string templatePath, RenderListViewModel<Article> model)
        {
            var values = new List<TemplateFieldValue>();

            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controller.ControllerContext,
                                    new WebFormView(controller.ControllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());


            RenderExtensions.RenderCommonKeywords(controller, values, templatePath);

            RenderListContentExtensions<Article, RenderListViewModel<Article>>.RenderCommonKeywords(controller, values, templatePath, controller.Resource("News, Articles"), model, this);

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("*{0}*", ListPresentationKeyword.Filter), templatePath))
            {
                var activeInFilter = new List<string>();

                values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                  string.Format("*{0}*", ListPresentationKeyword.Filter), helper.RenderFormArticleFilter((ArticleFilter)model.Filter, model.BaseUrl).ToString()));

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ArticleFilterPresentationKeyword.FilterArchived), templatePath))
                {
                    activeInFilter.Add(ArticleFilterPresentationKeyword.FilterArchived.ToString());

                    var value = helper.RenderArchivedArticleFilter((ArticleFilter)model.Filter);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", ArticleFilterPresentationKeyword.FilterArchived), value.ToString()));
                }

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ArticleFilterPresentationKeyword.FilterCategory), templatePath))
                {
                    activeInFilter.Add(ArticleFilterPresentationKeyword.FilterCategory.ToString());

                    var value = helper.RenderCategoriesArticleFilter((ArticleFilter)model.Filter);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", ArticleFilterPresentationKeyword.FilterCategory), value.ToString()));
                }

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ArticleFilterPresentationKeyword.FilterType), templatePath))
                {
                    activeInFilter.Add(ArticleFilterPresentationKeyword.FilterType.ToString());

                    var value = helper.RenderEntityTypeArticleFilter((ArticleFilter)model.Filter);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", ArticleFilterPresentationKeyword.FilterType), value.ToString()));
                }

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ArticleFilterPresentationKeyword.FilterDateFrom), templatePath))
                {
                    activeInFilter.Add(ArticleFilterPresentationKeyword.FilterDateFrom.ToString());

                    var value = helper.RenderDateFromArticleFilter((ArticleFilter)model.Filter);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", ArticleFilterPresentationKeyword.FilterDateFrom), value.ToString()));
                }

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ArticleFilterPresentationKeyword.FilterDateTo), templatePath))
                {
                    activeInFilter.Add(ArticleFilterPresentationKeyword.FilterDateTo.ToString());

                    var value = helper.RenderDateToArticleFilter((ArticleFilter)model.Filter);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", ArticleFilterPresentationKeyword.FilterDateTo), value.ToString()));
                }

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ArticleFilterPresentationKeyword.FilterName), templatePath))
                {
                    activeInFilter.Add(ArticleFilterPresentationKeyword.FilterName.ToString());

                    var value = helper.RenderNameArticleFilter((ArticleFilter)model.Filter);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", ArticleFilterPresentationKeyword.FilterName), value.ToString()));
                }

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ArticleFilterPresentationKeyword.FilterState), templatePath))
                {
                    activeInFilter.Add(ArticleFilterPresentationKeyword.FilterState.ToString());

                    var value = helper.RenderStatesArticleFilter((ArticleFilter)model.Filter);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", ArticleFilterPresentationKeyword.FilterState), value.ToString()));
                }

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ArticleFilterPresentationKeyword.FilterExpired), templatePath))
                {
                    //Si la plantilla contiene la palabra clave que renderiza el filtro de noticias experidas

                    activeInFilter.Add(ArticleFilterPresentationKeyword.FilterExpired.ToString());

                    var value = helper.RenderExpiredArticleFilter((ArticleFilter)model.Filter);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#",
                                                                    ArticleFilterPresentationKeyword.FilterExpired),
                                                      value.ToString()));

                }

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ListPresentationKeyword.FilterButtons), templatePath))
                {
                    var isActive = IsFilterActive(activeInFilter, (ArticleFilter)model.Filter);

                    var value = helper.RenderArticleButtonsFilter((ArticleFilter)model.Filter, model.ListInfo.PageSize, isActive, true);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", ListPresentationKeyword.FilterButtons), value.ToString()));
                }

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ListPresentationKeyword.FilterLinks), templatePath))
                {
                    var value = helper.RenderArticleLinksFilter((ArticleFilter)model.Filter, model.ListInfo.PageSize);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", ListPresentationKeyword.FilterLinks), value.ToString()));
                }

                values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                  string.Format("*{0}*", ListPresentationKeyword.EndFilter), helper.RenderEndFormArticleFilter((ArticleFilter)model.Filter).ToString()));
            }

            return values;
        }


        private static bool IsFilterActive(IList<string> activeInFilter, ArticleFilter filter)
        {
            var filterArchivedActive = false;
            var filterCategoryActive = false;
            var filterTypeActive = false;
            var filterStateActive = false;
            var filterDateFromActive = false;
            var filterDateToActive = false;
            var filterNameActive = false;

            if (activeInFilter.Contains(ArticleFilterPresentationKeyword.FilterArchived.ToString()))
            {
                filterArchivedActive = filter.IsArchived;
            }

            if (activeInFilter.Contains(ArticleFilterPresentationKeyword.FilterCategory.ToString()))
            {
                filterCategoryActive = filter.Category != null;
            }

            if (activeInFilter.Contains(ArticleFilterPresentationKeyword.FilterType.ToString()))
            {
                filterTypeActive = filter.EntityType != null;
            }

            if (activeInFilter.Contains(ArticleFilterPresentationKeyword.FilterState.ToString()))
            {
                filterStateActive = filter.State != null;
            }

            if (activeInFilter.Contains(ArticleFilterPresentationKeyword.FilterDateFrom.ToString()))
            {
                filterDateFromActive = filter.StartDate != null;
            }

            if (activeInFilter.Contains(ArticleFilterPresentationKeyword.FilterDateTo.ToString()))
            {
                filterDateToActive = filter.EndDate != null;
            }

            if (activeInFilter.Contains(ArticleFilterPresentationKeyword.FilterName.ToString()))
            {
                filterNameActive = !string.IsNullOrEmpty(filter.FilterString);
            }

            return filterArchivedActive || filterCategoryActive || filterTypeActive || filterStateActive || filterDateFromActive || filterDateToActive || filterNameActive;
        }


        private static List<TemplateFieldValue> ArticleKeywords(Controller controller, string appUrl, Article article, string templatePath, IPrincipal user)
        {
            var values = new List<TemplateFieldValue>
                                     {
                                         //new TemplateFieldValue(TemplateFieldType.Date, "publishdate",
                                         //                       article.PublishDate.ToString()),

                                         new DateTemplateFieldValue("publishdate",article.PublishDate),
                                         new TemplateFieldValue(TemplateFieldType.Text, "category",
                                                                article.Category.Title.SingleString),
                                         new TemplateFieldValue(TemplateFieldType.Text, "title",
                                                                article.Title.SingleString),
                                         new TemplateFieldValue(TemplateFieldType.Text, "body",
                                                                article.Body.SingleString),
                                         new TemplateFieldValue(TemplateFieldType.Text, "summary",
                                                                article.Summary.SingleString),
                                         //new TemplateFieldValue(TemplateFieldType.Date, "expirationdate",
                                         //                       article.ExpirationDate.ToString()),
                                         new DateTemplateFieldValue("expirationdate", article.ExpirationDate),
                                         new TemplateFieldValue(TemplateFieldType.Text, "entitytype",
                                                                article.EntityType.Name.SingleString),
                                         new TemplateFieldValue(TemplateFieldType.Text, "workflowstate",
                                                                controller.Resource(string.Format("Core, {0}",article.WorkflowState))),
                                        new TemplateFieldValue(TemplateFieldType.Text, "Url", appUrl)
                                     };


            //Añade el enlace para mostrar la noticia, si tiene ruta amigable pone esa ruta.
            var entryroutes = SiteService.GetFriendlyRoutes(article);
            var entryroute = entryroutes.SingleOrDefault(x => x.Culture == Thread.CurrentThread.CurrentUICulture.Name);

            var showLinkFieldvalue = new TemplateFieldValue(TemplateFieldType.Text, "ShowLink",
                                                            string.Format("{0}News/Articles/Render/{1}", appUrl,
                                                                          article.Code));
            if (entryroute != null)
            {
                var url = string.Format("{1}{2}/{0}", entryroute.Url, appUrl, NetworkRoutes.FriendlyPrefix);

                showLinkFieldvalue = new TemplateFieldValue(TemplateFieldType.Text, "ShowLink", url);
            }

            values.Add(showLinkFieldvalue);


            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            if (contentService != null)
            {
                var articleSrc = string.Empty;

                if (article.Image != null)
                {
                    var articleId = article.Image.Id;

                    var articleImageFile = contentService.GetFile(articleId);

                    articleSrc = articleImageFile != null
                                            ? string.Format("{0}/Core/File/GetFile/{1}?repository={2}", appUrl,
                                                            articleId,
                                                            NewsModule.ArticleImagesRepository)
                                            : string.Empty;
                }

                values.Add(new TemplateFieldValue(TemplateFieldType.Image, "image",
                                                        articleSrc));
            }

            RenderStaticContentExtensions<Article>.RenderKeywords(controller, values, article, templatePath,
                                                     NewsModule.NewsRepository);

            RenderExtensions.RenderCommonKeywords(controller, values, templatePath);

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ContentPresentationKeyword.BasicData), templatePath))
            {
                var value = BasicDataPresentation(article, controller);
                values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                  string.Format("#{0}#", ContentPresentationKeyword.BasicData), value));
            }

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ArticlePresentationKeyword.Events), templatePath))
            {
                var value = EventsPresentation(article, controller, user);
                values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                  string.Format("#{0}#", ArticlePresentationKeyword.Events), value));
            }

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ContentPresentationKeyword.Relations), templatePath))
            {
                TextWriter writer = new StringWriter();
                var helper =
                    new HtmlHelper(
                        new ViewContext(controller.ControllerContext,
                                        new WebFormView(controller.ControllerContext, "View"),
                                        new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

                var newsServices = ServiceLocator.Current.GetInstance<INewsService>();
                var relations = newsServices.GetRelatedArticles(article);

                var value = RenderStaticContentExtensions<Article>.RenderItemRelations(helper, relations, "Articles");
                values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                  string.Format("#{0}#", ContentPresentationKeyword.Relations),
                                                  value.ToHtmlString()));
            }

            return values;
        }


        /// <summary>
        /// Evalua si es la clase adecuada para presentar el contenido.
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        public bool IsMatch(StaticContent content)
        {
            var article = content as Article;

            return article != null;
        }

        public bool IsMatch(string nameEntity)
        {
            return false;
        }

        public IList<FriendlyRoute> CreateFriendlyRoute<T>(T entity, IDictionary<string, string> routes, bool list, string routevalues) where T : StaticContent
        {
            if (routes == null)
            {
                return new List<FriendlyRoute>();
            }

            var urls = new List<FriendlyRoute>();

            foreach (var route in routes)
            {
                var friendlyRoute = new FriendlyRoute
                {
                    Area = Area,
                    Controller = Controller,
                    Action = list ? RenderListAction : RenderAction,
                    Culture = route.Key,
                    Url = route.Value,
                    RouteValues = routevalues,
                    Content = entity
                };

                urls.Add(friendlyRoute);
            }

            return urls;
        }



        public CultureString GetFriendyRoutesAsCultureString<T>(T entity) where T : StaticContent, IHasFriendlyUrl
        {
            throw new NotImplementedException();
        }

        private static string EventsPresentation(Article article, Controller controller, IPrincipal user)
        {
            var presentationProvider = ServiceLocator.Current.GetInstance<ContentPresentationProvider>();

            var model = new RenderListViewModel<Event>
            {
                ListInfo = new ListInfo(),
                QueryItems = newsService.FindAllEventsByArticle(user, "View", article),
            };


            if (model.QueryItems.List().Any())
            {
                var divBuilder = new TagBuilder("div");

                divBuilder.AddCssClass("renderEvents");

                var ulBuilder = new TagBuilder("ul");
                ulBuilder.AddCssClass("presentationEvents");

                var sb = new StringBuilder();

                var contentPresentation = presentationProvider.GetContentPresentation(new Event());

                if (contentPresentation != null)
                {
                    sb.Append(contentPresentation.GetListPresentation(controller, model));
                }

                ulBuilder.InnerHtml = sb.ToString();

                var html = string.Format("<h2>{0}</h2>{1}", controller.Resource("News, Events"),
                                         ulBuilder.ToString(TagRenderMode.Normal));

                divBuilder.InnerHtml = html;

                return divBuilder.ToString(TagRenderMode.Normal);
            }

            return string.Empty;
        }



        public MvcHtmlString ListPresentation(ICollection<object> articles, Controller controller, string baseUrl, IPrincipal user)
        {
            var sb = new StringBuilder();
            if (articles.Count > 0)
            {
                foreach (var staticContent in articles)
                {
                    var article = staticContent as Article;

                    if (article != null)
                    {
                        var template = article.EntityType.NoInheritListSummaryTemplate ? article.EntityType.ListSummaryTemplate : article.EntityType.AssociatedListSummaryTemplate;
                        sb.Append(GetPresentation(controller, article, baseUrl, template, user).ToString());
                    }
                }
            }

            return new MvcHtmlString(sb.ToString());
        }

        private static string BasicDataPresentation(Article article, Controller controller)
        {
            var divBuilder = new TagBuilder("div");
            divBuilder.AddCssClass("ArticleBasicData");

            var ulBuilder = new TagBuilder("ul");

            ulBuilder.AddCssClass("presentationArticleBasicData");

            //Title
            var liTitleBuilder = new TagBuilder("li");
            liTitleBuilder.AddCssClass("presentationArticleTitle");
            liTitleBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("News, Title"), article.Title.SingleString));
            ulBuilder.InnerHtml = liTitleBuilder.ToString(TagRenderMode.Normal);

            //Summary
            var liSummaryBuilder = new TagBuilder("li");
            liSummaryBuilder.AddCssClass("presentationArticleSummary");
            liSummaryBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("News, Summary"), article.Summary.SingleString));
            ulBuilder.InnerHtml += liSummaryBuilder.ToString(TagRenderMode.Normal);

            //Body
            var liBodyBuilder = new TagBuilder("li");
            liBodyBuilder.AddCssClass("presentationArticleBody");
            liBodyBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("News, Body"), HttpUtility.HtmlDecode(article.Body.SingleString)));
            ulBuilder.InnerHtml += liBodyBuilder.ToString(TagRenderMode.Normal);

            //PublishDate
            var liPublishDateBuilder = new TagBuilder("li");
            liPublishDateBuilder.AddCssClass("presentationArticlePublishDate");
            liPublishDateBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("News, PublishDate"), article.PublishDate));
            ulBuilder.InnerHtml += liPublishDateBuilder.ToString(TagRenderMode.Normal);

            //ExpirationDate
            var liExpirationDateBuilder = new TagBuilder("li");
            liExpirationDateBuilder.AddCssClass("presentationArticleExpirationBuilder");
            liExpirationDateBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("News, ExpirationDate"), article.ExpirationDate));
            ulBuilder.InnerHtml += liExpirationDateBuilder.ToString(TagRenderMode.Normal);

            //Category
            var liPublishCategory = new TagBuilder("li");
            liPublishCategory.AddCssClass("presentationArticleCategory");
            liPublishCategory.SetInnerText(string.Format("{0}: {1}", controller.Resource("News, Category"), article.Category.Name));
            ulBuilder.InnerHtml += liPublishCategory.ToString(TagRenderMode.Normal);

            //EntityType
            var liEntityTypeBuilder = new TagBuilder("li");
            liEntityTypeBuilder.AddCssClass("presentationArticleEntityType");
            liEntityTypeBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("News, ArticleType"), article.EntityType.Name.SingleString));
            ulBuilder.InnerHtml += liEntityTypeBuilder.ToString(TagRenderMode.Normal);

            //WorkflowState
            var liWorkflowStateBuilder = new TagBuilder("li");
            liWorkflowStateBuilder.AddCssClass("presentationArticleWorkflowState");
            liWorkflowStateBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("News, WorkflowState"), article.WorkflowState));
            ulBuilder.InnerHtml += liWorkflowStateBuilder.ToString(TagRenderMode.Normal);

            divBuilder.InnerHtml = ulBuilder.ToString(TagRenderMode.Normal);
            return divBuilder.ToString(TagRenderMode.Normal);
        }

        public enum ArticlePresentationKeyword
        {
            Events
        }

        public enum ArticleFilterPresentationKeyword
        {
            FilterName,
            FilterType,
            FilterState,
            FilterCategory,
            FilterDateFrom,
            FilterDateTo,
            FilterArchived,
            FilterExpired
        }

        public static event EventHandler<PresentationEventArgs> BeforeRenderList;

        public void OnBeforeRenderList(PresentationEventArgs e)
        {
            if (BeforeRenderList != null)
            {
                BeforeRenderList(null, e);
            }
        }
        public static event EventHandler<PresentationEventArgs> BeforeRenderArticle;

        public void OnBeforeRenderArticle(Article article, PresentationEventArgs e)
        {
            if (BeforeRenderArticle != null)
            {
                BeforeRenderArticle(article, e);
            }
        }
    }
}
