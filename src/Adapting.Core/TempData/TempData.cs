namespace Adapting.Core.TempData
{
    using System;
    using Common;
    using Common.Interfaces;
    using NHibernate.Validator.Constraints;
    public class TempData : PersistentObjectWithTypedId<Guid>, IEntityBase
    {
        [NotNullNotEmpty]
        public virtual string Code { get; set; }
        public virtual string Value { get; set; }
        public virtual DateTime DateToExpire { get; set; }
        public virtual string Username { get; set; }

        [NotNullNotEmpty]
        public virtual string Description { get; set; }
        public virtual DateTime DateCreated { get; set; }
        public virtual DateTime DateModified { get; set; }
    }
}
