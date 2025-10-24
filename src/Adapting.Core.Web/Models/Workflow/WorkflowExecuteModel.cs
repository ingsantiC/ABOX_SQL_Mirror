namespace Adapting.Core.Models.Workflow
{
    using System;
    using Common.Culture;
    using Core.Web.Models;

    public class WorkflowExecuteModel : BaseViewModel
    {
        public Guid ItemId { get; set; }

        public string TransitionName { get; set; }

        public CultureString Comments { get; set; }
    }
}
