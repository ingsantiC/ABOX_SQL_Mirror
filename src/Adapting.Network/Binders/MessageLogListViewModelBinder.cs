namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models.Portal;

    public class MessageLogListViewModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as MessageLogListViewModel ?? new MessageLogListViewModel();

            model.Title = helper.BindText("title");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(MessageLogListViewModel));
        }
    }
}
