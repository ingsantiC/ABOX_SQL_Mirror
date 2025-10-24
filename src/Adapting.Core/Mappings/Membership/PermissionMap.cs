namespace Adapting.Core.Mappings.Membership
{
    using Core.Membership;
    using FluentNHibernate.Mapping;

    public class PermissionMap : ClassMap<Permission>
    {
        public PermissionMap()
        {
            Cache.NonStrictReadWrite().Region("Core");

            Table("Permissions");

            Id(x => x.Id);

            References(x => x.Role).Column("Role");

            Map(x => x.Allow).Not.Nullable();
            Map(x => x.Module).Length(255);
            Map(x => x.Action).Length(255);
            Map(x => x.Entity).Length(255);
        }
    }
}
