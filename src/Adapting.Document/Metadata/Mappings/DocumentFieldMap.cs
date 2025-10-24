namespace Adapting.Document.Metadata.Mappings
{
    using FluentNHibernate.Mapping;

    public class DocumentFieldMap : SubclassMap<DocumentField>
    {
        public DocumentFieldMap()
        {
            DiscriminatorValue("Document");
        }
    }
}
