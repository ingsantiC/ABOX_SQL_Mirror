namespace Adapting.Document.Domain.Mappings.Compress
{
    using Adapting.Document.Domain.Compress;
    using FluentNHibernate.Mapping;

    class ContainerFolderCompressedMap : ClassMap<ContainerFolderCompressed>
    {
        public ContainerFolderCompressedMap()
        {
            Table("ContainersFoldersCompressed");
            CompositeId()
                .KeyProperty(x => x.ContainerId)
                .KeyProperty(x => x.FolderCompressedId);
        }
    }
}
