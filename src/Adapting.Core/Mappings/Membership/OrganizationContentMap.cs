namespace Adapting.Core.Mappings.Membership
{
    using Core.Membership;
    using FluentNHibernate.Mapping;

    public class OrganizationContentMap : SubclassMap<OrganizationContent>
    {
        public OrganizationContentMap()
        {
            Table("OrganizationContents");
            KeyColumn("organizationContentId");

            HasOne(x => x.Organization).PropertyRef(x => x.Content);
        }
    }
}