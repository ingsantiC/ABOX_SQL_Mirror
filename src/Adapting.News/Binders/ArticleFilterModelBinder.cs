namespace Adapting.News.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Portal;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using System.Globalization;
    using Services;

    public class ArticleFilterModelBinder : IFilteredModelBinder
    {
        public ICategoryService CategoryService { get; set; }
        public INewsService NewsService { get; set; }

        public ISiteService SiteService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ArticleFilter));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(ArticleFilter).Name;

            var filter = bindingContext.Model as ArticleFilter ?? new ArticleFilter();

            // Si exite un filtro en sesión, lo precargamos
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<ArticleFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;
                
                filter.Category = sessionFilter.Category;
                if (filter.Category != null)
                {
                    bindingContext.ModelState.SetModelValue("category", new ValueProviderResult(filter.Category.Id.ToString(), filter.Category.Id.ToString(), CultureInfo.InvariantCulture));
                }

                filter.EntityType = sessionFilter.EntityType;
                if (filter.EntityType != null)
                {
                    bindingContext.ModelState.SetModelValue("entityType", new ValueProviderResult(filter.EntityType.Id.ToString(), filter.EntityType.Id.ToString(), CultureInfo.InvariantCulture));
                }

                filter.StartDate = sessionFilter.StartDate;
                if (filter.StartDate != null)
                {
                    bindingContext.ModelState.SetModelValue("startDate", new ValueProviderResult(filter.StartDate.ToString(), filter.StartDate.ToString(), CultureInfo.InvariantCulture));
                }


                filter.EndDate = sessionFilter.EndDate;
                if (filter.EndDate != null)
                {
                    bindingContext.ModelState.SetModelValue("endDate", new ValueProviderResult(filter.EndDate.ToString(), filter.EndDate.ToString(), CultureInfo.InvariantCulture));
                }
                
                filter.State = sessionFilter.State;
                if (filter.State != null)
                {
                    bindingContext.ModelState.SetModelValue("state", new ValueProviderResult(filter.State, filter.State, CultureInfo.InvariantCulture));
                }
                
                filter.IsArchived = sessionFilter.IsArchived;
               
                return filter;
            }

            filter.FilterString = helper.BindText("filterString");            
            filter.Category = helper.BindEntityByGuid("category", x => CategoryService.GetCategory(x));
            filter.EntityType = helper.BindEntityByGuid("entityType", x => NewsService.GetArticleType(x));
            filter.StartDate = helper.BindNullableDateTime("startDate");
            filter.EndDate = helper.BindNullableDateTime("endDate");
            filter.State = helper.BindText("state");
            filter.IsArchived = helper.BindBool("archived");

            var strExpired = helper.BindText("expired");

            if (string.IsNullOrEmpty(strExpired))
            {
                filter.Expired = null;
            }
            else
            {
                filter.Expired = helper.BindBool("expired");
            }

            
            filter.PageSize = helper.BindInt("pageSize");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }
        
    }
}
