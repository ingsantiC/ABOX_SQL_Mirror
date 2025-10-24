namespace Adapting.News.Controllers
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Util;
    using Core.Contents;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using System;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Domain;
    using Models;
    using Services;
    using System.Linq;

    [ManagesEntity("WebPage")]
    [Area("News")]
    public class WebPageAnnexesController : CommonController<Annex, Guid, WebPageAnnexListViewModel, WebPageAnnexFormViewModel>
    {
        public IWebManagerService WebManagerService { get; set; }
        public IContentService ContentService { get; set; }
        public IRepositoryService RepositoryService { get; set; }

        public INewsSettings DocumentSettings { get; set; }

        protected override void OnList(WebPageAnnexListViewModel model)
        {
            UpdateModel(model);

            model.ListInfo.SetDefaults("DateModified", false);

            // Compruebo si tengo permiso para ver la página que contiene el listado de anexos
            if (!AuthorizationService.CheckStaticAccess(ContentPermissionType.View.ToString(), this.User, model.WebPage))
            {
                AuditService.RegisterAccessDenied(this.User, model.WebPage, this.Resource("messages,UnauthorizedContentAudit", this.User.Identity.Name));
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
            }

            if (model.WebPage != null)
            {
                model.Items = model.WebPage.Annexes;

                model.CanEditWebPage = AuthorizationService.CheckAccess(HttpContext.User, new[] { "WebPage_Edit" });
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

        protected override IList<RelatedActionsGroup> GetListRelatedActions(WebPageAnnexListViewModel model)
        {
            return WebPagesController.GetWebPageCommonOperations(this, model.WebPage, this.HttpContext.User.Identity.Name);
        }

        protected override Annex LoadItem(WebPageAnnexFormViewModel model)
        {
            return ContentService.GetAnnex(model.Id);
        }

        protected override void LoadFormModelData(WebPageAnnexFormViewModel model)
        {
            var webPageId = model.WebPage == null ? Request.Params["itemId"] : model.WebPage.Id.ToString();

            model.WebPage = webPageId.IsGuid() ? WebManagerService.GetWebPage(new Guid(webPageId)) : WebManagerService.GetWebPage(webPageId);

            if (NewsSettings.Current.SupportedNewsExtensions != null)
            {
                foreach (var ext in NewsSettings.Current.SupportedNewsExtensions)
                {
                    model.SupportedExtensions += ext + ", ";
                }
            }

            model.MaxFileSize = (GlobalSettings.Current.MaxFileSize / 1024) / 1024; // convertimos a MB

            // Idiomas disponibles
            var cultures = new List<CultureInfo>();

            foreach (string culture in GlobalSettings.Current.AvailableCultures)
            {
                cultures.Add(new CultureInfo(culture));
            }

            cultures.OrderBy(lc => lc.Name.Length).ThenBy(lc => lc.DisplayName);

            model.AvailableLanguages = new SelectList(cultures, "IetfLanguageTag", "DisplayName", model.WebPage.Language ?? CultureInfo.CurrentCulture.IetfLanguageTag);

            model.RigthTabsActions = this.GetFormRightTabs(model);
            model.LeftTabsActions = this.GetFormLeftTabs(model);
        }

        protected override void OnNew(WebPageAnnexFormViewModel model)
        {
            model.UploadFileForm = new UploadFileFormViewModel();

            GetPageInfo(model);
        }

        protected override void OnEdit(WebPageAnnexFormViewModel model)
        {
        }

        protected override void OnSave(WebPageAnnexFormViewModel model, Annex item)
        {
            if (model.UploadFileForm != null)
            {
                if (model.UploadFileForm.File != null)
                {
                    var stream =
                        RepositoryService.GetRepository(FileRepository.TempRepository).GetContent(
                            model.UploadFileForm.File.Path);    

                    RepositoryService.GetRepository(NewsModule.WebPageRepository).SaveContent(stream, item);

                    item.MimeType = model.UploadFileForm.File.MimeType;
                    item.Size = stream.Length;

                    if (string.IsNullOrEmpty(item.Name))
                    {
                        item.Name = model.UploadFileForm.File.Name;
                    }

                    stream.Close();

                    RepositoryService.GetRepository(NewsModule.WebPageRepository).RemoveContent(
                        model.UploadFileForm.File.Path);
                    ContentService.DeleteFile(model.UploadFileForm.File);

                }
            }

            if (item != null)
            {
                item.RepositoryName = NewsModule.WebPageRepository;

                if (model.IsNew())
                {
                    // Asociamos el archivo a la noticia
                    model.WebPage.AddChildren(item);

                    ContentService.SaveFile(item, true);
                }
                else
                {
                    ContentService.UpdateFile(item);
                }

                WebManagerService.SaveWebPage(model.WebPage, true);
            }

            var route = new RouteValueDictionary {{"itemId", model.WebPage.Code}};

            model.WebPage.DateModified = DateTime.Now.ToUniversalTime();

            model.ActionToRedirect = Url.Action("List", "WebPageAnnexes", route);
        }

        protected override void OnDelete(WebPageAnnexFormViewModel model, Annex item)
        {
            model.WebPage.DateModified = DateTime.Now.ToUniversalTime();

            RepositoryService.GetRepository(NewsModule.WebPageRepository).RemoveContent(item.Path);

            this.ContentService.DeleteFile(item);
        }

        protected override void OnShow(WebPageAnnexFormViewModel model)
        {

        }

        protected override IList<ListAction> GetFormActions(WebPageAnnexFormViewModel model)
        {
            var route = new { Id = model.Item.Id, itemId = model.WebPageCode };

            return new List<ListAction>
                       {
                           new ListAction("Edit", this.Resource("Core, Edit"), route),
                           new ListAction("Delete",
                                          this.Resource("Core, Delete"),
                                          this.Resource("Core, AlertDelete"),
                                          route)
                       };
        }

        protected override ListAction GetCancelAction(WebPageAnnexFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"), new { controller = "WebPages" });
        }

        protected override IList<RelatedAction> GetListRightTabs(WebPageAnnexListViewModel model)
        {
            return WebPagesController.GetWebPageFormRightTabs(this, model.WebPage, WebPageTabs.Annexes, AuthorizationService);
        }

        protected override IList<RelatedAction> GetFormRightTabs(WebPageAnnexFormViewModel model)
        {
            return WebPagesController.GetWebPageFormRightTabs(this, model.WebPage, WebPageTabs.Annexes, AuthorizationService);
        }

        protected override IList<RelatedAction> GetListLeftTabs(WebPageAnnexListViewModel model)
        {
            return GetLeftTabs(model.WebPage);
        }

        protected override IList<RelatedAction> GetFormLeftTabs(WebPageAnnexFormViewModel model)
        {
            return GetLeftTabs(model.WebPage);
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(WebPageAnnexFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        private IList<RelatedAction> GetLeftTabs(WebPage webPage)
        {
            var relatedActions = new List<RelatedAction>
                                     {
                                         new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","WebPages",new {Id=webPage.Code}), new {},string.Empty)
                                     };


            if (CustomFieldService.SomeSchemaAvailable(webPage.EntityType))
            {
                relatedActions.Add(new RelatedAction(this.Resource("Core, Metadatas"), this.Url.Action("Show","WebPages",new {Id=webPage.Code, selectedTab="tabMetadata"}), new {},string.Empty)
                                                     );
            }


            var seoaction = new RelatedAction(this.Resource("Core, Seo"), this.Url.Action("Show", "WebPages",
                                                                  new
                                                                  {
                                                                      Id = webPage.Code,
                                                                      SelectedTab =
                                                                  "tabSeoData"
                                                                  }), string.Empty);


            relatedActions.Add(seoaction);


            return relatedActions;
        }

        protected override bool OnMultipleDelete(WebPageAnnexListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    RepositoryService.GetRepository(NewsModule.WebPageRepository).RemoveContent(item.Path);

                    this.ContentService.DeleteFile(item);
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }



        protected override PageInfo GetListPageInfo(WebPageAnnexListViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("News, WebPages") + ", " + this.Resource("Core, Show") + " " + model.WebPage.Title.SingleString,
                Crumbs = new List<ListAction>
                                        {
                                            new ListAction(this.Resource("News, WebPages"), "List",
                                                           new {Controller = "WebPages",Id=model.WebPage.Parent.Id})
                                        }
            };
        }

        protected override PageInfo GetPageInfo(WebPageAnnexFormViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("News, WebPage") + "," + this.Resource("Core, Show") + model.WebPage.Title.SingleString,
                Crumbs = new List<ListAction>
                                        {
                                            new ListAction(this.Resource("News, WebPages"), "List",
                                                           new {Controller = "WebPages", Id = model.WebPage.Parent.Id})
                                        }
            };
        }
    }
}
