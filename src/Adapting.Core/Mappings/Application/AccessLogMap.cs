namespace Adapting.Core.Mappings.Application
{
    using Common.NH;
    using Core.Application;
    using FluentNHibernate.Mapping;

    public class AccessLogMap : ClassMap<AccessLog>
    {
        public AccessLogMap()
        {
            Id(x => x.Id);

            References(x => x.User);

            Map(x => x.Action).Length(255).CustomType(typeof(AccessActionType)).Column("Action").Not.Nullable();
            Map(x => x.Date).Not.Nullable();
            Map(x => x.IP).Length(255);
            Map(x => x.IsSuccess);
            Map(x => x.Reason).Length(255);
        }
    }
}
