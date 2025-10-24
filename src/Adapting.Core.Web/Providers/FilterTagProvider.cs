namespace Adapting.Core.Web.Providers
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using Common.Attributes;
    using Common.Interfaces;
    using Tags;

    /// <summary>
    /// Proveedor filtros de etiquetado
    /// </summary>
    [Provider]
    public class FilterTagProvider : IProvider
    {
        /// <summary>
        /// Colección de Filtros de etiquetados registrados (importados por MEF)
        /// </summary>
        [ImportMany]
        public IEnumerable<Lazy<IFilterTag, IFilterTagMetadata>> FilterTags { get; set; }

        ///<summary>
        /// Obtiene el filtro del etiquetado
        ///</summary>
        ///<returns></returns>
        public IFilterTag GetFilterTag(Type entityType)
        {
            var serializer =
                (from s in FilterTags where s.Metadata.EntityType == entityType select s.Value).FirstOrDefault();

            return serializer;
        }
    }
}
