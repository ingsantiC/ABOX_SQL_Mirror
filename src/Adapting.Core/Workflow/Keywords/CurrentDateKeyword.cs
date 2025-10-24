namespace Adapting.Core.Workflow.Keywords
{
    using System;
    using System.ComponentModel.Composition;        
    using Interfaces;
    using Metadata;
    
    [Export(typeof(IWorkflowKeyword))]    
    public class CurrentDateKeyword : IWorkflowKeyword
    {
        public WorkflowKeyword GetValue(WorkflowContextBase context)
        {
            var result = new WorkflowKeyword(GetFieldType(), GetDisplayName(), GetDescription())
                             {                                 
                                 Value = DateTime.Now.ToShortDateString()
                             };

            return result;
        }

        public string GetDescription()
        {
            return "Obtiene la fecha actual";
        }

        public string GetDisplayName()
        {
            return "Fecha actual";
        }

        public string GetFieldType()
        {
            return FieldType.Date;
        }
    }
}
