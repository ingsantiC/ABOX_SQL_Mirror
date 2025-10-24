namespace Adapting.News.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Core.Workflow;
    using Domain;
    using Models;
    using Services;
    using Core.Template;

    public class WebPageTypeFormViewModelBinder : IFilteredModelBinder
    {
        public IWebManagerService WebManagerService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public ITemplateService TemplateService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as WebPageTypeFormViewModel ?? new WebPageTypeFormViewModel();

            model.Item = new WebPageType();

            model.Id = helper.BindGuid("id");

            model.Item.Code = helper.BindText("code");

            model.Item.Name = helper.BindCultureString("name");

            model.Item.IsProtected = helper.BindBool("isProtected");

            model.Item.Description = helper.BindText("description");

            var workflowOption = helper.BindText("workflowOption");

            helper.AssignWorkflow(workflowOption, model.Item, WorkflowService);

            model.TemplateMode = helper.BindEnum<TemplateMode>("templateOption");

            switch (model.TemplateMode)
            {
                case TemplateMode.InheritTemplate:
                    model.Item.NoInheritTemplate = false;
                    break;
                case TemplateMode.OwnTemplate:
                    model.Item.NoInheritTemplate = true;
                    model.Item.Template = helper.BindEntityByGuid("template", x => TemplateService.GetTemplate(x));
                    break;
            }          

            model.Item.IsLocked = helper.BindBool("isLocked");

            var file = controllerContext.HttpContext.Request.Files["image"];

            if (file != null && file.ContentLength > 0)
            {
                model.Image = file;
            }

            model.ActionToRedirect = helper.BindText("actionToRedirect");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(WebPageTypeFormViewModel));
        }
    }
}
