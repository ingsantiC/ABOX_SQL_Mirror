using System;
using System.Globalization;
using System.Web.Mvc;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Core.Web.Binding;
using Adapting.Core.Web.Settings;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Binders
{
    public class ServiceFilterModelBinder :  IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();
            var sessionFilterName = typeof(ServiceFilter).Name;
            var filter = bindingContext.Model as ServiceFilter ?? new ServiceFilter();

            // Si exite un filtro en sesión, lo precargamos
            var request = controllerContext.HttpContext.Request;
            if (request.Form.AllKeys.Length == 0 && request.QueryString.AllKeys.Length == 0 && session.HasValue(sessionFilterName))
            {
                var sessionFilter = session.GetValue<ServiceFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;
                if (!string.IsNullOrEmpty(filter.FilterString))
                {
                    bindingContext.ModelState.SetModelValue("name", new ValueProviderResult(filter.Name, filter.Name, CultureInfo.InvariantCulture));

                }

                filter.Code = sessionFilter.Code;
                if (!string.IsNullOrEmpty(filter.Code))
                {
                    bindingContext.ModelState.SetModelValue("code", new ValueProviderResult(filter.Code, filter.Code, CultureInfo.InvariantCulture));
                }


                filter.ServiceType = sessionFilter.ServiceType;
                if (!string.IsNullOrEmpty(filter.ServiceType))
                {
                    bindingContext.ModelState.SetModelValue("ServiceType", new ValueProviderResult(filter.ServiceType, filter.ServiceType, CultureInfo.InvariantCulture));
                }
                filter.ServiceState = sessionFilter.ServiceState;
                if (!string.IsNullOrEmpty(filter.ServiceState))
                {
                    bindingContext.ModelState.SetModelValue("state", new ValueProviderResult(filter.ServiceState, filter.ServiceState, CultureInfo.InvariantCulture));
                }

                
                filter.ShowClosed = sessionFilter.ShowClosed;

                filter.DevolucionIncompleta = sessionFilter.DevolucionIncompleta;
                filter.DevueltosCompletos = sessionFilter.DevueltosCompletos;
               
                return filter;
            }
            
            filter.FilterString = helper.BindText("filterString");
            filter.Code = helper.BindText("code");
            filter.ServiceType = helper.BindText("ServiceType");
            filter.PageSize = helper.BindInt("pageSize");
            filter.ServiceState = helper.BindText("state");
            filter.ShowClosed = helper.BindBool("showServiceClosed");
            filter.DevueltosCompletos = helper.BindBool("DevueltosCompletos");
            filter.DevolucionIncompleta = helper.BindBool("DevolucionIncompleta");
            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);
            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ServiceFilter));
        }
    }
}
