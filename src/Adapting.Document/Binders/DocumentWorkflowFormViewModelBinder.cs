namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models;
    using Services;

    public class DocumentWorkflowFormViewModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as DocumentWorkflowFormViewModel ?? new DocumentWorkflowFormViewModel();

            model.Id = helper.BindGuid("id");

            if (model.Id == Guid.Empty)
            {
                model.DocumentCode = helper.BindText("id");
                model.Item = DocumentService.GetDocument(model.DocumentCode);
            }
            else
            {
                model.Item = DocumentService.GetDocument(model.Id);
            }

            model.DocumentVersion = helper.BindText("version");
            
            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(DocumentWorkflowFormViewModel));
        }
    }
}
