namespace Adapting.News.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Template;
    using Core.Web.Binding;
    using Core.Workflow;
    using Domain;
    using Models;
    using Services;

    public class ArticleTypeFormViewModelBinder : IFilteredModelBinder
    {
        public IWorkflowService WorkflowService { get; set; }
        public INewsService UserService { get; set; }
        public ITemplateService TemplateService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as ArticleTypeFormViewModel ?? new ArticleTypeFormViewModel();

            model.Item = new ArticleType();

            model.Id = helper.BindGuid("id");

            model.ActionToRedirect = helper.BindText("actionToRedirect");

            model.Item.Code = helper.BindText("code");

            model.Item.Description = helper.BindText("description");
            
            model.Item.IsProtected = helper.BindText("isProtected") == "yes";

            var file = controllerContext.HttpContext.Request.Files["image"];

            if (file != null && file.ContentLength > 0)
            {
                model.Image = file;
            }
            
            model.Item.Name = helper.BindCultureString("name");

            model.Item.IsLocked = helper.BindBool("isLocked");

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

            model.MailingSummaryTemplateMode = helper.BindEnum<TemplateMode>("mailingSummaryTemplateOption");

            switch (model.MailingSummaryTemplateMode)
            {
                case TemplateMode.InheritTemplate:
                    model.Item.NoInheritMailingSummaryTemplate = false;
                    break;
                case TemplateMode.OwnTemplate:
                    model.Item.NoInheritMailingSummaryTemplate = true;
                    model.Item.MailingSummaryTemplate = helper.BindEntityByGuid("mailingSummaryTemplate", x => TemplateService.GetTemplate(x));
                    break;
            }

            model.ListSummaryTemplateMode = helper.BindEnum<TemplateMode>("listSummaryTemplateOption");

            switch (model.ListSummaryTemplateMode)
            {
                case TemplateMode.InheritTemplate:
                    model.Item.NoInheritListSummaryTemplate = false;
                    break;
                case TemplateMode.OwnTemplate:
                    model.Item.NoInheritListSummaryTemplate = true;
                    model.Item.ListSummaryTemplate = helper.BindEntityByGuid("listSummaryTemplate", x => TemplateService.GetTemplate(x));
                    break;
            }      

            model.ActionToRedirect = helper.BindText("actionToRedirect");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ArticleTypeFormViewModel));
        }
    }
}
