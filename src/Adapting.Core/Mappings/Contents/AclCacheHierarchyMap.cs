namespace Adapting.Core.Mappings.Contents
{
    using Core.Contents;
    using FluentNHibernate.Mapping;

    public class AclCacheHierarchyMap : ClassMap<AclCacheHierarchy>
    {
         public AclCacheHierarchyMap()
         {
             Cache.NonStrictReadWrite().Region("Core");

             Id(x => x.Id).GeneratedBy.GuidComb();

             References(x => x.Parent).Not.Nullable();

             References(x => x.Child).Fetch.Join().Not.Nullable().Not.LazyLoad();
        }
    }
}
