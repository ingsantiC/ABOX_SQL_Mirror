namespace Adapting.Network.Web.Models.Membership
{
    using System;
    using System.Collections.Generic;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.Models;
    using System.Web.Mvc;
    using Network.Models;

    public class PermissionViewModel : ViewModel<Permission>
    {
        /// <summary>
        /// Obtiene o establece los permisos asociados a un role
        /// </summary>
        public IDictionary<Permission, string> Permissions { get; set;}

        // Obtiene o establece los nombres de los módulos permitidos <código, traducción>
        public IDictionary<string, string> Modules { get; set; }

        /// <summary>
        /// Obtiene o establece las entidades seleccionadas
        /// </summary>
        public IList<PermissionsSelectedEntity> SelectedEntities { get; set; }

        /// <summary>
        /// Obtiene o establece los roles de la aplicación
        /// </summary>
        public IList<Role> Roles { get; set; }

        /// <summary>
        /// Obtiene o establece los usuarios de la aplicación
        /// </summary>
        public IList<User> Users { get; set; }

        /// <summary>
        /// Obtiene o establece las organizaciones de la aplicación
        /// </summary>
        public IList<Organization> Organizations { get; set; }

        /// <summary>
        /// Obtiene o establece los usuarios seleccionados para la asignación de permisos
        /// </summary>
        public IList<User> SelectedUsers { get; set; }

        /// <summary>
        /// Obtiene o establece las organizaciones seleccionadas para la asignación de permisos
        /// </summary>
        public IList<Organization> SelectedOrganizations { get; set; }

        /// <summary>
        /// Obtiene o establece los roles seleccionados para la asignación de permisos
        /// </summary>
        public IList<Role> SelectedRoles { get; set; }

        public PermissionFilter Filter { get; set; }

        public string EntityType { get; set; }

        public string EntitiesNames { get; set; }

        public string SelectedEntitiesNames { get; set; }

        public string HiddenUsers { get; set; }

        public string HiddenRoles { get; set; }

        public string HiddenOrganizations { get; set; }

        public string UsersIds { get; set; }

        public SelectList RolesIds { get; set; }

        public IDictionary<string, IList<PermissionValue>> EntitiesPermissions { get; set; }

        public IDictionary<string, IList<PermissionValue>> TraslatedEntitiesPermissions { get; set; }
        
        public string ItemId { get; set; }

        /// <summary>
        /// Indica si el modelo de permisos actual es del rol pasivo o de un usuario con rol pasivo
        /// </summary>
        public bool IsPassiveUser { get; set; }
    }
}
