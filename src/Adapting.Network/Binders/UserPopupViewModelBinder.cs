namespace Adapting.Network.Binders
{
    using System;
    using Core.Web.Binding;
    using System.Web.Mvc;
    using Models.Membership;

    public class UserPopupViewModelBinder: IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as UserPopupViewModel ?? new UserPopupViewModel();

            model.SelectedIds = helper.BindText("selectedIds");

            model.SingleResult = helper.BindBool("singleResult");
            model.LabelName = helper.BindText("labelName");

            if (string.IsNullOrEmpty(model.LabelName))
            {
                //Para no romper los popups que no pasaban este parámetro
                model.LabelName = "hUsers";
            }
            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(UserPopupViewModel));
        }
    }
}
