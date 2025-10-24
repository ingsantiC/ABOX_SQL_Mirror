using Adapting.Core.Metadata;
using FluentNHibernate.Mapping;

namespace Adapting.Document.Metadata.Mappings
{
    public class SignPdfFieldMap : SubclassMap<SignPdfField>
    {
        public SignPdfFieldMap()
        {
            DiscriminatorValue(FieldType.SignPdf);
        }
    }
}
