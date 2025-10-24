namespace Adapting.Document.Workflow.Actions
{
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Text;
    using Core.Workflow;
    using Core.Workflow.Actions;
    using Microsoft.Practices.ServiceLocation;
    using Services;

    /// <summary>
    /// Activa la versión, archiva las versiones y desactiva si había alguna versión posterior.
    /// También tiene en cuenta si había alguna versión enganchada a algún hueco del expediente para actuarlizarla
    /// </summary>
    [Export(typeof(IWorkflowAction))]
    public class ActiveVersionAction : IWorkflowAction
    {
        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> actionParams)
        {
            if (context == null)
            {
                return new WorkflowResult(false, "El contexto al ejecutar \"ActiveVersionAction\" no puede ser nulo.");
            }

            if (context.Content == null)
            {
                return new WorkflowResult(false, "El contenido no puede ser nulo.");
            }

            var document = context.Content as Domain.Document;

            if (document == null)
            {
                return new WorkflowResult(false, "El contenido no puede convertir a un documento.");
            }

            
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            if (!document.IsActive)
            {
                documentService.ActivateVersion(document);
            }
            
            return new WorkflowResult(true);
        }

        public WorkflowResult Validate(WorkflowAction workflowAction)
        {
            if (!DocumentSettings.Current.HasVersions)
            {
                return new WorkflowResult(false, "Para utilizar la acción \"ActiveVersion\" deben estar habilitadas las versiones");
            }

            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            var sb = new StringBuilder();

            sb.Append("Marca el documento como la versión activa, realizando las siguientes acciones:");

            sb.Append("1.- Archivar las versiones antiguas.");

            sb.Append("2.- Si hay una versión activa que es más nueva, la marca como no activa, sin archivarla.");

            sb.Append("3.- Si existe una versión enganchada a un hueco de un expediente, actualiza el hueco con la nueva versión activa.");

            return sb.ToString();
        }

        public string GetDisplayName()
        {
            return "Activar versión";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>();
        }
    }
}
