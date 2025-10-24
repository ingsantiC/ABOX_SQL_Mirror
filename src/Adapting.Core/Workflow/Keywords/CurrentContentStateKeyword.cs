namespace Adapting.Core.Workflow.Keywords
{
    using System.ComponentModel.Composition;    
    using Interfaces;
    using Metadata;

    [Export(typeof(IWorkflowKeyword))]
    public class CurrentContentStateKeyword : IWorkflowKeyword
    {
        public WorkflowKeyword GetValue(WorkflowContextBase context)
        {
            var result = new WorkflowKeyword(GetFieldType(), GetDisplayName(), GetDescription())
            {            
                Description = this.GetDescription(),
                DisplayName = this.GetDisplayName(),
                Value = string.Empty
            };

            if (context != null && context.Content != null)
            {
                result.Value = context.Content.WorkflowState;
            }

            return result;
        }        

        public string GetFieldType()
        {
            return FieldType.String;
        }

        public string GetDescription()
        {
            return "Obtiene el estado del contenido actual";
        }

        public string GetDisplayName()
        {
            return "Estado actual";
        }
    }
}
