namespace Adapting.Core.Web.Providers
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using Common.Attributes;
    using Common.Interfaces;
    using Interfaces;


    /// <summary>
    /// Proveedor filtros de transiciones múltiples
    /// </summary>
    [Provider]
    public class FilterMultipleTransitionProvider : IProvider
    {
        /// <summary>
        /// Colección de Filtros de etiquetados registrados (importados por MEF)
        /// </summary>
        [ImportMany]
        public IEnumerable<Lazy<IMultipleTransitionFilter, IFilterMultipleTransitionMetadata>> FilterMultipleTransitions { get; set; }

        ///<summary>
        /// Obtiene el filtro del etiquetado
        ///</summary>
        ///<returns></returns>
        public IMultipleTransitionFilter GetMultipleTransitionFilter(Type entityType)
        {
            var serializer =
                (from s in FilterMultipleTransitions where s.Metadata.EntityType == entityType select s.Value).FirstOrDefault();

            return serializer;
        }
    }
}
