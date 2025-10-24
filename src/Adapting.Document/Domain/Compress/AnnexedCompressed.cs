using System;

namespace Adapting.Document.Domain.Compress
{
    using Adapting.Common;
    using NHibernate.Validator.Constraints;

    public class AnnexedCompressed : PersistentObject
    {
        public virtual string CodeDoc { get; set; }
        public virtual string Name { get; set; }

        [NotNullNotEmpty]
        public virtual string Code { get; set; }

        public virtual string Description { get; set; }

        public virtual string Author { get; set; }

        [NotNullNotEmpty]
        public virtual DateTime DateCreated { get; set; }
        public virtual long Size { get; set; }
        public virtual string Extension { get; set; }
        public virtual string Path { get; set; }
    }
}
