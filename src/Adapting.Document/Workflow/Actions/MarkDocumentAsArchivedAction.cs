namespace Adapting.Document.Workflow.Actions
{
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using Core.Workflow;
    using Core.Workflow.Actions;
    using Microsoft.Practices.ServiceLocation;
    using Services;
    using Document.Domain;

    /// <summary>
    /// Marca un documento como archivado
    /// </summary>
    [Export(typeof(IWorkflowAction))]
    public class MarkDocumentAsArchivedAction : IWorkflowAction
    {
        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> methodParams)
        {
            if (context == null)
            {
                return new WorkflowResult(false, "El contexto al ejecutar \"MarkDocumentAsArchivedAction\" no puede ser nulo.");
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
            

            document.IsArchived = true;

            documentService.SaveDocument(document, false);

            return new WorkflowResult(true);
          
        }

        /// <summary>
        /// Valida que la acción del xml esta bien definida
        /// Estructura:
        /// <code>
        ///     <action type="MarkDocumentAsArchived" />
        /// </code>
        /// </summary>
        /// <returns></returns>
        public WorkflowResult Validate(WorkflowAction action)
        {
            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Marca un documento como archivado";
        }

        public string GetDisplayName()
        {
            return "Archivar documento";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>();
        }
    }
}
