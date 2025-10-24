using Adapting.Common.NH;
namespace Adapting.Document.Domain.Mappings.Compress
{
    using FluentNHibernate.Mapping;
    using Domain.Compress;

    public class DocumentTypesFieldsCompressedMap : ClassMap<DocumentTypesFieldsCompressed>
    {
        public DocumentTypesFieldsCompressedMap()
        {

            Table("DocumentTypesFieldsCompressed");
            CompositeId()
                .KeyReference(x => x.DocumentTypeCompressed, "DocumentTypeCompressedId")
                .KeyReference(x => x.FieldCompressed, "FieldCompressedId");
            Map(x => x.OrderToShow).Nullable();
        }

    }
}
