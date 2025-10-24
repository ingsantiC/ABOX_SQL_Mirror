namespace Adapting.Mailing.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class MailingContentRelationMap : SubclassMap<MailingContentRelation>
    {

        public MailingContentRelationMap()
        {
            Table("MailingContents");

            KeyColumn("mailingRelationId");

            Map(x => x.Area).CustomType(typeof(MailingAreaType)).Column("MailingArea").Nullable();

        }
    }
}
