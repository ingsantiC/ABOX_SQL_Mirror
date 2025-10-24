namespace Adapting.Document.Domain.Mappings.Compress
{
    using Adapting.Document.Domain.Compress;
    using FluentNHibernate.Mapping;

    public class FolderTypesFieldsCompressedMap : ClassMap<FolderTypesFieldsCompressed>
    {
        public FolderTypesFieldsCompressedMap()
        {
            Table("FolderTypesFieldsCompressed");
            CompositeId()
                .KeyReference(x => x.FolderTypeCompressed, "FolderTypeCompressedId")
                .KeyReference(x => x.FieldCompressed, "FieldCompressedId");
            Map(x => x.OrderToShow).Nullable();
        }
    }
}
