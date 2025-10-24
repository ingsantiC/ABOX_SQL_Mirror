namespace Adapting.Common.Interfaces
{
    /// <summary>
    /// Representa una entidad que puede ser protegida, lo que implica que no puede ser editada ni eliminada
    /// </summary>
    public interface IProtected
    {
        /// <summary>
        /// Indica si la entidad esta protegida (no puede ser editada ni eliminada)
        /// </summary>
        bool IsProtected { get; set; }
    }
}
