namespace Adapting.News.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using CodeGenerators.Context;
    using Common.Data;
    using Common.Events;
    using Common.Exceptions;
    using Common.Providers;
    using Common.Util;
    using Core.Contents;
    using Core.Data;
    using Core.Metadata;
    using Core.Template;
    using Core.Web.Models;
    using Core.Web.Providers;
    using Core.Workflow;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate;

    public class NewsService : INewsService
    {
        private IRepository<ArticleType> ArticleTypeRepository { get; set; }
        private IContentRepository<Event> EventRepository { get; set; }

        private IRepository<Schema> ArticleSectionRepository { get; set; }
        private IRepository<Field> FieldRepository { get; set; }
        private IContentRepository<Article> ArticleRepository { get; set; }
        private IRepository<FieldValue> FieldValueRepository { get; set; }
        private IContentRepository<StaticContent> StaticContentRepository { get; set; }

        public CodeGenerationProvider CodeGenerationProvider { get; set; }
        private IRepository<ContentRelation> ContentRelationRepository { get; set; }
        public StaticContentCodeGenerator ContentCodeGenerator { get; set; }
        public ContentPresentationProvider PresentationProvider { get; set; }

        public IContentRepository<StaticContentCategory> StaticContentCategoryRepository { get; set; }

        public ITemplateService TemplateService { get; set; }


        public IWorkflowService WorkflowService { get; set; }

        public void Initialize()
        {
            // TODO :: Completar la inicialización si es necesaria
        }

        public NewsService(IContentRepository<Article> articleRepository, IContentRepository<Event> eventRepository, IRepository<ArticleType> articleTypeRepository, IRepository<Field> fieldRepository, IRepository<Schema> articleSectionRepository, IRepository<FieldValue> fieldValueRepository, IRepository<ContentRelation> contentRelationRepository, IContentRepository<StaticContent> staticContentRepository, IContentRepository<StaticContentCategory> staticContentCategoryRepository, ITemplateService templateService)
        {
            this.ArticleRepository = articleRepository;
            this.EventRepository = eventRepository;
            this.ArticleTypeRepository = articleTypeRepository;
            this.FieldRepository = fieldRepository;
            this.ArticleSectionRepository = articleSectionRepository;
            this.FieldValueRepository = fieldValueRepository;
            this.ContentRelationRepository = contentRelationRepository;
            this.StaticContentRepository = staticContentRepository;
            this.StaticContentCategoryRepository = staticContentCategoryRepository;
            this.TemplateService = templateService;
        }


        #region ArticleType
        public ArticleType GetArticleType(Guid id)
        {
            return ArticleTypeRepository.Get(id);
        }

        public ArticleType GetArticleType(string code)
        {
            return ArticleTypeRepository.FindAll().Where(x => x.Code.ToLower() == code.ToLower()).SingleOrDefault();
        }

        public ArticleType SaveArticleType(ArticleType articleType)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingArticleType(articleType, e);

            if (!e.Cancel)
            {
                var savedArticleType = ArticleTypeRepository.SaveOrUpdate(articleType);

                OnAfterSavingArticleType(articleType, e);

                return savedArticleType;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public ArticleType SetDefaultArticleType()
        {
            return ArticleTypeRepository.FindOne(x => x.Code == ArticleType.RootCode);
        }

        public void DeleteArticleType(ArticleType articleType)
        {
            var e = new DeleteEventArgs();

            OnDeletingArticleTypeValidation(articleType, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingArticleType(articleType, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            // Le asignamos como padre de los hijos del elemento a borrar al padre de este
            if (articleType.Children.Count > 0)
            {
                foreach (var type in articleType.Children)
                {
                    articleType.Parent.AddChildren(type);
                }
                this.ArticleTypeRepository.Update(articleType.Parent as ArticleType);
            }

            this.ArticleTypeRepository.Delete(articleType);
        }

        public void DeleteArticleType(Guid id)
        {
            DeleteArticleType(GetArticleType(id));
        }

        public IList<ArticleType> FindAllArticleType()
        {
            return ArticleTypeRepository.FindAll().ToList();
        }

        public IList<ArticleType> FindAllNoLockedArticleType()
        {
            return ArticleTypeRepository.FindAll().Where(x => !x.IsLocked).ToList();
        }

        public IList<ArticleType> FindAllArticleTypeByCode(string code)
        {
            return ArticleTypeRepository.FindAll().Where(x => x.Code.ToLower() == code.ToLower()).ToList();
        }

        public IList<ArticleType> FindAllRootArticleType()
        {
            return (from articleType in this.ArticleTypeRepository.FindAll() where articleType.Parent == null select articleType).ToList();
        }

        public string GenerateArticleTypeCode()
        {
            var code = string.Empty;

            var generator = this.CodeGenerationProvider.GetGenerator(typeof(ArticleType), NewsSettings.Current.ArticleTypesCodeGenerator);
            var context = new ArticleTypeCodeGenerationContext(this);

            if (generator != null)
            {
                code = generator.Generate(context);
            }

            return code;
        }
        #endregion

        #region Articles
        public Article GetArticle(Guid id)
        {
            return ArticleRepository.Get(id);
        }

        public Article GetArticle(string code)
        {
            return (from article in ArticleRepository.FindAll()
                    where article.Code == code
                    select article).FirstOrDefault();
        }


        public Article SaveArticle(Article article)
        {
            return SaveArticle(article, false);
        }

        public Article SaveArticle(Article article, bool rebuildHierarchie)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingArticle(article, e);

            if (!e.Cancel)
            {
                var savedArticle = ArticleRepository.SaveOrUpdateContent(article, rebuildHierarchie);

                OnAfterSavingArticle(article, e);

                return savedArticle;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public Article UpdateArticle(Article article)
        {
            return ArticleRepository.SaveOrUpdate(article);
        }

        public void DeleteArticle(Article article)
        {
            var e = new DeleteEventArgs();

            OnDeletingArticleValidation(article, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingArticle(article, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            ArticleRepository.Delete(article);
        }

        public void DeleteArticle(Article article, IPrincipal user)
        {
            var e = new DeleteEventArgs
                        {
                            User = user
                        };

            OnDeletingArticleValidation(article, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingArticle(article, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            ArticleRepository.Delete(article);
        }

        public void DeleteArticle(Guid id)
        {
            ArticleRepository.Delete(ArticleRepository.Get(id));
        }

        public IList<Article> FindAllArticles()
        {
            return (from article in ArticleRepository.FindAll() select article).ToList();
        }

        public IList<Article> FindAllArticlesByCategory(Category category)
        {
            return (from article in ArticleRepository.FindAll() where article.Category == category select article).ToList();
        }

        public IEnumerable<Article> GetArticles()
        {
            // Por defecto no muestro las noticias que no estan publicadas
            return GetArticles(false);
        }

        public IEnumerable<Article> GetArticles(bool? showNoPublished)
        {
            var articles = from article in ArticleRepository.FindAll() select article;
            if (showNoPublished.HasValue)
            {
                if (!showNoPublished.Value)
                {
                    articles = articles.Where(a => a.PublishDate < DateTime.Now);
                }
            }
            return articles;
        }

        public IEnumerable<Article> GetArticles(bool? showNoPublished, string searchString)
        {
            var articles = GetArticles(showNoPublished);

            return from article in articles
                   where (article.Title.Contains(searchString) || article.Summary.Contains(searchString) || article.Body.Contains(searchString))
                   select article;
        }


        public IEnumerable<Article> GetArticles(bool? showNoPublished, string searchString, Category category)
        {
            var articles = GetArticles(showNoPublished, searchString);

            if (category != null)
            {
                articles = articles.Where(a => a.Category == category);
            }

            return articles;
        }

        public IEnumerable<Article> GetArticles(bool? showNoPublished, string searchString, Category category, DateTime? startDate, DateTime? endDate)
        {
            var articles = GetArticles(showNoPublished, searchString, category);

            if (startDate.HasValue)
            {
                articles = articles.Where(a => a.PublishDate > startDate);
            }

            if (endDate.HasValue)
            {
                articles = articles.Where(a => a.PublishDate < endDate);
            }

            return articles;
        }

        public IList<Article> FindArticlesByCategory(Category category)
        {
            return (from article in ArticleRepository.FindAll()
                    where article.Category == category
                    select article).ToList();
        }

        public string GenerateArticleCode(Article article)
        {
            var code = article.Title.SingleString.ConvertToAlias();

            var count = StaticContentRepository.FindAll().Where(x => x.Code == code).Count();

            code = CalculateArticleCode(count, code);

            return code;
        }

        private string CalculateArticleCode(int count, string code)
        {
            var articleCode = count == 0 ? code : string.Format("{0}-{1}", code, count);

            if (StaticContentRepository.FindAll().Where(x => x.Code == articleCode).Count() > 0)
            {
                count++;
                articleCode = CalculateArticleCode(count, code);
            }

            return articleCode;
        }

        public IList<Article> GetRelatedArticles(Article article)
        {
            var relations = from r in ContentRelationRepository.FindAll()
                            where r.Source == article
                            select r;

            var result = new List<Article>();

            foreach (var relation in relations)
            {
                var d = relation.Target as Article;

                if (d != null)
                {
                    result.Add(d);
                }
            }

            return result;
        }

        public MvcHtmlString RenderArticle(Article article, string baseUrl, Controller controller, IPrincipal user)
        {
            var sb = new StringBuilder();

            var contentPresentation = this.PresentationProvider.GetContentPresentation(article);

            if (contentPresentation != null)
            {
                var template = article.EntityType.AssociatedTemplate;
                sb.Append(contentPresentation.GetPresentation(controller, article, baseUrl, template, user));
            }

            return new MvcHtmlString(HttpUtility.HtmlDecode(sb.ToString()));
        }

        public MvcHtmlString RenderListArticle(RenderListViewModel<Article> model, Controller controller)
        {
            var sb = new StringBuilder();

            var contentPresentation = this.PresentationProvider.GetContentPresentation(new Article());

            if (contentPresentation != null)
            {
                sb.Append(
                    contentPresentation.GetListPresentation(controller, model).ToString());
            }

            return new MvcHtmlString(HttpUtility.HtmlDecode(sb.ToString()));
        }

        public IQueryOver<Article, Article> FindAllAllowedArticles(IPrincipal user, string permission)
        {
            return this.ArticleRepository.FindAllFiltered(user, permission);
        }

        /// <summary>
        /// Establece el valor por el que se va a ordenar la consulta sobre las noticias.
        /// </summary>
        /// <param name="c"></param>
        /// <param name="column"></param>
        /// <param name="descending"></param>
        /// <returns></returns>
        public IQueryOver<Article, Article> OrderArticlesQuery(IQueryOver<Article, Article> c, string column, bool @descending)
        {
            return this.ArticleRepository.OrderQueryBy(c, column, descending);
        }

        public Workflow GetArticleWorkflow(Article article, out string workflowName)
        {
            workflowName = "La noticia no tiene ningún workflow asociada.";
            var newsSettings = ServiceLocator.Current.GetInstance<INewsSettings>();
            var articleWorkflow = new Workflow();

            if (newsSettings.HasArticleWorkflow)
            {
                // Comprobamos que el documento actual tiene algún workflow asociado
                var workflow = WorkflowService.LoadWorkflow(article);

                if (workflow != null)
                {
                    // obtenemos nombre del workflow
                    var typeWithWorkflow = article.EntityType as ArticleType;

                    if (typeWithWorkflow != null)
                    {
                        while (typeWithWorkflow.Workflow == null && typeWithWorkflow.Parent != null)
                        {
                            typeWithWorkflow = typeWithWorkflow.Parent as ArticleType;
                        }

                        articleWorkflow = typeWithWorkflow.Workflow;

                        workflowName = typeWithWorkflow.Workflow == null
                                           ? workflowName
                                           : typeWithWorkflow.Workflow.Name.SingleString;
                    }
                }
            }

            return articleWorkflow;
        }
        #endregion

        #region Category

        public StaticContentCategory SaveCategory(StaticContentCategory category)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingCategory(category, e);

            if (!e.Cancel)
            {
                var savedCategory = StaticContentCategoryRepository.SaveOrUpdateContent(category, false);

                OnAfterSavingCategory(category, e);

                return savedCategory;
            }

            throw new OperationNotPossibleException(e.Message);
        }


        public void DeleteCategory(StaticContentCategory category)
        {
            var e = new DeleteEventArgs();

            OnDeletingCategoryValidation(category, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingCategory(category, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            //Borramos la categoría
            StaticContentCategoryRepository.Delete(category);
        }

        public string GenerateCategoryCode()
        {
            var context = new CategoryCodeGenerationContext(this);
            return this.ContentCodeGenerator.Generate(typeof(Category), NewsSettings.Current.CategoryCodeGenerator, context, false);

        }

        #endregion

        #region Event

        public Event GetEvent(Guid id)
        {
            return EventRepository.Get(id);
        }

        public Event GetEvent(string code)
        {
            return EventRepository.FindAll().Where(x => x.Code == code).SingleOrDefault();
        }


        public Event SaveEvent(Event myEvent)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingEvent(myEvent, e);

            if (!e.Cancel)
            {
                var savedEvent = EventRepository.SaveOrUpdateContent(myEvent, false);

                OnAfterSavingEvent(myEvent, e);

                return savedEvent;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public Event UpdateEvent(Event e)
        {
            return EventRepository.SaveOrUpdate(e);
        }

        public void DeleteEvent(Event myEvent)
        {
            var e = new DeleteEventArgs();

            OnDeletingEventValidation(myEvent, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingEvent(myEvent, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            EventRepository.Delete(myEvent);
        }

        public void DeleteEvent(Guid id)
        {
            EventRepository.Delete(EventRepository.Get(id));
        }

        public IList<Event> FindAllEvents()
        {
            return (from e in EventRepository.FindAll() select e).ToList();
        }

        public IList<Event> FindAllEventsByArticle(Article article)
        {
            return EventRepository.FindAll().Where(x => x.Article == article).ToList();
        }

        public IQueryOver<Event, Event> FindAllEventsByArticle(IPrincipal user, string permission, Article article)
        {
            return EventRepository.FindAllFiltered(x => x.Article == article, user, permission);
        }


        public IList<Event> FindEventsByName(string searchString)
        {
            return (from e in EventRepository.FindAll()
                    where e.Name == searchString
                    select e).ToList();
        }

        public IList<Event> FindEventsByDate(DateTime searchStartDate, DateTime searchEndDate)
        {
            var events = FindAllEvents();

            return
                 events.Where(a => a.StartDate >= searchStartDate && a.EndDate <= searchEndDate).ToList();
        }

        public IList<Event> FindEventsByDay(DateTime searchDate)
        {
            var events = FindAllEvents();
            return
                events.Where(a => a.StartDate <= searchDate && a.EndDate >= searchDate).ToList();

        }

        public Event GetPreviusEvent(Event element)
        {
            return EventRepository.FindOne(x => x.Article == element.Article && x.Position == element.Position - 1);
        }

        public Event GetNextEvent(Event element)
        {
            return EventRepository.FindOne(x => x.Article == element.Article && x.Position == element.Position + 1);
        }

        public Event GetFirstEvent(Event firstEvent)
        {
            return EventRepository.FindAll().Where(x => x.Article == firstEvent.Article).OrderBy(x => x.Position).FirstOrDefault();
        }

        public Event GetLastEvent(Event secondEvent)
        {
            return EventRepository.FindAll().Where(x => x.Article == secondEvent.Article).OrderByDescending(x => x.Position).FirstOrDefault();
        }

        public void ToogleEventElementPosition(Event fromElementPosition, Event toElementPosition)
        {
            if (fromElementPosition != null && toElementPosition != null && fromElementPosition.Position > 0 && toElementPosition.Position > 0)
            {
                int auxPosition = fromElementPosition.Position;
                fromElementPosition.Position = toElementPosition.Position;
                toElementPosition.Position = auxPosition;

                EventRepository.SaveOrUpdate(fromElementPosition);
                EventRepository.SaveOrUpdate(toElementPosition);
            }
        }

        public string GenerateEventCode(Article article)
        {
            var context = new EventCodeGenerationContext(this, article);
            return this.ContentCodeGenerator.Generate(typeof(Event), NewsSettings.Current.EventCodeGenerator, context, false);

        }

        public MvcHtmlString RenderEvent(Event articleEvent, string url, Controller controller, IPrincipal user)
        {
            var sb = new StringBuilder();

            var contentPresentation = this.PresentationProvider.GetContentPresentation(articleEvent);

            if (contentPresentation != null)
            {
                var template = TemplateService.GetDefaultTemplateByEntityAndType(TemplateEntity.Event,
                                                                                 TemplateType.Content);
                sb.Append(contentPresentation.GetPresentation(controller, articleEvent, url, template, user));
            }

            return new MvcHtmlString(HttpUtility.HtmlDecode(sb.ToString()));
        }

        #endregion

        #region Eventos

        public static event EventHandler<DeleteEventArgs> DeletingEventValidation;

        public void OnDeletingEventValidation(Event myEvent, DeleteEventArgs e)
        {
            if (DeletingEventValidation != null)
            {
                DeletingEventValidation(myEvent, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> BeforeDeletingEvent;

        public void OnBeforeDeletingEvent(Event myEvent, DeleteEventArgs e)
        {
            if (BeforeDeletingEvent != null)
            {
                BeforeDeletingEvent(myEvent, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> DeletingCategoryValidation;

        public void OnDeletingCategoryValidation(StaticContentCategory category, DeleteEventArgs e)
        {
            if (DeletingCategoryValidation != null)
            {
                DeletingCategoryValidation(category, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> BeforeDeletingCategory;

        public void OnBeforeDeletingCategory(StaticContentCategory category, DeleteEventArgs e)
        {
            if (BeforeDeletingCategory != null)
            {
                BeforeDeletingCategory(category, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> DeletingArticleValidation;

        public void OnDeletingArticleValidation(Article article, DeleteEventArgs e)
        {
            if (DeletingArticleValidation != null)
            {
                DeletingCategoryValidation(article, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> BeforeDeletingArticle;

        public void OnBeforeDeletingArticle(Article article, DeleteEventArgs e)
        {
            if (BeforeDeletingArticle != null)
            {
                BeforeDeletingArticle(article, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> DeletingArticleTypeValidation;

        private void OnDeletingArticleTypeValidation(ArticleType articleType, DeleteEventArgs e)
        {
            if (DeletingArticleTypeValidation != null)
            {
                DeletingArticleTypeValidation(articleType, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> BeforeDeletingArticleType;

        private void OnBeforeDeletingArticleType(ArticleType articleType, DeleteEventArgs e)
        {
            if (BeforeDeletingArticleType != null)
            {
                BeforeDeletingArticleType(articleType, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingArticle;

        public void OnBeforeSavingArticle(Article article, SaveEventArgs e)
        {
            if (BeforeSavingArticle != null)
            {
                BeforeSavingArticle(article, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingArticle;

        public void OnAfterSavingArticle(Article article, SaveEventArgs e)
        {
            if (AfterSavingArticle != null)
            {
                AfterSavingArticle(article, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingArticleType;

        public void OnBeforeSavingArticleType(ArticleType articleType, SaveEventArgs e)
        {
            if (BeforeSavingArticleType != null)
            {
                BeforeSavingArticleType(articleType, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingArticleType;

        public void OnAfterSavingArticleType(ArticleType articleType, SaveEventArgs e)
        {
            if (AfterSavingArticleType != null)
            {
                AfterSavingArticleType(articleType, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingCategory;

        public void OnBeforeSavingCategory(StaticContentCategory category, SaveEventArgs e)
        {
            if (BeforeSavingCategory != null)
            {
                BeforeSavingCategory(category, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingCategory;

        public void OnAfterSavingCategory(StaticContentCategory category, SaveEventArgs e)
        {
            if (AfterSavingCategory != null)
            {
                AfterSavingCategory(category, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingEvent;

        public void OnBeforeSavingEvent(Event myEvent, SaveEventArgs e)
        {
            if (BeforeSavingEvent != null)
            {
                BeforeSavingEvent(myEvent, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingEvent;

        public void OnAfterSavingEvent(Event myEvent, SaveEventArgs e)
        {
            if (AfterSavingEvent != null)
            {
                AfterSavingEvent(myEvent, e);
            }
        }

        #endregion
    }
}
