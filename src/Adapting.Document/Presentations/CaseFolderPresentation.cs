namespace Adapting.Document.Presentations
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Security.Principal;
    using System.Threading;
    using System.Web.Mvc;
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
    using Core.Web.Helpers;
    using Core.Web.Models;
    using Core.Web.Presentation;
    using Domain;
    using Helpers;
    using Microsoft.Practices.ServiceLocation;
    using Network;
    using Services;

    public class CaseFolderPresentation : IContentPresentation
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
            var wrapperBuilder = new TagBuilder("div");

            return MvcHtmlString.Create(wrapperBuilder.ToString(TagRenderMode.Normal));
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

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            if (documentService == null)
            {
                throw new ResourceNotFoundException();
            }

            var caseFolder = documentService.GetCaseFolder(content.Id);

            if (caseFolder == null)
            {
                throw new ArgumentOutOfRangeException(nameof(content), @"El contenido que se quiere pintar no es un documento");
            }

            var language = Thread.CurrentThread.CurrentUICulture.Name;
            var templateFile = template.TemplateFiles.FirstOrDefault(x => x.Language == language);

            if (templateFile != null)
            {
                var values = new List<TemplateFieldValue>();

                var caseFolderIcon = DocumentExtensions.FolderImage(caseFolder).ToHtmlString();

                if (caseFolderIcon.StartsWith("~"))
                {
                    caseFolderIcon = caseFolderIcon.TrimStart('~');

                    caseFolderIcon = string.Format("{0}/{1}", appUrl, caseFolderIcon);

                }
                values.Add(new TemplateFieldValue(TemplateFieldType.Text, "CaseFolderIcon", caseFolderIcon));

                var stateInfo = string.Empty;

                if (caseFolder.Documents != null && caseFolder.CaseFolderHolders != null)
                {
                    stateInfo = string.Format("({0}/{1} + {2} docs)", caseFolder.GetLinkedDocuments().Count(),
                                              caseFolder.CaseFolderHolders.Count,
                                              caseFolder.Documents.Where(x => x.IsActiveVersion).Except(
                                                  caseFolder.GetLinkedDocuments()).Count());
                }

                values.Add(new TemplateFieldValue(TemplateFieldType.Text, "StateSummary", stateInfo));

                var contentService = ServiceLocator.Current.GetInstance<IContentService>();
                if (contentService != null)
                {
                    var typeIconId = new Guid(DocumentType.DefaultDocTypeImageId);

                    if (caseFolder.EntityType.Image.HasValue)
                    {
                        typeIconId = caseFolder.EntityType.Image.Value;
                    }

                    var typeImage = contentService.GetFile(typeIconId);

                    if (typeImage != null)
                    {
                        var caseFolderTypeIcon = ImageHelper.GetHtmlImage(appUrl + "/", FileRepository.ImageTypeRepository,
                                                                        typeImage,
                                                                        caseFolder.EntityType.Name.SingleString,
                                                                        string.Empty);

                        values.Add(new TemplateFieldValue(TemplateFieldType.Text, "CaseFolderTypeIcon", caseFolderTypeIcon.ToHtmlString()));


                    }
                }

                var state = caseFolder.IsCompleted
                                ? "Completo"
                                : "Abierto";

                values.Add(new TemplateFieldValue(TemplateFieldType.Text, "state", state));
                values.Add(new TemplateFieldValue(TemplateFieldType.Text, "foldername", caseFolder.Folder != null ? caseFolder.Folder.Title.SingleString : string.Empty));
                values.Add(new TemplateFieldValue(TemplateFieldType.Text, "title", caseFolder.Title.SingleString));
                values.Add(new TemplateFieldValue(TemplateFieldType.Text, "Url", appUrl));
                values.Add(new TemplateFieldValue(TemplateFieldType.Text, "ShowLink", string.Format("{0}Document/CaseFolders/Show/{1}", appUrl, caseFolder.Code)));

                var templatePath = Path.Combine(MailTemplateRepository.RootPath, templateFile.Path);

                var e = new PresentationEventArgs { Content = caseFolder, TemplateFieldValues = values, Template = template, AppUrl = appUrl };

                OnBeforeRenderCaseFolder(caseFolder, e);

                if (e.Cancel)
                {
                    throw new OperationNotPossibleException(e.Message);
                }

                var caseFolderRendered = HtmlTemplateEngine.ApplyTemplate(templatePath, values);

                return new MvcHtmlString(caseFolderRendered.ReplaceRenderedKeywords());

            }

            throw new ResourceNotFoundException("No existe una plantilla para la presentación de un documento.");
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


        /// <summary>
        /// Evalua si es la clase adecuada para presentar el contenido.
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        public bool IsMatch(StaticContent content)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            if (documentService != null)
            {
                var caseFolder = content as CaseFolder;

                if (caseFolder != null)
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
            throw new NotImplementedException();
        }

        public CultureString GetFriendyRoutesAsCultureString<T>(T entity) where T : StaticContent, IHasFriendlyUrl
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Este evento se llama justo antes de aplicar la plantilla al expediente. Permite añadir etiquetas junto con sus valores. 
        /// </summary>
        public static event EventHandler<PresentationEventArgs> BeforeRenderCaseFolder;

        public void OnBeforeRenderCaseFolder(CaseFolder caseFolder, PresentationEventArgs e)
        {
            if (BeforeRenderCaseFolder != null)
            {
                BeforeRenderCaseFolder(caseFolder, e);
            }
        }

    }
}
