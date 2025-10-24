namespace Adapting.Common.Interfaces
{
    /// <summary>
    /// Esta interfaz es usada para las entidades auditables
    /// </summary>
    public interface IAuditable
    {
        /// <summary>
        /// Gets or sets the reason. Este es el motivo por el cual se realiza el cambio.
        /// </summary>
        /// <value>The reason of the change.</value>
        string Reason { get; set; }
    }
}