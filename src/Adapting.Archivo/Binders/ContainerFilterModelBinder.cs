using System;
using System.Web.Mvc;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Core.Portal;
using Adapting.Core.Web.Binding;
using Adapting.Core.Web.Settings;

using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Binders
{
    public class ContainerFilterModelBinder : IFilteredModelBinder
    {
        public IArchivoService ArchivoService { get; set; }

        public ISiteService SiteService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(ContainerFilter).Name;

            var filter = bindingContext.Model as ContainerFilter ?? new ContainerFilter();

            // Si exite un filtro en sesión, lo precargamos
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<ContainerFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;
                filter.Author = sessionFilter.Author;
                filter.IsArchived = sessionFilter.IsArchived;

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");
            filter.Author = helper.BindText("author");
            filter.ContainerType = helper.BindEntityByGuid("ContainerType", x => ArchivoService.GetContainerType(x));
            filter.IsArchived = helper.BindBool("archived");
            filter.PageSize = helper.BindInt("pageSize");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ContainerFilter));
        }
    }
}
