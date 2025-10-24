namespace Adapting.Document.Metadata.Mappings
{
    using FluentNHibernate.Mapping;

    public class CaseFolderFieldMap : SubclassMap<CaseFolderField>
    {
        public CaseFolderFieldMap()
        {
            DiscriminatorValue("CaseFolder");
        }
    }
}
