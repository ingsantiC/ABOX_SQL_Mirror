using Adapting.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Document.Domain.Compress
{
    public class SearchConfigCompress : PersistentObjectWithTypedId<Guid>
    {
        public virtual string Code { get; set; }
        public virtual string Name { get; set; }
        public virtual string Description { get; set; }

    }
}
