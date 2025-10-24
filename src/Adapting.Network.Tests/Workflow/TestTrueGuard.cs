namespace Adapting.Network.Tests.Workflow
{
    using System.Collections.Generic;
    using Adapting.Core.Workflow;
    using Adapting.Core.Workflow.Guards;

    /// <summary>
    /// Representa una guarda que siempre se cumple para hacer pruebas
    /// </summary>
    public class TestTrueGuard : IWorkflowGuard
    {
        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowGuardParam> guardParams)
        {
            return new WorkflowResult(true);
        }

        public WorkflowResult Validate(WorkflowGuard workflowGuard)
        {
            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Guarda para tests. Siempre se cumple.";
        }

        public string GetDisplayName()
        {
            return "Guarda de test";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>();
        }
    }
}
