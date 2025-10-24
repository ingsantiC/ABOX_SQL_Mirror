using System;
using System.Runtime.Serialization;

namespace Adapting.Document.Domain
{
    using Adapting.Common;
    using Adapting.Common.Attributes;
    using Adapting.Common.Interfaces;
    using NHibernate.Validator.Constraints;
    using System.Collections.Generic;

    [RegistryEntityAttribute(IsExportable = false, IsImportable = false, IsAjaxImportable = false)]
    [DataContract(Name = "Trd", Namespace = "Adapting.Document.Domain")]
    public class Trd : PersistentObjectWithTypedId<Guid>, IComposite<Trd>, IEntity<Guid>
    {
        [NotNullNotEmpty]
        public virtual string Name { get; set; }
        public virtual string Description { get; set; }
        public virtual string Code { get; set; }
        [NotNullNotEmpty]
        public virtual Guid EntityTypeRefId { get; set; }
        public virtual Guid EntityRefId { get; set; }
        public virtual EntityTypeRef EntityTypeRef { get; set; }
        public virtual Guid EntityCompressRefId { get; set; }
        public virtual Guid FolderId { get; set; }
        public virtual string ParentCode { get; set; }
        public virtual Guid TrdVersionId { get; set; }
        public virtual Trd Parent { get; set; }
        public virtual IList<Trd> Children { get; set; }
        public virtual DateTime DateCreated { get; set; }
        public virtual DateTime DateModified { get; set; }
        public virtual int? AG { get; set; }
        public virtual int? AC { get; set; }
        public virtual bool? F { get; set; }
        public virtual bool? EL { get; set; }
        public virtual bool? CT { get; set; }
        public virtual bool? E { get; set; }
        public virtual bool? S { get; set; }
        public virtual bool? MD { get; set; }
        public virtual string Proced { get; set; }

        public virtual void AddChildren(Trd trd)
        {
            if (trd != null)
            {
                this.Children.Add(trd);
                trd.Parent = this;
            }
        }

        public virtual void RemoveChildren(Trd trd)
        {
            if (trd != null)
            {
                this.Children.Remove(trd);
                trd.Parent = null;
            }
        }
    }
}
