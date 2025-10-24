namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models;

    public class KeywordPopupViewModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as KeywordPopupViewModel ?? new KeywordPopupViewModel();

            model.SelectedIds = helper.BindText("selectedIds");

            model.EntityTypeFilter = helper.BindBool("entityTypeFilter");

            model.EntityTypeFilterCode = helper.BindText("entityTypeFilterCode");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(KeywordPopupViewModel));
        }
    }
}
