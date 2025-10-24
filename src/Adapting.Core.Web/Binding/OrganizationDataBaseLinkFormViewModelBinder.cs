namespace Adapting.Core.Web.Binding
{
    using Models;
    using System;
    using System.Web.Mvc;

    public class OrganizationDataBaseLinkFormViewModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var model = bindingContext.Model as OrganizationDataBaseLinkFormViewModel ?? new OrganizationDataBaseLinkFormViewModel();

            var helper = new ModelBindingHelper(bindingContext);

            var fieldName = helper.BindText("fieldName");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(OrganizationDataBaseLinkFormViewModel));
        }
    }
}