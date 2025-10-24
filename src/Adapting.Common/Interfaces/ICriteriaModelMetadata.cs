namespace Adapting.Common.Interfaces
{
    using System;

    /// <summary>
    /// Interfaz de metadatos de MEF con los datos básicos de un criterio de búsqueda
    /// </summary>
    public interface ICriteriaModelMetadata
    {
        /// <summary>
        /// Tipo de criterio
        /// </summary>
        Type CriteriaType { get; }

        /// <summary>
        /// Tipo del modelo al que se aplica el criterio
        /// </summary>
        Type ModelType { get; }

        /// <summary>
        /// Descripción textual del criterio
        /// </summary>
        string Description { get; }
    }
}
