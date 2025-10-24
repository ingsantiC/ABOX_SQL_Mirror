namespace Adapting.Mailing.Messaging
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Messaging;
    using Core.Membership;
    using Domain;
    using Network.Domain.Messaging;

    public class MailingAddress : IMultipleAddress
    {
        private readonly IList<ISingleAddress> addresses = new List<ISingleAddress>();
        private readonly IList<System.Guid> contents;
        private MailList mailList;

        public MailingAddress(MailList mailList)
        {
            this.mailList = mailList;

            if (mailList == null)
            {
                throw new ArgumentException("La lista de correos no puede ser Null");
            }

            if (mailList.Users != null)
            {
                foreach (var user in mailList.Users)
                {
                    AddUserToAddresses(user);
                }
            }

            if (mailList.Contacts != null)
            {
                foreach (var contact in mailList.Contacts)
                {
                    AddContactToAddresses(contact);
                }
            }

            if (mailList.Roles != null)
            {
                foreach (var role in mailList.Roles)
                {
                    foreach (var user in role.Users)
                    {
                        AddUserToAddresses(user);
                    }
                }
            }

            if (mailList.Organizations != null)
            {
                foreach (var organization in mailList.Organizations)
                {
                    foreach (var user in organization.Users)
                    {
                        AddUserToAddresses(user);
                    }
                }
            }

            if (mailList.UserTypes != null)
            {
                foreach (var userType in mailList.UserTypes)
                {
                    foreach (var user in userType.Users)
                    {
                        AddUserToAddresses(user);
                    }
                }
            }

            if (mailList.NotRegisteredMails != null)
            {
                foreach (var mail in mailList.NotRegisteredMails)
                {
                    if (this.addresses.Where(x => x.Address == mail).Count() == 0)
                    {
                        var address = new MailAddress("Not Registered User", mail);
                        addresses.Add(address);
                    }
                }
            }
        }

        public IEnumerable<ISingleAddress> Addresses
        {
            get { return addresses; }
        }

        public IEnumerable<System.Guid> Contents
        {
            get { return this.contents; }
        }

        private void AddUserToAddresses(User user)
        {
            if (user.AllowMailing && user.Enabled)
            {
                var address = new MailAddress(user.FullName, user.Email);

                if (!addresses.Contains(address))
                {
                    addresses.Add(address);
                }
            }

        }

        private void AddContactToAddresses(Contact contact)
        {
            if (contact.LOPD)
            {
                var address = new MailAddress(string.Format("{0} {1}",contact.FirstName, contact.LastName), contact.Email);

                if (!addresses.Contains(address))
                {
                    addresses.Add(address);
                }
            }

        }
    }
}
