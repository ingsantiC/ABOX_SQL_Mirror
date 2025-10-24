using System.Collections.Generic;
using System.Runtime.Serialization;
using Adapting.Core.Metadata;

namespace Adapting.Archivo.Domain
{

    [DataContract(Name = "ServiceType", Namespace = "Adapting.Archivo.Domain")]
    public class ServiceType : EntityTypeBase
    {
        /// <summary>
        /// Código con el que se identifica el tipo de servicio raíz, del  que heredan  todos
        /// </summary>
        public static string RootCode = "RootServiceType";
        public ServiceType()
        {
            Entity = "Service";
            Schemas = new List<Schema>();
            Children = new List<EntityTypeBase>();
        }
    }
}
