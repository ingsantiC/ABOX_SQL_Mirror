namespace Adapting.Core.Mappings.Application
{
    using Core.Application;
    using FluentNHibernate.Mapping;

    public class MessageLogMap : ClassMap<MessageLog>
    {
        public MessageLogMap()
        {
            Table("MessageLog");
            Id(x => x.Id).GeneratedBy.GuidComb();
            Map(x => x.Sender).Not.Nullable();
            Map(x => x.Recipient).Not.Nullable();
            Map(x => x.SentDate).Not.Nullable();
            Map(x => x.Transport).Not.Nullable();
            Map(x => x.Status).Not.Nullable();
            Map(x => x.Error);
            Map(x => x.Subject);
            Map(x => x.Body);
            Map(x => x.IdContent);
        }
    }
}
