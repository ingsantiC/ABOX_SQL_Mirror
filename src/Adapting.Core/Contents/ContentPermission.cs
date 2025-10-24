namespace Adapting.Core.Contents
{
    using Common.Interfaces;
    using Common;
    using Membership;

    /// <summary>
    /// Implements the relationship between a <see cref="StaticContent"/> and named permission.
    /// </summary>
    public class ContentPermission : PersistentObject, INodePermission, IAuditable
    {
        /// <summary>
        /// Obtiene o establece el contenido estatico sobre el que se aplica el permiso
        /// </summary>
        /// <value>The assigned role.</value>
        public virtual StaticContent StaticContent { get; set; }

        /// <summary>
        /// Gets or sets the role that has access to the action.
        /// </summary>
        /// <value>The assigned role.</value>
        public virtual Role Role { get; set; }

        /// <summary>
        /// Indica si el rol tiene permiso de ver sobre el contenido
        /// </summary>
        public virtual bool ViewPermission { get; set; }

        /// <summary>
        /// Indica si el rol tiene permiso de editar sobre el contenido
        /// </summary>
        public virtual bool EditPermission { get; set; }

        /// <summary>
        /// Indica si el rol tiene permiso de borrar sobre el contenido
        /// </summary>
        public virtual bool DeletePermission { get; set; }
        public virtual string Reason { get; set; }
    }
}