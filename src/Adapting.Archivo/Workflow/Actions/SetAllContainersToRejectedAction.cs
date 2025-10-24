using System.Collections.Generic;
using System.ComponentModel.Composition;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Core.Metadata;
using Adapting.Core.Workflow;
using Adapting.Core.Workflow.Actions;
using Adapting.Document.Services;

namespace Adapting.Archivo.Workflow.Actions
{
    [Export(typeof(IWorkflowAction))]
    public class SetAllContainersToRejectedAction : IWorkflowAction
    {
        public IServiceService ServiceService { get; set; }

        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> actionParams)
        {
            Service service = context.Content as Service;
            if (service == null) return new WorkflowResult(false);

            var serviceContainersState = service.ServiceContainerStates;
            foreach (var serviceContainer in serviceContainersState)
            {
                serviceContainer.State = "Rechazado";
                ServiceService.SaveServiceContainerState(serviceContainer);
                if (serviceContainer.Container != null)
                {
                    var serviceDocumentsState = ServiceService.FindAllServiceDocumentState(service, serviceContainer.Container);
                    foreach (var serviceDocument in serviceDocumentsState)
                    {
                        serviceDocument.State = "Rechazado";
                        ServiceService.SaveServiceDocumentState(serviceDocument);
                    }
                }
            }
            return new WorkflowResult(true);
        }

        public WorkflowResult Validate(WorkflowAction workflowAction)
        {
            if (workflowAction.WorkflowParams.Count != 0)
            {
                const string errorMessage = "La acción \"SetAllContainersToRejected\" no debe tener parámetros.";
                return new WorkflowResult(false, errorMessage);
            }
            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Cambia el estado de la solicitud de contenedores y sus documentos a rechazados";
        }

        public string GetDisplayName()
        {
            return "Marcar contenedores como rechazados";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>();
        }
    }
}
