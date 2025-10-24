using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using Adapting.Archivo.Domain;
using Adapting.Core.Workflow;
using Adapting.Core.Workflow.Guards;

namespace Adapting.Archivo.Workflow.Guards
{
    [Export(typeof(IWorkflowGuard))]
    public class IsServiceNoEmptyGuard : IWorkflowGuard
    {

        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowGuardParam> guardParams)
        {
            Service service = context.Content as Service;
            if (service == null) return new WorkflowResult(false, "El servicio no puede ser nulo.");

            if ((service.ServiceContainerStates != null && service.ServiceContainerStates.Count > 0) || (service.ServiceDocumentStates != null && service.ServiceDocumentStates.Count > 0))
            {
                return new WorkflowResult(true);
            }
            else
            {
                if ((service.ServiceContainerStatesQO != null && service.ServiceContainerStatesQO.Count() > 0) || (service.ServiceDocumentStatesQO != null && service.ServiceDocumentStatesQO.Count() > 0))
                {
                    return new WorkflowResult(true);
                }
                string message = string.Format("El servicio \"{0}\" no tiene elementos para prestar", service.Name);
                return new WorkflowResult(false, message);
            }
        }

        public WorkflowResult Validate(WorkflowGuard workflowGuard)
        {
            if (workflowGuard.WorkflowGuardParams.Count != 0)
            {
                const string errorMessage = "La guarda \"IsServiceNoEmptyGuard\" no debe tener parámetros.";
                return new WorkflowResult(false, errorMessage);
            }
            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Indica si el servicio tiene al menos un documento o contenedo solicitado.";
        }

        public string GetDisplayName()
        {
            return "Servicio no vacio.";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>();
        }
    }
}
