using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Document.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class EntityTypesToStatsMap : ClassMap<EntityTypesToStats>
    {
        public EntityTypesToStatsMap()
        {
            Table("EntityTypesToStats");
            CompositeId().
                KeyProperty(x => x.EntityTypeId, "EntityTypeId");
        }
    }
}
