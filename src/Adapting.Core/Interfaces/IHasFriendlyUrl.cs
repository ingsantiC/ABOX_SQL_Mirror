namespace Adapting.Core.Interfaces
{
    using Common.Culture;

    /// <summary>
    /// Las entidades a las que se les quiere asignar una ruta amigable deben implementar esta interface.
    /// </summary>
    public interface IHasFriendlyUrl
    {
        /// <summary>
        /// Ruta amigable en varios idiomas.
        /// </summary>
        CultureString FriendlyUrl { get; set; }

        /// <summary>
        /// Determina si una entrada de menú tiene una ruta amigable relacionada.
        /// </summary>
        bool HasFriendlyUrl { get; set; }
    }
}
