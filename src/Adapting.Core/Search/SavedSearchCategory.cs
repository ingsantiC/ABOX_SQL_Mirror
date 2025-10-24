namespace Adapting.Core.Search
{
    using System;
    using Common;
    using System.Collections.Generic;
    using Common.Culture;
    using NHibernate.Validator.Constraints;

    public class SavedSearchCategory : PersistentObjectWithTypedId<Guid>
    {
        public SavedSearchCategory()
        {
            SavedSearchs = new List<SavedSearch>();
        }

        [Length(Max = 50)]
        [NotNullNotEmpty]
        [DomainSignature]
        public virtual string Code { get; set; }

        [NotNullNotEmpty]
        public virtual CultureString Name { get; set; }

        public virtual CultureString Description { get; set; }

        public virtual DateTime DateCreated { get; set; }

        public virtual DateTime DateModified { get; set; }

        public virtual IList<SavedSearch> SavedSearchs { get; set; }
    }
}
