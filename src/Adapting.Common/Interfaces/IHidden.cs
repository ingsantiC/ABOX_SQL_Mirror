namespace Adapting.Common.Interfaces
{
    /// <summary>
    /// Representa una entidad que puede ser oculta, lo que indica que no será visible en la web
    /// </summary>
    public interface IHidden
    {
        /// <summary>
        /// Indica si la entidad es oculta (no puede será visible por nadie)
        /// FIXME :: cambiar el nombre por IsHidden
        /// </summary>
        bool Hidden { get; set; }
    }
}
