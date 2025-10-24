namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models.Portal;

    public class EventLogListViewModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as EventLogListViewModel ?? new EventLogListViewModel();

            model.Title = helper.BindText("title");

            model.ModuleName = helper.BindText("module");

            model.Username = helper.BindText("username");
             
            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(EventLogListViewModel));
        }
    }
}
