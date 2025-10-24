using Adapting.Common.NH;
namespace Adapting.Document.Domain.Mappings.Compress
{
    using FluentNHibernate.Mapping;
    using Domain.Compress;

    public class SearchConfigIndexesCompressMap : ClassMap<SearchConfigIndexesCompress>
    {
        public SearchConfigIndexesCompressMap()
        {

            Table("SearchConfigIndexesCompress");
            CompositeId()
                .KeyReference(x => x.SearchConfig, "SearchConfigId")
                .KeyReference(x => x.Indexes, "IndexesId");
            Map(x => x.OrderToShow).Nullable();
        }

    }
}
