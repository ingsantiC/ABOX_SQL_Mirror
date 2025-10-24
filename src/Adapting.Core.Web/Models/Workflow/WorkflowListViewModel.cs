namespace Adapting.Core.Models.Workflow
{
    using Core.Web.Models;
    using Core.Workflow;

    public class WorkflowListViewModel : ListViewModel<Workflow>
    {
        /// <summary>
        /// Indica si en la licencia actual se permite el alta de workflows
        /// </summary>
        public bool IsNewWorkflowEnabled { get; set; }
    }
}
