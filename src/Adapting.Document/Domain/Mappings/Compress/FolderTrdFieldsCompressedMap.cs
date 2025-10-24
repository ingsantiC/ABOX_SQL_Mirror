namespace Adapting.Document.Domain.Mappings.Compress
{
    using Adapting.Document.Domain.Compress;
    using FluentNHibernate.Mapping;

    public class FolderTrdFieldsCompressedMap : ClassMap<FolderTrdFieldsCompressed>
    {
        public FolderTrdFieldsCompressedMap()
        {

            Table("FolderTrdFieldsCompressed");
            CompositeId()
                .KeyReference(x => x.Trd, "TrdId")
                .KeyReference(x => x.FieldCompressed, "FieldCompressedId");
            Map(x => x.OrderToShow).Nullable();
        }
    }
}
