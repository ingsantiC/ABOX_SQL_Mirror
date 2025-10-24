namespace Adapting.Network.Binders
{
    using System;
    using System.Web;
    using System.Web.Mvc;
    using Common.Licensing;
    using Common.Providers;
    using Core.Contents;
    using Core.Membership;
    using Core.Models.Workflow;
    using Core.Web.Binding;
    using Core.Workflow;

    public class WorkflowListViewModelBinder : IFilteredModelBinder
    {
        private IWorkflowService WorkflowService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as WorkflowListViewModel ?? new WorkflowListViewModel();          

            return model;

        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(WorkflowListViewModel));
        }
    }
}
