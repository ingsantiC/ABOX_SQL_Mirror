namespace Adapting.News.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Web;
    using System.Web.Mvc;
    using Common.Util;
    using Core.Contents;
    using Core.Metadata;
    using Core.Portal;
    using Core.Template;
    using Core.Web.Binding;
    using Core.Web.Controllers;
    using Core.Web.Helpers;
    using Core.Workflow;
    using Domain;
    using Models;
    using Services;

    public class WebPageFormViewModelBinder : IFilteredModelBinder
    {
        public ITemplateService TemplateService { get; set; }
        public IWebManagerService WebManagerService { get; set; }
        public ICustomFieldService CustomFieldService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public ICategoryService CategoryService { get; set; }
        public ISiteService SiteService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as WebPageFormViewModel ?? new WebPageFormViewModel();

            model.Id = helper.BindGuid("id");

            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("id") == "undefined" ? string.Empty : helper.BindText("id");
            }

            model.Item = new WebPage { Name = helper.BindText("Name"), Code = helper.BindText("Code") };

            model.Item.Code = model.Item.Code.ConvertToAlias();

            model.Item.Body = helper.BindCultureString("Body");

            model.Item.Title = helper.BindCultureString("Title");

            model.Item.EntityType = helper.BindEntityByGuid("webPageType", x => WebManagerService.GetWebPageType(x)) ??
                                    WebManagerService.SetDefaultWebPageType();

            model.Item.Category = helper.BindEntityByGuid("category", x => CategoryService.GetCategory(x));

            if (model.Item.EntityType != null)
            {
                CustomFieldHelper.BindCustomFields(model.Item, (CommonController)controllerContext.Controller, model.Files, this.CustomFieldService);
            }

            model.Item.WorkflowState = helper.BindText("state");
            model.Item.WorkflowStateDate = DateTime.Now.ToUniversalTime();
            
            model.Preview = helper.BindBool("Preview");
            model.SiteView = helper.BindEntityById("siteView", x=> SiteService.GetSiteView(x));

            // Recoge el banner
            try
            {
                HttpPostedFileBase file = controllerContext.HttpContext.Request.Files["banner"];

                if (file != null && file.ContentLength > 0)
                {
                    model.Banner = file;
                }
            }
            catch (KeyNotFoundException)
            {
                // No hacemos nada, no esta la foto
            }


            CustomFieldHelper.BindSeoFields(model.Item, bindingContext);

            CustomFieldHelper.BindFriendlyUrl(model.Item, bindingContext);

            model.ActionToRedirect = helper.BindText("actionToRedirect");

            model.SelectedTab = helper.BindText("selectedTab");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(WebPageFormViewModel));
        }
    }

}