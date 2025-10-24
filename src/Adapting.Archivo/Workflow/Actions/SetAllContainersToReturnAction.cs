using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Core.Workflow;
using Adapting.Core.Workflow.Actions;

namespace Adapting.Archivo.Workflow.Actions
{
    [Export(typeof(IWorkflowAction))]
    public class SetAllContainersToReturnAction : IWorkflowAction
    {
        public IServiceService ServiceService { get; set; }

        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> actionParams)
        {
            Service service = context.Content as Service;
            if (service == null) return new WorkflowResult(false);

            var serviceContainersState = service.ServiceContainerStates;
            ServiceService.DevolverContenedores(serviceContainersState.ToList());
            return new WorkflowResult(true);
        }

        public WorkflowResult Validate(WorkflowAction workflowAction)
        {
            if (workflowAction.WorkflowParams.Count != 0)
            {
                const string errorMessage = "La acción \"SetAllContainersToReturn\" no debe tener parámetros.";
                return new WorkflowResult(false, errorMessage);
            }
            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Cambia el estado de los contenedores a devuelto y pasa la solicitud a cerrada";
        }

        public string GetDisplayName()
        {
            return "Marcar contenedores como devueltos";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>();
        }
    }
}
