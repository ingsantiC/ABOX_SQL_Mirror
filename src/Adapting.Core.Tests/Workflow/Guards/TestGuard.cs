namespace Adapting.Core.Tests.Workflow.Guards
{
    using System.Collections.Generic;
    using Core.Workflow;
    using Core.Workflow.Guards;

    /// <summary>
    /// Representa una guarda que siempre se cumple para hacer pruebas
    /// Solamente requiere que haya parámetros.
    /// </summary>
    public class TestGuard : IWorkflowGuard
    {
        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowGuardParam> guardParams)
        {
            if (guardParams.Count == 0)
            {
                return new WorkflowResult(false, "Se requiere por lo menos un parámetro.");
            }

            return new WorkflowResult(true);
        }

        public WorkflowResult Validate(WorkflowGuard workflowGuard)
        {
            if (workflowGuard.WorkflowGuardParams.Count == 0)
            {
                return new WorkflowResult(false, "Se requiere por lo menos un parámetro.");
            }

            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Guarda para realizar tests";
        }

        public string GetDisplayName()
        {
            return "Guarda de test";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>()
                       {
                           new WorkflowArgumentInfo("TestParam", string.Empty, string.Empty, 1, 1, string.Empty)
                       };
        }
    }
}