namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Membership;
    using Core.Portal;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Models.Membership;

    public class UserTypeFilterModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        public ISiteService SiteService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(UserTypeFilter).Name;

            var filter = bindingContext.Model as UserTypeFilter;

            if (filter == null)
            {
                filter = new UserTypeFilter();
            }

            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                // Aplico el filtro almacenado en la de sesión            
                var sessionFilter = session.GetValue<UserTypeFilter>(sessionFilterName);
                
                filter.FilterString = sessionFilter.FilterString;

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");

            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(UserTypeFilter));
        }
    }
}
