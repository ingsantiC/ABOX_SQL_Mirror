namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Application;
    using Core.Banners;
    using Core.Web.Binding;
    using Models;

    public class BannerFormViewModelBinder : IFilteredModelBinder
    {
        public IBannerService BannerService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as BannerFormViewModel ?? new BannerFormViewModel();

            model.Item = new Banner();

            model.Id = helper.BindGuid("id");
            model.Item.Code = helper.BindText("code");
            model.Item.Title = helper.BindCultureString("title");
            
            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");
            
            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(BannerFormViewModel));
        }
    }
}
