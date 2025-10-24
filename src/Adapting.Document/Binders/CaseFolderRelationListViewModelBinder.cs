namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models;
    using Services;

    public class CaseFolderRelationListViewModelBinder: IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as CaseFolderRelationListViewModel ?? new CaseFolderRelationListViewModel();

            model.Item = string.IsNullOrEmpty(helper.BindText("caseFolderId")) ? helper.BindEntityByGuid("Id", x => DocumentService.GetCaseFolder(x)) : helper.BindEntityByGuidOrString("caseFolderId", x => DocumentService.GetCaseFolder(x), x => DocumentService.GetCaseFolder(x));
            
            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(CaseFolderRelationListViewModel));
        }
    }
}
