namespace Adapting.Document.Domain.Mappings.Compress
{
    using FluentNHibernate.Mapping;
    using Domain.Compress;
    public class DataSourceCompressMap : ClassMap<DataSourceCompress>
    {
        public DataSourceCompressMap()
        {

            Table("DataSourceCompress");
            Id(x => x.Id).GeneratedBy.GuidComb().Column("Id");
            Map(x => x.Code).Length(70).Not.Nullable();
            Map(x => x.Name).Length(255).Not.Nullable();
            Map(x => x.Description);
            Map(x => x.Icon);
            Map(x => x.HtmlClass);
            HasMany(x => x.DocumentsCompressed).KeyColumn("DataSourceCompressId");

        }
    }
}