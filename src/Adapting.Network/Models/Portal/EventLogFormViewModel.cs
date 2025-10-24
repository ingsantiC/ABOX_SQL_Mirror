namespace Adapting.Network.Models.Portal
{
    using System;
    using Core.Application;
    using Core.Web.Models;

    public class EventLogFormViewModel : FormViewModel<EventLog, int>
    {
        public override bool IsNew()
        {
            return this.Id == 0;
        }

        public override void UpdateItem(EventLog item)
        {
            
        }
    }
}
