namespace Adapting.Common.Interfaces
{
    /// <summary>
    /// Interfaz de metadatos de MEF que indica los datos básicos de un tipo de campo
    /// </summary>
    public interface IFieldImplMetadata
    {
        /// <summary>
        /// Nombre textual del tipo de campo
        /// </summary>
        string FieldType { get; }

        /// <summary>
        /// Descripción del tipo de campo
        /// </summary>
        string Description { get; }

        /// <summary>
        /// Determina si la implementación del campo es buscable
        /// </summary>
        bool Searchable { get; }
    }
}
