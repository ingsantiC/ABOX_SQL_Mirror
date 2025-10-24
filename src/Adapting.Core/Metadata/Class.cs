using Adapting.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Core.Metadata
{
   public class Class: PersistentObjectWithTypedId<Guid>
    {
        public virtual string Code { get; set; }
        public virtual string Name { get; set; }
        public virtual string Mode { get; set; }
        public virtual string Icon { get; set; }
        public virtual string BlockedRoles { get; set; }

    }
}
