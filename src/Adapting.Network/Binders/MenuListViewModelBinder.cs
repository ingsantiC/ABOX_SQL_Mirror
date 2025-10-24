namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Portal;
    using Core.Web.Binding;
    using Models.Portal;

    public class MenuListViewModelBinder : IFilteredModelBinder
    {
        public ISiteService SiteService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(MenuListViewModel));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as MenuListViewModel ?? new MenuListViewModel();

            model.SiteView = helper.BindEntityById("siteView", x => SiteService.GetSiteView(x));

            if (model.SiteView != null)
            {
                model.Items = SiteService.GetMenusBySiteView(model.SiteView);
            }

            return model;
        }
    }
}
