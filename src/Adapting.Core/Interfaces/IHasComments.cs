namespace Adapting.Core.Interfaces
{
    using System.Collections.Generic;
    using Contents;

    /// <summary>
    /// Indica que se van a poder realizar comentarios sobre la entidad
    /// </summary>
    public interface IHasComments
    {
        /// <summary>
        /// Gets the comments of the content
        /// </summary>
        IList<Comment> Comments { get; set; }
    }
}
