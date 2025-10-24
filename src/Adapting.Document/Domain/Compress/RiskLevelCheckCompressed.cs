using Adapting.Common;
using Adapting.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Document.Domain.Compress
{
    public class RiskLevelCheckCompressed: PersistentObjectWithTypedId<Guid>
    {    
        public virtual  Guid Id { get;set; }
        public virtual  string  Type { get; set; }
        public virtual  string LevelRiskCode { get; set; }
        public virtual  string Role { get; set; }
        public virtual  string Organization { get; set; }
        public virtual  string UserCode { get; set; }
        public virtual  string  RolelinkMetadata { get; set; }
    }
}
