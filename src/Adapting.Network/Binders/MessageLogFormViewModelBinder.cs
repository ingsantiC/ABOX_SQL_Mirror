namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Application;
    using Core.Web.Binding;
    using Models.Portal;

    public class MessageLogFormViewModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as MessageLogFormViewModel ?? new MessageLogFormViewModel();

            model.Item = new MessageLog();

            model.Id = helper.BindGuid("id");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(MessageLogFormViewModel));
        }
    }
}
