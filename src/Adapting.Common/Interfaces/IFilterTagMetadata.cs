namespace Adapting.Common.Interfaces
{
    using System;

    /// <summary>
    /// Interfaz de metadatos de MEF que indica los datos básicos de un filtro de etiquetado
    /// </summary>
    public interface IFilterTagMetadata
    {
        /// <summary>
        /// Tipo de filtro
        /// </summary>
        Type EntityType { get; }
    }
}
