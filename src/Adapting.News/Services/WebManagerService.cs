namespace Adapting.News.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using Common.Data;
    using Common.Events;
    using Common.Exceptions;
    using Common.Providers;
    using Core.Contents;
    using Core.Data;
    using Core.Web.Providers;
    using Core.Workflow;
    using Core.Template;
    using Domain;
    using CodeGenerators.Context;
    using Common.Util;
    using Microsoft.Practices.ServiceLocation;

    public class WebManagerService : IWebManagerService
    {
        private IRepository<WebPageType> WebPageTypeRepository { get; set; }
        private IContentRepository<WebPage> WebPageRepository { get; set; }
        private IRepository<WebPageContentRelation> WebPageContentRelationRepository { get; set; }
        private IRepository<StaticContent> StaticContentRepository { get; set; }
        private IContentRepository<StaticContentCategory> StaticContentCategoryRepository { get; set; }

        public StaticContentCodeGenerator ContentCodeGenerator { get; set; }

        public ContentPresentationProvider PresentationProvider { get; set; }

        private IRepository<ContentRelation> ContentRelationRepository { get; set; }

        public CodeGenerationProvider CodeGenerationProvider { get; set; }

        public IWorkflowService WorkflowService { get; set; }

        public ITemplateService TemplateService { get; set; }

        public IRepositoryService RepositoryService { get; set; }

        public void Initialize()
        {
            // TODO :: Completar la inicialización si es necesaria
        }

        public WebManagerService(IRepository<WebPageType> webPageTypeRepository, IContentRepository<WebPage> webPageRepository, IRepository<ContentRelation> contentRelationRepository, IRepository<WebPageContentRelation> webPageContentRelationRepository, IRepository<StaticContent> staticContentRepository, IContentRepository<StaticContentCategory> staticContentCategoryRepository)
        {
            WebPageTypeRepository = webPageTypeRepository;
            WebPageRepository = webPageRepository;
            WebPageContentRelationRepository = webPageContentRelationRepository;
            ContentRelationRepository = contentRelationRepository;
            StaticContentRepository = staticContentRepository;
            StaticContentCategoryRepository = staticContentCategoryRepository;
        }

        #region WebPageType
        public WebPageType GetWebPageType(Guid id)
        {
            return WebPageTypeRepository.Get(id);
        }

        public WebPageType GetWebPageType(string code)
        {
            return WebPageTypeRepository.FindAll().Where(x => x.Code.ToLower() == code.ToLower()).SingleOrDefault();
        }

        public WebPageType SaveWebPageType(WebPageType webPageType)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingWebPageType(webPageType, e);

            if (!e.Cancel)
            {
                var savedWebPageType = WebPageTypeRepository.SaveOrUpdate(webPageType);

                OnAfterSavingWebPageType(webPageType, e);

                return savedWebPageType;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public WebPageType SetDefaultWebPageType()
        {
            return WebPageTypeRepository.FindOne(x => x.Code == WebPageType.RootCode);
        }

        public void DeleteWebPageType(WebPageType webPageType)
        {
            var e = new DeleteEventArgs();

            OnDeletingWebPageTypeValidation(webPageType, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingWebPageType(webPageType, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            // Le asignamos como padre de los hijos del elemento a borrar al padre de este
            if (webPageType.Children.Count > 0)
            {
                foreach (var type in webPageType.Children)
                {
                    webPageType.Parent.AddChildren(type);
                }
                WebPageTypeRepository.Update(webPageType.Parent as WebPageType);
            }

            WebPageTypeRepository.Delete(webPageType);
        }

        public void DeleteWebPageType(Guid id)
        {
            DeleteWebPageType(GetWebPageType(id));
        }

        public IQueryable<WebPageType> FindAllWebPageType()
        {
            return WebPageTypeRepository.FindAll();
        }

        public IQueryable<WebPageType> FindAllWebPageTypeExceptRoot()
        {
            return WebPageTypeRepository.FindAll().Where(x => x.Code != WebPageType.RootCode);
        }

        public IQueryable<WebPageType> FindAllNotBlockedWebPageType()
        {
            return WebPageTypeRepository.FindAll().Where(x => !x.IsLocked);
        }

        public IQueryable<WebPageType> FindAllWebPageTypeByCode(string code)
        {
            return WebPageTypeRepository.FindAll().Where(x => x.Code.ToLower() == code.ToLower());
        }


        public IQueryable<WebPageType> FindWebPageTypeByCodeExceptActual(string code, Guid id)
        {
            return WebPageTypeRepository.FindAll().Where(x => x.Code == code && x.Id != id);
        }


        public string GenerateWebPageTypeCode()
        {
            var code = string.Empty;

            var generator = CodeGenerationProvider.GetGenerator(typeof(WebPageType), NewsSettings.Current.WebPageTypesCodeGenerator);
            var context = new WebPageTypeCodeGenerationContext(this);

            if (generator != null)
            {
                code = generator.Generate(context);
            }

            return code;
        }

        public bool IsWebPageTypeCodeEditable()
        {
            var generator = this.CodeGenerationProvider.GetGenerator(typeof(WebPageType), NewsSettings.Current.WebPageTypesCodeGenerator);

            if (generator != null)
            {
                return generator.IsEditable();
            }

            return false;
        }

        #endregion


        #region WebPage
        public WebPage GetWebPage(Guid id)
        {
            return WebPageRepository.Get(id);
        }

        public WebPage GetWebPage(string code)
        {
            return WebPageRepository.FindAll().Where(x => x.Code == code).FirstOrDefault();
        }

        public WebPage SaveWebPage(WebPage webPage, bool rebuildHierarchie)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingWebPage(webPage, e);

            if (!e.Cancel)
            {
                var savedWebPage = WebPageRepository.SaveOrUpdateContent(webPage, rebuildHierarchie);

                OnAfterSavingWebPage(webPage, e);

                return savedWebPage;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public WebPage SaveWebPage(WebPage webPage)
        {
            return SaveWebPage(webPage, false);
        }

       
        public void DeleteWebPage(WebPage webPage)
        {
            var e = new DeleteEventArgs();

            OnDeletingWebPageValidation(webPage, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingWebPage(webPage, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            WebPageRepository.Delete(webPage);
        }

        public void DeleteWebPage(Guid id)
        {
            DeleteWebPage(GetWebPage(id));
        }

        public IQueryable<WebPage> FindAllWebPage()
        {
            return WebPageRepository.FindAll();
        }

        public IQueryable<WebPage> FindAllWebPageExceptActual(Guid id)
        {
            return WebPageRepository.FindAll().Where(x => x.Id != id);
        }

        public IQueryable<WebPage> FindAllWebPageByCode(string code)
        {
            return WebPageRepository.FindAll().Where(x => x.Code == code);
        }

        public IQueryable<WebPage> FindWebPageByCodeExceptActual(string code, Guid id)
        {
            return WebPageRepository.FindAll().Where(x => x.Code == code && x.Id != id);
        }


        public string GenerateWebPageCode(WebPage webPage)
        {
            var code = webPage.Title.SingleString.ConvertToAlias();

            var count = StaticContentRepository.FindAll().Where(x => x.Code == code).Count();

            code = CalculateWebPageCode(count, code);

            return code;
        }

        private string CalculateWebPageCode(int count, string code)
        {
            var webPageCode = count == 0 ? code : string.Format("{0}-{1}", code, count);

            if (StaticContentRepository.FindAll().Where(x => x.Code == webPageCode).Count() > 0)
            {
                count++;
                webPageCode = CalculateWebPageCode(count, code);
            }

            return webPageCode;
        }

        public bool IsWebPageCodeEditable()
        {
            var generator = this.CodeGenerationProvider.GetGenerator(typeof(WebPage), NewsSettings.Current.WebPagesCodeGenerator);

            if (generator != null)
            {
                return generator.IsEditable();
            }

            return false;
        }

        public WebPage RestoreWebPage(WebPage webPage)
        {
            var body = webPage.Body;
            webPage.Body = webPage.BodyBackup;
            webPage.BodyBackup = body;
            
            return WebPageRepository.SaveOrUpdate(webPage);
        }

        public WebPage AddRelatedContents(WebPage webPage, IList<StaticContent> contents)
        {
            if (webPage == null)
            {
                throw new ArgumentNullException(nameof(webPage));
            }

            if (contents == null)
            {
                throw new ArgumentNullException(nameof(contents));
            }

            foreach (var content in contents)
            {

                var webPageRelation = new WebPageContentRelation { Target = content };

                this.WebPageContentRelationRepository.SaveOrUpdate(webPageRelation);

                webPage.AddRelatedContent(webPageRelation);

            }


            return this.WebPageRepository.SaveOrUpdate(webPage);
        }

        public WebPage RemoveRelatedContents(WebPage webPage, IList<StaticContent> contents)
        {
            if (webPage == null)
            {
                throw new ArgumentNullException(nameof(webPage));
            }

            if (contents == null)
            {
                throw new ArgumentNullException(nameof(contents));
            }

            foreach (var content in contents)
            {

                if (webPage.RelatedContents.Contains(content))
                {
                    webPage.RemoveRelatedContent(content);
                }
            }

            return this.WebPageRepository.SaveOrUpdate(webPage);
        }

        public WebPage UpdateRelatedContents(WebPage webPage, IList<WebPageContentRelation> contentRelations)
        {
            if (webPage == null)
            {
                throw new ArgumentNullException(nameof(webPage));
            }

            if (contentRelations == null)
            {
                throw new ArgumentNullException(nameof(contentRelations));
            }

            webPage.ContentRelations.Clear();

            foreach (var contentRelation in contentRelations)
            {

                webPage.AddRelatedContent(contentRelation);
                this.WebPageContentRelationRepository.SaveOrUpdate(contentRelation);

            }

            return this.WebPageRepository.SaveOrUpdate(webPage);
        }

        public MvcHtmlString RenderWebPage(WebPage webPage, string baseUrl, Controller controller, IPrincipal user)
        {
            var sb = new StringBuilder();

            var contentPresentation = this.PresentationProvider.GetContentPresentation(webPage);

            if (contentPresentation != null)
            {
                var template = webPage.EntityType.Template;
                sb.Append(contentPresentation.GetPresentation(controller,webPage, baseUrl, template, user));
            }

            return new MvcHtmlString(HttpUtility.HtmlDecode(sb.ToString()));
        }
        
        public IList<WebPage> GetRelatedWebPages(WebPage webPage)
        {
            var relations = from r in ContentRelationRepository.FindAll()
                            where r.Source == webPage
                            select r;

            var result = new List<WebPage>();

            foreach (var relation in relations.ToList())
            {
                var d = relation.Target as WebPage;

                if (d != null)
                {
                    result.Add(d);
                }
            }

            return result;
        }

        public Workflow GetWebPageWorkflow(WebPage webPage, out string workflowName)
        {
            workflowName = "La página web no tiene ningún workflow asociada.";
            var newsSettings = ServiceLocator.Current.GetInstance<INewsSettings>();
            var webPageWorkflow = new Workflow();


            if (newsSettings.HasWebPageWorkflow)
            {
                // Comprobamos que el documento actual tiene algún workflow asociado
                var workflow = WorkflowService.LoadWorkflow(webPage);

                if (workflow != null)
                {
                    // obtenemos nombre del workflow
                    var typeWithWorkflow = webPage.EntityType as WebPageType;

                    if (typeWithWorkflow != null)
                    {
                        while (typeWithWorkflow != null && typeWithWorkflow.Workflow == null && typeWithWorkflow.Parent != null)
                        {
                            typeWithWorkflow = typeWithWorkflow.Parent as WebPageType;
                        }

                        webPageWorkflow = typeWithWorkflow.Workflow;

                        workflowName = typeWithWorkflow.Workflow == null
                                           ? workflowName
                                           : typeWithWorkflow.Workflow.Name.SingleString;
                    }
                }
            }

            return webPageWorkflow;

        }

        public WebPage SetDefaultWebPage()
        {
            return WebPageRepository.FindAll().Where(x => x.Code == WebPage.RootCode).FirstOrDefault();
        }

        #endregion

        #region WebPageCategory
        public StaticContentCategory SaveWebPageCategory(StaticContentCategory webPageCategory)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingWebPageCategory(webPageCategory, e);

            if (!e.Cancel)
            {
                var savedWebPageCategory = StaticContentCategoryRepository.SaveOrUpdateContent(webPageCategory,false);

                OnAfterSavingWebPageCategory(webPageCategory, e);

                return savedWebPageCategory;
            }

            throw new OperationNotPossibleException(e.Message);
        }
        
        public void DeleteWebPageCategory(StaticContentCategory webPageCategory)
        {
            var e = new DeleteEventArgs();

            OnDeletingWebPageCategoryValidation(webPageCategory, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingWebPageCategory(webPageCategory, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            //Borramos la categoría
            StaticContentCategoryRepository.Delete(webPageCategory);
        }

        public string GenerateWebPageCategoryCode()
        {
            var context = new WebPageCategoryCodeGenerationContext(this);
            return this.ContentCodeGenerator.Generate(typeof(WebPageCategory), NewsSettings.Current.CategoryCodeGenerator, context, false);
        }

        #endregion


        #region Eventos

        public static event EventHandler<DeleteEventArgs> DeletingWebPageTypeValidation;

        public void OnDeletingWebPageTypeValidation(WebPageType webPageType, DeleteEventArgs e)
        {
            if (DeletingWebPageTypeValidation != null)
            {
                DeletingWebPageTypeValidation(webPageType, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> BeforeDeletingWebPageType;

        public void OnBeforeDeletingWebPageType(WebPageType webPageType, DeleteEventArgs e)
        {
            if (BeforeDeletingWebPageType != null)
            {
                BeforeDeletingWebPageType(webPageType, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> DeletingWebPageValidation;

        public void OnDeletingWebPageValidation(WebPage webPage, DeleteEventArgs e)
        {
            if (DeletingWebPageValidation != null)
            {
                DeletingWebPageValidation(webPage, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> BeforeDeletingWebPage;

        public void OnBeforeDeletingWebPage(WebPage webPage, DeleteEventArgs e)
        {
            if (BeforeDeletingWebPage != null)
            {
                BeforeDeletingWebPage(webPage, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingWebPage;

        public void OnBeforeSavingWebPage(WebPage webPage, SaveEventArgs e)
        {
            if (BeforeSavingWebPage != null)
            {
                BeforeSavingWebPage(webPage, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingWebPage;

        public void OnAfterSavingWebPage(WebPage webPage, SaveEventArgs e)
        {
            if (AfterSavingWebPage != null)
            {
                AfterSavingWebPage(webPage, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingWebPageType;

        public void OnBeforeSavingWebPageType(WebPageType webPageType, SaveEventArgs e)
        {
            if (BeforeSavingWebPageType != null)
            {
                BeforeSavingWebPageType(webPageType, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingWebPageType;

        public void OnAfterSavingWebPageType(WebPageType webPageType, SaveEventArgs e)
        {
            if (AfterSavingWebPageType != null)
            {
                AfterSavingWebPageType(webPageType, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> DeletingWebPageCategoryValidation;

        public void OnDeletingWebPageCategoryValidation(StaticContentCategory webPageCategory, DeleteEventArgs e)
        {
            if (DeletingWebPageCategoryValidation != null)
            {
                DeletingWebPageCategoryValidation(webPageCategory, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> BeforeDeletingWebPageCategory;

        public void OnBeforeDeletingWebPageCategory(StaticContentCategory webPageCategory, DeleteEventArgs e)
        {
            if (BeforeDeletingWebPageCategory != null)
            {
                BeforeDeletingWebPageCategory(webPageCategory, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingWebPageCategory;

        public void OnBeforeSavingWebPageCategory(StaticContentCategory webPageCategory, SaveEventArgs e)
        {
            if (BeforeSavingWebPageCategory != null)
            {
                BeforeSavingWebPageCategory(webPageCategory, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingWebPageCategory;

        public void OnAfterSavingWebPageCategory(StaticContentCategory webPageCategory, SaveEventArgs e)
        {
            if (AfterSavingWebPageCategory != null)
            {
                AfterSavingWebPageCategory(webPageCategory, e);
            }
        }

        #endregion

    }
}
