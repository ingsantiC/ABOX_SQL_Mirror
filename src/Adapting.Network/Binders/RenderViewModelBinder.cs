namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Web.Binding;
    using Core.Web.Models;

    public class RenderViewModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as RenderViewModel ?? new RenderViewModel();

            model.Id = helper.BindGuid("id");

            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("id") == "undefined" ? string.Empty : helper.BindText("id");
            }

            model.RenderType = helper.BindText("type");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(RenderViewModel));
        }
    }
}
