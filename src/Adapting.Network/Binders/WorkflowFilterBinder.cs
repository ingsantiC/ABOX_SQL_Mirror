namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Portal;
    using Core.Web.Binding;
    using Core.Web.Models.Workflow;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;

    public class WorkflowFilterBinder : IFilteredModelBinder
    {
        public ISiteService SiteService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(WorkflowFilter).Name;

            var filter = bindingContext.Model as WorkflowFilter ?? new WorkflowFilter();

            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                // Aplico el filtro almacenado en la de sesión            
                var sessionFilter = session.GetValue<WorkflowFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;
                filter.EntityName = sessionFilter.EntityName;

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");
            filter.EntityName = helper.BindText("entity");

            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(WorkflowFilter));
        }
    }
}
