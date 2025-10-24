using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Adapting.Document.Domain.Compress;
using FluentNHibernate.Mapping;
namespace Adapting.Document.Domain.Mappings.Compress
{
    class RiskLevelCheckCompressedMap : ClassMap<RiskLevelCheckCompressed>
    {
        public RiskLevelCheckCompressedMap()
        {
            Table("RiskLevelCheckCompressed");
            Id(x => x.Id);
            Map(x => x.Type);
            Map(x => x.LevelRiskCode);
            Map(x => x.Role);
            Map(x => x.Organization);
            Map(x => x.UserCode );
            Map(x => x.RolelinkMetadata);
        }
    }
}
