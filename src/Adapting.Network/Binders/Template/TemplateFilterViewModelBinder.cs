namespace Adapting.Network.Binders.Template
{
    using System;
    using System.Web.Mvc;
    using Core.Portal;
    using Core.Template;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Models.Template;

    public class TemplateFilterViewModelBinder : IFilteredModelBinder
    {
        public ISiteService SiteService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
         var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(TemplateFilter).Name;

            var filter = bindingContext.Model as TemplateFilter ?? new TemplateFilter();

            // Si exite un filtro en sesión, lo precargamos
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<TemplateFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;
                filter.Type = sessionFilter.Type;
                filter.Entity = sessionFilter.Entity;

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");
            filter.Type = helper.BindEnum<TemplateType>("type");
            filter.Entity = helper.BindEnum<TemplateEntity>("entity");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(TemplateFilter));
        }
    }
}
