namespace Adapting.Network.Binders
{
    using System;
    using System.Globalization;
    using System.Linq;
    using System.Web.Mvc;
    using Core.Portal;
    using Core.Web.Binding;
    using Models.Membership;
    using Core.Membership;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;

    public class OrganizationsFilterModelBinder : IFilteredModelBinder
    {
        public ISiteService SiteService { get; set; }

        public IUserService UserService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (OrganizationsFilter));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(OrganizationsFilter).Name;

            var filter = bindingContext.Model as OrganizationsFilter ?? new OrganizationsFilter();

            filter.OrganizationTypes = UserService.FindAllOrganizationTypes().ToList();
            filter.OrganizationGroups = UserService.FindAllOrganizationGroups();

            // Si exite un filtro en sesión, lo precargamos
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<OrganizationsFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;
                
                filter.OrganizationType = sessionFilter.OrganizationType;
                if (filter.OrganizationType != null)
                {
                    bindingContext.ModelState.SetModelValue("organizationType", new ValueProviderResult(filter.OrganizationType.Id.ToString(), filter.OrganizationType.Id.ToString(), CultureInfo.InvariantCulture));
                }

                filter.OrganizationGroup = sessionFilter.OrganizationGroup;
                if (filter.OrganizationGroup != null)
                {
                    bindingContext.ModelState.SetModelValue("organizationGroup", new ValueProviderResult(filter.OrganizationGroup.Id.ToString(), filter.OrganizationGroup.Id.ToString(), CultureInfo.InvariantCulture));
                }

                filter.Parent = sessionFilter.Parent;

                filter.State = sessionFilter.State;
                if (filter.State != null)
                {
                    bindingContext.ModelState.SetModelValue("state", new ValueProviderResult(filter.State, filter.State, CultureInfo.InvariantCulture));
                }
                filter.Enabled = SetState(filter.State);

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");
            filter.OrganizationType = helper.BindEntityByGuidOrString("organizationType", x => UserService.GetOrganizationType(x), x => UserService.GetOrganizationType(x));
            filter.LabelName = helper.BindText("labelName");

            filter.DefaultOrganizationType = helper.BindBool("defaultOrganizationType");

            filter.OrganizationGroup = helper.BindEntityByGuid("organizationGroup", x => UserService.GetOrganizationGroup(x));

            filter.Parent = helper.BindEntityByGuidOrString("parentId", x => UserService.GetOrganization(x), x => UserService.GetOrganization(x));
            
            filter.State = helper.BindText("state");
            filter.HideParentOrganization = helper.BindBool("hideParentOrganization");
            
            filter.Enabled = SetState(filter.State);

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
                    return true;

                case "disabled":
                    return false;

                default:
                    return null;
            }
        }


    }
}
