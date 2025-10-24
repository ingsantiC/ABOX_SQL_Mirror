namespace Adapting.Document.Domain.Compress
{
    using System;
    using Common;

    public class IndexesCompress : PersistentObjectWithTypedId<Guid>
    {
        public virtual string TableName { get; set; }
        public virtual string ColumnName { get; set; }
        public virtual string ColumnType { get; set; }
        public virtual string MetadataCode { get; set; }
        public virtual string MetadataName { get; set; }

    }
}
