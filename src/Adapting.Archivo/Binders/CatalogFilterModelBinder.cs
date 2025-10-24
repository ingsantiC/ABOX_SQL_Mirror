using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using Adapting.Archivo.Models;
using Adapting.Core.Portal;
using Adapting.Core.Web.Binding;
using Adapting.Core.Web.Settings;
using Adapting.Document.Models;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Binders
{
    public class CatalogFilterModelBinder: IFilteredModelBinder
    {
        public ISiteService SiteService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(CatalogFilter));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(CatalogFilter).Name;

            var filter = bindingContext.Model as CatalogFilter ?? new CatalogFilter();

            filter.DocumentFilter = new DocumentFilter();

            filter.ContainerFilter = new ContainerFilter();
            

            // Si exite un filtro en sesión, lo precargamos            
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<CatalogFilter>(sessionFilterName);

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
                                 //{"documents", "Documentos"},
                                 {"containers", "Contenedores"}
                             };

           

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

