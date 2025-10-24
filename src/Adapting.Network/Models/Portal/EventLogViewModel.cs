namespace Adapting.Network.Web.Models.Portal
{
    using System;
    using Adapting.Core.Application;
    using Adapting.Core.Web.Models;

    [Obsolete("User EventLogFormViewModel o EventLogListViewModel")]
    public class EventLogViewModel : ListViewModel<EventLog>
    {
        public string Title { get; set; }
    }
}
