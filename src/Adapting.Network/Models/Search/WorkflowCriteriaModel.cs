namespace Adapting.Network.Models.Search
{
    using System.Collections.Generic;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Core.Workflow;
    using Microsoft.Practices.ServiceLocation;

    public class WorkflowCriteriaModel : CriteriaModel
    {
        public Workflow Workflow { get; set; }
        
        public SelectList States { get; set; }

        public IList<StateInfo> GetWorkflowStates(IPrincipal principal)
        {
            var list = new List<StateInfo>();

            if (this.Workflow != null && principal != null)
            {
                var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();

                return workflowService.GetAllWorkflowStatesByUser(this.Workflow, principal);
            }

            return list;
        }
    }
}
