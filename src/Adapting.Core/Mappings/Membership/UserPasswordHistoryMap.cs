namespace Adapting.Core.Mappings.Membership
{
    using Adapting.Core.Membership;
    using FluentNHibernate.Mapping;

    public class UserPasswordHistoryMap : ClassMap<UserPasswordHistory>
    {
        public UserPasswordHistoryMap()
        {
            Table("UserPasswordHistory");

            Id(x => x.Id).GeneratedBy.Identity();

            Map(x => x.Password);

            Map(x => x.Salt).Not.Nullable().Length(12);

            References(x => x.User);           
        }
    }
}