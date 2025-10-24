using System.Collections.Generic;
using System.ComponentModel.Composition;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Core.Workflow;
using Adapting.Core.Workflow.Guards;

namespace Adapting.Archivo.Workflow.Guards
{
    [Export(typeof(IWorkflowGuard))]
    public class IsServiceOkToCloseGuard : IWorkflowGuard
    {
        public IServiceService ServiceService { get; set; }
        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowGuardParam> guardParams)
        {
            Service service = (Service)(context.Content);
            if (service != null)
            {
                var validationMessage = ServiceService.CloseServiceValidation(service);

                if (string.IsNullOrEmpty(validationMessage))
                {
                    return new WorkflowResult(true);
                }
                else
                {
                    string message = string.Format("El servicio \"{0}\" no puede ser cerrado. " + validationMessage, service.Name);
                    return new WorkflowResult(false, message);
                }
            }
            return new WorkflowResult(false);
        }

        public WorkflowResult Validate(WorkflowGuard workflowGuard)
        {
            if (workflowGuard.WorkflowGuardParams.Count != 0)
            {
                const string errorMessage = "La guarda \"IsReturnDateToExpired\" no debe tener parámetros.";
                return new WorkflowResult(false, errorMessage);
            }
            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Valida que los documentos y contenedores hayan sido devueltos para poder cerrar el servicio.";
        }

        public string GetDisplayName()
        {
            return "Servicio listo para cerrar";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>();
        }
    }
}
