namespace Adapting.Document.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Core.Portal;
    using Core.Web.Binding;
    using Models;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;

    public class BrowserFilterModelBinder : IFilteredModelBinder
    {
        public ISiteService SiteService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(BrowserFilter));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(BrowserFilter).Name;

            var filter = bindingContext.Model as BrowserFilter ?? new BrowserFilter();

            filter.DocumentFilter = new DocumentFilter();

            filter.FolderFilter = new FolderFilter();
            filter.CaseFolderFilter = new CaseFolderFilter();

            // Si exite un filtro en sesión, lo precargamos            
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<BrowserFilter>(sessionFilterName);

                filter.SearchIn = sessionFilter.SearchIn;
                filter.Entities = sessionFilter.Entities;
                filter.FilterString = sessionFilter.FilterString;
                filter.IsArchived = sessionFilter.IsArchived;
                filter.DocumentState = sessionFilter.DocumentState;
                filter.IsLocked = sessionFilter.IsLocked;
                filter.IsRecord = sessionFilter.IsRecord;
                filter.IsArchived = sessionFilter.IsArchived;

                return filter;
            }

            filter.SearchIn = helper.BindText("searchIn");


            var entities = new Dictionary<string, string>
                             {
                                 {"documents", "Documentos"},
                                 {"folders", "Carpetas"}
                             };

            if (DocumentSettings.Current.HasCaseFolders)
            {
                entities["folders"] += " y expedientes"; 
            }

            filter.Entities = new SelectList(entities, "Key", "Value", filter.SearchIn);

            filter.FilterString = helper.BindText("filterString");
            filter.IsArchived = helper.BindBool("archived");
            filter.DocumentState = helper.BindText("state");
            filter.IsLocked = helper.BindBool("isLocked");
            filter.IsRecord = helper.BindBool("isRecord");
            filter.Author = helper.BindText("author");
            filter.MinimumCreationDate = helper.BindNullableDateTime("minimumCreationDate");
            filter.MaximumCreationDate = helper.BindNullableDateTime("maximumCreationDate");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }

    }
}
