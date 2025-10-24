namespace Adapting.Core.Mappings.Membership
{
    using Core.Membership;
    using FluentNHibernate.Mapping;

    public class ContactMap : SubclassMap<Contact>
    {
        public ContactMap()
        {
            Table("Contacts");
            KeyColumn("contactId");

            Map(x => x.Email).Not.Nullable().Unique();
            Map(x => x.FirstName).Not.Nullable();
            Map(x => x.LastName).Not.Nullable();
            Map(x => x.Organization);
            Map(x => x.Address);
            Map(x => x.Location);
            Map(x => x.Province);
            Map(x => x.Country);

            Map(x => x.BirthdayDate);

            Map(x => x.LOPD);

            Map(x => x.Origen);

       }

    }
}
