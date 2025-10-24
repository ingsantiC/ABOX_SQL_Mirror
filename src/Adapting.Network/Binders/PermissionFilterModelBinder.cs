namespace Adapting.Network.Web.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Web.Binding;
    using Adapting.Network.Web.Models.Membership;
    using Core.Portal;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;

    public class PermissionFilterModelBinder : IFilteredModelBinder
    {
        public ISiteService SiteService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(PermissionFilter).Name;

            var filter = bindingContext.Model as PermissionFilter;

            if (filter == null)
            {
                filter = new PermissionFilter();
            }

            // Si exite un filtro en sesión, lo precargamos
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<PermissionFilter>(sessionFilterName);

                filter.Module = sessionFilter.Module;
                filter.Entity = sessionFilter.Entity;                

                return filter;
            }
     
            filter.Module = helper.BindText("moduleFilter");
            filter.Entity = helper.BindText("entityFilter");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(PermissionFilter));
        }
    }
}