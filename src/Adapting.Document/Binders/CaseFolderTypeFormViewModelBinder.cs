namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Core.Workflow;    
    using Domain;
    using Models;
    using Services;

    public class CaseFolderTypeFormViewModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }
        public IWorkflowService WorkflowService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as CaseFolderTypeFormViewModel ?? new CaseFolderTypeFormViewModel();

            model.Item = new CaseFolderType();

            model.Id = helper.BindGuid("Id");

            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("Id") == "undefined" ? string.Empty : helper.BindText("Id");
            }

            model.NewMode = helper.BindBool("newMode");

            model.MultipleTransition = helper.BindBool("multipleTransition");

            model.Item.Code = helper.BindText("code");

            model.Item.Name = helper.BindCultureString("name");

            model.Item.IsProtected = helper.BindBool("isProtected");

            model.Item.OrderChildrenByDate = helper.BindBool("orderChildrenByDate");

            model.Item.Description = helper.BindText("description");

            model.Item.IsLocked = helper.BindBool("isLocked");

            model.Item.IsStorageType = helper.BindBool("isStorageType");

            model.Item.AreHoldersBeforeDocuments = helper.BindBool("areHoldersBeforeDocuments");

            model.HasNotLinkedCaseFolderTypes = helper.BindBool("hasExcludedCaseFolderTypes");

            model.Item.Parent = helper.BindEntityByGuid("hcaseFolderTypeId", x => DocumentService.GetCaseFolderType(x));

            model.Item.DefaultFolder = helper.BindEntityByGuid("hFolderId", x => DocumentService.GetFolder(x));

            var workflowOption = helper.BindText("workflowOption");

            helper.AssignWorkflow(workflowOption, model.Item, WorkflowService);

            var smallFilledCaseFolderImage = controllerContext.HttpContext.Request.Files["smallFilledCaseFolderImage"];

            if (smallFilledCaseFolderImage != null && smallFilledCaseFolderImage.ContentLength > 0)
            {
                model.SmallFilledCaseFolderImage = smallFilledCaseFolderImage;
            }

            var largeFilledCaseFolderImage = controllerContext.HttpContext.Request.Files["largeFilledCaseFolderImage"];

            if (largeFilledCaseFolderImage != null && largeFilledCaseFolderImage.ContentLength > 0)
            {
                model.LargeFilledCaseFolderImage = largeFilledCaseFolderImage;
            }

            var smallEmptyCaseFolderImage = controllerContext.HttpContext.Request.Files["smallEmptyCaseFolderImage"];

            if (smallEmptyCaseFolderImage != null && smallEmptyCaseFolderImage.ContentLength > 0)
            {
                model.SmallEmptyCaseFolderImage = smallEmptyCaseFolderImage;
            }

            var largeEmptyCaseFolderImage = controllerContext.HttpContext.Request.Files["largeEmptyCaseFolderImage"];

            if (largeEmptyCaseFolderImage != null && largeEmptyCaseFolderImage.ContentLength > 0)
            {
                model.LargeEmptyCaseFolderImage = largeEmptyCaseFolderImage;
            }

            model.RootCaseFolderType = DocumentService.GetCaseFolderType(CaseFolderType.RootCode);
            
            model.SelectedItem = helper.BindEntityByGuid("selectedId", x => DocumentService.GetCaseFolderType(x));

            model.ActionToRedirect = helper.BindText("actionToRedirect");


            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(CaseFolderTypeFormViewModel));
        }
    }
}
