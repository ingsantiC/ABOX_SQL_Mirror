namespace Adapting.Document.Domain.Compress
{
    using Common;
    using System;
    using System.Collections.Generic;

    public class DataSourceCompress : PersistentObjectWithTypedId<Guid>
    {
        public virtual string Code { get; set; }
        public virtual string Name { get; set; }
        public virtual string Description { get; set; }
        public virtual string Icon { get; set; }
        public virtual string HtmlClass { get; set; }
        public virtual IList<DocumentCompressed> DocumentsCompressed { get; set; }

    }
}