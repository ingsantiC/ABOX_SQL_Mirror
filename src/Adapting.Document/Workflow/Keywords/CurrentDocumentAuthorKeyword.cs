namespace Adapting.Document.Workflow.Keywords
{
    using System.ComponentModel.Composition;    
    using Core.Interfaces;
    using Core.Metadata;
    using Core.Workflow;
    using Domain;

    /// <summary>
    /// Obtiene el autor del documento, expediente o carpeta actual
    /// </summary>
    [Export(typeof(IWorkflowKeyword))]
    public class CurrentDocumentAuthorKeyword : IWorkflowKeyword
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
                keywordValue = document.Author;
            }
            else
            {
                var caseFolder = context.Content as CaseFolder;

                if (caseFolder != null)
                {
                    keywordValue = caseFolder.Author;
                }
                else
                {
                    var folder = context.Content as Folder;

                    if (folder != null)
                    {
                        keywordValue = folder.Author;
                    }
                }
            }

            result.Value = keywordValue;

            return result;
        }

        public string GetDescription()
        {
            return "Obtiene el autor del documento/expediente o carpeta actual";
        }

        public string GetDisplayName()
        {
            return "Autor del documento,expediente o carpeta actual";
        }

        public string GetFieldType()
        {
            return FieldType.String;
        }
    }
}
