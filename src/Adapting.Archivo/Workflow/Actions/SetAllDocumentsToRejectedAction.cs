using System.Collections.Generic;
using System.ComponentModel.Composition;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Core.Workflow;
using Adapting.Core.Workflow.Actions;

namespace Adapting.Archivo.Workflow.Actions
{
    [Export(typeof(IWorkflowAction))]
    public class SetAllDocumentsToRejectedAction : IWorkflowAction
    {
        public IServiceService ServiceService { get; set; }

        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> actionParams)
        {
            Service service = context.Content as Service;
            if (service == null) return new WorkflowResult(false);

            var serviceDocumentsState = service.ServiceDocumentStates;
            foreach (var serviceDocument in serviceDocumentsState)
            {
                serviceDocument.State = "Rechazado";
                ServiceService.SaveServiceDocumentState(serviceDocument);
            }
            return new WorkflowResult(true);
        }

        public WorkflowResult Validate(WorkflowAction workflowAction)
        {
            if (workflowAction.WorkflowParams.Count != 0)
            {
                const string errorMessage = "La acción \"SetAllDocumentsToRejected\" no debe tener parámetros.";
                return new WorkflowResult(false, errorMessage);
            }
            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Cada solicitud de documento cambia a rechazada.";
        }

        public string GetDisplayName()
        {
            return "Marcar documentos como rechazados";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>();
        }
    }
}
