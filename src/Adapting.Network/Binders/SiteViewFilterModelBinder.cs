using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using Adapting.Core.Web.Binding;
using Adapting.Network.Models.Portal;

namespace Adapting.Network.Binders
{
    using Core.Portal;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;

    public class SiteViewFilterModelBinder: IFilteredModelBinder
    {
        public ISiteService SiteService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(SiteViewFilter).Name;

            var filter = bindingContext.Model as SiteViewFilter ?? new SiteViewFilter();

            // Si exite un filtro en sesión, lo precargamos
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<SiteViewFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;               

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(SiteViewFilter));
        }
    }
}
