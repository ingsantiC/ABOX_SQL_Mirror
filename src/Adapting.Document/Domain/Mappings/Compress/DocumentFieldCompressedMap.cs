namespace Adapting.Document.Domain.Mappings.Compress
{
    using FluentNHibernate.Mapping;
    using Domain.Compress;
    public class DocumentFieldCompressedMap : ClassMap<DocumentFieldCompressed>
    {
        public DocumentFieldCompressedMap()
        {

            Table("DocumentFieldsCompressed");
            Id(x => x.Id).GeneratedBy.GuidComb().Column("Id");
            Map(x => x.AboxId);
            Map(x => x.Code).Length(255);
            Map(x => x.Name);
            Map(x => x.Type).Length(255).Not.Nullable();
            Map(x => x.AboxSchemaId);
            Map(x => x.SchemaName);
            Map(x => x.Description);
            Map(x => x.ImportId).Column("ImportId");
            HasMany(x => x.DocumentFieldValuesCompressed).KeyColumn("FieldCompressedId");
        
        }
    }
}