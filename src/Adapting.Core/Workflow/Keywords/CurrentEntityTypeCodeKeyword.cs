namespace Adapting.Core.Workflow.Keywords
{
    using System.ComponentModel.Composition;    
    using Interfaces;
    using Metadata;

    [Export(typeof(IWorkflowKeyword))]
    public class CurrentEntityTypeCodeKeyword : IWorkflowKeyword
    {
        public WorkflowKeyword GetValue(WorkflowContextBase context)
        {
            var result = new WorkflowKeyword(GetFieldType(), GetDisplayName(), GetDescription())
            {                
                Value = string.Empty
            };

            if (context != null && context.Content != null && context.Content.EntityType != null)
            {
                result.Value = context.Content.EntityType.Code;
            }

            return result;
        }

        public string GetDescription()
        {
            return "Obtiene el código del tipo de la entidad actual";
        }

        public string GetDisplayName()
        {
            return "Tipo de la entidad actual";
        }

        public string GetFieldType()
        {
            return FieldType.String;
        }
    }
}
