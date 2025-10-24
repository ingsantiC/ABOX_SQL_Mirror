namespace Adapting.Core.Workflow.Keywords
{
    using System.ComponentModel.Composition;    
    using Interfaces;
    using Metadata;

    /// <summary>
    /// Obtiene el código del contenido actual
    /// </summary>
    [Export(typeof(IWorkflowKeyword))]
    public class CurrentContentCodeKeyword : IWorkflowKeyword
    {
        public WorkflowKeyword GetValue(WorkflowContextBase context)
        {
            var result = new WorkflowKeyword(GetFieldType(), GetDisplayName(), GetDescription())
                             {                                 
                                 Value = string.Empty
                             };

            if (context != null && context.Content != null)
            {
                result.Value = context.Content.Code;
            }

            return result;
        }

        public string GetDescription()
        {
            return "Obtiene el código del contenido actual";
        }

        public string GetDisplayName()
        {
            return "Código del contenido actual";
        }

        public string GetFieldType()
        {
            return FieldType.String;
        }
    }
}
