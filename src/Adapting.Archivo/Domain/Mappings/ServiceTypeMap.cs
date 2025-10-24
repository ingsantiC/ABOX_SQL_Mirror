
using FluentNHibernate.Mapping;

namespace Adapting.Archivo.Domain.Mappings
{
    public class ServiceTypeMap: SubclassMap<ServiceType>
    {
        public ServiceTypeMap()
        {
            DiscriminatorValue("service");
        }
    }
}

