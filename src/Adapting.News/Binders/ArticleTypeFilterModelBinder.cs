namespace Adapting.News.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Portal;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Services;

    public class ArticleTypeFilterModelBinder : IFilteredModelBinder
    {
        public INewsService UserService { get; set; }

        public ISiteService SiteService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(ArticleTypeFilter).Name;

            var filter = bindingContext.Model as ArticleTypeFilter;

            if (filter == null)
            {
                filter = new ArticleTypeFilter();
            }
            
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                // Aplico el filtro almacenado en la de sesión            
                var sessionFilter = session.GetValue<ArticleTypeFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");

            filter.PageSize = helper.BindInt("pageSize");

            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ArticleTypeFilter));
        }
    }
}
