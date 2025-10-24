namespace Adapting.Network.Domain.Messaging
{
    using System.Collections.Generic;
    using Adapting.Core.Contents;
    using Common.Messaging;
    using Common.Validation;
    using Core.Membership;
    using NHibernate.Validator.Util;

    public class UserListAddress : IMultipleAddress
    {
        private readonly IList<ISingleAddress> addresses = new List<ISingleAddress>();
        private readonly IList<System.Guid> contentss = new List<System.Guid>();
        /// <summary>
        /// Obtiene la colección de direcciones a usar.
        /// </summary>
        /// <value>Las direcciones.</value>
        public IEnumerable<ISingleAddress> Addresses
        {
            get { return this.addresses; }
        }
        public IEnumerable<System.Guid> Contents
        {
            get { return this.contentss; }
        }

        public UserListAddress(IEnumerable<User> list)
        {
            foreach (var user in list)
            {
                if (ValidUser(user))
                {
                    addresses.Add(new UserAddress(user));
                    
                }
               
            }
        }

        public UserListAddress(IEnumerable<User> list, IEnumerable<string> extraList, IList<StaticContent> contents = null)
        {
            if (list != null)
            {
                foreach (var user in list)
                {
                    if (ValidUser(user))
                    {
                        addresses.Add(new UserAddress(user));
                    }
                }
            }

            if (extraList != null)
            {
                foreach (var extra in extraList)
                {
                    var userAddress = new UserAddress(extra.TrimEnd('\r'));
                    if (!addresses.Contains(userAddress))
                    {
                        addresses.Add(userAddress);
                    }
                }
            }

            if (contents != null)
            {
                foreach (var contenido in contents)
                {
                    contentss.Add(contenido.Id);

                }
            }
        }

        private bool ValidUser(User user)
        {
            if(!user.AllowMailing)
            {
                return false;
            }

            if(!ValidationHelpers.IsEmail(user.Email))
            {
                return false;
            }

            return true;
        }
    }
}
