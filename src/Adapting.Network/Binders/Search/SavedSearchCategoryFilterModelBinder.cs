using Adapting.Core.Web.Models.Search;

namespace Adapting.Network.Binders.Search
{
    using System;
    using System.Web.Mvc;
    using Core.Portal;
    using Core.Web.Binding;
    using Core.Web.Models.Tasks;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;

    public class SavedSearchCategoryFilterModelBinder : IFilteredModelBinder
    {
        public ISiteService SiteService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(SavedSearchCategoryFilter).Name;

            var filter = bindingContext.Model as SavedSearchCategoryFilter ?? new SavedSearchCategoryFilter();

            // Si exite un filtro en sesión, lo precargamos
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<SavedSearchCategoryFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");

            filter.PageSize = helper.BindInt("pageSize");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(SavedSearchCategoryFilter));
        }
    }
}
