namespace Adapting.Network.Binders.Forms
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models.Forms;
    using Services;

    public class FormFieldListViewModelBinder : IFilteredModelBinder
    {

        public IFormService FormService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as FormFieldListViewModel ?? new FormFieldListViewModel();

            model.Form = helper.BindEntityByGuid("formId", x => FormService.GetForm(x));

            model.Items = helper.BindGuidList("Ids_Check", x => FormService.GetFormField(x));

            model.id = helper.BindGuid("id");

            model.SelectedTab = helper.BindText("selectedTab");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (FormFieldListViewModel));
        }
    }
}
