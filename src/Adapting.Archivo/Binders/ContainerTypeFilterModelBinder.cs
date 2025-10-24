using System.Globalization;

namespace Adapting.Archivo.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Archivo.Models;
    using Adapting.Core.Web.Binding;
    using Adapting.Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;

    public class ContainerTypeFilterModelBinder: IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();
            var sessionFilterName = typeof(ContainerTypeFilter).Name;
            var filter = bindingContext.Model as ContainerTypeFilter ?? new ContainerTypeFilter();

            // Si exite un filtro en sesión, lo precargamos
            var request = controllerContext.HttpContext.Request;
            if (request.Form.AllKeys.Length == 0 && request.QueryString.AllKeys.Length == 0 && session.HasValue(sessionFilterName))
            {
                var sessionFilter = session.GetValue<ContainerTypeFilter>(sessionFilterName);
                filter.FilterString = sessionFilter.FilterString;
                filter.Author = sessionFilter.Author;
                filter.Name = sessionFilter.Name;
                filter.Code = sessionFilter.Code;
                if (!string.IsNullOrEmpty(filter.Code))
                {
                    bindingContext.ModelState.SetModelValue("code", new ValueProviderResult(filter.Code, filter.Code, CultureInfo.InvariantCulture));
                }
              
                if (!string.IsNullOrEmpty(filter.FilterString))
                {
                    bindingContext.ModelState.SetModelValue("name", new ValueProviderResult(filter.Name, filter.Name, CultureInfo.InvariantCulture));

                }
                return filter;
            }

            filter.Code = helper.BindText("code");
            filter.FilterString = helper.BindText("filterString");
            session.SetValue(sessionFilterName, filter);
            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ContainerTypeFilter));
        }
    }
}
