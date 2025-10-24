namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models;
    using Services;

    public class CaseFolderWorkflowFormViewModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as CaseFolderWorkflowFormViewModel ?? new CaseFolderWorkflowFormViewModel();

            model.Id = helper.BindGuid("id");

            if (model.Id == Guid.Empty)
            {
                model.CaseFolderCode = helper.BindText("id");
                model.Item = DocumentService.GetCaseFolder(model.CaseFolderCode);
            }
            else
            {
                model.Item = DocumentService.GetCaseFolder(model.Id);
            }

           
            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(CaseFolderWorkflowFormViewModel));            
        }
    }
}
