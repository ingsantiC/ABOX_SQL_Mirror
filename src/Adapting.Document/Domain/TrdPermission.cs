using System;
using System.Runtime.Serialization;

namespace Adapting.Document.Domain
{
    using Adapting.Common;
    using Adapting.Common.Attributes;
    using NHibernate.Validator.Constraints;

    [RegistryEntityAttribute(IsExportable = false, IsImportable = false, IsAjaxImportable = false)]
    [DataContract(Name = "TrdPermission", Namespace = "Adapting.Document.Domain")]
    public class TrdPermission : PersistentObjectWithTypedId<Guid>
    {
        [NotNullNotEmpty]
        public virtual string Code { get; set; }
        public virtual string State { get; set; }
        public virtual DateTime DateCreated { get; set; }

        [NotNullNotEmpty]
        public virtual string Entity { get; set; }
        public virtual Guid ContentId { get; set; }

        public virtual bool RecalculatePermission { get; set; }

        public virtual Guid Trd { get; set; }
    }
}
