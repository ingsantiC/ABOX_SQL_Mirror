namespace Adapting.Document.Metadata.Mappings
{
    using FluentNHibernate.Mapping;

    public class FolderFieldMap:SubclassMap<FolderField>
    {
        public FolderFieldMap()
        {
            DiscriminatorValue("Folder");
        }
    }
}
