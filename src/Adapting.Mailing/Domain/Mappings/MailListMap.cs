namespace Adapting.Mailing.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class MailListMap : ClassMap<MailList>
    {
        public MailListMap()
        {
            Table("MailLists");

            Id(x => x.Id).GeneratedBy.GuidComb().Column("Id");
            References(x => x.Mailing);
            HasManyToMany(x => x.Users).Table("MailListUsers");
            HasManyToMany(x => x.UserTypes).Table("MailListUserTypes");
            HasManyToMany(x => x.Roles).Table("MailListRoles");
            HasManyToMany(x => x.Organizations).Table("MailListOrganizations");
            HasManyToMany(x => x.Contacts).Table("MailListContacts");
            HasMany(x => x.NotRegisteredMails).AsBag().KeyColumn("mailListId").Element("mail");
        }
    }
}
