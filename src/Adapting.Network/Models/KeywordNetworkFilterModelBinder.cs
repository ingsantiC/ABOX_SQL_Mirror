namespace Adapting.Network.Models
{
    using System;
    using System.Web.Mvc;
    using Core.Portal;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;

    public class KeywordNetworkFilterModelBinder : IFilteredModelBinder
    {
        public ISiteService SiteService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(KeywordNetworkFilter).Name;

            var filter = bindingContext.Model as KeywordNetworkFilter ?? new KeywordNetworkFilter();

            // Si exite un filtro en sesión, lo precargamos
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<KeywordNetworkFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;
                filter.Definition = sessionFilter.Definition;
                filter.EntityTypeFilter = sessionFilter.EntityTypeFilter;

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");
            filter.Definition = helper.BindText("definition");
            filter.EntityTypeFilter = helper.BindText("typeFilterCode");

            filter.PageSize = helper.BindInt("pageSize");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(KeywordNetworkFilter));
        }
    }
}
