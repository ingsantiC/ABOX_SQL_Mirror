namespace Adapting.Core.Workflow.Keywords
{
    using System;
    using System.ComponentModel.Composition;    
    using Interfaces;
    using Metadata;

    [Export(typeof(IWorkflowKeyword))]
    public class CurrentContentDateModifiedKeyword : IWorkflowKeyword
    {
        public WorkflowKeyword GetValue(WorkflowContextBase context)
        {
            var result = new WorkflowKeyword(GetFieldType(), GetDisplayName(), GetDescription())
            {
                Value = string.Empty
            };

            if (context != null && context.Content != null)
            {
                result.Value = context.Content.DateModified.ToShortDateString();
            }

            return result;
        }

        public string GetDescription()
        {
            return "Obtiene la fecha de modificación del contenido actual";
        }

        public string GetDisplayName()
        {
            return "Fecha de modificación del contenido actual";
        }

        public string GetFieldType()
        {
            return FieldType.Date;
        }
    }
}

