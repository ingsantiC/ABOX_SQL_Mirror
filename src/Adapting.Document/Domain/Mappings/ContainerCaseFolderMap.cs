namespace Adapting.Document.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class ContainerCaseFolderMap : ClassMap<ContainerCaseFolder>
    {
        public ContainerCaseFolderMap()
        {

            Table("ContainersCaseFolders");
            CompositeId()
                .KeyProperty(x => x.ContainerId)
                .KeyProperty(x => x.CaseFolderId);
        }
    }
}
