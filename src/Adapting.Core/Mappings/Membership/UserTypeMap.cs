namespace Adapting.Core.Mappings.Membership
{
    using Core.Membership;
    using FluentNHibernate.Mapping;

    public class UserTypeMap : SubclassMap<UserType>
    {
        public UserTypeMap()
        {
            DiscriminatorValue("user");

            Map(x => x.IsPassive).Nullable().Column("Passive");

            HasMany(x => x.Users).Inverse().KeyColumn("userTypeId");

            HasManyToMany(x => x.Roles).Table("RolesUserTypes").Inverse();
        }
    }
}
