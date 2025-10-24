namespace Adapting.News.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Util;
    using Core.Contents;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Domain;
    using Models;
    using Services;

    [ManagesEntity("Article")]
    [Area("News")]
    public class ArticleAnnexesController : CommonController<Annex, Guid, ArticleAnnexListViewModel, ArticleAnnexFormViewModel>
    {
        public INewsService NewsService { get; set; }
        public IContentService ContentService { get; set; }
        public IRepositoryService RepositoryService { get; set; }

        public INewsSettings DocumentSettings { get; set; }

        protected override void OnList(ArticleAnnexListViewModel model)
        {
            UpdateModel(model);

            model.ListInfo.SetDefaults("DateModified", false);
            
            // Compruebo si tengo permiso para ver la noticia que contiene el listado de anexos
            if (!AuthorizationService.CheckStaticAccess(ContentPermissionType.View.ToString(), this.User, model.Article))
            {
                AuditService.RegisterAccessDenied(this.User, model.Article, this.Resource("messages,UnauthorizedContentAudit", this.User.Identity.Name));
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
            }

            if (model.Article != null)
            {
                model.Items = model.Article.Annexes;

                model.CanEditArticle = AuthorizationService.CheckAccess(HttpContext.User, new[] { "Article_Edit" });
            }


            if (model.TransitionInfo != null && model.TransitionInfo.GuardFails)
            {
                TempData[MessageType.Info] = model.TransitionInfo.GuardFailMessage;
            }
        }
        

        protected override IViewFilter<Annex> BindFilter()
        {
            return null;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {                           
                           new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"))
                       };
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(ArticleAnnexListViewModel model)
        {
            return ArticlesController.GetArticlesCommonOperations(this, model.Article, this.HttpContext.User.Identity.Name);
        }

        protected override Annex LoadItem(ArticleAnnexFormViewModel model)
        {
            return ContentService.GetAnnex(model.Id);
        }

        protected override void LoadFormModelData(ArticleAnnexFormViewModel model)
        {
            var articleId = model.Article == null ? Request.Params["itemId"] : model.Article.Id.ToString();

            model.Article = articleId.IsGuid() ? NewsService.GetArticle(new Guid(articleId)) : NewsService.GetArticle(articleId);

            if (NewsSettings.Current.SupportedNewsExtensions != null)
            {
                foreach (var ext in NewsSettings.Current.SupportedNewsExtensions)
                {
                    model.SupportedExtensions += ext + ", ";
                }
            }

            model.MaxFileSize = (GlobalSettings.Current.MaxFileSize / 1024) / 1024; // convertimos a MB

            // Idiomas disponibles
            var cultures = GlobalSettings.Current.AvailableCultures.Select(culture => new CultureInfo(culture)).ToList();

            cultures.OrderBy(lc => lc.Name.Length).ThenBy(lc => lc.DisplayName);

            model.AvailableLanguages = new SelectList(cultures, "IetfLanguageTag", "DisplayName", model.Article.Language ?? CultureInfo.CurrentCulture.IetfLanguageTag);

            model.RigthTabsActions = this.GetFormRightTabs(model);
            model.LeftTabsActions = this.GetFormLeftTabs(model);
        }

        protected override void OnNew(ArticleAnnexFormViewModel model)
        {
            model.UploadFileForm = new UploadFileFormViewModel();

            GetPageInfo(model);
        }

        protected override void OnEdit(ArticleAnnexFormViewModel model)
        {
        }

        protected override void OnSave(ArticleAnnexFormViewModel model, Annex item)
        {
            if (model.UploadFileForm != null)
            {
                if (model.UploadFileForm.File != null)
                {
                    var stream =
                        RepositoryService.GetRepository(FileRepository.TempRepository).GetContent(
                            model.UploadFileForm.File.Path);

                    RepositoryService.GetRepository(NewsModule.NewsRepository).SaveContent(stream, item);

                    item.MimeType = model.UploadFileForm.File.MimeType;
                    item.Size = stream.Length;

                    if (string.IsNullOrEmpty(item.Name))
                    {
                        item.Name = model.UploadFileForm.File.Name;
                    }

                    stream.Close();

                    RepositoryService.GetRepository(NewsModule.NewsRepository).RemoveContent(
                        model.UploadFileForm.File.Path);
                    ContentService.DeleteFile(model.UploadFileForm.File);

                }
            }

           if (item != null)
            {
                item.RepositoryName = NewsModule.NewsRepository;

                if (model.IsNew())
                {
                    // Asociamos el archivo a la noticia
                    model.Article.AddChildren(item);

                    ContentService.SaveFile(item, true);
                }
                else
                {
                    ContentService.UpdateFile(item);
                }

                NewsService.SaveArticle(model.Article,false);
            }

            var route = new RouteValueDictionary {{"itemId", model.Article.Code}};

            model.Article.DateModified = DateTime.Now.ToUniversalTime();
            
            model.ActionToRedirect = Url.Action("List", "ArticleAnnexes", route);
        }

        protected override void OnDelete(ArticleAnnexFormViewModel model, Annex item)
        {
            model.Article.DateModified = DateTime.Now.ToUniversalTime();

            RepositoryService.GetRepository(NewsModule.NewsRepository).RemoveContent(item.Path);

            this.ContentService.DeleteFile(item);
        }

        protected override void OnShow(ArticleAnnexFormViewModel model)
        {

        }

        protected override IList<ListAction> GetFormActions(ArticleAnnexFormViewModel model)
        {
            var route = new {Id = model.Item.Id, itemId = model.ArticleCode};
                            
            return new List<ListAction>
                       {
                           new ListAction("Edit", this.Resource("Core, Edit"), route),
                           new ListAction("Delete",
                                          this.Resource("Core, Delete"),
                                          this.Resource("Core, AlertDelete"),
                                          route)
                       };
        }

        protected override ListAction GetCancelAction(ArticleAnnexFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"), new { controller = "Articles" });
        }

        protected override IList<RelatedAction> GetListRightTabs(ArticleAnnexListViewModel model)
        {
            return ArticlesController.GetArticleFormRightTabs(this, model.Article, ArticleTabs.Annexes, AuthorizationService);
        }

        protected override IList<RelatedAction> GetFormRightTabs(ArticleAnnexFormViewModel model)
        {
            return ArticlesController.GetArticleFormRightTabs(this, model.Article, ArticleTabs.Annexes, AuthorizationService);
        }

        protected override IList<RelatedAction> GetListLeftTabs(ArticleAnnexListViewModel model)
        {
            return GetLeftTabs(model.Article);
        }

        protected override IList<RelatedAction> GetFormLeftTabs(ArticleAnnexFormViewModel model)
        {
            return GetLeftTabs(model.Article);
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(ArticleAnnexFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        private IList<RelatedAction> GetLeftTabs(Article article)
        {
            var relatedActions = new List<RelatedAction>
                                     {
                                         new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Articles",new {id=article.Code}),string.Empty)                  
                                     };


            if (CustomFieldService.SomeSchemaAvailable(article.EntityType))
            {
                relatedActions.Add(new RelatedAction(this.Resource("Core, Metadatas"), this.Url.Action("Show","Articles",new {id=article.Code, selectedTab="tabMetadata"}), new {},string.Empty)                  
                                                     );
            }

            var seoaction = new RelatedAction(this.Resource("Core, Seo"), this.Url.Action("Show", "Articles",
                                                                              new
                                                                              {
                                                                                  Id =article.Code,
                                                                                  SelectedTab =
                                                                              "tabSeoData"
                                                                              }), string.Empty);


            relatedActions.Add(seoaction);

            return relatedActions;
        }

        protected override bool OnMultipleDelete(ArticleAnnexListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    if (item != null)
                    {
                        RepositoryService.GetRepository(NewsModule.NewsRepository).RemoveContent(item.Path);

                        this.ContentService.DeleteFile(item);
                    }
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }



        protected override PageInfo GetListPageInfo(ArticleAnnexListViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("News, Article") + ", " + this.Resource("Core, Show") + " " + model.Article.Title.SingleString,
                Crumbs = new List<ListAction>
                                        {
                                            new ListAction(this.Resource("News, Articles"), "List",
                                                           new {Controller = "Articles",Id=model.Article.Parent.Id})
                                        }
            };
        }

        protected override PageInfo GetPageInfo(ArticleAnnexFormViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("News, Article") + "," + this.Resource("Core, Show") + model.Article.Title.SingleString,
                Crumbs = new List<ListAction>
                                        {
                                            new ListAction(this.Resource("News, Articles"), "List",
                                                           new {Controller = "Articles", Id = model.Article.Parent.Id})
                                        }
            };
        }
    }
}
