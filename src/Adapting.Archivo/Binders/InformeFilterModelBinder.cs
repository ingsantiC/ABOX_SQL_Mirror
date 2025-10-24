using System;
using System.Globalization;
using System.Web.Mvc;
using Adapting.Archivo.Models;
using Adapting.Core.Web.Binding;
using Adapting.Core.Web.Settings;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Binders
{
    public class InformeFilterModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();
            var sessionFilterName = typeof(InformeFilter).Name;
            var filter = bindingContext.Model as InformeFilter ?? new InformeFilter();
            // Si exite un filtro en sesión, lo precargamos
            var request = controllerContext.HttpContext.Request;
            if (request.Form.AllKeys.Length == 0 && request.QueryString.AllKeys.Length == 0 && session.HasValue(sessionFilterName))
            {
                var sessionFilter = session.GetValue<InformeFilter>(sessionFilterName);

                filter.Bodega = sessionFilter.Bodega;
                if (!string.IsNullOrEmpty(filter.Bodega))
                {
                    bindingContext.ModelState.SetModelValue("bodega", new ValueProviderResult(filter.Bodega, filter.Bodega, CultureInfo.InvariantCulture));
                }

                filter.FechaInicial = sessionFilter.FechaInicial;
                if (!string.IsNullOrEmpty(filter.FechaInicial.ToShortDateString()))
                {
                    bindingContext.ModelState.SetModelValue("fechaInicial", new ValueProviderResult(filter.FechaInicial, filter.FechaInicial.ToShortDateString(), CultureInfo.InvariantCulture));
                }

                filter.FechaFinal = sessionFilter.FechaFinal;
                if (!string.IsNullOrEmpty(filter.FechaFinal.ToShortDateString()))
                {
                    bindingContext.ModelState.SetModelValue("fechaFinal", new ValueProviderResult(filter.FechaFinal, filter.FechaFinal.ToShortDateString(), CultureInfo.InvariantCulture));
                }

                return filter;

            }

            filter.Bodega = helper.BindText("bodega");
            
            var fecha = helper.BindText("fechaInicial");
            filter.FechaInicial = !string.IsNullOrEmpty(fecha) ? Convert.ToDateTime(fecha) : new DateTime(DateTime.Now.Year, 1, 1);
            
            fecha = helper.BindText("fechaFinal");
            filter.FechaFinal = !string.IsNullOrEmpty(fecha) ? Convert.ToDateTime(fecha) : DateTime.Now;
            
            filter.PageSize = helper.BindInt("pageSize");
            session.SetValue(sessionFilterName, filter);
            return filter;

        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(InformeFilter));
        }
    }
}
