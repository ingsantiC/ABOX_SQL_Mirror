namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models.Membership;

    public class UserTypePopupViewModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as UserTypePopupViewModel ?? new UserTypePopupViewModel();

            model.SelectedIds = helper.BindText("selectedIds");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (UserTypePopupViewModel));
        }
    }
}
