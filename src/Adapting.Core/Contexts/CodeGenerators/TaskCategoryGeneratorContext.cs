namespace Adapting.Network.Services.CodeGenerators.Context
{
    using Common.Interfaces;
    using Core.Tasks;

    public class TaskCategoryGeneratorContext : ICodeGenerationContext
    {
        public ITaskService TaskService { get; set; }

        public TaskCategoryGeneratorContext(ITaskService taskService)
        {
            this.TaskService = taskService;
        }
    }
}
