namespace Adapting.Core.Mappings.Membership
{
    using Core.Membership;
    using FluentNHibernate.Mapping;

    public class OrganizationMap : ClassMap<Organization>
    {
        public OrganizationMap()
        {
            Table("Organizations");
            Cache.NonStrictReadWrite().Region("Core");
            Id(x => x.Id).GeneratedBy.GuidComb();
            Map(x => x.Name).Length(255);
            Map(x => x.Description);
            Map(x => x.Code);
            Map(x => x.DateCreated);
            Map(x => x.DateModified);
            Map(x => x.Enabled).Not.Nullable().Default("1");
            Map(x => x.AllowEditTrd);
            References(x => x.OrganizationType).Column("idOrganizationType");
            HasManyToMany(x => x.Users).Table("UsersOrganizations").Inverse();
            HasManyToMany(x => x.OrganizationGroups).Table("OrganizationsOrganizationGroups").Not.Inverse();
            HasManyToMany(x => x.Roles).Table("RolesOrganizations").Not.Inverse();
            References(x => x.Content).Unique().Class(typeof(OrganizationContent)).Cascade.All();
            References(x => x.Parent).Column("parentId").Nullable().Not.LazyLoad().Fetch.Select();
        }
    }
}
