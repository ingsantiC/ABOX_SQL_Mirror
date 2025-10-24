namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Web.Binding;
    using Core.Portal;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Services;

    public class CaseFolderBrowserFilterModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }

        public ISiteService SiteService { get; set; }

        /// <summary>
        ///             Binds the model to a value.
        /// </summary>
        /// <param name="controllerContext">The controller context.</param>
        /// <param name="bindingContext">The binding context.</param>
        /// <returns>
        /// The bounded value.
        /// </returns>
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as CaseFolderBrowserViewModel ?? new CaseFolderBrowserViewModel();

            model.Id = helper.BindGuid("id");

            model.Item = model.Id == Guid.Empty ? null : DocumentService.GetCaseFolder(model.Id);
            
            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(CaseFolderBrowserFilter).Name;

            var filter = bindingContext.Model as CaseFolderBrowserFilter ?? new CaseFolderBrowserFilter();

            filter.DocumentFilter = new DocumentFilter();
            filter.HolderFilter = new CaseFolderHolderFilter();

            // Si exite un filtro en sesión, lo precargamos            
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<CaseFolderBrowserFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;
                filter.ShowOnlyLinked = sessionFilter.ShowOnlyLinked;
                filter.IsArchived = sessionFilter.IsArchived;

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");
            filter.ShowOnlyLinked = helper.BindBool("showOnlyLinked");
            filter.IsArchived = helper.BindBool("archived");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (CaseFolderBrowserFilter));
        }
    }
}
