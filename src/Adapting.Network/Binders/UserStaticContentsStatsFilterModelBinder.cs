namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Portal;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Models.Contents;

    public class UserStaticContentsStatsFilterModelBinder : IFilteredModelBinder
    {
        public ISiteService SiteService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(UserStaticContentsFilter).Name;

            var filter = bindingContext.Model as UserStaticContentsFilter ?? new UserStaticContentsFilter();

            // Si exite un filtro en sesión, lo precargamos
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<UserStaticContentsFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;
                filter.Code = sessionFilter.Code;
                filter.DateEnd = sessionFilter.DateEnd;
                filter.DateInit = sessionFilter.DateInit;
                filter.Module = sessionFilter.Module;
                filter.Entity = sessionFilter.Entity;

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");
            filter.Code = helper.BindText("code");
            filter.DateEnd = helper.BindNullableDateTime("dateEnd");
            filter.DateInit = helper.BindNullableDateTime("dateInit");
            filter.Module = helper.BindText("moduleFilter");
            filter.Entity = helper.BindText("entityFilter");

            filter.PageSize = helper.BindInt("pageSize");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(UserStaticContentsFilter));
        }
    }
}
