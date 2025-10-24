namespace Adapting.Core.Mappings.Application
{
    using Common.NH;
    using Core.Application;
    using FluentNHibernate.Mapping;

    public class EventLogMap : ClassMap<EventLog>
    {
        public EventLogMap()
        {
            Id(x => x.Id);

            Map(x => x.UserName).Length(255).Not.Nullable();
            Map(x => x.Action).CustomType(typeof(EventActionType)).Column("Action").Length(255).Not.Nullable();
            Map(x => x.Date).Not.Nullable();
            Map(x => x.Target).Length(255).Not.Nullable();
            Map(x => x.TargetName).Length(255).Not.Nullable();
            Map(x => x.TargetId).Not.Nullable();
            Map(x => x.Module).Length(255).Not.Nullable();
            Map(x => x.Ip).Length(255);
            Map(x => x.Description);
            Map(x => x.Parameters).CustomType(typeof(XmlDataType)).Column("Parameters");
        }
    }

}
