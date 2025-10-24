namespace Adapting.AboxReport.Domain
{
    using System;
    using System.Collections.Generic;
    using Core.Application;

    public class StaticContentWorkflowLogs
    {
        public Guid Id { get; set; }

        public Guid WorkflowId { get; set; }

        public string WorkflowName { get; set; }

        public List<WorkflowLog> WorkflowLogs { get; set; }

        public StaticContentWorkflowLogs()
        {
            WorkflowLogs = new List<WorkflowLog>();
        }
    }
}
