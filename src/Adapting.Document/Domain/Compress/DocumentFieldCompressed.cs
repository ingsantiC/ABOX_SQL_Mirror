namespace Adapting.Document.Domain.Compress
{
    using Common;
    using System;
    using System.Collections.Generic;
    using NHibernate.Validator.Constraints;

    public class DocumentFieldCompressed : PersistentObjectWithTypedId<Guid>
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

        public virtual IList<DocumentFieldValueCompressed> DocumentFieldValuesCompressed { get; set; }

    }
}