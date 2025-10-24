namespace Adapting.Core.Membership
{
    using Common;  
    using NHibernate.Validator.Constraints;
    using System;

    public class UserPasswordHistory : PersistentObject
    {
        [NotNullNotEmpty]
        public virtual string Password { get; set; }

        [NotNullNotEmpty]
        public virtual string Salt { get; set; }

        [NotNullNotEmpty]
        public virtual User User { get; set; }       
        
    }
}