using Adapting.Core.Metadata;
using Adapting.Document.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.TRD.Models
{
    public class TreeEntityType
    {
        public Trd Parent { get; set; }
        public List<TreeEntityType> Children { get; set; }
    }
}
