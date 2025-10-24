namespace Adapting.News.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Portal;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Models;
    using Services;
    using Microsoft.Practices.ServiceLocation;

    public class WebPageFilterModelBinder : IFilteredModelBinder
    {
        public IWebManagerService WebManagerService { get; set; }
        
        public ICategoryService CategoryService { get; set; }

        public ISiteService SiteService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(WebPageFilter).Name;

            var filter = bindingContext.Model as WebPageFilter ?? new WebPageFilter();
            
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                // Aplico el filtro almacenado en la de sesión            
                var sessionFilter = session.GetValue<WebPageFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;
                filter.IsArchived = sessionFilter.IsArchived;
                filter.Category = sessionFilter.Category;

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");
            filter.IsArchived = helper.BindBool("archived");
            filter.Category = helper.BindEntityByGuid("category", x => CategoryService.GetCategory(x));

            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(WebPageFilter));
        }
    }
}
