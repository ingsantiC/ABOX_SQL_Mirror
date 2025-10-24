namespace Adapting.Common.Interfaces
{
    /// <summary>
    /// Interfaz de metadatos de MEF que indica los datos básicos de un tipo de campo
    /// </summary>
    public interface IBaseContactMetadata
    {
        /// <summary>
        /// Nombre textual del tipo de campo
        /// </summary>
        string Type { get; }

        /// <summary>
        /// Descripción del tipo de campo
        /// </summary>
        string Description { get; }       

   
     
    }
}
