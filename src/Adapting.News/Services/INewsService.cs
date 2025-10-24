namespace Adapting.News.Services
{
    using System;
    using System.Collections.Generic;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Common.Interfaces;
    using Core.Contents;
    using Core.Web.Models;
    using Domain;
    using Core.Workflow;
    using NHibernate;

    public interface INewsService : IService
    {
        #region ArticlesTypes

        ArticleType GetArticleType(Guid id);
        ArticleType GetArticleType(string code);
        ArticleType SaveArticleType(ArticleType articleType);
        ArticleType SetDefaultArticleType();
        void DeleteArticleType(ArticleType articleType);
        void DeleteArticleType(Guid id);
        IList<ArticleType> FindAllArticleType();
        IList<ArticleType> FindAllNoLockedArticleType();
        IList<ArticleType> FindAllArticleTypeByCode(string code);
        IList<ArticleType> FindAllRootArticleType();
        string GenerateArticleTypeCode();

        #endregion
        
        #region Articles
        Article GetArticle(Guid id);
        Article GetArticle(string code);
        
        [Obsolete("OJO: Este método NO tiene en cuenta si la categoría ha sido cambiado, y no reconstruirá la caché de permisos en el caso de que así sea. Utilizar SaveArticle(Article article, bool rebuildHierachie) indicando si se ha cambiado la categoría (y por tanto hay que reconstruir la jerarquía)")]
        Article SaveArticle(Article article);
        
        Article SaveArticle(Article article, bool rebuildHierarchie);
        
        [Obsolete ("Usar SaveArticle")]
        Article UpdateArticle(Article article);
        
        void DeleteArticle(Article article, IPrincipal user);
        void DeleteArticle(Article article);
        void DeleteArticle(Guid id);

        IList<Article> FindAllArticles();
        IList<Article> FindAllArticlesByCategory(Category category);
        IEnumerable<Article> GetArticles();
        IEnumerable<Article> GetArticles(bool? showNoPublished);
        IEnumerable<Article> GetArticles(bool? showNoPublished, string searchString);
        IEnumerable<Article> GetArticles(bool? showNoPublished, string searchString, Category category);
        IEnumerable<Article> GetArticles(bool? showNoPublished, string searchString, Category category, DateTime? startDate, DateTime? endDate);
        IList<Article> FindArticlesByCategory(Category category);

        string GenerateArticleCode(Article article);

        Workflow GetArticleWorkflow(Article article, out string workflowName);

        IList<Article> GetRelatedArticles(Article article);

        MvcHtmlString RenderArticle(Article article, string url, Controller controller, IPrincipal user);

        MvcHtmlString RenderListArticle(RenderListViewModel<Article> model, Controller controller);

        /// <summary>
        /// Busca todos los articulos evaluando el permiso que tiene el usuario sobre el contenido
        /// </summary>
        /// <param name="user"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        IQueryOver<Article, Article> FindAllAllowedArticles(IPrincipal user, string permission);


        /// <summary>
        /// Establece el valor por el que se va a ordenar la consulta sobre las noticias.
        /// </summary>
        /// <param name="c"></param>
        /// <param name="column"></param>
        /// <param name="descending"></param>
        /// <returns></returns>
        IQueryOver<Article, Article> OrderArticlesQuery(IQueryOver<Article, Article> c, string column, bool @descending);

            #endregion
        
        #region Category

        StaticContentCategory SaveCategory(StaticContentCategory category);

        void DeleteCategory(StaticContentCategory category);
        
        string GenerateCategoryCode();
        
        #endregion

       

        #region Events

        Event GetEvent(Guid id);
        Event GetEvent(string code);
        Event SaveEvent(Event e);
        Event UpdateEvent(Event e);
        void DeleteEvent(Event e);
        void DeleteEvent(Guid id);

        IList<Event> FindAllEvents();
        IList<Event> FindAllEventsByArticle(Article article);
        IQueryOver<Event, Event> FindAllEventsByArticle(IPrincipal user, string permission, Article article);
        IList<Event> FindEventsByName(string searchString);
        IList<Event> FindEventsByDate(DateTime searchStartDate, DateTime searchEndDate);
        IList<Event> FindEventsByDay(DateTime searchDate);

        Event GetPreviusEvent(Event element);
        Event GetNextEvent(Event element);
        Event GetFirstEvent(Event firstEvent);
        Event GetLastEvent(Event secondEvent);
        void ToogleEventElementPosition(Event fromElementPosition, Event toElementPosition);

        string GenerateEventCode(Article article);
        MvcHtmlString RenderEvent(Event articleEvent, string url, Controller controller, IPrincipal user);

        #endregion
    }
}
