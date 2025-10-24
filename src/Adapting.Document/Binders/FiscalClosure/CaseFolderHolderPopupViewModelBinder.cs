using Adapting.Document.Models;
using Adapting.Document.Services;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Document.Binders.FiscalClosure
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;

    public class CaseFolderHolderPopupViewModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as CaseFolderHolderPopupViewModel ?? new CaseFolderHolderPopupViewModel();
            var documentReferenceId=helper.BindGuid("documentReference");
            model.DocumentReference = documentService.GetDocument(documentReferenceId);
            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(CaseFolderHolderPopupViewModel));
        }
    }
}
