namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Template;
    using Core.Workflow;
    using Core.Web.Binding;
    using Domain;
    using Models;
    using Services;

    public class DocumentTypeFormViewModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public ITemplateService TemplateService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(DocumentTypeFormViewModel));
        }
        
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as DocumentTypeFormViewModel ?? new DocumentTypeFormViewModel();

            model.Item = new DocumentType();

            model.Id = helper.BindGuid("id");

            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("id") == "undefined" ? string.Empty : helper.BindText("id");
            }

            model.NewMode = helper.BindBool("newMode");

            model.ModeType = helper.BindText("modeType");

            model.MultipleTransition = helper.BindBool("multipleTransition");

            model.HasNotLinkedDocumentTypes = helper.BindBool("hasNotLinkedDocumentTypes");

            model.Item.Code = helper.BindText("code");

            model.Item.Name = helper.BindCultureString("name");

            model.Item.Versionable = helper.BindBool("versionable");

            model.Item.Description = helper.BindText("description");

            model.Item.IsLocked = helper.BindBool("isLocked");

            model.Item.Record = helper.BindBool("record");

            model.Item.IsProtected = helper.BindBool("isProtected");

            model.Item.OnlyForms = helper.BindBool("onlyForms");

            model.Item.Class = DocumentService.GetClass(helper.BindGuid("Class"));

            if (!string.IsNullOrEmpty(controllerContext.HttpContext.Request["hDocumentTypeId"]))
            {
                model.Item.Parent = DocumentService.GetDocumentType(new Guid(controllerContext.HttpContext.Request["hDocumentTypeId"]));
            }
            
            if (!string.IsNullOrEmpty(controllerContext.HttpContext.Request["hFolderId"]))
            {
                model.Item.DefaultFolder = DocumentService.GetFolder(new Guid(controllerContext.HttpContext.Request["hFolderId"]));
            }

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

            var file = controllerContext.HttpContext.Request.Files["image"];

            if (file != null && file.ContentLength > 0)
            {
                model.Image = file;
            }

            if (!string.IsNullOrEmpty(controllerContext.HttpContext.Request["selectedId"]))
            {
                model.SelectedItem = DocumentService.GetDocumentType(new Guid(controllerContext.HttpContext.Request["selectedId"]));
            }

            model.RootDocumentType = DocumentService.GetDocumentType(DocumentType.RootCode);

            model.ActionToRedirect = helper.BindText("actionToRedirect");


            return model;
        }
    }
}