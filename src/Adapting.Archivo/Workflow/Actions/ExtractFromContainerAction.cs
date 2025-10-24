using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using Adapting.Archivo.Services;
using Adapting.Core.Workflow;
using Adapting.Core.Workflow.Actions;

namespace Adapting.Archivo.Workflow.Actions
{
    [Export(typeof(IWorkflowAction))]
    public class ExtractFromContainerAction : IWorkflowAction
    {
        public IArchivoService Archivoservice { get; set; }

        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> actionParams)
        {
            Document.Domain.Document document = context.Content as Document.Domain.Document;
            if (document != null)
            {
                var documentselected = new List<Document.Domain.Document>{document};
                var container = Archivoservice.GetContainer(document);
                var cantActualDocs = container.Documents.Count();
                container = Archivoservice.DeleteRelationsContainer(container, documentselected, true);
                if (container.Documents.Count() == cantActualDocs - documentselected.Count())
                    return new WorkflowResult(true);
                else
                {
                    return new WorkflowResult(false);
                }
            }
            return new WorkflowResult(false);
        }

        public WorkflowResult Validate(WorkflowAction workflowAction)
        {
            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Extrae un documento del contenedor";
        }

        public string GetDisplayName()
        {
            return "Extraer documentos";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>();
        }
    }
}
