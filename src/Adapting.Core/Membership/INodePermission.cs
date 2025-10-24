namespace Adapting.Core.Membership
{
    public interface INodePermission
    {
        /// <summary>
        /// Indica si el rol tiene permiso de ver sobre el contenido
        /// </summary>
        bool ViewPermission { get; set; }

        /// <summary>
        /// Indica si el rol tiene permiso de editar sobre el contenido
        /// </summary>
        bool EditPermission { get; set; }

        /// <summary>
        /// Indica si el rol tiene permiso de borrar sobre el contenido
        /// </summary>
        bool DeletePermission { get; set; }
    }
}
