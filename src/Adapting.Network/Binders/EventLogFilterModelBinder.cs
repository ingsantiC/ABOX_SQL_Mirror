namespace Adapting.Network.Web.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.Binding;
    using Adapting.Network.Web.Models.Portal;
    using Core.Portal;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;

    public class EventLogFilterModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        public ISiteService SiteService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(EventLogFilter));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(EventLogFilter).Name;

            var filter = bindingContext.Model as EventLogFilter;

            if (filter == null)
            {
                filter = new EventLogFilter();
            }

            // Si exite un filtro en sesión, lo precargamos
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<EventLogFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;
                filter.Role = sessionFilter.Role;
                filter.Organization = sessionFilter.Organization;
                filter.StartDate = sessionFilter.StartDate;
                filter.EndDate = sessionFilter.EndDate;
                filter.UserGroup = sessionFilter.UserGroup;
                filter.Module = sessionFilter.Module;
                filter.Entity = sessionFilter.Entity;
                filter.Action = sessionFilter.Action;

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");
            filter.StartDate = helper.BindNullableDateTime("startDate");
            filter.EndDate = helper.BindNullableDateTime("endDate");
            filter.Role = helper.BindEntityByGuid("role", x => UserService.GetRole(x));
            filter.Organization = helper.BindEntityByGuid("organization", x => UserService.GetOrganization(x));
            filter.UserGroup = helper.BindEntityByGuid("userGroup", x => UserService.GetUserGroup(x));
            filter.Module = helper.BindText("moduleFilter");
            
            // TODO :: Esto se podrá quitar cuando se junte Network con Core
            if (filter.Module == "Network")
            {
                filter.Module = "Core";
            }

            filter.Entity = helper.BindText("entityFilter");

            filter.Action = helper.BindText("actionFilter");

            filter.PageSize = helper.BindInt("pageSize");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }
    }
}
