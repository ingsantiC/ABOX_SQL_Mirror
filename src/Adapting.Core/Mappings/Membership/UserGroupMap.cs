namespace Adapting.Core.Mappings.Membership
{
    using Core.Membership;
    using FluentNHibernate.Mapping;

    public class UserGroupMap : ClassMap<UserGroup>
    {
        public UserGroupMap()
        {
            Table("UserGroups");

            Id(x => x.Id).GeneratedBy.GuidComb();

            Map(x => x.Name).Length(255);
            Map(x => x.Code).Length(20).Unique();
            Map(x => x.Description);
            Map(x => x.DateCreated);
            Map(x => x.DateModified);

            HasManyToMany(x => x.Users).Table("UsersUserGroups").ParentKeyColumn("groupId").Inverse();
            HasManyToMany(x => x.Roles).Table("RolesUserGroups").Not.Inverse();
        }
    }
}
