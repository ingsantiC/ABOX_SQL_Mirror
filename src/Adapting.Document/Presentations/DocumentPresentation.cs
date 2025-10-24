using System.Text.RegularExpressions;
using Adapting.Core.Metadata;

namespace Adapting.Document.Presentations
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Security.Principal;
    using System.Threading;
    using System.Text;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Web.Messaging;
    using Core.Web.Settings;
    using Common.Culture;
    using Common.Exceptions;
    using Common.Messaging;
    using Common.Messaging.Impl;
    using Common.Util;
    using Core.Contents;
    using Core.Events;
    using Core.Interfaces;
    using Core.Portal;
    using Core.Membership;
    using Core.Template;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Core.Web.Models;
    using Core.Web.Presentation;
    using Helpers;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Network;
    using Network.Helpers;
    using Network.Presentations;
    using Services;
    using Domain;
    using Microsoft.Web.Mvc;

    public class DocumentPresentation : IContentPresentation
    {
        private static ITemplateService templateService;
        private static IRepositoryService repositoryService;
        private static FileRepository mailNotificationRepository;
        private static IUserService userService;
        private static IDocumentService documentService;
        private static IContentService contentService;
        private static ICustomFieldService customFieldService;


        private const string RenderAction = "Render";
        private const string RenderListAction = "RenderList";
        private const string Controller = "Documents";
        private const string Area = "Document";

        public static IDocumentService DocumentService
        {
            get { return documentService ?? (documentService = ServiceLocator.Current.GetInstance<IDocumentService>()); }
            set { documentService = value; }
        }

        public static ICustomFieldService CustomFieldService
        {
            get { return customFieldService ?? (customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>()); }
            set { customFieldService = value; }
        }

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

        private static IContentService ContentService
        {
            get
            {
                return contentService ??
                       (contentService = ServiceLocator.Current.GetInstance<IContentService>());
            }
        }

        /// <summary>
        /// Obtiene el Html a mostrar en un listado.
        /// </summary>
        /// <returns></returns>
        public MvcHtmlString GetListPresentation(Controller controller, object model)
        {
            var renderListModel = model as RenderListViewModel<Document>;

            if (renderListModel != null)
            {
                var template = TemplateService.GetDefaultTemplateByEntityAndType(TemplateEntity.Document, TemplateType.List);

                if (template != null)
                {
                    var aboxUser = UserService.GetUser(renderListModel.User.Identity.Name);

                    string language;
                    if (aboxUser == null)
                    {
                        var currentSiteView = controller.HttpContext.Items[HttpContextKeys.SiteView] as SiteView ?? SiteViewHelpers.GetSiteViewFromUrl(controller.HttpContext);

                        language = currentSiteView.DefaultLanguage;
                    }
                    else
                    {
                        language = aboxUser.DefaultLanguage;
                    }

                    var templateFile = template.TemplateFiles.FirstOrDefault(x => x.Language == language);

                    if (templateFile != null)
                    {
                        var templatePath = Path.Combine(MailTemplateRepository.RootPath, templateFile.Path);

                        var templateRepository = repositoryService.GetRepository(NetworkModule.TemplateRepository);

                        if (templateRepository != null)
                        {
                            var values = ListDocumentKeywords(controller, templatePath, renderListModel);

                            var listDocumentRendered = HtmlTemplateEngine.ApplyTemplate(templatePath, values);

                            return new MvcHtmlString(listDocumentRendered.ReplaceRenderedKeywords());
                        }
                    }
                }

                throw new TemplateNotFoundException();
            }

            throw new IncorrectModelException();
        }

        /// <summary>
        /// Obtiene el Html a mostrar como resumen del contenido, sin tener en cuenta el usuario.
        /// </summary>
        /// <param name="controller"></param>
        /// <param name="content"></param>
        /// <param name="appUrl">Url donde esta la aplicación</param>
        /// <param name="template"></param>
        /// <returns></returns>
        public MvcHtmlString GetPresentation(Controller controller, StaticContent content, string appUrl, Template template)
        {
            return GetPresentation(controller, content, appUrl, template, null);
        }

        public MvcHtmlString GetPresentation(Controller controller, string id, string appUrl, Template template)
        {
            throw new NotImplementedException();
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

            var document = DocumentService.GetDocument(content.Id);

            if (document == null)
            {
                throw new ArgumentOutOfRangeException(nameof(content), controller.Resource("Messages, ContentNotDocument"));
            }

            if (template == null)
            {
                throw new TemplateNotFoundException();
            }

            var language = Thread.CurrentThread.CurrentUICulture.Name;
            var templateFile = template.TemplateFiles.FirstOrDefault(x => x.Language == language);

            if (templateFile != null)
            {
                var templatePath = Path.Combine(MailTemplateRepository.RootPath, templateFile.Path);

                var templateRepository = repositoryService.GetRepository(NetworkModule.TemplateRepository);


                if (templateRepository != null)
                {
                    var values = new List<TemplateFieldValue>();
                    if (user != null)
                    {
                        values.AddRange(DocumentKeywords(controller, appUrl, document, templatePath, user));
                    }
                    else
                    {
                        values.AddRange(DocumentKeywords(controller, appUrl, document, templatePath));
                    }

                    var e = new PresentationEventArgs { Content = document, TemplateFieldValues = values, Template = template };
                    OnBeforeRenderDocument(document, e);

                    if (e.Cancel)
                    {
                        throw new OperationNotPossibleException(e.Message);
                    }

                    var documentRendered = HtmlTemplateEngine.ApplyTemplate(templatePath, values);

                    return new MvcHtmlString(documentRendered.ReplaceRenderedKeywords());
                }
            }


            return new MvcHtmlString(string.Format("{0}<br/>", document.Title.SingleString));
        }

        public MvcHtmlString FilterPresentation<T, TListModel>(HtmlHelper helper, TListModel model)
            where T : StaticContent
            where TListModel : RenderListViewModel<T>
        {
            return helper.RenderDocumentFilter((DocumentFilter)model.Filter, model.BaseUrl, true);
        }


        public MvcHtmlString ListPresentation(ICollection<object> items, Controller controller, string baseUrl, IPrincipal user)
        {
            var sb = new StringBuilder();
            if (items.Count > 0)
            {
                foreach (var staticContent in items)
                {
                    var document = staticContent as Document;

                    if (document != null)
                    {
                        var template = document.EntityType.NoInheritListSummaryTemplate ? document.EntityType.ListSummaryTemplate : document.EntityType.AssociatedListSummaryTemplate;
                        sb.Append(GetPresentation(controller, document, baseUrl, template, user).ToString());
                    }
                }
            }

            return new MvcHtmlString(sb.ToString());
        }

        private List<TemplateFieldValue> ListDocumentKeywords(Controller controller, string templatePath, RenderListViewModel<Document> model)
        {
            var values = new List<TemplateFieldValue>();

            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controller.ControllerContext,
                                    new WebFormView(controller.ControllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());
            RenderExtensions.RenderCommonKeywords(controller, values, templatePath);

            RenderListContentExtensions<Document, RenderListViewModel<Document>>.RenderCommonKeywords(controller, values, templatePath, controller.Resource("Document, Documents"), model, this);

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("*{0}*", ListPresentationKeyword.Filter), templatePath))
            {
                var activeInFilter = new List<string>();

                values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                  string.Format("*{0}*", ListPresentationKeyword.Filter), helper.RenderFormDocumentFilter((DocumentFilter)model.Filter, model.BaseUrl).ToString()));

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", DocumentFilterPresentationKeyword.FilterType), templatePath))
                {
                    activeInFilter.Add(DocumentFilterPresentationKeyword.FilterType.ToString());

                    var value = helper.RenderEntityTypeDocumentFilter((DocumentFilter)model.Filter, model.BaseUrl);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", DocumentFilterPresentationKeyword.FilterType), value.ToString()));
                }

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", DocumentFilterPresentationKeyword.FilterCreateDate), templatePath))
                {
                    activeInFilter.Add(DocumentFilterPresentationKeyword.FilterCreateDate.ToString());

                    var value = helper.RenderCreateDateDocumentFilter((DocumentFilter)model.Filter);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", DocumentFilterPresentationKeyword.FilterCreateDate), value.ToString()));
                }

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", DocumentFilterPresentationKeyword.FilterUpdateDate), templatePath))
                {
                    activeInFilter.Add(DocumentFilterPresentationKeyword.FilterUpdateDate.ToString());

                    var value = helper.RenderUpdateDateDocumentFilter((DocumentFilter)model.Filter);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", DocumentFilterPresentationKeyword.FilterUpdateDate), value.ToString()));
                }

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", DocumentFilterPresentationKeyword.FilterName), templatePath))
                {
                    activeInFilter.Add(DocumentFilterPresentationKeyword.FilterName.ToString());

                    var value = helper.RenderNameDocumentFilter((DocumentFilter)model.Filter);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", DocumentFilterPresentationKeyword.FilterName), value.ToString()));
                }

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", DocumentFilterPresentationKeyword.FilterState), templatePath))
                {
                    activeInFilter.Add(DocumentFilterPresentationKeyword.FilterState.ToString());

                    var value = helper.RenderStateDocumentFilter((DocumentFilter)model.Filter);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", DocumentFilterPresentationKeyword.FilterState), value.ToString()));
                }

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", DocumentFilterPresentationKeyword.FilterAuthor), templatePath))
                {
                    activeInFilter.Add(DocumentFilterPresentationKeyword.FilterAuthor.ToString());

                    var value = helper.RenderAuthorDocumentFilter((DocumentFilter)model.Filter);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", DocumentFilterPresentationKeyword.FilterAuthor), value.ToString()));
                }

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", DocumentFilterPresentationKeyword.FilterWorkflow), templatePath))
                {
                    activeInFilter.Add(DocumentFilterPresentationKeyword.FilterWorkflow.ToString());

                    var value = helper.RenderWorkflowDocumentFilter((DocumentFilter)model.Filter, model.BaseUrl);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", DocumentFilterPresentationKeyword.FilterWorkflow), value.ToString()));
                }

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ListPresentationKeyword.FilterButtons), templatePath))
                {
                    var isActive = IsFilterActive(activeInFilter, (DocumentFilter)model.Filter);

                    var value = helper.RenderDocumentButtonsFilter((DocumentFilter)model.Filter, model.ListInfo.PageSize, isActive, true);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", ListPresentationKeyword.FilterButtons), value.ToString()));
                }

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ListPresentationKeyword.FilterLinks), templatePath))
                {
                    var value = helper.RenderDocumentLinksFilter((DocumentFilter)model.Filter, model.ListInfo.PageSize);

                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", ListPresentationKeyword.FilterLinks), value.ToString()));
                }

                values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                  string.Format("*{0}*", ListPresentationKeyword.EndFilter), helper.RenderEndFormDocumentFilter((DocumentFilter)model.Filter).ToString()));
            }

            return values;
        }

        private static List<TemplateFieldValue> DocumentKeywords(Controller controller, string appUrl, Document document, string templatePath)
        {
            return DocumentKeywords(controller, appUrl, document, templatePath, null);
        }

        private static List<TemplateFieldValue> DocumentKeywords(Controller controller, string appUrl, Document document, string templatePath, IPrincipal user)
        {
            var values = new List<TemplateFieldValue>
                                     {
                                         new TemplateFieldValue(TemplateFieldType.Text, "entitytype",
                                                                document.EntityType.Name.SingleString),
                                         new TemplateFieldValue(TemplateFieldType.Text, "author",
                                                                document.Author),
                                         new TemplateFieldValue(TemplateFieldType.Text,"folder",
                                                                document.Folder.Name),
                                         new TemplateFieldValue(TemplateFieldType.Text, "title",
                                                                document.Title.SingleString),
                                         new TemplateFieldValue(TemplateFieldType.Text, "description",
                                                                document.Description.SingleString),
                                         new TemplateFieldValue(TemplateFieldType.Text, "versiondetail",
                                                                document.VersionDetail),
                                         new TemplateFieldValue(TemplateFieldType.Text, "recordauthor",
                                                                document.RecordAuthor),
                                         new DateTemplateFieldValue( "recorddatecreated",document.RecordDateCreated),
                                         new DateTemplateFieldValue("recorddatehashchecked",document.RecordDateHashChecked),
                                         new TemplateFieldValue(TemplateFieldType.Text, "mode",
                                                                controller.Resource(string.Format("Document, {0}",document.Mode))),
                                         new TemplateFieldValue(TemplateFieldType.Text, "workflowstate",
                                                                controller.Resource(string.Format("Workflow, {0}",document.WorkflowState))),
                                         new TemplateFieldValue(TemplateFieldType.Text, "Url", appUrl)
                                     };

            if (user != null)
            {
                //Añade el enlace para mostrar el documento
                var showLinkFieldvalue = new TemplateFieldValue(TemplateFieldType.Text, "ShowLink",
                                                                string.Format("{0}Document/Documents/Render/{1}", appUrl,
                                                                              document.Code));
                values.Add(showLinkFieldvalue);
            }
            else
            {
                //Añade el enlace para mostrar el documento
                var showLinkFieldvalue = new TemplateFieldValue(TemplateFieldType.Text, "ShowLink",
                                                                string.Format("{0}Document/Documents/RenderAnonymus/{1}", appUrl,
                                                                              document.Code));
                values.Add(showLinkFieldvalue);
            }

            


            RenderStaticContentExtensions<Document>.RenderKeywords(controller, values, document, templatePath,
                                                     DocumentModule.DocumentRepository);

            RenderExtensions.RenderCommonKeywords(controller, values, templatePath);

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", DocumentPresentationKeyword.MimeTypeIcon), templatePath))
            {
                var value = MimeTypeIconPresentation(document, appUrl);
                values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                  string.Format("#{0}#", DocumentPresentationKeyword.MimeTypeIcon), value));
            }

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", DocumentPresentationKeyword.ParentStatus), templatePath))
            {
                var value = GetParentState(document,controller);
                values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                  string.Format("#{0}#", DocumentPresentationKeyword.ParentStatus), value));
            }

            if (document.HasRelations)
            {
                var fieldRelated = GetListKeywordField(templatePath);
                if (fieldRelated.Any())
                {
                    foreach (var field in fieldRelated)
                    {
                        var split = field.Split('$');
                        var code = split[1].Substring(0, split[1].Length - 1);
                        if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}${1}#", DocumentPresentationKeyword.RelatedFieldValue, code), templatePath))
                        {
                            var value = GetMetadaDocumentRelated(controller,document,code);
                            values.Add(new TemplateFieldValue(TemplateFieldType.Text, string.Format("#{0}${1}#", DocumentPresentationKeyword.RelatedFieldValue, code), value));
                        }
                    }
                }   
            }
            
            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", DocumentPresentationKeyword.DocumentSize), templatePath))
            {
                var value = document.MainFile != null ? document.MainFile.Size.ParseFileSize() : string.Empty;
                values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                  string.Format("#{0}#", DocumentPresentationKeyword.DocumentSize), value));
            }

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", DocumentPresentationKeyword.DocumentTypeIconUrl), templatePath))
            {
                var value = DocumentTypeIconPresentation(document, appUrl);
                values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                  string.Format("#{0}#", DocumentPresentationKeyword.DocumentTypeIconUrl), value));
            }
            
            if (user != null)
            {
                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", DocumentPresentationKeyword.MainFile), templatePath))
                {
                    var value = MainFilePresentation(document, user, appUrl, controller);
                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", DocumentPresentationKeyword.MainFile), value));
                }

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", DocumentPresentationKeyword.ImageMainFile), templatePath))
                {
                    var value = ImageMainFilePresentation(document, user, controller, false);
                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", DocumentPresentationKeyword.ImageMainFile), value));
                }

                if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", DocumentPresentationKeyword.ImageSmallMainFile), templatePath))
                {
                    var value = ImageMainFilePresentation(document, user, controller, true);
                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", DocumentPresentationKeyword.ImageSmallMainFile), value));
                }    
            }
            
            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", DocumentPresentationKeyword.Keywords), templatePath))
            {
                var value = KeywordsPresentation(document);
                values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                  string.Format("#{0}#", DocumentPresentationKeyword.Keywords), value));
            }

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ContentPresentationKeyword.BasicData), templatePath))
            {
                var value = BasicDataPresentation(document, controller);
                values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                  string.Format("#{0}#", ContentPresentationKeyword.BasicData), value));
            }

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", ContentPresentationKeyword.Relations), templatePath))
            {
                TextWriter writer = new StringWriter();
                var helper =
                    new HtmlHelper(
                        new ViewContext(controller.ControllerContext,
                                        new WebFormView(controller.ControllerContext, "View"),
                                        new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

                var documentServices = ServiceLocator.Current.GetInstance<IDocumentService>();
                var relations = documentServices.GetRelatedDocuments(document);

                var value = RenderStaticContentExtensions<Document>.RenderItemRelations(helper, relations, Controller);
                if (user != null)
                {
                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                      string.Format("#{0}#", ContentPresentationKeyword.Relations),
                                                      value.ToHtmlString()));    
                }
                else
                {
                    values.Add(new TemplateFieldValue(TemplateFieldType.Text,
                                                  string.Format("#{0}#", ContentPresentationKeyword.Relations),
                                                  value.ToHtmlString().Replace("Render","RenderAnonymus")));
                }
                
            }

            //anexos
            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}#", DocumentPresentationKeyword.SecundaryAnnex), templatePath))
            {
                if (document.FileAnnexes.Any())
                {
                    var sb = new StringBuilder();
                    sb.Append(string.Format("<ul>{0}", controller.Resource("Document, Annexes")));
                    foreach (var annex in document.FileAnnexes)
                    {
                        sb.Append(string.Format("<li><span>Nombre: {0}, Tamaño: {1}, Formato: {2}</span></li>", annex.Name,
                                                annex.Size, annex.MimeType));
                    }
                    sb.Append(string.Format("</ul>"));
                    values.Add(new TemplateFieldValue(TemplateFieldType.Text, string.Format("#{0}#", DocumentPresentationKeyword.SecundaryAnnex), sb.ToString()));
                }
                
            }

            return values;
        }

        //sacar valores de la plantilla
        private static List<string> GetListKeywordField(string tamplatePath)
        {
            var result = new List<string>();
            string templateText;
            try
            {
                using (var streamReader = new StreamReader(tamplatePath, Encoding.Default))
                {
                    templateText = streamReader.ReadToEnd();
                }
            }
            catch (FileNotFoundException)
            {
                // Si no se ha encontrado la plantilla
                return result;
            }

            const string pattern = @"#RelatedFieldValue\$.*?#";
            var rgx = new Regex(pattern, RegexOptions.IgnoreCase);
            //aqui obtenemos todos los fields
            foreach (Match match in rgx.Matches(templateText))
            {
                result.Add(match.Value);
            }

            return result;
        }

        private static string GetMetadaDocumentRelated(Controller controller,Document document,string metadataCode)
        {
            var docRelated = documentService.GetRelatedDocuments(document).FirstOrDefault();
            if (docRelated == null)
            {
                return string.Empty;
            }
            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controller.ControllerContext,
                                    new WebFormView(controller.ControllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());
            
            var fieldValue = docRelated.GetFieldValue(metadataCode);
            var value = fieldValue.Field.StringValue(helper, fieldValue.Value, docRelated);

            if (!string.IsNullOrEmpty(value))
            {
                return string.Format("<span class='presentationField'>{0}</span>", value);
            }

            return string.Empty;
        }

        private static  string GetParentState(Document document, Controller controller)
        {
            if (document.Parent == null)
            {
                return string.Empty;
            }
            var cf = document.Parent as CaseFolder;
            if (cf == null)
            {
                return "Aún no existe información.";
            }

            if (cf.EntityDiscriminator != "casefolder")
            {
                return "Aún no existe información.";
            }

            return controller.Resource("Workflow,"+cf.WorkflowState).SanitizeWorkflow();
        }

        private static string MimeTypeIconPresentation(Document document, string appUrl)
        {
            var srcImage = string.Empty;

            if (document.MainFile != null)
            {
                srcImage = MimeHelper.MimeTypeImageSource(document.MainFile.MimeType, true);

                if (srcImage.StartsWith("~"))
                {
                    srcImage = srcImage.TrimStart('~');

                    srcImage = string.Format("{0}{1}", appUrl, srcImage);

                    return srcImage;
                }
            }

            return string.Empty;
        }

        private static string DocumentTypeIconPresentation(Document document, string appUrl)
        {

            var documentIconId = new Guid(DocumentType.DefaultDocTypeImageId);

            if (document.EntityType.Image.HasValue)
            {
                documentIconId = document.EntityType.Image.Value;
            }

            var documentTypeImage = ContentService.GetFile(documentIconId);

            if (documentTypeImage != null)
            {
                var documentTypeIcon = ImageHelper.GetHtmlImage(appUrl, FileRepository.ImageTypeRepository,
                                                                documentTypeImage,
                                                                document.EntityType.Name.SingleString,
                                                                string.Empty);

                return documentTypeIcon.ToHtmlString();
            }

            return string.Empty;
        }


        private static string ImageMainFilePresentation(Document document, IPrincipal user, Controller controller, bool smallImage)
        {
            var divBuilder = new TagBuilder("div");
            divBuilder.AddCssClass("DocumentImagenMainFile");

            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controller.ControllerContext,
                                    new WebFormView(controller.ControllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            if (document.IsLocked && user.Identity.Name.ToLower() != document.LockedBy.ToLower())
            {
                divBuilder.SetInnerText(helper.Image(MimeHelper.MimeTypeImageSource(document.MainFile != null ? document.MainFile.MimeType : string.Empty, false), document.MainFile != null ? document.MainFile.Name : string.Empty).ToHtmlString());
            }
            else
            {
                if (helper.GetMainFileType(document) == DocumentMainFileType.Swf)
                {
                    divBuilder.SetInnerText(helper.FileImageActionLink(document.MainFile, "ViewFlash", "Documents",
                                               new
                                                   {
                                                       area = "Document",
                                                       id = document.Code,
                                                       version = document.VersionLabel
                                                   },
                                               new { rel = "external" }, smallImage).ToHtmlString());

                }
                else
                {
                    divBuilder.SetInnerText(helper.FileImageActionLink(document.MainFile, "GetFile", "Documents",
                                               new
                                                   {
                                                       area = "Document",
                                                       id = document.Code,
                                                       version = document.VersionLabel
                                                   },
                                               smallImage).ToHtmlString());

                }
            }

            return divBuilder.ToString(TagRenderMode.Normal);
        }


        private static string MainFilePresentation(Document document, IPrincipal user, string appUrl, Controller controller)
        {
            var divBuilder = new TagBuilder("div");
            divBuilder.AddCssClass("DocumentMainFile");

            if (document.MainFile != null)
            {
                if (document.IsLocked && user.Identity.Name.ToLower() != document.LockedBy.ToLower())
                {
                    divBuilder.SetInnerText(document.MainFile.Name.Shorten(30));
                }
                else
                {

                    TextWriter writer = new StringWriter();
                    var helper =
                        new HtmlHelper(
                            new ViewContext(controller.ControllerContext,
                                            new WebFormView(controller.ControllerContext, "View"),
                                            new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

                    var mainFile = string.Format("{0} {1}",
                        helper.ImageActionLink(string.Format("{0}/Content/Images/download.png", appUrl),
                                               controller.Resource("Core, Download"), "GetFile", "Documents",
                                               controller.Resource("Core, Download"),
                                               new
                                                   {
                                                       area = "Document",
                                                       id = document.Code,
                                                       version = document.VersionLabel
                                                   }).ToHtmlString(),
                                                   helper.ActionLink(
                           string.IsNullOrEmpty(document.MainFile.Name) ? "File" : document.MainFile.Name.Shorten(30),
                           "GetFile", "Documents",
                           new { area = "Document", id = document.Code, version = document.VersionLabel }, null).ToHtmlString()
                                                   );

                    divBuilder.SetInnerText(mainFile);
                }

            }
            else
            {
                divBuilder.SetInnerText(controller.Resource("Document,PendingMainFile"));
            }

            return divBuilder.ToString(TagRenderMode.Normal);
        }

        private static string KeywordsPresentation(Document document)
        {
            var divBuilder = new TagBuilder("div");
            divBuilder.AddCssClass("DocumentKeywords");

            var ulBuilder = new TagBuilder("ul");

            ulBuilder.AddCssClass("presentationDocumentKeywords");

            foreach (var keyword in document.Keywords)
            {
                var liKeyword = new TagBuilder("li");
                liKeyword.AddCssClass("presentationDocumentKeyword");
                liKeyword.SetInnerText(keyword.Name);
                ulBuilder.InnerHtml += liKeyword.ToString(TagRenderMode.Normal);
            }

            divBuilder.InnerHtml = ulBuilder.ToString(TagRenderMode.Normal);
            return divBuilder.ToString(TagRenderMode.Normal);
        }

        private static string BasicDataPresentation(Document document, Controller controller)
        {
            var divBuilder = new TagBuilder("div");
            divBuilder.AddCssClass("DocumentBasicData");

            var ulBuilder = new TagBuilder("ul");

            ulBuilder.AddCssClass("presentationDocumentBasicData");

            //EntityType
            var liEntityTypeBuilder = new TagBuilder("li");
            liEntityTypeBuilder.AddCssClass("presentationDocumentEntityType");
            liEntityTypeBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("Document, DocumentType"), document.EntityType.Name.SingleString));
            ulBuilder.InnerHtml = liEntityTypeBuilder.ToString(TagRenderMode.Normal);

            //Code
            var liCodeBuilder = new TagBuilder("li");
            liCodeBuilder.AddCssClass("presentationDocumentCode");
            liCodeBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("Document, Code"), document.Code));
            ulBuilder.InnerHtml = liCodeBuilder.ToString(TagRenderMode.Normal);

            //Author
            var liAuthorBuilder = new TagBuilder("li");
            liAuthorBuilder.AddCssClass("presentationAuthor");
            liAuthorBuilder.SetInnerText(string.Format("{0}: {1}", controller.Resource("Document, Author"), document.Author));
            ulBuilder.InnerHtml = liAuthorBuilder.ToString(TagRenderMode.Normal);

            divBuilder.InnerHtml = ulBuilder.ToString(TagRenderMode.Normal);
            return divBuilder.ToString(TagRenderMode.Normal);
        }


        private static bool IsFilterActive(ICollection<string> activeInFilter, DocumentFilter filter)
        {
            var filterAuthor = false;
            var filterCreatedDate = false;
            var filterUpdatedDate = false;
            var filterName = false;
            var filterState = false;
            var filterEntityType = false;
            var filterWorkflow = false;

            if (activeInFilter.Contains(DocumentFilterPresentationKeyword.FilterAuthor.ToString()))
            {
                filterAuthor = filter.Author != null;
            }

            if (activeInFilter.Contains(DocumentFilterPresentationKeyword.FilterCreateDate.ToString()))
            {
                filterCreatedDate = filter.MaximumCreationDate != null || filter.MinimumCreationDate != null;
            }

            if (activeInFilter.Contains(DocumentFilterPresentationKeyword.FilterUpdateDate.ToString()))
            {
                filterUpdatedDate = filter.MaximumModificationDate != null || filter.MinimumModificationDate != null;
            }

            if (activeInFilter.Contains(DocumentFilterPresentationKeyword.FilterName.ToString()))
            {
                filterName = filter.FilterString != null;
            }

            if (activeInFilter.Contains(DocumentFilterPresentationKeyword.FilterState.ToString()))
            {
                filterState = filter.DocumentState != null;
            }

            if (activeInFilter.Contains(DocumentFilterPresentationKeyword.FilterType.ToString()))
            {
                filterEntityType = filter.DocumentType != null;
            }

            if (activeInFilter.Contains(DocumentFilterPresentationKeyword.FilterWorkflow.ToString()))
            {
                filterWorkflow = filter.Workflow != null;
            }

            return filterAuthor || filterCreatedDate || filterUpdatedDate || filterName || filterState || filterEntityType || filterWorkflow;
        }

        /// <summary>
        /// Evalua si es la clase adecuada para presentar el contenido.
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        public bool IsMatch(StaticContent content)
        {
            var document = content as Document;

            return document != null;
        }

        public bool IsMatch(string nameEntity)
        {
            return false;
        }

        public IList<FriendlyRoute> CreateFriendlyRoute<T>(T entity, IDictionary<string, string> routes, bool list, string routevalues) where T : StaticContent
        {
            throw new NotImplementedException();
        }

        public CultureString GetFriendyRoutesAsCultureString<T>(T entity) where T : StaticContent, IHasFriendlyUrl
        {
            throw new NotImplementedException();
        }


        public enum DocumentPresentationKeyword
        {
            MainFile,
            ImageMainFile,
            ImageSmallMainFile,
            Keywords,
            DocumentSize,
            DocumentTypeIconUrl,
            MimeTypeIcon, 
            SecundaryAnnex,
            ParentStatus,
            RelatedFieldValue
        }


        public enum DocumentFilterPresentationKeyword
        {
            FilterName,
            FilterType,
            FilterState,
            FilterCreateDate,
            FilterUpdateDate,
            FilterAuthor,
            FilterWorkflow,
        }


        #region Eventos
        public static event EventHandler<PresentationEventArgs> BeforeRenderDocument;

        public void OnBeforeRenderDocument(Document document, PresentationEventArgs e)
        {
            if (BeforeRenderDocument != null)
            {
                BeforeRenderDocument(document, e);
            }
        }
        #endregion
    }
}
