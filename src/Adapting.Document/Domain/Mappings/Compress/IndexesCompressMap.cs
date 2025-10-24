namespace Adapting.Document.Domain.Mappings.Compress
{
    using FluentNHibernate.Mapping;
    using Domain.Compress;

    public class IndexesCompressMap : ClassMap<IndexesCompress>
    {
        public IndexesCompressMap()
        {
            Table("IndexesCompress");

            Id(x => x.Id).GeneratedBy.GuidComb().Column("Id");
            Map(x => x.TableName).Length(255).Not.Nullable();
            Map(x => x.ColumnName).Length(50).Not.Nullable();
            Map(x => x.ColumnType).Length(20).Not.Nullable().Default("string");
            Map(x => x.MetadataCode).Length(255).Nullable();
            Map(x => x.MetadataName).Length(255).Not.Nullable();
        }
    }
}
