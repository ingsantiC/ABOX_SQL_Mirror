namespace Adapting.Core.Mappings.Membership
{
    using Core.Membership;
    using FluentNHibernate.Mapping;

    public class RoleMap : ClassMap<Role>
    {
        public RoleMap()
        {
            Table("Roles");
            Cache.NonStrictReadWrite().Region("Core");
            Id(x => x.Id).GeneratedBy.GuidComb();
            Map(x => x.Name).Not.Nullable();
            Map(x => x.Description);
            Map(x => x.Code).Length(70).Unique();
            Map(x => x.Hidden);
            Map(x => x.IsProtected).Column("Protected");
            Map(x => x.DateCreated);
            Map(x => x.DateModified);
            HasManyToMany(x => x.Users).Inverse();
            HasManyToMany(x => x.Organizations).Table("RolesOrganizations").Inverse().ForeignKeyConstraintNames("roleId", "organizationId");
            HasManyToMany(x => x.UserGroups).Inverse().ForeignKeyConstraintNames("roleId", "userGroupId");
            HasManyToMany(x => x.OrganizationGroups).Table("RolesOrganizationGroups").Inverse().ForeignKeyConstraintNames("roleId", "organizationId");
            HasManyToMany(x => x.UserTypes).ForeignKeyConstraintNames("roleId", "userTypeId");
            HasManyToMany(x => x.Tasks).Inverse().Table("TasksRoles"); // FIXME :: Por un bug del FNH hay que ponerlo a mano
        }
    }
}
