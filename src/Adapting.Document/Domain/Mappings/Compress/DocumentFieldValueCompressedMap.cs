using Adapting.Common.NH;
namespace Adapting.Document.Domain.Mappings.Compress
{
    using FluentNHibernate.Mapping;
    using Domain.Compress;

    public class DocumentFieldValueCompressedMap : ClassMap<DocumentFieldValueCompressed>
    {
        public DocumentFieldValueCompressedMap()
        {

            Table("DocumentFieldValuesCompressed");
            CompositeId()
                .KeyReference(x => x.DocumentCompressed, "DocumentCompressedId")
                .KeyReference(x => x.FieldCompressed, "FieldCompressedId");
            Map(x => x.Value).WithMaxLength().Nullable();
            Map(x => x.RawValue).WithMaxLength().Nullable();
        }

    }
}