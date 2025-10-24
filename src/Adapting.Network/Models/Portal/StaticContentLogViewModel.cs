namespace Adapting.Network.Web.Models.Portal
{
    using System.Collections.Generic;
    using Adapting.Core.Application;
    using Adapting.Core.Web.Models;

    public class StaticContentLogViewModel : ViewModel<StaticContentLog>
    {
        public StaticContentLogFilter Filter { get; set; }

        public IDictionary<string, string> Modules { get; set; }
    }
}