namespace Adapting.Core.Mappings.Membership
{
    using Core.Membership;
    using FluentNHibernate.Mapping;

    public class OrganizationGroupMap : ClassMap<OrganizationGroup>
    {
        public OrganizationGroupMap()
        {
            Table("OrganizationGroups");

            Id(x => x.Id).GeneratedBy.GuidComb();

            Map(x => x.Name).Length(255).Not.Nullable();
            Map(x => x.Code).Length(20).Unique();
            Map(x => x.Description);
            Map(x => x.DateCreated);
            Map(x => x.DateModified);

            HasManyToMany(x => x.Organizations).Not.Inverse().Table("OrganizationsOrganizationGroups").ParentKeyColumn("organizationGroupId").ChildKeyColumn("organizationId");
            HasManyToMany(x => x.Roles).Table("RolesOrganizationGroups").Not.Inverse();
        }
    }
}
