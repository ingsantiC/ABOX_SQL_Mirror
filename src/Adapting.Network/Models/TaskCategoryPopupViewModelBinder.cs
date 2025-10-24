namespace Adapting.Network.Models
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;

    public class TaskCategoryPopupViewModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as TaskCategoryPopupViewModel ?? new TaskCategoryPopupViewModel();

            model.SelectedIds = helper.BindText("selectedIds");

            model.PopupName = helper.BindText("popupName");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(TaskCategoryPopupViewModel));
        }
    }
}
