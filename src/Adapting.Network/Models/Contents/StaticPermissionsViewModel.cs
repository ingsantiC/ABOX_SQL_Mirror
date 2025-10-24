namespace Adapting.Network.Web.Models.Contents
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.Models;
    using Microsoft.Practices.ServiceLocation;

    public class StaticPermissionsViewModel : ViewModel<ContentPermission>
    {
        /// <summary>
        /// Obtiene o establece los permisos heredados de otros contenidos estáticos
        /// </summary>
        public IDictionary<string, StaticPermissionDetails> InheritedPermissions { get; set; }

        /// <summary>
        /// Obtiene o establece los permisos propios del actual contenido estático
        /// </summary>
        public IDictionary<string, StaticPermissionDetails> LocalPermissions { get; set; }

        /// <summary>
        /// Obtiene o establece todos los permisos, tanto heredados como propios
        /// </summary>
        public IDictionary<string, StaticPermissionDetails> AllPermissions { get; set; }

        /// <summary>
        /// Obtiene o establece el contenido estático al que se asocian los permisos
        /// </summary>

        /// <summary>
        /// Obtiene o establece los contenidos estáticos a los que se asocian los permisos
        /// </summary>
        public IList<StaticContent> StaticContents { get; set; }
        public string StaticContentsIds { get; set; }

        /// <summary>
        /// Obtiene o establece los usuarios seleccionados para la asignación de permisos
        /// </summary>
        public IList<SelectedContent> SelectedUsers { get; set; }

        /// <summary>
        /// Obtiene o establece las organizaciones seleccionadas para la asignación de permisos
        /// </summary>
        public IList<SelectedContent> SelectedOrganizations { get; set; }

        /// <summary>
        /// Obtiene o establece los roles seleccionados para la asignación de permisos
        /// </summary>
        public IList<SelectedContent> SelectedRoles { get; set; }

        public string UsersIds { get; set; }

        public string OrganizationsIds { get; set; }

        public string RolesIds { get; set; }

        /// <summary>
        /// Url a la que volver tras finalizar la asignación de permisos
        /// </summary>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string UrlReferer { get; set; }

        /// <summary>
        /// Indica si se va a asignar permisos a varios contenidos o solo a uno
        /// </summary>
        public bool IsMultipleAssignment { get; set; }

        /// <summary>
        /// Indica si NO se va a asignar permisos a los hijos del contenido actual
        /// </summary>
        public bool NotAssignChildren { get; set; }

        /// <summary>
        /// Indica si se ha cortado la herencia para el contenido actual (en la asignación simple, en la múltiple no tiene sentido)
        /// </summary>
        public bool IsInheritanceBroken
        {
            get { return (this.StaticContents.Any() && this.StaticContents[0].NoInheritPermissions); }
        }

        public StaticPermissionsViewModel()
        {
        }

        public StaticPermissionsViewModel(StaticContent staticContent)
        {
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            this.StaticContents = new List<StaticContent>{ staticContent };            

            this.AllPermissions = new Dictionary<string, StaticPermissionDetails>();
            this.InheritedPermissions = new Dictionary<string, StaticPermissionDetails>();
            this.LocalPermissions = new Dictionary<string, StaticPermissionDetails>();

            var roles = authorizationService.FindAllRolesWithPermissions(StaticContents);

            foreach (var role in roles)
            {                
                var allpermissions = authorizationService.GetAllStaticPermissions(this.StaticContents[0],new List<Role> {role});
                if (allpermissions.Count>0)
                {
                    this.AllPermissions.Add(role.Code, new StaticPermissionDetails(role.Name, allpermissions[0], role.RoleType));
                }

                var inheritPermissions = authorizationService.GetInheritedStaticPermissions(this.StaticContents[0],role.Code);
                if (inheritPermissions.Count>0)
                {
                    this.InheritedPermissions.Add(role.Code, new StaticPermissionDetails(role.Name, inheritPermissions[0], role.RoleType));
                }

                var localPermissions = authorizationService.GetLocalStaticPermission(this.StaticContents[0], role);
                if (localPermissions.Count>0)
                {
                    this.LocalPermissions.Add(role.Code, new StaticPermissionDetails(role.Name, localPermissions[0], role.RoleType));
                }
            }
        }
     
        public class StaticPermissionDetails
        {           
            public StaticPermissionDetails(string name, StaticPermissionInfo permissionInfo, Type roleType)
            {
                this.Name = name;
                this.PermissionInfo = permissionInfo;
                this.Entity = roleType;
            }

            public string Name { get; private set; }

            /// <summary>
            /// Tipo de la entidad a la que se aplica el permisos (rol, usuario u organización)
            /// </summary>
            public Type Entity { get; private set;  }

            /// <summary>
            /// Obtiene el nombre del icono según el tipo de entidad
            /// </summary>
            public string ImageEntityName
            {
                get
                {
                    var imageName = "user.png";
                    if (this.Entity == typeof(Organization))
                    {
                        imageName = "organizations_16x16.png";
                    }
                    else
                    {
                        if (this.Entity == typeof(Role))
                        {
                            imageName = "roles_16x16.png";
                        }
                    }
                    return imageName;
                }
            }

            public StaticPermissionInfo PermissionInfo { get; private set; }
        }
    }
}
