namespace Adapting.Network.Tests.Workflow
{
    using System.Collections.Generic;
    using Adapting.Core.Workflow;
    using Adapting.Core.Workflow.Guards;

    /// <summary>
    /// Representa una guarda que nunca se cumple para hacer pruebas
    /// </summary>
    public class TestFalseGuard : IWorkflowGuard
    {
        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowGuardParam> guardParams)
        {
            return new WorkflowResult(false);
        }

        public WorkflowResult Validate(WorkflowGuard workflowGuard)
        {
            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Guarda para tests. Nunca se cumple.";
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