namespace Adapting.Network.Binders.Template
{
    using System;
    using System.Web.Mvc;
    using Core.Template;
    using Core.Web.Binding;
    using Models.Template;

    public class TemplatePopupViewModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as TemplatePopupViewModel ?? new TemplatePopupViewModel();

            model.SelectedIds = helper.BindText("selectedIds");

            model.TemplateEntity = helper.BindEnum<TemplateEntity>("templateEntity");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(TemplatePopupViewModel));
        }
    }
}