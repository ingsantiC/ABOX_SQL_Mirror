namespace Adapting.Network.Binders.Forms
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models.Forms;
    using Services;

    public class FormListViewModelBinder : IFilteredModelBinder
    {
        public IFormService FormService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as FormListViewModel ?? new FormListViewModel();

            model.Items = helper.BindGuidList("Ids_Check", x => FormService.GetForm(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(FormListViewModel));
        }
    }
}
