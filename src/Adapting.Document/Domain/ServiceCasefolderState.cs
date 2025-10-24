using System;

namespace Adapting.Document.Domain
{
    using Adapting.Common;

    public class ServiceCasefolderState : PersistentObjectWithTypedId<Guid>
    {
        public virtual string State { get; set; }
        public virtual bool IsClosed { get; set; }
        public virtual bool IsArchived { get; set; }
        public virtual DateTime DateCreated { get; set; }
        public virtual DateTime DateModified { get; set; }
        public virtual string Name { get; set; }
        public virtual Guid ServiceId { get; set; }
        public virtual Guid? ContainerId { get; set; }
        public virtual Guid? FolderId { get; set; }
    }
}
