namespace Adapting.Network.Web.Models.Portal
{
    using System;
    using System.Collections.Generic;
    using Adapting.Core.Application;
    using Adapting.Core.Portal;
    using Adapting.Core.Web.Models;

    public class ConfigurationViewModel : ViewModel<ConfigurationEntry, Guid>
    {
        public IEnumerable<SiteView> SiteViews { get; set; }

        public IDictionary<string, IList<ConfigurationEntry>> ConfigurationSections { get; set; }
    }
}
