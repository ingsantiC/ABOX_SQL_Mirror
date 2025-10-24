namespace Adapting.Network.Domain.Messaging
{
    using System.Collections.Generic;
    using Common.Messaging;
    using Core.Membership;

    public class RoleAddress : IMultipleAddress
    {
        private readonly IList<ISingleAddress> addresses = new List<ISingleAddress>();
        private readonly IList<System.Guid> contents;
        public IEnumerable<ISingleAddress> Addresses
        {
            get { return addresses; }
        }
        public IEnumerable<System.Guid> Contents
        {
            get { return this.contents; }
        }

        public RoleAddress(Role role)
        {
            foreach (var user in role.Users)
            {
                addresses.Add(new UserAddress(user));
            }
        }
    }
}
