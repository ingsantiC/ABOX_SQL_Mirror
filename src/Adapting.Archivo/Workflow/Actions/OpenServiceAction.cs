using System.Collections.Generic;
using System.ComponentModel.Composition;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Core.Workflow;
using Adapting.Core.Workflow.Actions;

namespace Adapting.Archivo.Workflow.Actions
{
     [Export(typeof(IWorkflowAction))]
    public class OpenServiceAction : IWorkflowAction
    {
        public IServiceService ServiceService { get; set; }
        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> actionParams)
        {
           var service = (Service)(context.Content);
            if (service != null)
            {
                ServiceService.OpenService(service);
                return new WorkflowResult(true);
            }

            return new WorkflowResult(false);
        }

        public WorkflowResult Validate(WorkflowAction workflowAction)
        {
           return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Acción para abrir un servicio que se encuentra cerrado";
        }

        public string GetDisplayName()
        {
            return "Reabrir servicio";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>();
        }
    }
}
