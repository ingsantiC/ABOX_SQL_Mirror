using Adapting.Core.Application;
using Adapting.Core.Membership;
using Adapting.Network.Models.Contents;
using Adapting.Network.Web.Models.Membership;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Network.Web.Models.Membership
{
    public class UsersHistoryFormViewModel : HistoryFormViewModelBase<User>
    {
        public IList<EventLog> Events { get; set; }
    }
}
