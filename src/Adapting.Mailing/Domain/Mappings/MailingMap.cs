namespace Adapting.Mailing.Domain.Mappings
{
    using Common.NH;
    using FluentNHibernate.Mapping;

    public class MailingMap : SubclassMap<Mailing>
    {
        public MailingMap()
        {
            Table("Mailings");
            KeyColumn("mailingId");

            Map(x => x.Body).WithMaxLength().Not.Nullable();
            Map(x => x.Subject).Not.Nullable();
            Map(x => x.BodyBackup).WithMaxLength();
            Map(x => x.SentHtml).WithMaxLength();

            Map(x => x.SendDate).Nullable();
            Map(x => x.IsSended);
            Map(x => x.Errors).Column("Errors");
            Map(x => x.SendAddresses).WithMaxLength();
            Map(x => x.NotSentAddresses).WithMaxLength();

            Map(x => x.SenderEmail);
            Map(x => x.SenderName);

            References(x => x.AttachFile).Column("attachFile");
            References(x => x.MailList).Cascade.Delete();

            References(x => x.Template).Column("templateId");

            HasMany(x => x.ContentRelations).Cascade.Delete().Table("MailingContents").KeyColumn("MailingId");
        }

    }
}
