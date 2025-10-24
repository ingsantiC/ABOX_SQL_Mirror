namespace Adapting.Network.Web.Binders
{
    using System;
    using Core.Portal;
    using Core.Web.Binding;
    using System.Web.Mvc;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Network.Models.Portal;

    public class MenuFilterModelBinder: IFilteredModelBinder
    {
        public ISiteService SiteService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(MenuFilter).Name;

            var filter = bindingContext.Model as MenuFilter ?? new MenuFilter();

            // Si exite un filtro en sesión, lo precargamos
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<MenuFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;
                filter.SiteView = sessionFilter.SiteView;               

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");

            filter.SiteView = helper.BindEntityById("siteView", x => SiteService.GetSiteView(x));

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(MenuFilter));
        }
    }
}
