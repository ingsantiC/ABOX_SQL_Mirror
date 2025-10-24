using Adapting.Core.Metadata;
using Adapting.Core.Template;
using NHibernate.Type;

namespace Adapting.Document.Domain
{
    using System;
    using System.Collections.Generic;
    using Common;
    using Common.Interfaces;
    using Core.Contents;
    using Core.Membership;

    public class RequestForm : PersistentObjectWithTypedId<Guid>, IEntity<Guid>
    {
        public virtual DateTime DateCreated { get; set; }
        public virtual DateTime DateModified { get; set; }
        public virtual string Name { get; set; }

        public virtual string Code { get; set; }

        public virtual User DefaultUser { get; set; }
        public virtual Template Template { get; set; }


        public virtual IList<EntityTypeBase> DocTypes { get; set; }
        public virtual IList<RequestFormField> Fields { get; set; }

    }
}
