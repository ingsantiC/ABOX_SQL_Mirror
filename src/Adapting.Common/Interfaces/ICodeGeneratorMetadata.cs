namespace Adapting.Common.Interfaces
{
    using System;

    /// <summary>
    /// Interfaz de metadatos de MEF con los datos básicos de un generador de códigos
    /// </summary>
    public interface ICodeGeneratorMetadata
    {
        /// <summary>
        /// Nombre del generador
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Descripción del generador.
        /// </summary>
        string Description { get; }

        /// <summary>
        /// Tipo al que se aplica este generador
        /// </summary>
        Type TargetType { get; }
    }
}
