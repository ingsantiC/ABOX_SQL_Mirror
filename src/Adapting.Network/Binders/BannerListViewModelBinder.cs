namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Banners;
    using Core.Web.Binding;
    using Models;

    public class BannerListViewModelBinder : IFilteredModelBinder
    {
        public IBannerService BannerService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as BannerListViewModel ?? new BannerListViewModel();

            model.Items = helper.BindGuidList("Ids_Check", x => BannerService.GetBanner(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(BannerListViewModel));
        }
    }
}
