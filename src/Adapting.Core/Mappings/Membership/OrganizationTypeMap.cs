namespace Adapting.Core.Mappings.Membership
{
    using Core.Membership;
    using FluentNHibernate.Mapping;

    public class OrganizationTypeMap : SubclassMap<OrganizationType>
    {
        public OrganizationTypeMap()
        {
            DiscriminatorValue("organization");
            References(x => x.Parent).Not.Update().Not.Insert();
            HasMany(x => x.Children).Not.Inverse().Not.LazyLoad().KeyColumn("parentId");
            HasMany(x => x.Organizations).Inverse().KeyColumn("idOrganizationType");
        }
    }
}
