using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Core.Interfaces;
using Adapting.Core.Metadata;
using Adapting.Core.Web.Attributes;
using Adapting.Core.Web.Binding;
using Adapting.Core.Web.Extensions;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Filters
{
    using Adapting.Core.Workflow;
    [MultipleTransitionFilter(typeof(Service))]
    public class ServiceMultipleTransitionFilter : IMultipleTransitionFilter
    {
        public EntityTypeBase EntityType { get; set; }
        public Workflow Workflow { get; set; }
        public MultipleTransitionFilterType MultipleTransitionFilterType { get; set; }
        public string Transition { get; set; }
        public IEnumerable<Workflow> AllWorkflows { get; set; }
        public IList<ServiceType> ServiceTypes { get; set; } 
        public void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var serviceService = ServiceLocator.Current.GetInstance<IServiceService>();
            var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();
            this.EntityType = helper.BindEntityByGuidOrString("hServiceTypeId", serviceService.GetServiceType, serviceService.GetServiceType);
            this.Workflow = helper.BindEntityByGuidOrString("hWorkflowId", workflowService.GetWorkflow, workflowService.GetWorkflow);
            this.AllWorkflows = workflowService.FindAllWorkflowsAvailableWorkflowsByEntity("Service");
            this.Transition = helper.BindText("transition");
            this.ServiceTypes = serviceService.FindAllServiceType();
        }

        public IEnumerable<object> Apply(IEnumerable<object> collection)
        {
            IEnumerable<Service> filterCollection = collection as IEnumerable<Service>;
            if (filterCollection != null)
            {
                if (this.MultipleTransitionFilterType == MultipleTransitionFilterType.Type && this.EntityType != null)
                {
                    filterCollection = filterCollection.Where(x => x.EntityType == this.EntityType);
                }

                if (this.MultipleTransitionFilterType == MultipleTransitionFilterType.Workflow && this.Workflow != null)
                {
                    filterCollection = filterCollection.Where(x => x.EntityType.AssociatedWorkflow == Workflow);
                }
                return filterCollection;
            }
            return collection;
        }

        public void Validate(Controller controller)
        {
            if (this.MultipleTransitionFilterType == MultipleTransitionFilterType.Type && this.EntityType == null)
            {
                controller.ModelState.AddModelError("hServiceTypeId", controller.Resource("Core, SelectType"));
            }

            if (this.MultipleTransitionFilterType == MultipleTransitionFilterType.Workflow && this.Workflow == null)
            {
                controller.ModelState.AddModelError("hWorkflowId", controller.Resource("Core, SelectWorkflow"));
            }
        }
    }
}

