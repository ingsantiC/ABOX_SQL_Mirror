namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Application;
    using Core.Web.Binding;
    using Models.Portal;

    public class EventLogFormViewModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as EventLogFormViewModel ?? new EventLogFormViewModel();

            model.Item = new EventLog();

            model.Id = helper.BindInt("id");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(EventLogFormViewModel));
        }
    }
}
