namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Web.Binding;
    using Adapting.Core.Workflow;
    using Adapting.Document.Domain;
    using Adapting.Document.Models;
    using Adapting.Document.Services;

    public class FolderTypeFormViewModelBinder: IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }
        public IWorkflowService WorkflowService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as FolderTypeFormViewModel ?? new FolderTypeFormViewModel();

            model.Item = new FolderType();

            model.Id = helper.BindGuid("id");

            model.Item.Code = helper.BindText("code");

            model.Item.Name = helper.BindCultureString("name");

            model.Item.IsProtected = helper.BindBool("isProtected");

            model.Item.OrderChildrenByDate = helper.BindBool("orderChildrenByDate");

            model.Item.Description = helper.BindText("description");

            model.Item.Workflow = helper.BindEntityByGuid("workflow", x => WorkflowService.GetWorkflow(x));

            model.ActionToRedirect = helper.BindText("actionToRedirect");

            var smallFilledFolderImage = controllerContext.HttpContext.Request.Files["smallFilledFolderImage"];

            if (smallFilledFolderImage != null && smallFilledFolderImage.ContentLength > 0)
            {
                model.SmallFilledFolderImage = smallFilledFolderImage;
            }

            var largeFilledFolderImage = controllerContext.HttpContext.Request.Files["largeFilledFolderImage"];

            if (largeFilledFolderImage != null && largeFilledFolderImage.ContentLength > 0)
            {
                model.LargeFilledFolderImage = largeFilledFolderImage;
            }

            var smallEmptyFolderImage = controllerContext.HttpContext.Request.Files["smallEmptyFolderImage"];

            if (smallEmptyFolderImage != null && smallEmptyFolderImage.ContentLength > 0)
            {
                model.SmallEmptyFolderImage = smallEmptyFolderImage;
            }

            var largeEmptyFolderImage = controllerContext.HttpContext.Request.Files["largeEmptyFolderImage"];

            if (largeEmptyFolderImage != null && largeEmptyFolderImage.ContentLength > 0)
            {
                model.LargeEmptyFolderImage = largeEmptyFolderImage;
            }

            model.Item.FolderAutomatismDocuments= helper.BindBool("automatismDocuments");

            model.Item.FolderAutomatismCasefolders = helper.BindBool("automatismCasefolders");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(FolderTypeFormViewModel));
        }
    }
}
