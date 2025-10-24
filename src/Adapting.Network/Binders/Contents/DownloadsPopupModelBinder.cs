namespace Adapting.Network.Binders.Contents
{
    using System;
    using System.Web.Mvc;
    using Core.Banners;
    using Core.Contents;
    using Core.Web.Binding;
    using Models.Contents;

    public class DownloadsPopupModelBinder : IFilteredModelBinder
    {
        public IBannerService BannerService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as DownloadsPopupModel ?? new DownloadsPopupModel();

            model.Downloads = helper.BindBool("downloads");

            model.Banner = helper.BindBool("banner");
            
            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(DownloadsPopupModel));
        }
    }
}
