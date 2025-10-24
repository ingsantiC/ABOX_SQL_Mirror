namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models.Membership;

    public class RolePopupViewModelBinder: IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as RolePopupViewModel ?? new RolePopupViewModel();

            model.SelectedIds = helper.BindText("selectedIds");
            model.LabelName = helper.BindText("labelName");

            model.SingleResult = helper.BindBool("singleResult");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(RolePopupViewModel));
        }
    }
}
