namespace Adapting.Network.Web.Models.Membership
{
    using System;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.Models;
    using Web;

    public class UserGroupViewModel : ViewModel<UserGroup, Guid>
    {
        public string UsersIds { get; set; }
    }
}