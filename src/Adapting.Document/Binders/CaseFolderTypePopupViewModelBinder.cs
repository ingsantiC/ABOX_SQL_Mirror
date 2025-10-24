namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Web.Binding;
    using Adapting.Document.Models;

    public class CaseFolderTypePopupViewModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as CaseFolderTypePopupViewModel ?? new CaseFolderTypePopupViewModel();

            model.SelectedIds = helper.BindText("selectedIds");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(CaseFolderTypePopupViewModel));
        }
    }
}
