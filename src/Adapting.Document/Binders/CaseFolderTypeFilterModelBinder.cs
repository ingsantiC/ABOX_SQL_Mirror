namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Portal;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Services;

    public class CaseFolderTypeFilterModelBinder :IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }

        public ISiteService SiteService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(CaseFolderTypeFilter).Name;

            var filter = bindingContext.Model as CaseFolderTypeFilter ?? new CaseFolderTypeFilter();
            
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                // Aplico el filtro almacenado en la de sesión            
                var sessionFilter = session.GetValue<CaseFolderTypeFilter>(sessionFilterName);
                
                filter.FilterString = sessionFilter.FilterString;
                filter.Code = sessionFilter.Code;
                filter.Parent = sessionFilter.Parent;

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");
            filter.Code = helper.BindText("code");
            filter.Parent = helper.BindEntityByGuid("parentId", x => DocumentService.GetCaseFolderType(x)) ?? DocumentService.GetCaseFolderType(helper.BindText("parentId"));

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(CaseFolderTypeFilter));
        }
    }
}
