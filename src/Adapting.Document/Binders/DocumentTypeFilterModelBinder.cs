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

    public class DocumentTypeFilterModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }

        public ISiteService SiteService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(DocumentTypeFilter));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(DocumentTypeFilter).Name;

            var filter = bindingContext.Model as DocumentTypeFilter ?? new DocumentTypeFilter();

            // Si exite un filtro en sesión, lo precargamos
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<DocumentTypeFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;
                filter.Code = sessionFilter.Code;
                filter.Parent = sessionFilter.Parent;

                return filter;
            }


            filter.FilterString = helper.BindText("filterString");
            filter.Code = helper.BindText("code");
            filter.Parent = helper.BindEntityByGuid("parentId", x => DocumentService.GetDocumentType(x)) ?? DocumentService.GetDocumentType(helper.BindText("parentId"));

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }
    }
}