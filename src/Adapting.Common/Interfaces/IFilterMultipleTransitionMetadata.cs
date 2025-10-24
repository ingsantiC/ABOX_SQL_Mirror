namespace Adapting.Common.Interfaces
{
    using System;

    /// <summary>
    /// Interfaz de metadatos de MEF que indica los datos básicos de un filtro de transiciones múltiples
    /// </summary>
    public interface IFilterMultipleTransitionMetadata
    {
        /// <summary>
        /// Tipo de filtro
        /// </summary>
        Type EntityType { get; }
    }
}
