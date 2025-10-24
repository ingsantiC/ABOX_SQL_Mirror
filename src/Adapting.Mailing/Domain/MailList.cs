namespace Adapting.Mailing.Domain
{
    using System;
    using System.Collections.Generic;
    using Common;
    using Core.Membership;

    public class MailList : PersistentObjectWithTypedId<Guid>, ICloneable
    {
        public virtual Mailing Mailing { get; set; }
        public virtual IList<User> Users { get; set; }
        public virtual IList<UserType> UserTypes { get; set; }
        public virtual IList<Contact> Contacts { get; set; }
        public virtual IList<Role> Roles { get; set; }
        public virtual IList<Organization> Organizations { get; set; }
        public virtual IList<string> NotRegisteredMails { get; set; }

        public virtual object Clone()
        {
            var mailListClone = new MailList();

            return mailListClone;
        }
    }
}
