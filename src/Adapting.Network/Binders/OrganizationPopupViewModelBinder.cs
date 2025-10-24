namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models.Membership;

    public class OrganizationPopupViewModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as OrganizationPopupViewModel ?? new OrganizationPopupViewModel();

            model.SelectedIds = helper.BindText("selectedIds");
            model.LabelName = helper.BindText("labelName");

            if (string.IsNullOrEmpty(model.LabelName))
            {
                model.LabelName = "hOrganizations";
            }

            model.SingleResult = helper.BindBool("singleResult");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(OrganizationPopupViewModel));
        }
    }
}
