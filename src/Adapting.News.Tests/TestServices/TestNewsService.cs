namespace Adapting.News.Tests.TestServices
{
    using System;
    using System.Collections.Generic;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Web.Models;
    using Domain;
    using NHibernate;
    using Services;
    using Common.Culture;
    using Core.Metadata;
    using Core.Workflow;

    public class TestNewsService : INewsService
    {
        private Article article1;
        private Article article2;
        private Event event1;
        private Category category1;
        private Category category2;
        private WebPageCategory webPageCategory1;
        private WebPageCategory webPageCategory2;
        private ArticleType articleType1;
        private Comment comment;

        private IList<Article> articles;
        private IList<Event> events;
        private IList<Category> categories;
        private IList<ArticleType> articleTypes;
        private IList<WebPageCategory> webPagesCategories; 
        private IList<FieldValue> fieldValues;
        private IList<Comment> comments;

        public TestNewsService()
        {
            category1 = new Category { Name = "categoria1",Title = new CultureString("es","Categoría 1"), Code = "cat01" };
            category1.GetType().GetProperty("Id").SetValue(category1, new Guid(), null);

            category2 = new Category { Name = "categoria2",Title = new CultureString("es","Categoría 2"), Code = "cat02" };
            category2.GetType().GetProperty("Id").SetValue(category2, new Guid(), null);

            webPageCategory1 = new WebPageCategory { Name = "WebPageCategoria1", Title = new CultureString("es", "WebPageCategoria2"), Code = "wcat01" };
            webPageCategory1.GetType().GetProperty("Id").SetValue(category1, new Guid(), null);

            webPageCategory2 = new WebPageCategory { Name = "WebPageCategoria2", Title = new CultureString("es", "WebPageCategoria2"), Code = "wcat02" };
            webPageCategory2.GetType().GetProperty("Id").SetValue(category2, new Guid(), null);


            article1= new Article
                          {
                              Title = new CultureString("es", "título noticia1"),
                              Summary = new CultureString("es","subtitulo noticia1"),
                              Code = "art01",
                              Body = new CultureString("<string default=\"es\"><value lang=\"es\">Cuerpo de la noticia 1</value></string>"),
                              PublishDate = DateTime.Parse("01/01/2058"),
                              ExpirationDate = DateTime.Parse("01/01/2108")
                          };

            article1.GetType().GetProperty("Id").SetValue(article1, new Guid(), null);
            article1.Category=category1;


            article2 = new Article
                           {
                               Title = new CultureString("es","título noticia2"),
                               Summary = new CultureString("es","subtitulo noticia2"),
                               Code = "art02",
                               Body = new CultureString("<string default=\"es\"><value lang=\"es\">Cuerpo de la noticia 2</value></string>"),
                               PublishDate = DateTime.Parse("01/01/2008"),
                               ExpirationDate = DateTime.Parse("01/01/2108")
                           };            
            article2.GetType().GetProperty("Id").SetValue(article2, new Guid(), null);
            article2.Category=category1;

            event1 = new Event
            {
                Name = "nombre evento",
                Code = "event01",
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now
            };

            event1.GetType().GetProperty("Id").SetValue(event1, new Guid(), null);            

           
            articleType1 = new ArticleType{ Name = new CultureString("es","DefaultType") };
            articleType1.GetType().GetProperty("Id").SetValue(articleType1, new Guid(), null);

            articles = new List<Article> { article1, article2 };
            events = new List<Event>{ event1 };
            categories = new List<Category> { category1, category2 };
            articleTypes = new List<ArticleType> {articleType1 } ;
            webPagesCategories = new List<WebPageCategory> { webPageCategory1, webPageCategory2 };

            fieldValues = new List<FieldValue>();

            comment = new Comment { Text = "un comentario..."};
            comments = new List<Comment> { comment };            
        }

        public void Initialize()
        {
            // Nothing
        }

        public ArticleType SetDefaultType()
        {
            return articleType1;
        }

        public void DeleteAllFieldValues(Article article)
        {
            fieldValues.Clear();
        }

        public ArticleType GetArticleType(Guid id)
        {
            return articleType1;
        }

        public ArticleType GetArticleType(string code)
        {
            return articleType1;
        }

        public ArticleType SaveArticleType(ArticleType articleType)
        {
            return articleType1;
        }

        public ArticleType SetDefaultArticleType()
        {
            return articleType1;
        }

        public void DeleteArticleType(ArticleType articleType)
        {
            throw new NotImplementedException();
        }

        public void DeleteArticleType(Guid id)
        {
            throw new NotImplementedException();
        }

        public IList<ArticleType> FindAllArticleType()
        {
            return articleTypes;
        }

        public IList<ArticleType> FindAllNoLockedArticleType()
        {
            return articleTypes;
        }

        public IList<ArticleType> FindAllArticleTypeByCode(string code)
        {
            return articleTypes;
        }

        public IList<ArticleType> FindAllRootArticleType()
        {
            return articleTypes;
        }

        public string GenerateArticleTypeCode()
        {
            return "code";
        }

        public Article GetArticle(Guid id)
        {
            return article1;
        }

        public Article GetArticle(string code)
        {
            return article1;
        }

        public Article SaveArticle(Article article, bool rebuildHierarchie)
        {
            return article1;
        }

        public Article SaveArticle(Article article)
        {
            return article1;
        }

        public Article UpdateArticle(Article article)
        {
            return article1;
        }

        public void DeleteArticle(Article article, IPrincipal user)
        {
            
        }

        public void DeleteArticle(Article article)
        {
            
        }

        public void DeleteArticle(Guid id)
        {
            
        }

        public IList<Article> FindAllArticles()
        {
            return articles;
        }

        public IList<Article> FindAllArticlesByCategory(Category category)
        {
            return articles;
        }

        public IEnumerable<Article> GetArticles()
        {
            return articles;
        }

        public IEnumerable<Article> GetArticles(bool? showNoPublished)
        {
            return articles;
        }

        public IEnumerable<Article> GetArticles(bool? showNoPublished, string searchString)
        {
            return articles;
        }

        public IEnumerable<Article> GetArticles(bool? showNoPublished, string searchString, Category category)
        {
            return articles;
        }

        public IEnumerable<Article> GetArticles(bool? showNoPublished, string searchString, Category category, DateTime? startDate, DateTime? endDate)
        {
            return articles;
        }


        public IList<Article> FindArticlesByCategory(Category category)
        {
            return articles;
        }

        public string GenerateArticleCode(Article article)
        {
            return "Code";
        }

        public IList<Article> GetRelatedArticles(Article article)
        {
            throw new NotImplementedException();
        }

        public MvcHtmlString RenderArticle(Article article, string url, Controller controller, IPrincipal user)
        {
            throw new NotImplementedException();
        }
        

        public MvcHtmlString RenderListArticle(RenderListViewModel<Article> model, Controller controller)
        {
            throw new NotImplementedException();
        }
        
        public IQueryOver<Article, Article> FindAllAllowedArticles(IPrincipal user, string permission)
        {
            return null;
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
            throw new NotImplementedException();
        }

        public Comment SaveComment(Comment comment)
        {
            return comment;
        }

        public IList<Comment> FindAllComments()
        {
            return comments;
        }

        public IList<Comment> FindAllComments(Article article)
        {
            return comments;
        }

        public Category GetCategory(Guid id)
        {
            return category1;
        }

        public Category GetCategory(string code)
        {
            return category1;
        }

        public StaticContentCategory SaveCategory(StaticContentCategory category)
        {
            return category1;
        }

        public Category UpdateCategory(Category category)
        {
            return category1;            
        }

        public void DeleteCategory(StaticContentCategory category)
        {
        }

        public void DeleteCategory(Guid id)
        {
        }

        public IList<Category> FindAllCategories()
        {
            return categories;
        }

        public IList<Category> FindAllVisiblesCategories()
        {
            return categories;
        }

        public IList<Category> FindCategoriesByName(string searchString)
        {
            return categories;            
        }

        public IList<Category> FindCategoriesByCode(string code)
        {
            return categories;
        }

        public string GenerateCategoryCode()
        {
            return "Code";
        }

        public WebPageCategory GetWebPageCategory(Guid id)
        {
            return webPageCategory1;
        }

        public WebPageCategory GetWebPageCategory(string code)
        {
            return webPageCategory1;
        }

        public StaticContentCategory SaveWebPageCategory(StaticContentCategory category)
        {
            return webPageCategory1;
        }

        public void DeleteWebPageCategory(StaticContentCategory category)
        {
            
        }

        public void DeleteWebPageCategory(StaticContentCategory category, IPrincipal user)
        {
            
        }

        public void DeleteWebPageCategory(Guid id)
        {
            
        }

        public IList<WebPageCategory> FindAllWebPageCategories()
        {
            return webPagesCategories;
        }

        public IList<WebPageCategory> FindAllVisiblesWebPageCategories()
        {
            return webPagesCategories;
        }

        public IList<WebPageCategory> FindWebPageCategoriesByName(string searchString)
        {
            return webPagesCategories;
        }

        public IList<WebPageCategory> FindWebPageCategoriesByCode(string code)
        {
            return webPagesCategories;
        }

        public string GenerateWebPageCategoryCode()
        {
            throw new NotImplementedException();
        }

        public Event GetEvent(Guid id)
        {
            return event1;
        }

        public Event GetEvent(string code)
        {
            return event1;
        }

        public Event SaveEvent(Event e)
        {
            return event1;            
        }

        public Event UpdateEvent(Event e)
        {
            return event1;            
        }

        public void DeleteEvent(Event e)
        {
            
        }

        public void DeleteEvent(Guid id)
        {
        }

        public IList<Event> FindAllEvents()
        {
            return events;
        }

        public IList<Event> FindAllEventsByArticle(Article article)
        {
            throw new NotImplementedException();
        }

        public IQueryOver<Event, Event> FindAllEventsByArticle(IPrincipal user, string permission, Article article)
        {
            throw new NotImplementedException();
        }

        public IList<Event> FindEventsByName(string searchString)
        {
            return events;
        }

        //public ArticleSection GetArticleSection(int id)
        //{
        //    return articleSection1;
        //}

        //public ArticleSection SaveArticleSection(ArticleSection articleSection)
        //{
        //    articleSections.Add(articleSection);
        //    return articleSection;
        //}

        //public ArticleSection UpdateArticleSection(ArticleSection articleSection)
        //{
        //    return articleSection;
        //}

        //public void DeleteArticleSection(ArticleSection articleSection)
        //{
        //    articleSections.Remove(articleSection);
        //}

        //public void DeleteArticleSection(int id)
        //{
        //    articleSections.Remove(articleSection1);
        //}

        //public IList<ArticleSection> FindAllArticlesSections()
        //{
        //    return articleSections;
        //}

        //public IList<ArticleSection> FindArticlesSectionByName(string searchString)
        //{
        //    return articleSections;
        //}



        public IList<Event> FindEventsByDate(DateTime searchStartDate, DateTime searchEndDate)
        {
            return events;
        }


        public IList<Event> FindEventsByDay(DateTime searchDate)
        {
            return events;
        }

        public Event GetPreviusEvent(Event element)
        {
            throw new NotImplementedException();
        }

        public Event GetNextEvent(Event element)
        {
            throw new NotImplementedException();
        }

        public Event GetFirstEvent(Event firstEvent)
        {
            throw new NotImplementedException();
        }

        public Event GetLastEvent(Event secondEvent)
        {
            throw new NotImplementedException();
        }

        public void ToogleEventElementPosition(Event fromElementPosition, Event toElementPosition)
        {
            throw new NotImplementedException();
        }

        public string GenerateEventCode(Article article)
        {
            throw new NotImplementedException();
        }

        public MvcHtmlString RenderEvent(Event articleEvent, string url, Controller controller, IPrincipal user)
        {
            throw new NotImplementedException();
        }

        public MvcHtmlString RenderEvent(Event articleEvent, string url, Controller controller)
        {
            throw new NotImplementedException();
        }

        public Workflow GetArticleWorkflow(Article article, out string workflowName)
        {
            throw new NotImplementedException();
        }
    }
}
