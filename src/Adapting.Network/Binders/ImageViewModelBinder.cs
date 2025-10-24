using System;
using System.Web.Mvc;
using Adapting.Core.Web.Binding;
using Adapting.Core.Web.Metadata;
using Adapting.Network.Models;

namespace Adapting.Network.Binders
{
    public class ImageViewModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as ImageViewModel ?? new ImageViewModel();

            model.ImageId = helper.BindGuid("id");

            model.Repository = helper.BindText("repository");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ImageViewModel));
        }
    }
}
