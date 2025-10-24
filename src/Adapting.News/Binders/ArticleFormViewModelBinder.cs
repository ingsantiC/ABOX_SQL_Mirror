namespace Adapting.News.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Web;
    using System.Web.Mvc;
    using Common.Util;
    using Core.Contents;
    using Core.Metadata;
    using Core.Portal;
    using Core.Web.Binding;
    using Core.Web.Controllers;
    using Core.Web.Helpers;
    using Core.Workflow;
    using Domain;
    using Models;
    using Services;

    public class ArticleFormViewModelBinder : IFilteredModelBinder
    {
        public INewsService NewsService { get; set; }
        public ICategoryService CategoryService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public ICustomFieldService CustomFieldService { get; set; }
        public ISiteService SiteService { get; set; }


        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as ArticleFormViewModel ?? new ArticleFormViewModel();

            model.Item = new Article();

            model.Id = helper.BindGuid("id");

            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("id") == "undefined" ? string.Empty : helper.BindText("id");
            }

            if (model.Item.EntityType == null)
            {
                model.Item.EntityType = NewsService.SetDefaultArticleType();
            }                        

            model.Item.ExpirationDate = helper.BindNullableDateTime("expirationDate");
            model.Item.PublishDate = helper.BindNullableDateTime("publishDate");

            model.Item.Title = helper.BindCultureString("title");
            model.Item.Summary = helper.BindCultureString("summary");

            model.Item.Body = helper.BindCultureString("body");
            model.Item.Code = helper.BindText("code");
            model.Item.Code = model.Item.Code.ConvertToAlias();

            model.Item.Category = helper.BindEntityByGuid("category", x => CategoryService.GetCategory(x)); ;

            if (model.Item.EntityType != null)
            {
                CustomFieldHelper.BindCustomFields(model.Item, (CommonController)controllerContext.Controller, model.Files, this.CustomFieldService);                
            }

            model.Item.EntityType = helper.BindEntityByGuid("articleType", x => NewsService.GetArticleType(x));

            model.Item.WorkflowState = helper.BindText("state");
            model.Item.WorkflowStateDate = DateTime.Now.ToUniversalTime();

            model.Preview = helper.BindBool("Preview");
            model.SiteView = helper.BindEntityById("siteView", x => SiteService.GetSiteView(x));

            // Recoge la foto
            try
            {
                HttpPostedFileBase file = controllerContext.HttpContext.Request.Files["image"];

                if (file != null && file.ContentLength > 0)
                {
                    model.Image = file;
                }
            }
            catch (KeyNotFoundException)
            {
                // No hacemos nada, no esta la foto
            }

            // Combo de estados
            var states = new Dictionary<string, string> { { "all", "Todos" }, { "pendingPublication", "Pte. Publicación" }, { "published", "Publicado" }, { "archived", "Archivado" } };

            model.States = new SelectList(states, "key", "value", "published");

            CustomFieldHelper.BindSeoFields(model.Item, bindingContext);
            CustomFieldHelper.BindFriendlyUrl(model.Item, bindingContext);

            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ArticleFormViewModel));
        }
    }
}
