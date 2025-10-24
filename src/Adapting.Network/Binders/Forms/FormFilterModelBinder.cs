namespace Adapting.Network.Binders.Forms
{
    using System;
    using System.Globalization;
    using System.Web.Mvc;
    using Core.Forms;
    using Core.Portal;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;

    public class FormFilterModelBinder : IFilteredModelBinder
    {
        public ISiteService SiteService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(FormFilter).Name;

            var filter = bindingContext.Model as FormFilter ?? new FormFilter();

            // Si exite un filtro en sesión, lo precargamos            
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<FormFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;

                if (!string.IsNullOrEmpty(filter.FilterString))
                {
                    bindingContext.ModelState.SetModelValue("filterString", new ValueProviderResult(filter.FilterString, filter.FilterString, CultureInfo.InvariantCulture));
                }
                return filter;
            }

            filter.FilterString = helper.BindText("filterString");

            filter.PageSize = helper.BindInt("pageSize");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(FormFilter));
        }
    }
}
