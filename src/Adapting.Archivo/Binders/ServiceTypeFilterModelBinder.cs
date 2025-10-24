namespace Adapting.Archivo.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Archivo.Models;
    using Adapting.Archivo.Services;
    using Adapting.Core.Web.Binding;
    using Adapting.Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;

    public class ServiceTypeFilterModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();
            var sessionFilterName = typeof(ServiceTypeFilter).Name;
            var filter = bindingContext.Model as ServiceTypeFilter ?? new ServiceTypeFilter();

            // Si exite un filtro en sesión, lo precargamos
            var request = controllerContext.HttpContext.Request;
            if (request.Form.AllKeys.Length == 0 && request.QueryString.AllKeys.Length == 0 && session.HasValue(sessionFilterName))
            {
                var sessionFilter = session.GetValue<ServiceTypeFilter>(sessionFilterName);
                filter.FilterString = sessionFilter.FilterString;

                return filter;
            }

            filter.Code = helper.BindText("code");

            filter.FilterString = helper.BindText("filterString");
            session.SetValue(sessionFilterName, filter);
            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ServiceTypeFilter));
        }
    }
}
