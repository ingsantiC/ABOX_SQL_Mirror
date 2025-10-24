namespace Adapting.News.Presentations
{
    using System.Collections.Generic;
    using System.IO;
    using System.Security.Principal;
    using System.Threading;
    using System.Web;
    using System.Web.Mvc;
    using Common.Culture;
    using Common.Messaging;
    using Common.Messaging.Impl;
    using Common.Util;
    using Core.Contents;
    using Core.Interfaces;
    using Core.Membership;
    using Core.Portal;
    using Core.Template;
    using Core.Web.Models;
    using Core.Web.Presentation;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Network;
    using Network.Presentations;
    using Services;
    using System.Linq;
    using Core.Events;
    using Common.Exceptions;
    using System;

    public class WebPagePresentation : IContentPresentation
    {
        private const string RenderAction = "Render";
        private const string RenderListAction = "RenderList";
        private const string Controller = "WebPages";
        private const string Area = "News";


        private static IUserService userService;

        public static IUserService UserService
        {
            get { return userService ?? (userService = ServiceLocator.Current.GetInstance<IUserService>()); }
            set { userService = value; }
        }

        public MvcHtmlString GetListPresentation(Controller controller, object model)
        {
            throw new System.NotImplementedException();
        }

        public MvcHtmlString GetPresentation(Controller controller, StaticContent content, string appUrl, Template template, IPrincipal user)
        {
            var webPage = content as WebPage;

            if (webPage != null)
            {
                var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
                
                if (template != null)
                {
                    var language = Thread.CurrentThread.CurrentUICulture.Name;
                    var templateFile = template.TemplateFiles.FirstOrDefault(x => x.Language == language);

                    var templateRepository = repositoryService.GetRepository(NetworkModule.TemplateRepository);

                    if (templateRepository != null && templateFile != null)
                    {
                        var templatePath = Path.Combine(templateRepository.RootPath, templateFile.Path);

                        var bodyValue = new TemplateFieldValue(TemplateFieldType.Text, "body",
                                                               HttpUtility.HtmlDecode(webPage.Body.SingleString));

                        var values = new List<TemplateFieldValue> { bodyValue };

                        RenderStaticContentExtensions<WebPage>.RenderKeywords(controller, values, webPage, templatePath, NewsModule.WebPageRepository);

                        RenderExtensions.RenderCommonKeywords(controller, values, templatePath);

                        if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ContentPresentationKeyword.Relations), templatePath))
                        {
                            TextWriter writer = new StringWriter();
                            var helper =
                                new HtmlHelper(
                                    new ViewContext(controller.ControllerContext, new WebFormView(controller.ControllerContext, "View"),
                                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

                            var webManagerService = ServiceLocator.Current.GetInstance<IWebManagerService>();
                            var relations = webManagerService.GetRelatedWebPages(webPage);

                            var value = RenderStaticContentExtensions<WebPage>.RenderItemRelations(helper, relations, "WebPages");
                            values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                              string.Format("#{0}#", ContentPresentationKeyword.Relations),
                                                              value.ToHtmlString()));
                        }
                        
                        var e = new PresentationEventArgs { Content = webPage, TemplateFieldValues = values, Template = template,AppUrl = appUrl};

                        OnBeforeRenderPage(webPage, e);

                        if (e.Cancel)
                        {
                            throw new OperationNotPossibleException(e.Message);
                        }

                        var webPageRendered = HtmlTemplateEngine.ApplyTemplate(templatePath, values);

                        return new MvcHtmlString(webPageRendered.ReplaceRenderedKeywords());

                    }

                }

                return new MvcHtmlString(webPage.Body.SingleString);
            }

            return new MvcHtmlString(string.Empty);
        }

        public MvcHtmlString GetPresentation(Controller controller, StaticContent content, string appUrl, Template template)
        {
            throw new NotImplementedException();
        }

        public MvcHtmlString GetPresentation(Controller controller, string id, string appUrl, Template template)
        {
            throw new NotImplementedException();
        }

        public MvcHtmlString FilterPresentation<T, TListModel>(HtmlHelper helper, TListModel model) where T : StaticContent where TListModel : RenderListViewModel<T>
        {
            throw new NotImplementedException();
        }

        public MvcHtmlString ListPresentation(ICollection<object> items, Controller controller, string baseUrl, IPrincipal user)
        {
            throw new NotImplementedException();
        }

        public bool IsMatch(StaticContent content)
        {
            var webManagerService = ServiceLocator.Current.GetInstance<IWebManagerService>();

            if (webManagerService != null)
            {
                var webPage = webManagerService.GetWebPage(content.Id);

                if (webPage != null)
                {
                    return true;
                }
            }

            return false;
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
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Este evento se llama justo antes de aplicar la plantilla a la pagina web. Permite añadir etiquetas junto con sus valores. 
        /// </summary>
        public static event EventHandler<PresentationEventArgs> BeforeRenderPage;

        public void OnBeforeRenderPage(WebPage webpage, PresentationEventArgs e)
        {
            if (BeforeRenderPage != null)
            {
                BeforeRenderPage(webpage, e);
            }
        }
    }
}
