namespace Adapting.Document.Domain.Mappings.Compress
{
    using FluentNHibernate.Mapping;
    using Domain.Compress;
    public class SearchConfigCompressMap : ClassMap<SearchConfigCompress>
    {
        public SearchConfigCompressMap()
        {

            Table("SearchConfigCompress");
            Id(x => x.Id).GeneratedBy.GuidComb().Column("Id");
            Map(x => x.Code).Length(255);
            Map(x => x.Name);
            Map(x => x.Description);

        }
    }
}
