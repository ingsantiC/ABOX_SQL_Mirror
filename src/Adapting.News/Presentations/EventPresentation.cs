namespace Adapting.News.Presentations
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Security.Principal;
    using System.Threading;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;

    using Adapting.Core.Web.Settings;

    using Common.Culture;
    using Common.Exceptions;
    using Common.Messaging;
    using Common.Messaging.Impl;
    using Core.Contents;
    using Core.Events;
    using Core.Interfaces;
    using Core.Portal;
    using Core.Membership;
    using Core.Template;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Core.Web.Messaging;
    using Core.Web.Models;
    using Core.Web.Presentation;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Network;
    using Network.Presentations;
    using Services;

    public class EventPresentation : IContentPresentation
    {
        private static ITemplateService templateService;
        private static IRepositoryService repositoryService;
        private static FileRepository mailNotificationRepository;
        private static IUserService userService;

        public static IUserService UserService
        {
            get { return userService ?? (userService = ServiceLocator.Current.GetInstance<IUserService>()); }
            set { userService = value; }
        }

        public static ITemplateService TemplateService
        {
            get { return templateService ?? (templateService = ServiceLocator.Current.GetInstance<ITemplateService>()); }
            set { templateService = value; }
        }

        private static FileRepository MailTemplateRepository
        {
            get
            {
                return mailNotificationRepository ??
                       (mailNotificationRepository = RepositoryService.GetRepository(NetworkModule.TemplateRepository));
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

        public MvcHtmlString GetListPresentation(Controller controller, object model)
        {
            var renderListModel = model as RenderListViewModel<Event>;

            if (renderListModel != null)
            {
                var newsService = ServiceLocator.Current.GetInstance<INewsService>();
                
                if (newsService == null)
                {
                    throw new ResourceNotFoundException();
                }

                var template = TemplateService.GetDefaultTemplateByEntityAndType(TemplateEntity.Event,TemplateType.List);

                if (template != null)
                {
                    var aboxUser = UserService.GetUser(renderListModel.User.Identity.Name);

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

                    var templateFile = template.TemplateFiles.First(x => x.Language == language);

                    var templatePath = Path.Combine(MailTemplateRepository.RootPath, templateFile.Path);

                    var templateRepository = repositoryService.GetRepository(NetworkModule.TemplateRepository);

                    if (templateRepository != null)
                    {

                        var values = new List<TemplateFieldValue>();

                        return new MvcHtmlString(HtmlTemplateEngine.ApplyTemplate(templatePath, values));
                    }
                }

                return BasicEventList(controller,model);
            }

            throw new ResourceNotFoundException(
                   "No se ha pasado correctamente el parámetro model");
        }
        

        private MvcHtmlString BasicEventList(Controller controller, object model)
        {
            var eventListModel = model as RenderListViewModel<Event>;

            if (eventListModel != null)
            {
                TextWriter writer = new StringWriter();
                var helper =
                    new HtmlHelper(
                        new ViewContext(controller.ControllerContext,
                                        new WebFormView(controller.ControllerContext, "View"),
                                        new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

                var wrapperBuilder = new TagBuilder("div");

                wrapperBuilder.AddCssClass("listPresentationWrapper");

                var hearderBuilder = new TagBuilder("span");
                hearderBuilder.AddCssClass("listPresentationHeader");

                foreach (var content in eventListModel.QueryItems.List<Event>())
                {
                    var eventLink = helper.ActionLink(content.Name, "Render", "Events", new { Id = content.Code }, new { });

                    hearderBuilder.SetInnerText(eventLink.ToHtmlString());

                    wrapperBuilder.InnerHtml += hearderBuilder.ToString(TagRenderMode.Normal);
                }
                
                return MvcHtmlString.Create(wrapperBuilder.ToString(TagRenderMode.Normal));
            }

            throw new ResourceNotFoundException(
                  "No se ha pasado correctamente el parámetro model");
        }


        public MvcHtmlString GetPresentation(Controller controller, StaticContent content, string appUrl, Template template, IPrincipal user)
        {
            var articleEvent = content as Event;

            if (articleEvent != null)
            {
                var eventTemplate = TemplateService.GetDefaultTemplateByEntityAndType(TemplateEntity.Event,TemplateType.Content);

                if (eventTemplate != null)
                {
                    var language = Thread.CurrentThread.CurrentUICulture.Name;
                    var templateFile = template.TemplateFiles.FirstOrDefault(x => x.Language == language);

                    
                    var templateRepository = RepositoryService.GetRepository(NetworkModule.TemplateRepository);

                    if (templateFile!=null && templateRepository != null)
                    {
                        var templatePath = Path.Combine(templateRepository.RootPath, templateFile.Path);

                        var bodyValue = new TemplateFieldValue(TemplateFieldType.Text, "description",
                                                               HttpUtility.HtmlDecode(articleEvent.Description.SingleString));

                        var scheludeValue = new TemplateFieldValue(TemplateFieldType.Text, "schedule",
                                                              HttpUtility.HtmlDecode(articleEvent.Schedule));

                        var titleValue = new TemplateFieldValue(TemplateFieldType.Text, "title",
                                                             HttpUtility.HtmlDecode(articleEvent.Title.SingleString));

                        var startDateValue = new DateTemplateFieldValue("startdate",articleEvent.StartDate);

                        var endDateValue = new DateTemplateFieldValue( "enddate",articleEvent.StartDate);

                        var locationValue = new TemplateFieldValue(TemplateFieldType.Text, "location",
                                                             HttpUtility.HtmlDecode(articleEvent.Location));

                        var contactValue = new TemplateFieldValue(TemplateFieldType.Text, "contact",
                                                             HttpUtility.HtmlDecode(articleEvent.Contact));

                        var emailValue = new TemplateFieldValue(TemplateFieldType.Text, "email",
                                                             HttpUtility.HtmlDecode(articleEvent.Email));


                        var values = new List<TemplateFieldValue> { bodyValue, titleValue, scheludeValue, startDateValue, endDateValue, locationValue,contactValue, emailValue };

                        RenderStaticContentExtensions<Event>.RenderKeywords(controller, values, articleEvent, templatePath, NewsModule.WebPageRepository);

                        if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ContentPresentationKeyword.BasicData), templatePath))
                        {
                            var value = BasicDataPresentation(articleEvent, controller);
                            values.Add(new TemplateFieldValue(TemplateFieldType.Text, string.Format("#{0}#", ContentPresentationKeyword.BasicData), value));
                        }

                        var e = new PresentationEventArgs { Content = articleEvent, TemplateFieldValues = values, Template = template, AppUrl = appUrl };

                        OnBeforeRenderEvent(articleEvent, e);

                        if (e.Cancel)
                        {
                            throw new OperationNotPossibleException(e.Message);
                        }

                        return new MvcHtmlString(HtmlTemplateEngine.ApplyTemplate(templatePath, values));
                    }

                }

                return new MvcHtmlString(articleEvent.Title.SingleString);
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
            throw new System.NotImplementedException();
        }

        public MvcHtmlString ListPresentation(ICollection<object> items, Controller controller, string baseUrl, IPrincipal user)
        {
            throw new System.NotImplementedException();
        }

        public bool IsMatch(StaticContent content)
        {
            var eventAbox = content as Event;

            return eventAbox != null;
        }

        public bool IsMatch(string nameEntity)
        {
            return false;
        }

        public IList<FriendlyRoute> CreateFriendlyRoute<T>(T entity, IDictionary<string, string> routes, bool list, string routevalues) where T : StaticContent
        {
            throw new System.NotImplementedException();
        }

        public CultureString GetFriendyRoutesAsCultureString<T>(T entity) where T : StaticContent, IHasFriendlyUrl
        {
            throw new System.NotImplementedException();
        }

        private static string BasicDataPresentation(Event articleEvent, Controller controller)
        {
            var divBuilder = new TagBuilder("div");
            divBuilder.AddCssClass("EventBasicData");

            var ulBuilder = new TagBuilder("ul");

            ulBuilder.AddCssClass("presentationEventBasicData");

            //Title
            var liTitleBuilder = new TagBuilder("li");
            liTitleBuilder.AddCssClass("presentationEventTitle");
            liTitleBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("News, Title"), articleEvent.Title.SingleString));
            ulBuilder.InnerHtml = liTitleBuilder.ToString(TagRenderMode.Normal);

            //Description
            var liSummaryBuilder = new TagBuilder("li");
            liSummaryBuilder.AddCssClass("presentationEventDescription");
            liSummaryBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("News, Description"), HttpUtility.HtmlDecode(articleEvent.Description.SingleString)));
            ulBuilder.InnerHtml += liSummaryBuilder.ToString(TagRenderMode.Normal);

            //Location
            var liBodyBuilder = new TagBuilder("li");
            liBodyBuilder.AddCssClass("presentationEventLocation");
            liBodyBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("News, Location"), articleEvent.Location));
            ulBuilder.InnerHtml += liBodyBuilder.ToString(TagRenderMode.Normal);

            //Contact
            var liPublishDateBuilder = new TagBuilder("li");
            liPublishDateBuilder.AddCssClass("presentationEventContact");
            liPublishDateBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("News, Contact"), articleEvent.Contact));
            ulBuilder.InnerHtml += liPublishDateBuilder.ToString(TagRenderMode.Normal);

            //Email
            var liExpirationDateBuilder = new TagBuilder("li");
            liExpirationDateBuilder.AddCssClass("presentationEventEmail");
            liExpirationDateBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("News, Email"), articleEvent.Email));
            ulBuilder.InnerHtml += liExpirationDateBuilder.ToString(TagRenderMode.Normal);

            //Schedule
            var liPublishCategory = new TagBuilder("li");
            liPublishCategory.AddCssClass("presentationEventSchedule");
            liPublishCategory.SetInnerText(string.Format("{0}: {1}", controller.Resource("News, Schedule"), articleEvent.Schedule));
            ulBuilder.InnerHtml += liPublishCategory.ToString(TagRenderMode.Normal);

            //StatDate
            var liEntityTypeBuilder = new TagBuilder("li");
            liEntityTypeBuilder.AddCssClass("presentationEventStartDate");
            liEntityTypeBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("News, StartDate"), articleEvent.StartDate));
            ulBuilder.InnerHtml += liEntityTypeBuilder.ToString(TagRenderMode.Normal);

            //EndDate
            var liWorkflowStateBuilder = new TagBuilder("li");
            liWorkflowStateBuilder.AddCssClass("presentationEventEndDate");
            liWorkflowStateBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("News, EndDate"), articleEvent.EndDate));
            ulBuilder.InnerHtml += liWorkflowStateBuilder.ToString(TagRenderMode.Normal);

            divBuilder.InnerHtml=ulBuilder.ToString(TagRenderMode.Normal);


            return divBuilder.ToString(TagRenderMode.Normal);
        }


        /// <summary>
        /// Este evento se llama justo antes de aplicar la plantilla al evento. Permite añadir etiquetas junto con sus valores. 
        /// </summary>
        public static event EventHandler<PresentationEventArgs> BeforeRenderEvent;

        public void OnBeforeRenderEvent(Event aEvent, PresentationEventArgs e)
        {
            if (BeforeRenderEvent != null)
            {
                BeforeRenderEvent(aEvent, e);
            }
        }
    }
}
