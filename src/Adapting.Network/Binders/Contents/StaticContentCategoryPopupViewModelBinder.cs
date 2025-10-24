namespace Adapting.Network.Binders.Contents
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models.Contents;

    public class StaticContentCategoryPopupViewModelBinder: IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as StaticContentCategoryPopupViewModel ?? new StaticContentCategoryPopupViewModel();

            model.SelectedIds = helper.BindText("selectedIds");

            model.PopupName = helper.BindText("popupName");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(StaticContentCategoryPopupViewModel));
        }
    }
}
