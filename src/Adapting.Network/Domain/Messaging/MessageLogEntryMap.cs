namespace Adapting.Network.Domain.Messaging
{
    using FluentNHibernate.Mapping;

    public class MessageLogEntryMap : ClassMap<MessageLogEntry>
    {
        public MessageLogEntryMap()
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
