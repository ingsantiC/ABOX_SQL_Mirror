
using Adapting.Core.Application;
using Adapting.Core.Membership;
using Adapting.Network.Models.Contents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Network.Models.Membership
{
    public class OrganizationsHistoryFormViewModel : HistoryFormViewModelBase<Organization>
    {
        public IList<EventLog> Events { get; set; }
    }
}
