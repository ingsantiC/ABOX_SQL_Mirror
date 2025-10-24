namespace Adapting.Network.Models.Portal
{
    using Core.Application;
    using Core.Membership;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using System;

    public class StatsResetViewModel : FormViewModel<EventLog, int>
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime LimitDate { get; set; }

        public User User { get; set; }

        public override bool IsNew()
        {
            return this.Id == 0;
        }

        public override void UpdateItem(EventLog item)
        {
            
        }

        public override void Validate(System.Web.Mvc.Controller controller)
        {
            if (StartDate>EndDate)
            {
                controller.ModelState.AddModelError("startDate",controller.S("DateStartLessThanDateEnd", "Messages") );
            }

            if (LimitDate < StartDate)
            {
                controller.ModelState.AddModelError("startDate", controller.S("CantDeleteStatsDateGreaterThan", "Messages") + LimitDate.ToLocalTime().ToShortDateString());
            }

            if (LimitDate < EndDate)
            {
                controller.ModelState.AddModelError("endDate", controller.S("CantDeleteStatsDateGreaterThan", "Messages") + LimitDate.ToLocalTime().ToShortDateString());
            }

        }
    }
}
