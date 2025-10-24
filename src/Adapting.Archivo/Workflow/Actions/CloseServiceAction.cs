using System.Collections.Generic;
using System.ComponentModel.Composition;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Core.Workflow;
using Adapting.Core.Workflow.Actions;

namespace Adapting.Archivo.Workflow.Actions
{
    [Export(typeof(IWorkflowAction))]
    public class CloseServiceAction : IWorkflowAction
    {
        public IServiceService ServiceService { get; set; }


        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> actionParams)
        {
            var service = (Service)(context.Content);
            if (service != null)
            {
                var validationMessage = ServiceService.CloseServiceValidation(service);
                if (string.IsNullOrEmpty(validationMessage))
                {
                    ServiceService.CloseService(service, null);
                }
                else
                {
                    return new WorkflowResult(false);
                }
            }

            return new WorkflowResult(true);
        }

        public WorkflowResult Validate(WorkflowAction workflowAction)
        {
            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Acción para cerrar un servicio";
        }

        public string GetDisplayName()
        {
            return "Cerrar servicio";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>();
        }
    }
}
