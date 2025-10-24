namespace Adapting.Document.Workflow.Keywords
{
    using System.ComponentModel.Composition;    
    using Core.Interfaces;
    using Core.Metadata;
    using Core.Workflow;
    using Domain;

    /// <summary>
    /// Obtiene el título del documento o expediente actual
    /// </summary>
    [Export(typeof(IWorkflowKeyword))]
    public class CurrentDocumentTitleKeyword : IWorkflowKeyword
    {
        public WorkflowKeyword GetValue(WorkflowContextBase context)
        {
            var result = new WorkflowKeyword(GetFieldType(), GetDisplayName(), GetDescription())
            {                
                Value = string.Empty
            };

            if (context == null || context.Content == null)
            {
                return result;
            }

            var keywordValue = string.Empty;

            var document = context.Content as Document;

            if (document != null)
            {
                keywordValue = document.Title.ToString();
            }
            else
            {
                var caseFolder = context.Content as CaseFolder;

                if (caseFolder != null)
                {
                    keywordValue = caseFolder.Title.ToString();
                }
            }

            result.Value = keywordValue;

            return result;
        }

        public string GetDescription()
        {
            return "Obtiene le título del documento/expediente actual";
        }

        public string GetDisplayName()
        {
            return "Título del documento o expediente actual";
        }

        public string GetFieldType()
        {
            return FieldType.String;
        }
    }
}
