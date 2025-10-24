namespace Adapting.Core.Membership
{
    using System.Collections.Generic;

    /// <summary>
    /// Interfaz que indica que la entidad tiene roles asociados
    /// </summary>
    public interface IHasRoles
    {
        /// <summary>
        /// Gets the roles.
        /// </summary>
        /// <value>The roles.</value>
        IList<Role> Roles { get; }
    }
}