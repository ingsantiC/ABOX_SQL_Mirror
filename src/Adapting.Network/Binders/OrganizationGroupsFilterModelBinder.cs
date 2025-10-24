namespace Adapting.Network.Binders
{
    using Adapting.Core.Web.Binding;
    using Adapting.Network.Models.Membership;
    using System.Web.Mvc;
    using Core.Portal;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;

    public class OrganizationGroupsFilterModelBinder : IFilteredModelBinder
    {
        public ISiteService SiteService { get; set; }

        public bool IsMatch(System.Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(OrganizationGroupsFilter));
        }


        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();
            var sessionFilterName = typeof(OrganizationGroupsFilter).Name;

            var filter = bindingContext.Model as OrganizationGroupsFilter ?? new OrganizationGroupsFilter();

            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<OrganizationGroupsFilter>(sessionFilterName);

                filter.StringFilter = sessionFilter.StringFilter;

                return filter;
            }

            filter.StringFilter = helper.BindText("filterString");

            filter.PageSize = helper.BindInt("pageSize");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);
            return filter;
        }

    }
}
