namespace Adapting.News.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Common.Interfaces;
    using Domain;
    using Core.Contents;
    using Core.Workflow;

    public interface IWebManagerService : IService
    {
        #region WebPageCategory
        StaticContentCategory SaveWebPageCategory(StaticContentCategory category);

        void DeleteWebPageCategory(StaticContentCategory category);

        string GenerateWebPageCategoryCode();
        #endregion

        #region WebPageType
        WebPageType GetWebPageType(Guid id);
        WebPageType GetWebPageType(string code);
        WebPageType SaveWebPageType(WebPageType webPageType);
        WebPageType SetDefaultWebPageType();
        void DeleteWebPageType(WebPageType webPageType);
        void DeleteWebPageType(Guid id);
        IQueryable<WebPageType> FindAllWebPageType();
        IQueryable<WebPageType> FindAllWebPageTypeExceptRoot();
        IQueryable<WebPageType> FindAllNotBlockedWebPageType();
        IQueryable<WebPageType> FindAllWebPageTypeByCode(string code);
        IQueryable<WebPageType> FindWebPageTypeByCodeExceptActual(string code, Guid id);
        string GenerateWebPageTypeCode();
        bool IsWebPageTypeCodeEditable();
        #endregion

        #region WebPage
            WebPage GetWebPage(Guid id);
            WebPage GetWebPage(string code);

            [Obsolete("OJO: Este método NO tiene en cuenta si la categoría ha sido cambiado, y no reconstruirá la caché de permisos en el caso de que así sea. Utilizar SaveWebPage(WebPage webPage, bool rebuildHierachie) indicando si se ha cambiado la categoría (y por tanto hay que reconstruir la jerarquía)")]
            WebPage SaveWebPage(WebPage webPage);

            WebPage SaveWebPage(WebPage webPage, bool rebuildHierarchie);

            void DeleteWebPage(WebPage webPage);
            void DeleteWebPage(Guid id);
            IQueryable<WebPage> FindAllWebPage();
            IQueryable<WebPage> FindAllWebPageExceptActual(Guid id);
            IQueryable<WebPage> FindAllWebPageByCode(string code);
            IQueryable<WebPage> FindWebPageByCodeExceptActual(string code, Guid id);

           
            string GenerateWebPageCode(WebPage webPage);
            bool IsWebPageCodeEditable();
            IList<WebPage> GetRelatedWebPages(WebPage webPage);
            Workflow GetWebPageWorkflow(WebPage webPage, out string workflowPage);
            WebPage SetDefaultWebPage();
            WebPage RestoreWebPage(WebPage webPage);

            WebPage AddRelatedContents(WebPage webPage, IList<StaticContent> contents);

            WebPage RemoveRelatedContents(WebPage webPage, IList<StaticContent> contents);

            WebPage UpdateRelatedContents(WebPage webPage, IList<WebPageContentRelation> contentRelations);

            MvcHtmlString RenderWebPage(WebPage webPage, string url, Controller controller, IPrincipal user);

        #endregion

    }
}
