using System.Linq;

namespace Adapting.Network.Domain.Messaging
{
    using System.Collections.Generic;
    using System.Security.Principal;
    using Common.Messaging;
    using Common.Validation;
    using Core.Contents;
    using Core.Membership;
    using Microsoft.Practices.ServiceLocation;
    using Network.Domain.Messaging;

    public class UserActrenListAddress : IMultipleAddress
    {
        private readonly IList<ISingleAddress> addresses = new List<ISingleAddress>();
        private readonly IList<System.Guid> contentss =  new List<System.Guid>();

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

        public UserActrenListAddress AddExternalAddresses(IMultipleAddress multipleAddresses)
        {
            foreach (var singleAddress in multipleAddresses.Addresses.Where(singleAddress => !this.addresses.Contains(singleAddress)))
            {
                this.addresses.Add(singleAddress);
            }
            return this;
        }

        public UserActrenListAddress(IEnumerable<User> list)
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
        }

        public UserActrenListAddress(IEnumerable<User> list, IEnumerable<UserGroup> userGroupList, IList<StaticContent> contents)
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

            if (contents != null)
            {
                foreach (var contenido in contents)
                {
                   contentss.Add(contenido.Id);
                    
                }
            }

            if (userGroupList != null)
            {
                foreach (var userGroup in userGroupList)
                {
                    foreach (var user in userGroup.Users)
                    {
                            if (ValidUser(user))
                            {
                                var userAddress = new UserAddress(user);

                                if (!addresses.Contains(userAddress))
                                {
                                    addresses.Add(userAddress);
                                }
                            }
                    }
                }
            }

            
        }

        private bool ValidUser(User user)
        {
            if (!user.AllowMailing)
            {
                return false;
            }

            if (!ValidationHelpers.IsEmail(user.Email))
            {
                return false;
            }

            return true;
        }

        public UserActrenListAddress(IEnumerable<User> list, IEnumerable<string> extraList)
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
        }
    }
}
