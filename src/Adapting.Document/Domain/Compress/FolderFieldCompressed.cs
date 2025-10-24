using Adapting.Common;
using NHibernate.Validator.Constraints;
using System;
using System.Collections.Generic;

namespace Adapting.Document.Domain.Compress
{
    public class FolderFieldCompressed : PersistentObjectWithTypedId<Guid>
    {
        public virtual int AboxId { get; set; }
        public virtual string Code { get; set; }
        public virtual string Name { get; set; }

        [NotNullNotEmpty]
        public virtual string Type { get; set; }

        public virtual int AboxSchemaId { get; set; }

        public virtual string SchemaName { get; set; }

        public virtual string Description { get; set; }

        public virtual string ImportId { get; set; }

        public virtual IList<FolderFieldValueCompressed> FolderFieldValuesCompressed { get; set; }

    }
}
