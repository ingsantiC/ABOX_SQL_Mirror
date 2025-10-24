namespace Adapting.Core.Mappings.Contents
{
    using Core.Contents;
    using FluentNHibernate.Mapping;

    public class AclCacheEntryMap : ClassMap<AclCacheEntry>
    {
        public AclCacheEntryMap()
        {
            Table("AclCacheEntries");
            Id(x => x.Id).GeneratedBy.GuidComb();
            References(x => x.Content).LazyLoad();
            References(x => x.Role);
            Map(x => x.EditPermission);
            Map(x => x.ViewPermission);
            Map(x => x.DeletePermission);
            Map(x => x.IsRemoved);
        }
    }
}
