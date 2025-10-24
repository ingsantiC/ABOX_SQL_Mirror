namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Membership;
    using Core.Portal;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Models.Membership;
    using Microsoft.Practices.ServiceLocation;

    public class ContactFilterModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        public ISiteService SiteService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(ContactFilter).Name;

            var filter = bindingContext.Model as ContactFilter;

            if (filter == null)
            {
                filter = new ContactFilter();
            }

            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                // Aplico el filtro almacenado en la de sesión            
                var sessionFilter = session.GetValue<ContactFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;
                filter.Email = sessionFilter.Email;
                filter.OrigenType = sessionFilter.OrigenType;

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");
            filter.Email = helper.BindText("email");
            filter.OrigenType = helper.BindEnum<OrigenType>("origen");

            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ContactFilter));
        }
    }
}
