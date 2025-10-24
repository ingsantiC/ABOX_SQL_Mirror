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

    public class FolderFilterModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }

        public ISiteService SiteService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
                      
            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(FolderFilter).Name;

            var filter = bindingContext.Model as FolderFilter ?? new FolderFilter();

            // Si exite un filtro en sesión, lo precargamos
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<FolderFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;
                filter.Author = sessionFilter.Author;
                filter.IsArchived = sessionFilter.IsArchived;
                filter.MinimumCreationDate = sessionFilter.MinimumCreationDate;
                filter.MaximumCreationDate = sessionFilter.MaximumCreationDate;

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");
            filter.Author = helper.BindText("author");
            var caseFolderTypeId = helper.BindGuid("hCaseFolderTypeId");
            filter.CaseFolderType = caseFolderTypeId != Guid.Empty ? DocumentService.GetCaseFolderType(caseFolderTypeId) : DocumentService.GetCaseFolderType(helper.BindText("hCaseFolderTypeId"));
            filter.IsArchived = helper.BindBool("folderArchived");
            filter.MinimumCreationDate = helper.BindNullableDateTime("minimumCreationDate");
            filter.MaximumCreationDate = helper.BindNullableDateTime("maximumCreationDate");

            filter.PageSize = helper.BindInt("pageSize");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
           return modelType.IsAssignableFrom(typeof(FolderFilter));
        }
    }
}
