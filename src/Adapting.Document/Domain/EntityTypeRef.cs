using System;
using System.Runtime.Serialization;

namespace Adapting.Document.Domain
{
    using Adapting.Common;
    using Adapting.Common.Attributes;
    using NHibernate.Validator.Constraints;

    [RegistryEntityAttribute(IsExportable = false, IsImportable = false, IsAjaxImportable = false)]
    [DataContract(Name = "EntityTypeRef", Namespace = "Adapting.Document.Domain")]
    public class EntityTypeRef : PersistentObjectWithTypedId<Guid>
    {
        [NotNullNotEmpty]
        public virtual string Code { get; set; }
        [NotNullNotEmpty]
        public virtual string Entity { get; set; }
        [NotNullNotEmpty]
        public virtual string EntityCompressed { get; set; }
    }
}
