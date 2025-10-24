namespace Adapting.Document.Domain.Mappings.Compress
{
    using FluentNHibernate.Mapping;
    using Domain.Compress;

    public class DocumentTypeCompressedMap : ClassMap<DocumentTypeCompressed>
    {
        public DocumentTypeCompressedMap()
        {

            Table("DocumentTypesCompressed");
            Id(x => x.Id).GeneratedBy.GuidComb().Column("Id");
            Map(x => x.AboxId);
            Map(x => x.Code).Length(255);
            Map(x => x.Name);
            Map(x => x.Description);
            Map(x => x.VersionId).Column("VersionId");
            HasMany(x => x.DocumentsCompressed).KeyColumn("DocumentTypeCompressedId");

        }
    }
}