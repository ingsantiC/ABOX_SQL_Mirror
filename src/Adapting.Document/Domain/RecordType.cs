namespace Adapting.Document.Domain
{
    using System.Collections.Generic;
    using Core.Metadata;

    public class RecordType : EntityTypeBase
    {
        public RecordType()
        {
            this.Entity = "Record";

            Schemas = new List<Core.Metadata.Schema>();
        }
    }
}