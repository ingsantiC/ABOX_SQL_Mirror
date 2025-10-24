namespace Adapting.Core.Workflow.Keywords
{    
    using System.ComponentModel.Composition;    
    using Interfaces;
    using Metadata;

    [Export(typeof(IWorkflowKeyword))]
    public class CurrentContentDateCreatedKeyword : IWorkflowKeyword
    {
        public WorkflowKeyword GetValue(WorkflowContextBase context)
        {
            var result = new WorkflowKeyword(GetFieldType(), GetDisplayName(), GetDescription())
            {
                FieldType = FieldType.Date,
                Value = string.Empty
            };

            if (context != null && context.Content != null)
            {
                result.Value = context.Content.DateCreated.ToShortDateString();
            }

            return result;
        }

        public string GetDescription()
        {
            return "Obtiene la fecha de alta del contenido actual";
        }

        public string GetDisplayName()
        {
            return "Fecha de alta del contenido actual";
        }

        public string GetFieldType()
        {
            return FieldType.Date;
        }
    }
}
