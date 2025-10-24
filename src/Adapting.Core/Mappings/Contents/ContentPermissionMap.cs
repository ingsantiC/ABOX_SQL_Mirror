namespace Adapting.Core.Mappings.Contents
{
    using Core.Contents;
    using FluentNHibernate.Mapping;

    public class ContentPermissionMap : ClassMap<ContentPermission>
    {
        public ContentPermissionMap()
        {
            Cache.NonStrictReadWrite().Region("Core");

            Table("ContentPermissions");

            Id(x => x.Id);

            References(x => x.StaticContent).Column("staticContentId");
            References(x => x.Role);
            
            Map(x => x.ViewPermission);
            Map(x => x.EditPermission);
            Map(x => x.DeletePermission);
        }
    }
}
