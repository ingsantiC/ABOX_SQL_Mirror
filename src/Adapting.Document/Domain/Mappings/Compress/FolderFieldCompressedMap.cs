namespace Adapting.Document.Domain.Mappings.Compress
{
    using Adapting.Document.Domain.Compress;
    using FluentNHibernate.Mapping;

    public class FolderFieldCompressedMap : ClassMap<FolderFieldCompressed>
    {
        public FolderFieldCompressedMap()
        {
            Table("FolderFieldsCompressed");
            Id(x => x.Id).GeneratedBy.GuidComb().Column("Id");
            Map(x => x.AboxId);
            Map(x => x.Code).Length(255);
            Map(x => x.Name);
            Map(x => x.Type).Length(255).Not.Nullable();
            Map(x => x.AboxSchemaId);
            Map(x => x.SchemaName);
            Map(x => x.Description);
            Map(x => x.ImportId).Column("ImportId");
            HasMany(x => x.FolderFieldValuesCompressed).KeyColumn("FieldCompressedId");
        }
    }
}
