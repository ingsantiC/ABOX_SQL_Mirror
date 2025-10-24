using FluentNHibernate.Mapping;

namespace Adapting.Archivo.Metadata.Mappings
{
    public class ContainerLinkFieldMap : SubclassMap<ContainerLinkField>
    {
        public ContainerLinkFieldMap()
        {
            DiscriminatorValue("ContainerLink");
        }

    }
}
