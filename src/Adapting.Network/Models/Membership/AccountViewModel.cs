namespace Adapting.Network.Web.Models.Membership
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.Models;

    public class AccountViewModel : ViewModel<User, Guid>
    {
        public User User { get; set; }

        public SelectList AvailableLanguages { get; set; }

        public string ConfirmPassword { get; set; }
    }
}