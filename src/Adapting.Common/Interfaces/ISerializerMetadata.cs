namespace Adapting.Common.Interfaces
{
    using System;

    /// <summary>
    /// Interfaz de metadatos de MEF que indica los datos básicos de un serializador
    /// </summary>
    public interface ISerializerMetadata
    {
        /// <summary>
        /// Tipo de criterio
        /// </summary>
        Type EntityType { get; }
    }
}
