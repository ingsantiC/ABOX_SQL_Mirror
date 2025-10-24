using Adapting.Core.Application;
using FluentNHibernate.Mapping;

namespace Adapting.Core.Mappings.Application
{
    class TrdVersionLogMap : ClassMap<TrdVersionLog>
    {
        public TrdVersionLogMap()
        {
            Table("TrdVersionLogs");
            Id(x => x.Id);
            Map(x => x.EntityId).Not.Nullable();
            Map(x => x.Date).Not.Nullable();
            Map(x => x.Ip).Length(255);
            Map(x => x.Module).Length(255).Not.Nullable();
            References(x => x.User);
        }
    }
}
