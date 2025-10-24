namespace Adapting.Network.Binders
{
    using System;
    using Core.Portal;
    using Core.Web.Binding;
    using Models.Membership;
    using Core.Membership;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using System.Collections.Generic;

    public class RolesFilterModelBinder : IFilteredModelBinder
    {
        public ISiteService SiteService { get; set; }

        public IUserService UserService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(RoleFilter));
        }

        public object BindModel(System.Web.Mvc.ControllerContext controllerContext, System.Web.Mvc.ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(RoleFilter).Name;

            var filter = bindingContext.Model as RoleFilter ?? new RoleFilter();

            // Si exite un filtro en sesión, lo precargamos
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<RoleFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;
                filter.UserType = sessionFilter.UserType;

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");
            filter.UserType = helper.BindEntityByGuid("userType", x => UserService.GetUserType(x));
            //agregamos los roles al filtro para hacer el filtro #4695
            var rolesString = helper.BindText("idRoles");
            if (!string.IsNullOrEmpty(rolesString))
            {
                rolesString = rolesString.Trim(',');
                filter.RolesForFilter = new List<Role>();
                var rolesSplit = rolesString.Split(';');
                foreach (var roleId in rolesSplit)
                {
                    if (Guid.TryParse(roleId, out var id))
                    {
                        filter.RolesForFilter.Add(UserService.GetRole(id));
                    }
                }
            }
            filter.DefaultUserType = helper.BindBool("defaultUserType");

            filter.PageSize = helper.BindInt("pageSize");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }
    }
}
