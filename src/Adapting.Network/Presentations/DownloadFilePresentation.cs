namespace Adapting.Network.Presentations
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
    using System.Web.Mvc.Html;
    using Core.Web.Settings;
    using Common.Culture;
    using Common.Exceptions;
    using Common.Messaging;
    using Common.Messaging.Impl;
    using Common.Util;
    using Core.Contents;
    using Core.Events;
    using Core.Interfaces;
    using Core.Membership;
    using Core.Portal;
    using Core.Template;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Core.Web.Models;
    using Core.Web.Presentation;
    using Helpers;
    using Microsoft.Practices.ServiceLocation;
    using Models.Contents;
    using Services;

    public class DownloadFilePresentation : IContentPresentation
    {
        private static ITemplateService templateService;
        private static IUserService userService;
        private static IFileService fileService;

        private static IRepositoryService repositoryService;
        private static FileRepository templateRepository;

        public static ITemplateService TemplateService
        {
            get { return templateService ?? (templateService = ServiceLocator.Current.GetInstance<ITemplateService>()); }
            set { templateService = value; }
        }

        public static IUserService UserService
        {
            get { return userService ?? (userService = ServiceLocator.Current.GetInstance<IUserService>()); }
            set { userService = value; }
        }

        public static IFileService FileService
        {
            get { return fileService ?? (fileService = ServiceLocator.Current.GetInstance<IFileService>()); }
            set { fileService = value; }
        }

        private static IRepositoryService RepositoryService
        {
            get
            {
                return repositoryService ??
                       (repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>());
            }
        }

        private static FileRepository TemplateRepository
        {
            get
            {
                return templateRepository ??
                       (templateRepository = RepositoryService.GetRepository(NetworkModule.TemplateRepository));
            }
        }


        public MvcHtmlString GetListPresentation(Controller controller, object model)
        {
            var renderListModel = model as RenderListViewModel<DownloadFile>;

            if (renderListModel != null)
            {
                var template = TemplateService.GetDefaultTemplateByEntityAndType(TemplateEntity.DownloadFileContent,
                                                                                 TemplateType.List);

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

                    var templateFile = template.TemplateFiles.FirstOrDefault(x => x.Language == language);

                    if (templateFile != null)
                    {
                        var templatePath = Path.Combine(TemplateRepository.RootPath, templateFile.Path);

                        templateRepository = repositoryService.GetRepository(NetworkModule.TemplateRepository);

                        if (templateRepository != null)
                        {
                            var values = ListDownloadFileKeywords(controller, templatePath, renderListModel);

                            var listArticleRendered = HtmlTemplateEngine.ApplyTemplate(templatePath, values);

                            return new MvcHtmlString(listArticleRendered.ReplaceRenderedKeywords());
                        }
                    }
                }

                throw new TemplateNotFoundException();
            }

            throw new IncorrectModelException();
        }


        public MvcHtmlString GetPresentation(Controller controller, StaticContent content, string appUrl,
                                             Template template, IPrincipal user)
        {
            if (content == null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            var downloadFile = FileService.GetDowloadFile(content.Id);

            if (downloadFile == null)
            {
                throw new ArgumentOutOfRangeException(nameof(content), controller.Resource("Message, ContentNotDownloadFile"));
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
                        var values = DownloadFileKeywords(controller, appUrl, downloadFile, templatePath);

                        var e = new PresentationEventArgs { Content = downloadFile, TemplateFieldValues = values, Template = template };

                        OnBeforeRenderDownloadFile(downloadFile, e);

                        if (e.Cancel)
                        {
                            throw new OperationNotPossibleException(e.Message);
                        }

                        var articleRendered = HtmlTemplateEngine.ApplyTemplate(templatePath, values);

                        return new MvcHtmlString(articleRendered.ReplaceRenderedKeywords());
                    }
                }

            }

            return new MvcHtmlString(string.Format("{0}<br/>", downloadFile.Title.SingleString));
        }

        public MvcHtmlString GetPresentation(Controller controller, StaticContent content, string appUrl, Template template)
        {
            throw new NotImplementedException();
        }

        public MvcHtmlString GetPresentation(Controller controller, string id, string appUrl, Template template)
        {
            throw new NotImplementedException();
        }


        private static List<TemplateFieldValue> DownloadFileKeywords(Controller controller, string appUrl, DownloadFile downloadFile, string templatePath)
        {
            var values = new List<TemplateFieldValue>
                                     {
                                        new TemplateFieldValue(TemplateFieldType.Text, "category",
                                                                downloadFile.Category.Title.SingleString),
                                         new TemplateFieldValue(TemplateFieldType.Text, "title",
                                                                downloadFile.Title.SingleString),
                                         new TemplateFieldValue(TemplateFieldType.Text, "alt",
                                                                downloadFile.Alt.SingleString),
                                         new TemplateFieldValue(TemplateFieldType.Text, "filetype",
                                                                downloadFile.FileType.ToString()),
                                         new TemplateFieldValue(TemplateFieldType.Text, "description",
                                                                downloadFile.Description),
                                         new TemplateFieldValue(TemplateFieldType.Text, "size",
                                                                downloadFile.Size.ToString(Thread.CurrentThread.CurrentCulture)),
                                         new TemplateFieldValue(TemplateFieldType.Text, "mimetype",
                                                                downloadFile.MimeType),
                                        new TemplateFieldValue(TemplateFieldType.Text, "Url", appUrl)
                                     };



            RenderStaticContentExtensions<DownloadFile>.RenderKeywords(controller, values, downloadFile, templatePath, null);

            RenderExtensions.RenderCommonKeywords(controller, values, templatePath);


            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", DownloadFilePresentationKeyword.ShowMainFile), templatePath))
            {
                TextWriter writer = new StringWriter();

                var helper = new HtmlHelper(new ViewContext(controller.ControllerContext, new WebFormView(controller.ControllerContext, "View"), new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

                var value = downloadFile.FileType == DownloadsType.Image
                                ? helper.Image(downloadFile.Id, NetworkModule.DownloadsRepository).Titled(
                                downloadFile.Alt.SingleString).MaxDimensions(50).Render().ToHtmlString() : MvcHtmlString.Create(string.Empty).ToHtmlString();


                values.Add(new TemplateFieldValue(TemplateFieldType.Text, string.Format("#{0}#", DownloadFilePresentationKeyword.ShowMainFile), value));
            }

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", DownloadFilePresentationKeyword.DownloadMainFile), templatePath))
            {
                TextWriter writer = new StringWriter();

                var helper = new HtmlHelper(new ViewContext(controller.ControllerContext, new WebFormView(controller.ControllerContext, "View"), new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

                var value =
                    helper.FileImageActionLink(downloadFile, "GetFile", "File",
                                               new
                                                   {
                                                       id = downloadFile.Id,
                                                       repository = NetworkModule.DownloadsRepository,
                                                       area = "Network"
                                                   }).ToHtmlString();

                values.Add(new TemplateFieldValue(TemplateFieldType.Text, string.Format("#{0}#", DownloadFilePresentationKeyword.DownloadMainFile), value));
            }


            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", DownloadFilePresentationKeyword.DownloadMainFileLink), templatePath))
            {
                TextWriter writer = new StringWriter();

                var helper = new HtmlHelper(new ViewContext(controller.ControllerContext, new WebFormView(controller.ControllerContext, "View"), new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

                var value = helper.ActionLink(downloadFile.Name, "GetFile", "File", new { id = downloadFile.Id, repository = NetworkModule.DownloadsRepository, area = "Network" }, new { }).ToHtmlString();

                values.Add(new TemplateFieldValue(TemplateFieldType.Text, string.Format("#{0}#", DownloadFilePresentationKeyword.DownloadMainFileLink), value));
            }

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ContentPresentationKeyword.BasicData), templatePath))
            {
                var value = BasicDataPresentation(downloadFile, controller);

                values.Add(new TemplateFieldValue(TemplateFieldType.Text, string.Format("#{0}#", ContentPresentationKeyword.BasicData), value));
            }

            return values;
        }


        private static string BasicDataPresentation(DownloadFile downloadFile, Controller controller)
        {
            var divBuilder = new TagBuilder("div");
            divBuilder.AddCssClass("DownloadFileBasicData");

            var ulBuilder = new TagBuilder("ul");

            ulBuilder.AddCssClass("presentationDownloadFileBasicData");

            //Title
            var liTitleBuilder = new TagBuilder("li");
            liTitleBuilder.AddCssClass("presentationDownloadFileTitle");
            liTitleBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("Core, Title"), downloadFile.Title.SingleString));
            ulBuilder.InnerHtml = liTitleBuilder.ToString(TagRenderMode.Normal);

            //Summary
            var liAltBuilder = new TagBuilder("li");
            liAltBuilder.AddCssClass("presentationDownloadFileAlt");
            liAltBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("Core, Alt"), downloadFile.Alt.SingleString));
            ulBuilder.InnerHtml += liAltBuilder.ToString(TagRenderMode.Normal);

            //Body
            var liCategoryBuilder = new TagBuilder("li");
            liCategoryBuilder.AddCssClass("presentationDownloadFileCategory");
            liCategoryBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("Core, Category"), HttpUtility.HtmlDecode(downloadFile.Category.Title.SingleString)));
            ulBuilder.InnerHtml += liCategoryBuilder.ToString(TagRenderMode.Normal);

            //FileType
            var liFileTypeBuilder = new TagBuilder("li");
            liFileTypeBuilder.AddCssClass("presentationDownloadFileFileType");
            liFileTypeBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("Core, FileType"), downloadFile.FileType));
            ulBuilder.InnerHtml += liFileTypeBuilder.ToString(TagRenderMode.Normal);

            //Description
            var liDescriptionDateBuilder = new TagBuilder("li");
            liDescriptionDateBuilder.AddCssClass("presentationDownloadFileDescription");
            liDescriptionDateBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("Core, Description"), downloadFile.Description));
            ulBuilder.InnerHtml += liDescriptionDateBuilder.ToString(TagRenderMode.Normal);

            //Size
            var liSizeCategory = new TagBuilder("li");
            liSizeCategory.AddCssClass("presentationDownloadFileSize");
            liSizeCategory.SetInnerText(string.Format("{0}: {1}", controller.Resource("Core, Size"), downloadFile.Size.ToString(Thread.CurrentThread.CurrentCulture)));
            ulBuilder.InnerHtml += liSizeCategory.ToString(TagRenderMode.Normal);

            //MimeType
            var liMimeTypeBuilder = new TagBuilder("li");
            liMimeTypeBuilder.AddCssClass("presentationDownloadFileMimeType");
            liMimeTypeBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("Core, MimeType"), downloadFile.MimeType));
            ulBuilder.InnerHtml += liMimeTypeBuilder.ToString(TagRenderMode.Normal);

            //DateCreated
            var liDateCreatedBuilder = new TagBuilder("li");
            liDateCreatedBuilder.AddCssClass("presentationDownloadFileDateCreated");
            liDateCreatedBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("Core, DateCreated"), downloadFile.DateCreated));
            ulBuilder.InnerHtml += liDateCreatedBuilder.ToString(TagRenderMode.Normal);

            //DateModified
            var liDateModifiedBuilder = new TagBuilder("li");
            liDateModifiedBuilder.AddCssClass("presentationDownloadFileDateModified");
            liDateModifiedBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("Core, DateModified"), downloadFile.DateModified));
            ulBuilder.InnerHtml += liDateModifiedBuilder.ToString(TagRenderMode.Normal);

            //Code
            var liCodeBuilder = new TagBuilder("li");
            liCodeBuilder.AddCssClass("presentationDownloadFileCode");
            liCodeBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("Core, Code"), downloadFile.Code));
            ulBuilder.InnerHtml += liCodeBuilder.ToString(TagRenderMode.Normal);

            divBuilder.InnerHtml = ulBuilder.ToString(TagRenderMode.Normal);
            return divBuilder.ToString(TagRenderMode.Normal);
        }

        public MvcHtmlString FilterPresentation<T, TListModel>(HtmlHelper helper, TListModel model)
            where T : StaticContent
            where TListModel : RenderListViewModel<T>
        {
            return helper.RenderDownloadFilesFilter((DownloadsFilter)model.Filter, model.BaseUrl, true);
        }

        public MvcHtmlString ListPresentation(ICollection<object> items, Controller controller, string baseUrl,
                                              IPrincipal user)
        {
            var sb = new StringBuilder();
            if (items.Count > 0)
            {
                foreach (var staticContent in items)
                {
                    var downloadFile = staticContent as DownloadFile;

                    if (downloadFile != null)
                    {
                        var template = TemplateService.GetDefaultTemplateByEntityAndType(TemplateEntity.DownloadFileContent,
                                                                                         TemplateType.ListSummary);
                        sb.Append(template != null
                                      ? GetPresentation(controller, downloadFile, baseUrl, template, user).ToString()
                                      : downloadFile.Title.SingleString);
                    }
                }
            }

            return new MvcHtmlString(sb.ToString());
        }

        public bool IsMatch(StaticContent content)
        {
            var downladFile = content as DownloadFile;

            return downladFile != null;
        }

        public bool IsMatch(string nameEntity)
        {
            return false;
        }

        public IList<FriendlyRoute> CreateFriendlyRoute<T>(T entity, IDictionary<string, string> routes, bool list,
                                                           string routevalues) where T : StaticContent
        {
            return null;
        }

        public CultureString GetFriendyRoutesAsCultureString<T>(T entity) where T : StaticContent, IHasFriendlyUrl
        {
            return null;
        }

        private List<TemplateFieldValue> ListDownloadFileKeywords(Controller controller, string templatePath,
                                                                  RenderListViewModel<DownloadFile> model)
        {
            var values = new List<TemplateFieldValue>();

            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controller.ControllerContext,
                                    new WebFormView(controller.ControllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());


            RenderExtensions.RenderCommonKeywords(controller, values, templatePath);

            RenderListContentExtensions<DownloadFile, RenderListViewModel<DownloadFile>>.RenderCommonKeywords(
                controller, values, templatePath, controller.Resource("Core, DownloadFile"), model, this);


            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("*{0}*", ListPresentationKeyword.Filter), templatePath))
            {
                var activeInFilter = new List<string>();

                values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                  string.Format("*{0}*", ListPresentationKeyword.Filter),
                                                  helper.RenderFormDownloadFileFilter((DownloadsFilter)model.Filter,
                                                                                      model.BaseUrl).ToString()));


                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", DownloadFileFilterPresentationKeyword.FilterCategory), templatePath))
                {
                    activeInFilter.Add(DownloadFileFilterPresentationKeyword.FilterCategory.ToString());

                    var value = helper.RenderCategoriesDownLoadFilesFilter((DownloadsFilter)model.Filter);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#",
                                                                    DownloadFileFilterPresentationKeyword.FilterCategory),
                                                      value.ToString()));
                }


                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", DownloadFileFilterPresentationKeyword.FilterName), templatePath))
                {
                    activeInFilter.Add(DownloadFileFilterPresentationKeyword.FilterName.ToString());

                    var value = helper.RenderNameDownLoadFilesFilter((DownloadsFilter)model.Filter);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#",
                                                                    DownloadFileFilterPresentationKeyword.FilterName),
                                                      value.ToString()));
                }

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ListPresentationKeyword.FilterButtons), templatePath))
                {
                    var isActive = IsFilterActive(activeInFilter, (DownloadsFilter)model.Filter);

                    var value = helper.RenderDownloadFilesButtonsFilter((DownloadsFilter)model.Filter, model.ListInfo.PageSize, isActive, true);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", ListPresentationKeyword.FilterButtons), value.ToString()));
                }



                values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                  string.Format("*{0}*", ListPresentationKeyword.EndFilter),
                                                  helper.RenderEndFormArticleFilter((DownloadsFilter)model.Filter).
                                                      ToString()));
            }

            return values;
        }

        private static bool IsFilterActive(IList<string> activeInFilter, DownloadsFilter filter)
        {
            var filterNameActive = false;
            var filterCategoryActive = false;

            if (activeInFilter.Contains(DownloadFileFilterPresentationKeyword.FilterCategory.ToString()))
            {
                filterCategoryActive = filter.Category != null;
            }
            

            if (activeInFilter.Contains(DownloadFileFilterPresentationKeyword.FilterName.ToString()))
            {
                filterNameActive = !string.IsNullOrEmpty(filter.FilterString);
            }

            return filterCategoryActive || filterNameActive;
        }


        public enum DownloadFileFilterPresentationKeyword
        {
            FilterName,
            FilterCategory,
        }

        public enum DownloadFilePresentationKeyword
        {
            DownloadMainFileLink,
            DownloadMainFile,
            ShowMainFile
        }


        public static event EventHandler<PresentationEventArgs> BeforeRenderDownloadFile;

        public void OnBeforeRenderDownloadFile(DownloadFile downloadFile, PresentationEventArgs e)
        {
            if (BeforeRenderDownloadFile != null)
            {
                BeforeRenderDownloadFile(downloadFile, e);
            }
        }
    }
}
