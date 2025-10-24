namespace Adapting.Network.Services.CodeGenerators.Context
{
    using Adapting.Common.Interfaces;
    using Adapting.Core.Workflow;

    public class WorkflowCodeGenerationContext : ICodeGenerationContext
    {
        public IWorkflowService WorkflowService { get; set; }

        public WorkflowCodeGenerationContext(IWorkflowService workflowService)
        {
            this.WorkflowService = workflowService;
        }
    }
}
