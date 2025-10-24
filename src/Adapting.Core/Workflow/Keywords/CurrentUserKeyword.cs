namespace Adapting.Core.Workflow.Keywords
{
    using System.ComponentModel.Composition;    
    using Interfaces;
    using Metadata;

    [Export(typeof(IWorkflowKeyword))]  
    public class CurrentUserKeyword : IWorkflowKeyword
    {
        public WorkflowKeyword GetValue(WorkflowContextBase context)
        {
            var result = new WorkflowKeyword(GetFieldType(), GetDisplayName(), GetDescription())
            {                
                Value = string.Empty
            };

            if (context != null && context.User != null)
            {
                result.Value = context.User.Identity.Name;
            }

            return result;
        }

        public string GetDescription()
        {
            return "Obtiene el código de usuario del usuario actual";
        }

        public string GetDisplayName()
        {
            return "Código de usuario";
        }

        public string GetFieldType()
        {
            return FieldType.String;
        }
    }
}
