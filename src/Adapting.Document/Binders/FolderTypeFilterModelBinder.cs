namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Web.Binding;
    using Adapting.Core.Web.Settings;
    using Adapting.Document.Models;
    using Adapting.Document.Services;
    using Core.Portal;
    using Microsoft.Practices.ServiceLocation;

    public class FolderTypeFilterModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }

        public ISiteService SiteService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(FolderTypeFilter).Name;

            var filter = bindingContext.Model as FolderTypeFilter;

            if (filter == null)
            {
                filter = new FolderTypeFilter();
            }

            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                // Aplico el filtro almacenado en la de sesión            
                var sessionFilter = session.GetValue<FolderTypeFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");

            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(FolderTypeFilter));
        }
    }
}
