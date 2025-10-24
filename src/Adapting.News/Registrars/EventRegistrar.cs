namespace Adapting.News.Registrars
{
    using System.Linq;
    using System.Web;
    using Common.Attributes;
    using Common.Configuration;
    using Common.Events;
    using Core.Application;
    using Core.Contents;
    using Core.Membership;
    using Core.Portal;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Network.Controllers;
    using Services;

    [Registrar]
    public class EventRegistrar : IRegistrar
    {
        public void Register()
        {
            ConfigurationController.AfterConfigurationUpdate += ConfigurationController_AfterConfigurationUpdate;
            
            NewsService.DeletingCategoryValidation += NewsService_DeletingCategoryValidation;
            NewsService.DeletingArticleValidation += NewsService_DeletingArticleValidation;
            NewsService.BeforeDeletingCategory += NewsService_BeforeDeletingCategory;
            NewsService.BeforeDeletingArticle += NewsService_BeforeDeletingArticle;
            NewsService.DeletingArticleTypeValidation += NewsService_DeletingArticleTypeValidation;

            WebManagerService.DeletingWebPageTypeValidation += WebManagerService_DeletingWebPageTypeValidation;
            WebManagerService.DeletingWebPageValidation += WebManagerService_DeletingWebPageValidation;
            WebManagerService.BeforeDeletingWebPage += WebManagerService_BeforeDeletingWebPage;
            WebManagerService.DeletingWebPageCategoryValidation += WebManagerService_DeletingWebPageCategoryValidation;
        }


        internal void WebManagerService_DeletingWebPageCategoryValidation(object sender, DeleteEventArgs e)
        {
            var webPageCategory = sender as StaticContentCategory;
            var authorizationservice = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            if (webPageCategory!=null)
            {
                if (webPageCategory.Contents.Count > 0)
                {
                    e.Message = string.Format("{1} {0}, {2}", webPageCategory.Title.SingleString, HttpContext.GetGlobalResourceObject("Messages", "CantDeleteCategory"), HttpContext.GetGlobalResourceObject("Messages", "RelatedWebPages"));
                    e.Cancel = true;
                }
                
                if (!authorizationservice.CheckStaticAccess(ContentPermissionType.Delete.ToString(), HttpContext.Current.User, webPageCategory))
                {
                    e.Message = string.Format("{1} {0}", webPageCategory.Title.SingleString,HttpContext.GetGlobalResourceObject("Messages", "NotAuthorizedDelete")); 
                    e.Cancel = true;
                }
            }
        }

        internal void NewsService_DeletingArticleValidation(object sender, DeleteEventArgs e)
        {
            var article = sender as Article;
            var authorizationservice = ServiceLocator.Current.GetInstance<IAuthorizationService>();


            if (article != null)
            {
                if (!authorizationservice.CheckStaticAccess(ContentPermissionType.Delete.ToString(), HttpContext.Current.User, article))
                {
                    e.Message = string.Format("{1} {0}", article.Title.SingleString, HttpContext.GetGlobalResourceObject("Messages", "NotAuthorizedDelete"));
                    e.Cancel = true;
                }
            }
        }


        internal void WebManagerService_DeletingWebPageValidation(object sender, DeleteEventArgs e)
        {
            var siteService = ServiceLocator.Current.GetInstance<ISiteService>();
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            var webPage = sender as WebPage;

            if (webPage != null)
            {
                //Borramos las relaciones que tienen con los menús/Entradas de menu
                var allMenu = siteService.FindMenusByStaticContent(webPage);
                if (allMenu.Count() > 0)
                {
                    e.Message = string.Format("{1} {0}, {2}", webPage.Title.SingleString, HttpContext.GetGlobalResourceObject("Messages", "NotDeletePage"), HttpContext.GetGlobalResourceObject("Messages", "AssociatedWithMenu"));
                    e.Cancel = true;
                }

                //Borramos las relaciones que tienen con los menús/Entradas de menu
                var allMenuEntries = siteService.FindMenuEntriesByStaticContent(webPage);
                if (allMenuEntries.Count() > 0)
                {
                    e.Message = string.Format("{1} {0}, {2} ", webPage.Title.SingleString, HttpContext.GetGlobalResourceObject("Messages", "NotDeletePage"), HttpContext.GetGlobalResourceObject("Messages", "AssociatedMenuEntry"));
                    e.Cancel = true;
                }

                if (!authorizationService.CheckStaticAccess("Delete",HttpContext.Current.User,webPage))
                {
                    e.Message = string.Format("{1} {0}", webPage.Title.SingleString, HttpContext.GetGlobalResourceObject("Messages", "NotAuthorizedDelete"));
                    e.Cancel = true;
                }
            }
        }

        internal void WebManagerService_BeforeDeletingWebPage(object sender, DeleteEventArgs e)
        {
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var auditService = ServiceLocator.Current.GetInstance<IAuditService>();
            var siteService = ServiceLocator.Current.GetInstance<ISiteService>();

            var webPage = sender as WebPage;

            if (webPage != null)
            {
                //Borrar estadísticas
                // Borrar logs (num. visitas)
                var staticContentLogs = auditService.FindAllStaticContentLogs();
                var logs = from log in staticContentLogs
                           where log.StaticContent == webPage
                           select log;

                foreach (var log in logs)
                {
                    auditService.DeleteStaticContentLog(log);
                }

                // Borrar relaciones 
                var allContentRelations = contentService.FindAllContentRelations();
                var relations = (from rel in allContentRelations
                                 where rel.Source == webPage || rel.Target == webPage
                                 select rel).ToList();

                foreach (var relation in relations)
                {
                    contentService.DeleteContentRelation(relation.Id);
                }

                //Borrar rutas amigables
                siteService.DeleteFriendlyUrls(webPage);
            }

        }

        internal void ConfigurationController_AfterConfigurationUpdate(object sender, System.EventArgs e)
        {
            NewsSettings.Current.UpdateSettings();
        }

        internal void NewsService_BeforeDeletingArticle(object sender, DeleteEventArgs e)
        {
            var article = sender as Article;

            var auditService = ServiceLocator.Current.GetInstance<IAuditService>();
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var siteService = ServiceLocator.Current.GetInstance<ISiteService>();

            if (article != null)
            {
                // Borrar logs (num. visitas)
                var staticContentLogs = auditService.FindAllStaticContentLogs();
                var logs = from log in staticContentLogs
                           where log.StaticContent == article
                           select log;

                foreach (var log in logs)
                {
                    auditService.DeleteStaticContentLog(log);
                }

                // Borrar relaciones 
                var allContentRelations = contentService.FindAllContentRelations();
                var relations = (from rel in allContentRelations
                                 where rel.Source == article || rel.Target == article
                                 select rel).ToList();

                foreach (var relation in relations)
                {

                    contentService.DeleteContentRelation(relation.Id);
                }

                //Borrar rutas amigables
                siteService.DeleteFriendlyUrls(article);
            }
        }

        internal void NewsService_DeletingCategoryValidation(object sender, DeleteEventArgs e)
        {
            var category = sender as StaticContentCategory;

            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            if (category != null)
            {
                var prueba = HttpContext.GetGlobalResourceObject("Core", "InvalidCode");

                if (category.Contents.Count > 0)
                {
                    e.Message = string.Format("{1} {0}, {2}", category.Title.SingleString, HttpContext.GetGlobalResourceObject("Messages", "CantDeleteCategory"), HttpContext.GetGlobalResourceObject("Messages", "RelatedNews"));
                    e.Cancel = true;
                }

                if (!authorizationService.CheckStaticAccess(ContentPermissionType.Delete.ToString(), HttpContext.Current.User, category))
                {
                    e.Message = string.Format("{1} {0}", category.Title.SingleString,
                                              HttpContext.GetGlobalResourceObject("Messages", "NotAuthorizedDelete"));
                  
                    e.Cancel = true;

                    return;
                }
            }
        }

        internal void NewsService_BeforeDeletingCategory(object sender, DeleteEventArgs e)
        {
            var category = sender as Category;

            var auditService = ServiceLocator.Current.GetInstance<IAuditService>();

            if (category != null)
            {
                // Borrar logs (num. visitas)
                var staticContentLogs = auditService.FindAllStaticContentLogs();
                var logs = from log in staticContentLogs
                           where log.StaticContent == category
                           select log;

                foreach (var log in logs)
                {
                    auditService.DeleteStaticContentLog(log);
                }
            }
        }


        internal void NewsService_DeletingArticleTypeValidation(object sender, DeleteEventArgs e)
        {
            var articleType = sender as ArticleType;

            if (articleType != null)
            {
                var newsService = ServiceLocator.Current.GetInstance<INewsService>();

                // Si es un tipo raíz
                if (articleType.Code == ArticleType.RootCode)
                {
                    e.Message = string.Format("{1} {0}.", articleType.Name.SingleString, HttpContext.GetGlobalResourceObject("Messages", "NotDeleteRootType"));
                    e.Cancel = true;
                    return;
                }

                // No permitimos borrar los tipos de noticas que tengan noticias
                var articles = from d in newsService.FindAllArticles()
                               where d.EntityType == articleType
                               select d;

                if (articles.Any())
                {
                    e.Message = string.Format("{1} {0} {2}.", articleType.Name.SingleString, HttpContext.GetGlobalResourceObject("Messages", "NotDeleteType"), HttpContext.GetGlobalResourceObject("Messages", "RelatedNews"));
                    e.Cancel = true;
                    return;
                }

                // Que tengan esquemas de metadatos
                if (articleType.Schemas.Count > 0)
                {
                    e.Message = string.Format("{1} {0} {2}.", articleType.Name.SingleString, HttpContext.GetGlobalResourceObject("Messages", "Type"), HttpContext.GetGlobalResourceObject("Messages", "NotDeletedSchemas"));
                    e.Cancel = true;
                    return;
                }

                if (!(HttpContext.Current.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner)))
                {
                    if (articleType.IsProtected)
                    {
                        e.Message = string.Format("{1} {0} {2}", articleType.Name.SingleString, HttpContext.GetGlobalResourceObject("Messages", "Type"), HttpContext.GetGlobalResourceObject("Messages", "NotDeletedProtectedType"));
                        e.Cancel = true;
                    }
                }

            }
        }

        internal void WebManagerService_DeletingWebPageTypeValidation(object sender, DeleteEventArgs e)
        {
            var webPageType = sender as WebPageType;

            if (webPageType != null)
            {
                var webManagerService = ServiceLocator.Current.GetInstance<IWebManagerService>();

                // Si es un tipo raíz
                if (webPageType.Code == WebPageType.RootCode)
                {
                    e.Message = string.Format("{1}{0}.", webPageType.Name.SingleString, HttpContext.GetGlobalResourceObject("Messages", "NotDeleteRootType"));
                    e.Cancel = true;
                    return;
                }

                //No permitimos borrar los tipos de páginas que tengan páginas web
                var webPages = from d in webManagerService.FindAllWebPage()
                               where d.EntityType == webPageType
                               select d;

                if (webPages.Count() > 0)
                {
                    e.Message = string.Format("{1} {0} {2}.", webPageType.Name.SingleString, HttpContext.GetGlobalResourceObject("Messages", "NotDeleteType"), HttpContext.GetGlobalResourceObject("Messages", "RelatedWebPages"));
                    e.Cancel = true;
                    return;
                }

                // Que tengan esquemas de metadatos
                if (webPageType.Schemas.Count > 0)
                {
                    e.Message = string.Format("{1} {0} {2}", webPageType.Name.SingleString, HttpContext.GetGlobalResourceObject("Messages", "Type"), HttpContext.GetGlobalResourceObject("Messages", "NotDeletedSchemas"));
                    e.Cancel = true;
                    return;
                }

                if (!(HttpContext.Current.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner)))
                {
                    if (webPageType.IsProtected)
                    {
                        e.Message = string.Format("{1} {0} {2}", webPageType.Name.SingleString, HttpContext.GetGlobalResourceObject("Messages", "Type"), HttpContext.GetGlobalResourceObject("Messages", "NotDeletedProtectedType"));
                        e.Cancel = true;
                    }
                }

            }
        }


    }
}
