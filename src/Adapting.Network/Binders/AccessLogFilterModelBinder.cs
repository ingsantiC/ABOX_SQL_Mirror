namespace Adapting.Network.Web.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Membership;
    using Core.Portal;
    using Core.Web.Binding;
    using Models.Portal;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using System.Globalization;

    public class AccessLogFilterModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        public ISiteService SiteService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(AccessLogFilter));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(AccessLogFilter).Name;

            var filter = bindingContext.Model as AccessLogFilter ?? new AccessLogFilter();

            // Si exite un filtro en sesión, lo precargamos
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {                            
                var sessionFilter = session.GetValue<AccessLogFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;
                filter.Role = sessionFilter.Role;
                if (filter.Role != null)
                {
                    bindingContext.ModelState.SetModelValue("role", new ValueProviderResult(filter.Role.Id.ToString(), filter.Role.Id.ToString(), CultureInfo.InvariantCulture));
                }

                filter.Organization = sessionFilter.Organization;
                if (filter.Organization != null)
                {
                    bindingContext.ModelState.SetModelValue("organization", new ValueProviderResult(filter.Organization.Id.ToString(), filter.Organization.Id.ToString(), CultureInfo.InvariantCulture));
                }
  

                filter.StartDate = sessionFilter.StartDate;
                filter.EndDate = sessionFilter.EndDate;
                filter.UserGroup = sessionFilter.UserGroup;

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");
            filter.StartDate = helper.BindNullableDateTime("startDate");
            filter.EndDate = helper.BindNullableDateTime("endDate");
            filter.Role = helper.BindEntityByGuid("role", x => UserService.GetRole(x));
            filter.Organization = helper.BindEntityByGuidOrString("organization", x => UserService.GetOrganization(x), x => UserService.GetOrganization(x));
            filter.UserGroup = helper.BindEntityByGuid("userGroup", x => UserService.GetUserGroup(x));

            filter.PageSize = helper.BindInt("pageSize");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }
    }
}
