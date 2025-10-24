namespace Adapting.Common.Providers
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using Attributes;
    using Interfaces;

    /// <summary>
    /// Proveedor de serializadores XML para exportar listados de entidades
    /// </summary>
    [Provider]
    public class SerializerProvider : IProvider
    {
        /// <summary>
        /// Colección de Serializadores registrados (importados por MEF)
        /// </summary>
        [ImportMany]
        public IEnumerable<Lazy<IExportSerializer, ISerializerMetadata>> Serializers { get; set; }

        ///<summary>
        /// Obtiene el serializador de la entidad
        ///</summary>
        ///<returns></returns>
        public IExportSerializer GetSerializer<T>() 
        {
            var entityType = typeof(T);

            var serializer =
                (from s in Serializers where s.Metadata.EntityType == entityType select s.Value).FirstOrDefault() ??
                (from s in Serializers where s.Metadata.EntityType == null select s.Value).FirstOrDefault();

            return serializer;
        }

        /// <summary>
        /// Obtiene el todas las entidades registradas (que se pueden exportar)
        /// </summary>
        /// <returns></returns>
        public IList<Type> GetExportableEntities()
        {
            return (from s in Serializers where s.Metadata.EntityType != null select s.Metadata.EntityType).ToList();
        }
    }
}
