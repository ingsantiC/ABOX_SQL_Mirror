using System;
using System.Runtime.Serialization;

namespace Adapting.Document.Domain
{
    using Adapting.Common;
    using Adapting.Common.Attributes;
    using NHibernate.Validator.Constraints;

    [RegistryEntityAttribute(IsExportable = false, IsImportable = false, IsAjaxImportable = false)]
    [DataContract(Name = "TrdValues", Namespace = "Adapting.Document.Domain")]
    public class TrdValues : PersistentObjectWithTypedId<Guid>
    {
        [NotNullNotEmpty]
        public virtual string XmlTrd { get; set; }
        public virtual DateTime DateCreated { get; set; }
        public virtual DateTime DateModified { get; set; }

        [NotNullNotEmpty]
        public virtual string Entity { get; set; }
        public virtual TrdVersion TrdVersion { get; set; }



    }
}
