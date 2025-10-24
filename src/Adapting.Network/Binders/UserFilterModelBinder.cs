using Adapting.Common.Util;
using Adapting.Core.Contents;

namespace Adapting.Network.Binders
{
    using System;
    using System.Globalization;
    using System.Threading;
    using System.Web.Mvc;
    using Core.Membership;
    using Core.Portal;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Web.Models.Membership;
    using System.Collections.Generic;
    using NHibernate.Util;
    using System.Linq;

    public class UserFilterModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        public ISiteService SiteService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(UserFilter));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {

            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(UserFilter).Name;

            var filter = bindingContext.Model as UserFilter ?? new UserFilter();            
            
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                // Aplico el filtro almacenado en la de sesión            
                var sessionFilter = session.GetValue<UserFilter>(sessionFilterName);

                filter.Role = sessionFilter.Role;
                if (filter.Role != null)
                {
                    bindingContext.ModelState.SetModelValue("role",
                                                            new ValueProviderResult(filter.Role.Id.ToString(),
                                                                                    filter.Role.Id.ToString(),
                                                                                    CultureInfo.InvariantCulture));
                }
                
                filter.FilterString = sessionFilter.FilterString;
                filter.UserType = sessionFilter.UserType;
                if (filter.UserType != null)
                {
                    bindingContext.ModelState.SetModelValue("userType",
                                                            new ValueProviderResult(filter.UserType.Id.ToString(),
                                                                                    filter.UserType.Id.ToString(),
                                                                                    CultureInfo.InvariantCulture));
                }

                filter.Organization = sessionFilter.Organization;
                if (filter.Organization != null)
                {
                    bindingContext.ModelState.SetModelValue("organization",
                                                            new ValueProviderResult(
                                                                filter.Organization.Id.ToString(),
                                                                filter.Organization.Id.ToString(),
                                                                CultureInfo.InvariantCulture));
                }

                filter.RoleLinkFilter = sessionFilter.RoleLinkFilter;

                filter.State = sessionFilter.State;
                if (filter.State != null)
                {
                    bindingContext.ModelState.SetModelValue("state",
                                                            new ValueProviderResult(filter.State, filter.State,
                                                                                    CultureInfo.InvariantCulture));
                }
                filter.Disabled = SetState(filter.State);


                filter.UserGroup = sessionFilter.UserGroup;
                if (filter.UserGroup != null)
                {
                    bindingContext.ModelState.SetModelValue("userGroup",
                                                            new ValueProviderResult(filter.UserGroup.Id.ToString(),
                                                                                    filter.UserGroup.Id.ToString(),
                                                                                    CultureInfo.InvariantCulture));
                }

                filter.DefaultOrganization = sessionFilter.DefaultOrganization;

                return filter;                
            }

            filter.FilterString = helper.BindText("filterString");
            filter.FilterEmail = helper.BindText("filterEmail");
            filter.LabelName = helper.BindText("labelName");
            filter.UserType = helper.BindEntityByGuidOrString("userType", x => UserService.GetUserType(x), x => UserService.GetUserType(x));
            if (filter.UserType == null && !string.IsNullOrEmpty(filter.LabelName))
            {
                filter.UserType = helper.BindEntityByGuidOrString(filter.LabelName+"-userType", x => UserService.GetUserType(x), x => UserService.GetUserType(x));
            }

            filter.Organization = helper.BindEntityByGuidOrString("organization", x => UserService.GetOrganization(x), x => UserService.GetOrganization(x));
            filter.UserGroup = helper.BindEntityByGuidOrString("userGroup", x => UserService.GetUserGroup(x), x => UserService.GetUserGroup(x));
            filter.State = helper.BindText("state");

            filter.DefaultOrganization = helper.BindBool("defaultOrganization");
            filter.DefaultUserType = helper.BindBool("defaultUserType");
            
            if (filter.Organization == null && !string.IsNullOrEmpty(filter.LabelName))
            {
                filter.Organization = helper.BindEntityByGuidOrString("organization" + filter.LabelName,
                    x => UserService.GetOrganization(x), x => UserService.GetOrganization(x));
            }

            
            filter.RoleLinkFilter = helper.BindText("roleLinkFilter");

            if (!filter.RoleLinkFilter.IsNullOrEmpty())
            {
                //Obtengo los roles y organizaciones del metadato RoleLink para filtrar los usuarios

                string[] strings = filter.RoleLinkFilter.Split(',');

                var orgs = new List<Organization>();

                var o = strings.Where(x => x.StartsWith("o"));

                //obtengo las organizaciones
                foreach (string[] split in o.Select(s => s.Split('_')))
                {
                    var org = UserService.GetOrganization(new Guid(split[1]));

                    if (org != null)
                    {
                        orgs.Add(org);
                    }
                }

                filter.OrganizationsForRoleLinkFilter = orgs;

                //obtengo los roles
                var roles = new List<Role>();

                var r = strings.Where(x => x.StartsWith("r"));

                foreach (string[] split in r.Select(s => s.Split('_')))
                {
                    var role = UserService.GetRole(new Guid(split[1]));

                    if (role != null)
                    {
                        roles.Add(role);
                    }
                }

                filter.RolesForRoleLinkFilter = roles;
            }
            

            filter.Role = helper.BindEntityByGuidOrString("role", x => UserService.GetRole(x), x => UserService.GetRole(x));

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

            // Por defecto solo los habilitados
            if (string.IsNullOrEmpty(filter.State))
            {
                filter.State = "enabled";
            }

            filter.Disabled = SetState(filter.State);

            filter.PageSize = helper.BindInt("pageSize");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);
            
            return filter;
        }

        private static bool? SetState(string state)
        {
            switch (state)
            {
                case "enabled":
                    return false;
                    
                case "disabled":
                    return true;
                    
                default:
                    return null;                    
            }
        }
    }
}
