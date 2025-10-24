namespace Adapting.Common.Providers
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using Attributes;
    using Interfaces;

    /// <summary>
    /// Proveedor de serializadores para importar entidades desde xml
    /// </summary>
    [Provider]
    public class ImportProvider : IProvider
    {
        /// <summary>
        /// Colección de Serializadores registrados (importados por MEF)
        /// </summary>
        [ImportMany]
        public IEnumerable<Lazy<IImportSerializer, ISerializerMetadata>> ImportSerializers { get; set; }

        ///<summary>
        /// Obtiene el serializador de la entidad
        ///</summary>
        ///<returns></returns>
        public IImportSerializer GetImporter(Type entityType)
        {            
            var serializer = (from s in ImportSerializers where s.Metadata.EntityType == entityType select s.Value).FirstOrDefault();

            return serializer;
        }

        /// <summary>
        /// Obtiene el todas las entidades registradas (que se pueden impotar)
        /// </summary>
        /// <returns></returns>
        public IList<Type> GetImportableEntities()
        {
            return (from s in ImportSerializers select s.Metadata.EntityType).ToList();
        }
    }
}
