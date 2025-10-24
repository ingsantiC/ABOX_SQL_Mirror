using System.Text;

namespace Adapting.Network.Services
{
    using Common.Attributes;
    using Common.Data;
    using Common.Interfaces;
    using Common.Logging;
    using Common.NH;
    using Common.Providers;
    using Core.Contents;
    using Core.Data;
    using Core.Membership;
    using Core.Portal;
    using Microsoft.Practices.ServiceLocation;
    using Newtonsoft.Json;
    using NHibernate;
    using NHibernate.Burrow;
    using Properties;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Dynamic;
    using System.IO;
    using System.Linq;
    using System.Security.Principal;
    using System.Web;
    using System.Web.UI.WebControls;
    using System.Xml;
    using System.Xml.Linq;

    [Service]
    public class AuthorizationService : IAuthorizationService
    {
        private readonly ILogger logger;

        private IRepository<Permission> PermissionRepository { get; set; }

        private IContentRepository<StaticContent> StaticContentRepository { get; set; }

        private IRepository<User> UserRepository { get; set; }

        private IRepository<Role> RoleRepository { get; set; }

        private IRepository<ContentPermission> StaticPermissionRepository { get; set; }

        private IRepository<IModule> ModuleRepository { get; set; }

        private IRepository<AclCacheEntry> AclCacheEntryRepository { get; set; }

        private IRepository<AclCacheHierarchy> AclCacheHierarchyRepository { get; set; }

        public IContentService ContentService { get; set; }
        public IUserService userService { get; set; }
        public ISearchService SearchService { get; set; }

        private int contForRebuildBatchPermissions { get; set; }
        private int limitForRebuildBatchPermissions { get; set; }
        private int loteForRebuildBatchPermissions { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthorizationService"/> class.
        /// </summary>
        /// <param name="permissionRepository">The permission repository.</param>
        /// <param name="staticPermissionRepository">The static permission repository.</param>
        /// <param name="roleRepository">The role repository.</param>
        /// <param name="userRepository">The user repository.</param>
        /// <param name="moduleRepository">The module repository.</param>
        /// <param name="aclCacheHierarchyRepository"></param>
        /// <param name="aclCacheEntryRepository"></param>
        /// <param name="staticContentRepository"> </param>
        public AuthorizationService(IRepository<Permission> permissionRepository, IRepository<ContentPermission> staticPermissionRepository, IRepository<Role> roleRepository, IRepository<User> userRepository, IRepository<IModule> moduleRepository, IRepository<AclCacheHierarchy> aclCacheHierarchyRepository, IRepository<AclCacheEntry> aclCacheEntryRepository, IContentRepository<StaticContent> staticContentRepository)
        {
            this.logger = LogService.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
            this.PermissionRepository = permissionRepository;
            this.StaticPermissionRepository = staticPermissionRepository;
            this.RoleRepository = roleRepository;
            this.UserRepository = userRepository;
            this.ModuleRepository = moduleRepository;
            this.AclCacheHierarchyRepository = aclCacheHierarchyRepository;
            this.AclCacheEntryRepository = aclCacheEntryRepository;
            this.StaticContentRepository = staticContentRepository;
        }

        /// <summary>
        /// Initializes this instance.
        /// </summary>
        public void Initialize()
        {
            // Inicialización
        }

        /// <summary>
        /// Comprueba el acceso de un <see cref="IPrincipal"/> a un conjunto de permisos.
        /// </summary>
        /// <param name="principal">El usuario a comprobar.</param>
        /// <param name="permissions">Los permisos a comprobar si son accesibles.</param>
        /// <returns>
        /// True si el usuario tiene acceso a esos permisos, false en csao contrario.
        /// </returns>
        public bool CheckAccess(IPrincipal principal, string[] permissions)
        {
            return CheckAccess(principal, permissions, AccessCheckOperators.Or);
        }

        /// <summary>
        /// Comprueba el acceso de un elemento como principal a un conjunto de permisos.
        /// </summary>
        /// <param name="principal">El principal.</param>
        /// <param name="permissions">Los permissions.</param>
        /// <param name="accessCheckOperator">Tipo de verificacion a realizar (and, or)</param>
        /// <returns>True si el usuario tiene acceso a esos permisos, false en csao contrario.</returns>
        public bool CheckAccess(IPrincipal principal, string[] permissions, AccessCheckOperators accessCheckOperator)
        {
            if (this.logger.IsDebugEnabled)
            {
                var builder = new System.Text.StringBuilder();
                Array.ForEach(permissions, x => builder.Append(x));

                this.logger.Debug("Comprobando acceso de {0} a los permisos {1}.", principal.Identity.Name, builder);
            }

            if (principal.IsInRole(Role.SuperUser) || principal.IsInRole(Role.Partner))
            {
                return true;
            }

            var permissionList =
                 new PermissionCollection().AddPermissions(from p in GetPermissions(principal) where p.Allow select p);

            var joined = (from p in permissionList select p.Key).Intersect(permissions).ToArray();

            if (accessCheckOperator == AccessCheckOperators.Or)
            {
                return joined.Any();
            }

            return joined.Length == permissions.Distinct().Count();
            
            
        }

        /// <summary>
        /// Comprueba el acceso a un conjunto de permisos a partir de un código de usuario
        /// </summary>
        /// <param name="username"></param>
        /// <param name="permissions"></param>
        /// <returns></returns>
        public bool CheckAccess(string username, string[] permissions)
        {
            if (!string.IsNullOrEmpty(username))
            {
                var user = UserRepository.FindOne(x => x.UserName == username);

                if (user != null)
                {
                    var principal = new UserPrincipal(user);

                    var hasPermission = CheckAccess(principal, permissions);

                    if (hasPermission)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Da permiso al <see cref="Role"/> especificado sobre el <see cref="PermissionValue"/> en el módulo.
        /// </summary>
        /// <param name="role">El rol a otorgar permiso.</param>
        /// <param name="permissionValue">El valor del permiso a otorgar.</param>
        /// <param name="moduleName">El módulo en el que se trabaja.</param>
        /// <returns>El <see cref="IPermission"/> creado.</returns>
        public IPermission Allow(Role role, PermissionValue permissionValue, string moduleName)
        {
            // TODO :: Ojo, esto no soportará varios permisos para una acción
            var permission = new Permission { Action = permissionValue.Action, Entity = permissionValue.Entity, Role = role, Allow = true, Module = moduleName };

            return this.PermissionRepository.SaveOrUpdate(permission);
        }

        public IList<ContentPermission> GetStaticAcl(INode node)
        {
            if (this.logger.IsInfoEnabled)
            {
                this.logger.Info("Obteniendo ACL estática del nodo {0}.", node.Name);
            }

            var permissionList = new Stack<ContentPermission>();

            var current = node;

            while (current != null)
            {
                var temp = current;

                var localPermissions = this.StaticPermissionRepository.FindBySpec(new { StaticContent = temp });

                localPermissions.ToList().Reverse();

                foreach (var permission in localPermissions)
                {
                    permissionList.Push(permission);
                }

                current = (current as StaticContent).NoInheritPermissions ? null : current.Parent;
            }

            return permissionList.ToList();
        }

        /// <summary>
        /// Elimina todos los permisos del rol indicado para una determinada entidad.
        /// </summary>
        /// <param name="role">El rol a borrar permisos.</param>
        /// <param name="entityName">Nombre de la entidad a borrar permisos</param>
        public void DeleteAllPermissions(Role role, string entityName)
        {
            var pr = this.PermissionRepository.FindAll().Where(p => p.Role == role && p.Entity == entityName);

            foreach (Permission permission in pr)
            {
                this.PermissionRepository.Delete(permission);
            }
        }

        /// <summary>
        /// Elimina todos los permisos de acción del rol indicado
        /// </summary>
        /// <param name="role">
        /// El rol a borrar permisos.
        /// </param>
        public void DeleteAllActionPermissions(Role role)
        {
            var pr = this.PermissionRepository.FindAll().Where(p => p.Role == role);

            foreach (var permission in pr)
            {
                this.PermissionRepository.Delete(permission);
            }
        }

        /// <summary>
        /// Obtiene una colección de permisos de un role sobre una entidad
        /// </summary>
        /// <param name="role"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public PermissionCollection GetPermissions(Role role, string entity)
        {
            var permissionList = new PermissionCollection();

            var pr = from p in this.PermissionRepository.FindAll()
                     where (p.Role.Id == role.Id)
                     select p;

            if (!string.IsNullOrEmpty(entity))
            {
                pr = from p in pr
                     where (p.Entity == entity)
                     select p;
            }

            permissionList = permissionList.AddPermissions(pr);

            return permissionList;
        }

        /// <summary>
        /// Obtienen la colección de permisos de un role
        /// </summary>
        /// <param name="role"></param>
        /// <returns></returns>
        public PermissionCollection GetPermissions(Role role)
        {
            return this.GetPermissions(role, string.Empty);
        }

        private IQueryable<Permission> GetPermissions(User user)
        {
            if (logger.IsDebugEnabled && user != null)
            {
                logger.Debug("Obteniendo permisos para el usuario {0}.", user.UserName);
            }

            var pcl = this.PermissionRepository.FindAll();

            // Si está autenticado se tienen en cuenta los roles, si no, solo los del rol TODOS
            if (user != null)
            {
                // Contendrá los roles del usuario
                var roles = new List<Role>();

                // Si el usuario es Pasivo, aplicamos solo los permisos de ese rol: #2010
                if (user.Roles.Any(x => x.Code == Role.Passive))
                {
                    var passiveRole = user.Roles.FirstOrDefault(x => x.Code == Role.Passive);

                    roles.Add(passiveRole);

                    pcl = from p in pcl
                          where (p.Role == passiveRole)
                          select p;
                }
                else
                {
                    // Si no, aplicamos los del rol actual, Registrados y Todos
                    roles.AddRange(user.Roles);

                    foreach (var organization in user.Organizations)
                    {
                        roles.AddRange(organization.Roles);
                    }

                    pcl = from p in pcl
                          where (roles.Contains(p.Role) || p.Role.Code == Role.Registered || p.Role.Code == Role.All)
                          select p;
                }
            }
            else
            {
                pcl = from p in pcl
                      where (p.Role.Code == Role.All)
                      select p;
            }

            return pcl;
        }

        public IQueryable<Permission> GetPermissions(IPrincipal principal)
        {
            return principal.Identity.IsAuthenticated
                       ? GetPermissions(this.UserRepository.FindOne(x => x.UserName == principal.Identity.Name))
                       : GetPermissions((User)null);
        }

        public INodePermission SaveStaticPermission(INodePermission nodePermission)
        {
            this.StaticPermissionRepository.SaveOrUpdate((ContentPermission)nodePermission);

            return nodePermission;
        }
        
        public StaticPermissionCollection GetStaticPermission(INode node, Role role)
        {
            return GetStaticPermission(node, role, 0);
        }

        /// <summary>
        /// Devuelve todos los permisos estáticos concreto para un rol especificado
        /// </summary>
        /// <param name="role">Rol a comprobar</param>
        /// <param name="node">Nodo a comprobar</param>
        /// <param name="level">Nivel del permiso (mayor nivel, menos profundidad en el árbol)</param>
        /// <returns>Colección de permisos (positivos y negativos)</returns>
        public StaticPermissionCollection GetStaticPermission(INode node, Role role, int level)
        {
            var staticPermissionCollection = new StaticPermissionCollection();

            var pr = from p in this.StaticPermissionRepository.FindAll()
                     where (p.Role.Id == role.Id && p.StaticContent.Id == node.Id)
                     select p;

            foreach (var p in pr)
            {
                var staticPermissionInfo = new StaticPermissionInfo();

                staticPermissionInfo.Edit = staticPermissionInfo.Edit || p.EditPermission;
                staticPermissionInfo.View = staticPermissionInfo.View || p.ViewPermission;
                staticPermissionInfo.Delete = staticPermissionInfo.Delete || p.DeletePermission;

                staticPermissionCollection.Add(staticPermissionInfo);
            }

            return staticPermissionCollection;
        }

        public INodePermission GetStaticPermissionByNodeAndRole(INode node, Role role)
        {
            return this.StaticPermissionRepository.FindOne(x => (x.Role == role && x.StaticContent == node));
        }

        /// <summary>
        /// Se borran los permisos locales del nodo indicado para un rol concreto
        /// </summary>        
        public void DeleteLocalStaticPermissions(INode node, Role role)
        {
            var pr = this.StaticPermissionRepository.FindAll().Where(p => (p.Role == role && p.StaticContent == node));

            foreach (var permission in pr)
            {
                this.StaticPermissionRepository.Delete(permission);
            }

        }

        /// <summary>
        /// Se borran los permisos locales del nodo indicado 
        /// </summary>        
        public void DeleteLocalStaticPermissions(INode node)
        {
            var pr = this.StaticPermissionRepository.FindAll().Where(p => (p.StaticContent == node));

            foreach (var permission in pr)
            {
                this.StaticPermissionRepository.Delete(permission);
            }

        }

        /// <summary>
        /// Borra todos los permisos estáticos de un rol
        /// </summary>
        public void DeleteAllStaticPermissionsByRole(Role role)
        {
            var pr = this.StaticPermissionRepository.FindAll().Where(p => (p.Role == role));

            foreach (var permission in pr)
            {
                this.StaticPermissionRepository.Delete(permission);
            }
        }

        public IList<Permission> FindAllPermissionsByRole(Role role)
        {
            return this.PermissionRepository.FindAll().Where(x => x.Role == role).ToList();
        }

        public void CopyPermissionsFromRoleToRole(Role origenRol, Role destinationRol)
        {
            var permissions = FindAllPermissionsByRole(origenRol);

            foreach (var permission in permissions)
            {
                var newPermission = new Permission
                {
                    Action = permission.Action,
                    Allow = permission.Allow,
                    Entity = permission.Entity,
                    Module = permission.Module,
                    Role = destinationRol
                };

                PermissionRepository.SaveOrUpdate(newPermission);
            }
        }

        /// <summary>
        /// Obtiene los permisos estáticos heredados al contenido para el rol indicado.
        /// </summary>
        /// <param name="node">Nodo a comprobar.</param>
        /// <param name="roles">Código del rol o roles a consultar.</param>
        /// <returns>Colección con los permisos.</returns>
        public StaticPermissionCollection GetInheritedStaticPermissions(INode node, params string[] roles)
        {
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }

            if (roles.Length == 0)
            {
                throw new ArgumentNullException(nameof(roles));
            }

            var staticPermissionCollection = new StaticPermissionCollection();

            if (node.Parent == null)
            {
                return staticPermissionCollection;
            }

            var aclEntries = node.Parent.AclEntries.Where(x => x.IsRemoved == false).ToList();

            foreach (var role in roles)
            {
                var r = RoleRepository.GetBySpec(new { Code = role });
                var roleEntries = aclEntries.Where(x => x.Role == r);

                var staticPermissionInfo = new StaticPermissionInfo();

                if (!roleEntries.Any())
                {
                    continue;
                }

                foreach (var entry in roleEntries)
                {
                    staticPermissionInfo.Edit = staticPermissionInfo.Edit || entry.EditPermission;
                    staticPermissionInfo.View = staticPermissionInfo.View || entry.ViewPermission;
                    staticPermissionInfo.Delete = staticPermissionInfo.Delete || entry.DeletePermission;
                }

                staticPermissionCollection.Add(staticPermissionInfo);
            }

            return staticPermissionCollection;
        }

        /// <summary>
        /// Obtiene los permisos estáticos heredados al contenido para el usuario indicado.
        /// </summary>
        /// <param name="node"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public StaticPermissionCollection GetInheritedStaticPermissions(INode node, User user)
        {
            var roles = (from r in user.Roles select r.Code);

            foreach (var organization in user.Organizations)
            {
                roles.Concat(from r in organization.Roles select r.Code);
            }

            return this.GetInheritedStaticPermissions(node, roles.ToArray());
        }

        /// <summary>
        /// Obtiene todos los permisos estáticos, tanto locales como heredados al <see cref="INode"/>
        /// para el <see cref="Role"/> indicado.
        /// </summary>
        /// <param name="node">El nodo a comprobar permisos.</param>
        /// <param name="roles">Código o códigos del rol a consultar los permisos para el nodo.</param>
        /// <returns>Colección de permisos (sólo positivos).</returns>
        public StaticPermissionCollection GetAllStaticPermissions(INode node, IList<Role> roles)
        {
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }

            if (roles == null && roles.Count() == 0)
            {
                throw new ArgumentNullException(nameof(roles));
            }

            var staticPermissionCollection = new StaticPermissionCollection();

            var aclEntries = node.AclEntries.Where(x => x.IsRemoved == false).ToList();

            foreach (var role in roles)
            {
                var aclRoleEntries = aclEntries.Where(x => x.Role == role);

                if (!aclRoleEntries.Any())
                {
                    continue;
                }

                foreach (var aclEntry in aclRoleEntries)
                {
                    var staticPermissionInfo = new StaticPermissionInfo();

                    staticPermissionInfo.View = staticPermissionInfo.View || aclEntry.ViewPermission;
                    staticPermissionInfo.Edit = staticPermissionInfo.Edit || aclEntry.EditPermission;
                    staticPermissionInfo.Delete = staticPermissionInfo.Delete || aclEntry.DeletePermission;

                    staticPermissionCollection.Add(staticPermissionInfo);
                }
            }

            return staticPermissionCollection;
        }

        /// <summary>
        /// Obtiene todos los permisos estáticos, tanto locales como heredados al <see cref="INode"/>
        /// para el <see cref="Role"/> indicado.
        /// </summary>
        /// <param name="node">El nodo a comprobar permisos.</param>
        /// <param name="roles">Código o códigos del rol a consultar los permisos para el nodo.</param>
        /// <returns>Colección de permisos (sólo positivos).</returns>
        public StaticPermissionCollection GetAllStaticPermissions(INode node, params string[] roles)
        {
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }

            if (roles.Length == 0)
            {
                throw new ArgumentNullException(nameof(roles));
            }

            var roleEntities = new List<Role>();

            foreach (string role in roles)
            {
                var r = this.RoleRepository.GetBySpec(new { Code = role });

                if (r != null)
                {
                    roleEntities.Add(r);
                }
            }

            return GetAllStaticPermissions(node, roleEntities);
        }

        /// <summary>
        /// Obtiene todos los permisos estáticos, tanto locales como heredados al contenido
        /// para un usuario indicado.
        /// </summary>
        /// <param name="node"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public StaticPermissionCollection GetAllStaticPermissions(INode node, User user)
        {
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }

            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }

            var roles = (from r in user.Roles select r.Code).ToArray();

            if (roles.Length == 0)
            {
                return new StaticPermissionCollection();
            }

            return this.GetAllStaticPermissions(node, roles);
        }

        /// <summary>
        /// Obtiene los permisos estáticos locales al contenido para el rol indicado.
        /// </summary>
        /// <param name="node">Nodo a consultar.</param>
        /// <param name="role">Código del rol a consultar.</param>
        /// <returns>Colección de permisos (sólo positivos).</returns>
        public StaticPermissionCollection GetLocalStaticPermission(INode node, Role role)
        {
            if (node.Parent == null)
            {
                return this.GetStaticPermission(node, role);
            }

            var staticPermissionCollection = new StaticPermissionCollection();


            var pr = from p in this.StaticPermissionRepository.FindAll()
                     where (p.Role.Id == role.Id && p.StaticContent.Id == node.Id)
                     select p;

            foreach (var p in pr)
            {
                var staticPermissionInfo = new StaticPermissionInfo
                                               {
                                                   Edit = p.EditPermission,
                                                   View = p.ViewPermission,
                                                   Delete = p.DeletePermission
                                               };


                staticPermissionCollection.Add(staticPermissionInfo);
            }

            return staticPermissionCollection;
        }

        /// <summary>
        /// Comprueba el acceso de un <see cref="IPrincipal"/> a un <see cref="INode"/> con un permiso en concreto
        /// </summary>
        /// <param name="principal">Entidad de la que obtenemos los roles</param>
        /// <param name="node">Nodo a comprobar</param>
        /// <param name="permission"> Nombre del permiso</param>
        /// <returns>
        /// True si el usuario tiene acceso a ese permiso, false en caso contrario.
        /// </returns>
        public bool CheckStaticAccess(string permission, IPrincipal principal, INode node)
        {
            
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }

            if (logger.IsDebugEnabled)
            {
                logger.Debug("Comprobando permiso de {0} para el usuario {1} sobre el nodo {2}", permission, principal.Identity.Name, node.Name);
            }

            if (principal.IsInRole(Role.SuperUser) || principal.IsInRole(Role.Partner))
            {
                return true;
            }

            StaticPermissionCollection permissionCollection;

            // Obtener los permisos de ese content para cada role
            if (!principal.Identity.IsAuthenticated)
            {
                permissionCollection = this.GetAllStaticPermissions(node, Role.All);
            }
            else
            {
                var userPrincipal = principal as UserPrincipal;

                // Esto no debería ocurrir en ningún caso
                if (userPrincipal == null)
                {
                    throw new InvalidCastException("El Principal no es un UserPrincipal.");

                }

                // En los roles del principal vienen también los de las organizaciones del usuario
                permissionCollection = this.GetAllStaticPermissions(node, userPrincipal.Roles.ToArray());
            }

            var staticPermissionInfo = new StaticPermissionInfo();

            var permissionName = (ContentPermissionType)Enum.Parse(typeof(ContentPermissionType), permission, true);

            foreach (var p in permissionCollection)
            {
                staticPermissionInfo.View = staticPermissionInfo.View || p.View;
                staticPermissionInfo.Edit = staticPermissionInfo.Edit || p.Edit;
                staticPermissionInfo.Delete = staticPermissionInfo.Delete || p.Delete;

            }

            switch (permissionName)
            {
                case ContentPermissionType.Delete:
                    return staticPermissionInfo.Delete;

                case ContentPermissionType.Edit:
                    return staticPermissionInfo.Edit;

                default:
                    return staticPermissionInfo.View;

            }
        }
        public bool CheckStaticAccess(string permission, IPrincipal principal, INode node, out bool IsAuthor)
        {
            IsAuthor = false;
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }

            if (logger.IsDebugEnabled)
            {
                logger.Debug("Comprobando permiso de {0} para el usuario {1} sobre el nodo {2}", permission, principal.Identity.Name, node.Name);
            }

            if (principal.IsInRole(Role.SuperUser) || principal.IsInRole(Role.Partner))
            {
                return true;
            }
            var authorProperty = node.GetType().GetProperty("Author");
            if (authorProperty != null && principal.Identity.Name == authorProperty.GetValue(node, null).ToString())
            {
                IsAuthor = true;
            }
            StaticPermissionCollection permissionCollection;

            // Obtener los permisos de ese content para cada role
            if (!principal.Identity.IsAuthenticated)
            {
                permissionCollection = this.GetAllStaticPermissions(node, Role.All);
            }
            else
            {
                var userPrincipal = principal as UserPrincipal;

                // Esto no debería ocurrir en ningún caso
                if (userPrincipal == null)
                {
                    throw new InvalidCastException("El Principal no es un UserPrincipal.");

                }

                // En los roles del principal vienen también los de las organizaciones del usuario
                permissionCollection = this.GetAllStaticPermissions(node, userPrincipal.Roles.ToArray());
            }

            var staticPermissionInfo = new StaticPermissionInfo();

            var permissionName = (ContentPermissionType)Enum.Parse(typeof(ContentPermissionType), permission, true);

            foreach (var p in permissionCollection)
            {
                staticPermissionInfo.View = staticPermissionInfo.View || p.View;
                staticPermissionInfo.Edit = staticPermissionInfo.Edit || p.Edit;
                staticPermissionInfo.Delete = staticPermissionInfo.Delete || p.Delete;

            }

            switch (permissionName)
            {
                case ContentPermissionType.Delete:
                    return staticPermissionInfo.Delete;

                case ContentPermissionType.Edit:
                    return staticPermissionInfo.Edit;

                default:
                    return staticPermissionInfo.View;

            }
        }
        private bool ValidateAcces(bool IsAuthor, bool IsCorrect)
        {
            if(IsAuthor && !IsCorrect)
            {
                return true;
            }
            return false;
        }
        public IQueryable<T> CheckStaticAccess<T>(IQueryable<T> collection, IPrincipal principal, string permission) where T : StaticContent
        {
            if (collection == null)
            {
                throw new ArgumentNullException(nameof(collection), Resources.AuthorizationService_CheckStaticAccess_El_listado_de_contenidos_no_puede_ser_null);
            }

            if (logger.IsDebugEnabled)
            {
                var sb = new System.Text.StringBuilder();

                foreach (var item in collection)
                {
                    sb.Append(item.Code);
                }

                logger.Debug("Comprobando permiso {0} para el usuario {1} sobre el nodo {2}", permission, principal.Identity.Name, sb.ToString());
            }

            if (principal.IsInRole(Role.SuperUser) || principal.IsInRole(Role.Partner))
            {
                return collection;
            }

            // Si es el autor le damos permiso
            //TODO:OJO ME FALTA EVALUAR SI ES EL AUTOR DEL CONTENIDO.

            var listRole = new List<Role>();

            if (!principal.Identity.IsAuthenticated)
            {
                var role_All = this.RoleRepository.GetBySpec(new { Code = Role.All });

                listRole.Add(role_All);

            }
            else
            {
                var userPrincipal = principal as UserPrincipal;

                // Esto no debería ocurrir en ningún caso
                if (userPrincipal == null)
                {
                    throw new InvalidCastException("El Principal no es un UserPrincipal.");
                }

                // En los roles del principal vienen también los de las organizaciones del usuario

                listRole.AddRange(userPrincipal.Roles.Select(role => this.RoleRepository.GetBySpec(new { Code = role })));
            }


            var permissionName = (ContentPermissionType)Enum.Parse(typeof(ContentPermissionType), permission, true);

            switch (permissionName)
            {
                case ContentPermissionType.Delete:
                    collection = from sc in collection
                                 let allow = sc.AclEntries.Where(x => x.DeletePermission && listRole.Contains(x.Role)).Count() > 0
                                 where allow
                                 select sc;
                    break;
                case ContentPermissionType.Edit:
                    collection = from sc in collection
                                 let allow = sc.AclEntries.Where(x => x.EditPermission && listRole.Contains(x.Role)).Count() > 0
                                 where allow
                                 select sc;
                    break;
                default:
                    collection = from sc in collection
                                 let allow = sc.AclEntries.Where(x => x.ViewPermission && listRole.Contains(x.Role)).Count() > 0
                                 where allow
                                 select sc;
                    break;

            }

            return collection;
        }

        public IQueryable<AclCacheEntry> FindAllAclCacheEntries()
        {
            return AclCacheEntryRepository.FindAll().Where(x=> x.IsRemoved == false);
        }
        public IQueryable<AclCacheEntry> FindAllAclCacheEntriesByRole(Role rol)
        {
            return AclCacheEntryRepository.FindAll().Where(x => x.Role == rol && x.IsRemoved == false);
        }

        public void DeleteAclCacheEntry(AclCacheEntry aclCacheEntry)
        {
            aclCacheEntry.IsRemoved = false;
            AclCacheEntryRepository.SaveOrUpdate(aclCacheEntry);
            //AclCacheEntryRepository.Delete(aclCacheEntry);
        }

        /// <summary>
        /// Obtiene los módulos sobre los que el usuario tiene algún permiso
        /// </summary>
        /// <param name="principal">Usuario a comprobar</param>
        /// <returns>Listado con los nombres de los módulos disponibles</returns>
        public IList<string> GetAllowedModulesByUser(IPrincipal principal)
        {
            IList<string> result = new List<string>();

            if (principal.Identity.IsAuthenticated)
            {
                if (principal.IsInRole(Role.SuperUser) || principal.IsInRole(Role.Partner))
                {
                    var modules = from m in this.ModuleRepository.FindAll() select m.Name;

                    foreach (var module in modules)
                    {
                        result.Add(module);
                    }
                }
                else
                {
                    var user = this.UserRepository.FindOne(x => x.UserName == principal.Identity.Name);

                    if (user == null)
                    {
                        return result;
                    }

                    var permissions = this.PermissionRepository.FindAll();

                    foreach (var role in user.Roles)
                    {
                        var currentCode = role.Code;

                        var modules = (from p in permissions
                                       where (p.Role.Code == currentCode || p.Role.Code == Role.All) && p.Allow
                                       select p.Module).Distinct();

                        foreach (var module in modules)
                        {
                            if (!result.Contains(module))
                            {
                                result.Add(module);
                            }
                        }
                    }
                }
            }
            else
            {
                // Si no esta autenticado podrá entrar en los módulos donde alla algún permiso All
                var permissions = this.PermissionRepository.FindAll();

                var modules = (from p in permissions
                               where (p.Role.Code == Role.All) && p.Allow
                               select p.Module).Distinct();

                foreach (var module in modules)
                {
                    if (!result.Contains(module))
                    {
                        result.Add(module);
                    }
                }
            }

            return result;
        }

        public IQueryable<ContentPermission> FindAllContentPermissions(StaticContent content)
        {
            return (from permissions in this.StaticPermissionRepository.FindAll()
                    where permissions.StaticContent == content
                    select permissions);
        }

        /// <summary>
        /// Duplica los permisos propios de un staticContent a otro (los heredados se continuarán heredando igual)
        /// </summary>
        /// <param name="source">StaticContent origen</param>
        /// <param name="target">StaticContent destino</param> 
        public void DuplicateContentPermissions(StaticContent source, StaticContent target)
        {
            var permissions = this.FindAllContentPermissions(source);

            foreach (var permission in permissions)
            {
                SetStaticPermission(permission.ViewPermission, permission.EditPermission, permission.DeletePermission, target, permission.Role);
            }
        }

        /// <summary>
        /// Determina si el usuario definido por el parametro <paramref name="user"/> tiene acceso total
        /// a toda la aplicación.
        /// </summary>
        /// <param name="user">Usuario referencia para validar.</param>
        /// <returns>
        ///   <c>true</c> en caso que el usuario tenga acceso total; de lo contrario, <c>false</c>.
        /// </returns>
        public bool IsAllAccessUser(IPrincipal user)
        {
            return user.IsInRole(Role.SuperUser) || user.IsInRole(Role.Partner);
        }

        public int RebuildPermissionCache(StaticContent baseContent, bool recursive)
        {
            var count = 1;
            if (baseContent == null) return 0;
            RebuildPermissionCache(baseContent);
            if (!recursive) return count;

            foreach (var aclCacheHierarchy in AclCacheHierarchyRepository.FindAll().Where(x => x.Parent.Id == baseContent.Id))
            {
                DeleteInheritPermissionCache(aclCacheHierarchy.Child);
                RebuildPermissionCache(aclCacheHierarchy.Child);
                count++;
            }

            return count;
        }

        public void RebuildPermissionCache(StaticContent baseContent)
        {
            var basePermissions = this.GetStaticAcl(baseContent);

            var cache = new ContentPermissionCache(basePermissions);

            foreach (var cacheEntry in cache)
            {
                var role = this.RoleRepository.GetBySpec(new { Code = cacheEntry.Key });
                if (role != null)
                {
                    StaticContentRepository.SetAclEntry(cacheEntry.Value.View, cacheEntry.Value.Edit, cacheEntry.Value.Delete, role, baseContent);
                    this.ContentService.SaveContent(baseContent);
                    StaticContentRepository.RebuildPermissionsCache(baseContent, cacheEntry.Value.View, cacheEntry.Value.Edit, cacheEntry.Value.Delete, role);                
                }
            }
        }

        public void RebuildPermissionCacheChildren(StaticContent baseContent, bool permissionCacheChildren)
        {
            var basePermissions = this.GetStaticAcl(baseContent);

            var cache = new ContentPermissionCache(basePermissions);

            foreach (var cacheEntry in cache)
            {
                var role = this.RoleRepository.GetBySpec(new { Code = cacheEntry.Key });
                if (role != null)
                {
                    StaticContentRepository.SetAclEntry(cacheEntry.Value.View, cacheEntry.Value.Edit, cacheEntry.Value.Delete, role, baseContent);
                    this.ContentService.SaveContent(baseContent);
                }
            }
        }


        public void RebuildPermissionCacheOnlyContent(StaticContent baseContent)
        {
            var basePermissions = this.GetStaticAcl(baseContent);

            var cache = new ContentPermissionCache(basePermissions);
            var isSetAclEntry = false;
            foreach (var cacheEntry in cache)
            {
                var role = this.RoleRepository.GetBySpec(new { Code = cacheEntry.Key });
                if (role != null)
                {
                    StaticContentRepository.SetAclEntry(cacheEntry.Value.View, cacheEntry.Value.Edit, cacheEntry.Value.Delete, role, baseContent);
                    isSetAclEntry = true;
                }
            }
            if (isSetAclEntry) this.ContentService.SaveContent(baseContent);
        }
        public void RebuildPermissionCacheNode(ContentPermission nodePermission)
        {
            RebuildPermissionCacheNode(nodePermission, true);
        }
        public void RebuildPermissionCacheNode(ContentPermission nodePermission, bool rebuildPermissionsCache)
        {
            StaticContentRepository.SetAclEntry(nodePermission.ViewPermission, nodePermission.EditPermission, nodePermission.DeletePermission, nodePermission.Role, nodePermission.StaticContent);
            this.ContentService.SaveContent(nodePermission.StaticContent, true);
            //Asignar permisos a hijos
            if (rebuildPermissionsCache) StaticContentRepository.RebuildPermissionsCache(nodePermission.StaticContent, nodePermission.ViewPermission, nodePermission.EditPermission, nodePermission.DeletePermission, nodePermission.Role);
        }

        public void SaveAclEntry(ContentPermission nodePermission)
        {
            StaticContentRepository.SetAclEntry(nodePermission.ViewPermission, nodePermission.EditPermission, nodePermission.DeletePermission, nodePermission.Role, nodePermission.StaticContent);
            this.ContentService.SaveContent(nodePermission.StaticContent, true);
        }

        /// <summary>
        /// Reconstruye la jerarquía del contenido estático
        /// </summary>
        /// <param name="baseContent"></param>
        public void RebuildHierarchie(StaticContent baseContent)
        {
            // Actualizamos la tabla de relaciones de la cache (agilizará el borrado de la caché para un nodo)
            var parentContent = baseContent.Parent;

            while (parentContent != null)
            {
                var aclCacheHierarchy = new AclCacheHierarchy
                                            {
                                                Parent = parentContent as StaticContent,
                                                Child = baseContent
                                            };

                // Compruebo si ya existe en BD                    
                if (                                                                  
                    !AclCacheHierarchyRepository.Any(
                        x => x.Parent == aclCacheHierarchy.Parent && x.Child == aclCacheHierarchy.Child))
                {
                    AclCacheHierarchyRepository.SaveOrUpdate(aclCacheHierarchy);
                }

                parentContent = parentContent.Parent;
            }

            AclCacheHierarchyRepository.Flush();
        }

        public void DeleteInheritPermissionCache(StaticContent content)
        {
            //Borramos selectivamente la cache de los nodos hijos (hay que tener en cuenta si tienen permisos locales,
            // o si heredan permisos)
            var aclCacheEntries = AclCacheEntryRepository.FindAllQueryOver().Where(x=>x.Content.Id==content.Id && x.IsRemoved == false);

            foreach (var role in aclCacheEntries.List().Select(x=>x.Role).Distinct())
            {
                StaticContentRepository.DeletePermissioCache(content, role);
            }

            //Borramos la cache de ese nodo

            const string hql = "update AclCacheEntry set IsRemoved = 1 where contentId = :contentId";

            var session = (new BurrowFramework().GetSession(typeof(AclCacheHierarchy)));

            session.CreateQuery(hql)
                   .SetParameter("contentId", content.Id)
                   .ExecuteUpdate();

            session.Flush();
        }


        public void DeleteInheritPermissionCacheChildren(StaticContent content, bool permissionCacheChildren)
        {
            if (!permissionCacheChildren)
            {
                //Borramos selectivamente la cache de los nodos hijos (hay que tener en cuenta si tienen permisos locales,
                // o si heredan permisos)
                var aclCacheEntries = AclCacheEntryRepository.FindAllQueryOver().Where(x => x.Content.Id == content.Id && x.IsRemoved == false);

                foreach (var role in aclCacheEntries.List().Select(x => x.Role).Distinct())
                {
                    StaticContentRepository.DeletePermissioCache(content, role);
                }

            }

            //Borramos la cache de ese nodo
            const string hql = "update AclCacheEntry set IsRemoved = 1 where contentId = :contentId";

            var session = (new BurrowFramework().GetSession(typeof(AclCacheHierarchy)));

            session.CreateQuery(hql)
                   .SetParameter("contentId", content.Id)
                   .ExecuteUpdate();

            session.Flush();

        }
        /// <summary>
        /// Borra toda la caché de permisos para el rol especificado. Utilizada cuando se está borrando un rol (user, organization o role) 
        /// </summary>
        /// <param name="role">Contenido a partir del que borrar cachés</param>
        public void DeletePermissionCache(Role role)
        {
            this.logger.Info("Borrando caché de permisos para el role {0}.", role.Code);

            var dbSession = new BurrowDbSession();

            dbSession.OpenDbSession();

            /* BORRAMOS ENTRADAS DE LA CACHE */
            const string hqlEntries = "update AclCacheEntry set IsRemoved = 1 where roleId = :roleId";

            var session = (new BurrowFramework().GetSession(typeof(AclCacheEntry)));

            session.CreateQuery(hqlEntries)
                .SetParameter("roleId", role.Id)
                .ExecuteUpdate();

            session.Flush();
        }

        public void DeletePermissionCache(StaticContent content, Role role)
        {
            StaticContentRepository.DeletePermissioCache(content, role);
            this.ContentService.SaveContent(content, true);
        }

        /// <summary>
        /// Borra toda la caché de permisos para el nodo especificado y todos sus hijos.
        /// </summary>
        /// <param name="content">Contenido a partir del que borrar cachés</param>
        public void DeletePermissionCache(IContent content)
        {
            this.logger.Info("Borrando caché de permisos para el contenido {0}.", content.Code);

            var staticContent = content as StaticContent;

            if (staticContent == null)
            {
                throw new NullReferenceException("No se puede borrar la cache de un contenido que no es StaticContent");
            }

            // Para mejora de performance hacemos un borrado directamente con hql, 
            // de modo que borramos todas las entradas con una única consulta en lugar de hacer un delete para cada entrada
            var dbSession = new BurrowDbSession();

            dbSession.OpenDbSession();

            /* BORRAMOS ENTRADAS DE LA CACHE */
            //Obtenemos todos los hijos cacheados del contenido a borrar
            //var hqlEntries = string.Format("delete from AclCacheEntry where contentId = '{0}'", staticContent.Id);
            var hqlEntries = string.Format("update AclCacheEntry set IsRemoved = 1 where contentId = '{0}'", staticContent.Id);

            var session = (new BurrowFramework().GetSession(typeof(AclCacheHierarchy)));

            //El borrado se realizara de 50 a 50 contenidos.
            const int maxDelete = 50;
            var count = 0;

            foreach (var aclCacheHierarchy in AclCacheHierarchyRepository.FindAll()
                .Where(x => x.Parent.Id == staticContent.Id))
            {
                bool isChildren = false;

                var children = staticContent.Children.Where(x => x.Id == aclCacheHierarchy.Child.Id).AsQueryable();
                if (children.Count() > 0)
                {
                    isChildren = true;
                }

                if (!isChildren) continue;

                count++;

                if (string.IsNullOrWhiteSpace(hqlEntries))
                {
                    /*hqlEntries = string.Format("delete from AclCacheEntry where contentId = '{0}'",
                        aclCacheHierarchy.Child.Id);*/
                    hqlEntries = string.Format("update AclCacheEntry set IsRemoved = 1 where contentId = '{0}'",
                        aclCacheHierarchy.Child.Id);
                }
                else
                {
                    hqlEntries += string.Format(" or contentId='{0}'", aclCacheHierarchy.Child.Id);
                }

                if (count == maxDelete)
                {
                    if (hqlEntries.EndsWith("or"))
                    {
                        hqlEntries = hqlEntries.Substring(0, hqlEntries.Length - 2);
                    }

                    session.CreateQuery(hqlEntries).ExecuteUpdate();
                    hqlEntries = string.Empty;
                    count = 0;
                }
            }

            if (!string.IsNullOrWhiteSpace(hqlEntries))
            {
                if (hqlEntries.EndsWith("or"))
                {
                    hqlEntries = hqlEntries.Substring(0, hqlEntries.Length - 2);
                }

                session.CreateQuery(hqlEntries).ExecuteUpdate();
            }

            session.Flush();
        }

        /// <summary>
        /// Borra toda la caché de permisos EN BASE DE DATOS para el nodo especificado y todos sus hijos.
        /// </summary>
        /// <param name="content">Contenido a partir del que borrar cachés</param>
        public void DeletePermissionCacheInBD(IContent content)
        {
            this.logger.Info("Borrando caché de permisos para el contenido {0}.", content.Code);

            var staticContent = content as StaticContent;

            if (staticContent == null)
            {
                throw new NullReferenceException("No se puede borrar la cache de un contenido que no es StaticContent");
            }

            // Para mejora de performance hacemos un borrado directamente con hql, 
            // de modo que borramos todas las entradas con una única consulta en lugar de hacer un delete para cada entrada
            var dbSession = new BurrowDbSession();

            dbSession.OpenDbSession();

            /* BORRAMOS ENTRADAS DE LA CACHE */
            //Obtenemos todos los hijos cacheados del contenido a borrar
            var hqlEntries = string.Format("delete from AclCacheEntry where contentId = '{0}'", staticContent.Id);
            //var hqlEntries = string.Format("update AclCacheEntry set IsRemoved = 1 where contentId = '{0}'", staticContent.Id);

            var session = (new BurrowFramework().GetSession(typeof(AclCacheHierarchy)));

            //El borrado se realizara de 50 a 50 contenidos.
            const int maxDelete = 50;
            var count = 0;

            foreach (var aclCacheHierarchy in AclCacheHierarchyRepository.FindAll()
                .Where(x => x.Parent.Id == staticContent.Id))
            {

                bool isChildren = false;

                var children = staticContent.Children.Where(x => x.Id == aclCacheHierarchy.Child.Id).AsQueryable();
                if (children.Count() > 0)
                {
                    isChildren = true;
                }


                if (!isChildren) continue;

                count++;

                if (string.IsNullOrWhiteSpace(hqlEntries))
                {
                    hqlEntries = string.Format("delete from AclCacheEntry where contentId = '{0}'",
                        aclCacheHierarchy.Child.Id);
                    /*hqlEntries = string.Format("update AclCacheEntry set IsRemoved = 1 where contentId = '{0}'",
                        aclCacheHierarchy.Child.Id);*/
                }
                else
                {
                    hqlEntries += string.Format(" or contentId='{0}'", aclCacheHierarchy.Child.Id);
                }

                if (count == maxDelete)
                {
                    if (hqlEntries.EndsWith("or"))
                    {
                        hqlEntries = hqlEntries.Substring(0, hqlEntries.Length - 2);
                    }

                    session.CreateQuery(hqlEntries).ExecuteUpdate();
                    hqlEntries = string.Empty;
                    count = 0;
                }
            }

            if (!string.IsNullOrWhiteSpace(hqlEntries))
            {
                if (hqlEntries.EndsWith("or"))
                {
                    hqlEntries = hqlEntries.Substring(0, hqlEntries.Length - 2);
                }

                session.CreateQuery(hqlEntries).ExecuteUpdate();
            }

            session.Flush();
        }

        /// <summary>
        /// Borra toda la caché de permisos para el nodo especificado.
        /// </summary>
        /// <param name="content">Contenido del que borrar cachés</param>
        public void DeletePermissionCacheOnlyContent(IContent content)
        {
            const string hql = "update AclCacheEntry set IsRemoved = 1 where contentId = :contentId";

            var session = (new BurrowFramework().GetSession(typeof(AclCacheHierarchy)));

            session.CreateQuery(hql)
                   .SetParameter("contentId", content.Id)
                   .ExecuteUpdate();

            session.Flush();
        }

        public void DeleteHierarchie(StaticContent content)
        {
            DeleteHierarchie(content, true);
        }

        /// <summary>
        /// Borra la jerarquía del contenido
        /// </summary>
        /// <param name="content">Contenido a partir del que borrar cachés</param>
        /// <param name="deleteAllHierarchie"> Indica si borra sólo la jerárquía hacia arriba, o si la borra también hacia abajo </param>
        public void DeleteHierarchie(StaticContent content, bool deleteAllHierarchie)
        {
            DeleteHierarchie(content, deleteAllHierarchie, false);
        }

        /// <summary>
        /// Borra la jerarquía del contenido
        /// </summary>
        /// <param name="content">Contenido a partir del que borrar cachés</param>
        /// <param name="deleteAllHierarchie"> Indica si borra sólo la jerárquía hacia arriba, o si la borra también hacia abajo </param>
        /// <param name="deleteOnlyChildHierarchie">Borra la jerarquía de los hijos del contentido (content)</param>
        public void DeleteHierarchie(StaticContent content, bool deleteAllHierarchie, bool deleteOnlyChildHierarchie)
        {
            this.logger.Info("Borrando jerarquía para el contenido {0}.", content.Code);

            var contentsCacheToDelete = new List<IContent> { content };


            // Para mejora de performance hacemos un borrado directamente con hql, 
            // de modo que borramos todas las entradas con una única consulta en lugar de hacer un delete para cada entrada
            var dbSession = new BurrowDbSession();

            dbSession.OpenDbSession();

            /* BORRAMOS ENTRADAS DE LA TABLA DE JERARQUÍAS DE LA CACHE */


            //Solo borramos la jerarquía de los hijos, si estamos borrando toda la cache. Si la estamos borrando hacia arriba, no hace falta


            var hqlChildren = string.Empty;

            if (deleteAllHierarchie && !deleteOnlyChildHierarchie)
            {
                foreach (var aclCacheHierarchy in AclCacheHierarchyRepository.FindAll().Where(x => x.Parent.Id == content.Id))
                {
                    hqlChildren += string.Format(" or childId='{0}' or parentId='{0}'", aclCacheHierarchy.Child.Id);
                }
            }


            var hqlHierarchies = "delete from AclCacheHierarchy where ";

            foreach (IContent content1 in contentsCacheToDelete)
            {
                if (deleteOnlyChildHierarchie)
                    hqlHierarchies = hqlHierarchies + string.Format(" parentId = '{0}'", content1.Id);
                else
                {
                    hqlHierarchies = hqlHierarchies + string.Format(" childId = '{0}' ", content1.Id);

                    if (deleteAllHierarchie)
                    {
                        hqlHierarchies = hqlHierarchies + string.Format("or parentId = '{0}'", content1.Id);
                    }
                }
            }

            hqlHierarchies = string.Format("{0} {1}", hqlHierarchies, hqlChildren);

            if (hqlHierarchies.EndsWith("or"))
            {
                hqlHierarchies = hqlHierarchies.Substring(0, hqlHierarchies.Length - 2);
            }

            var session = (new BurrowFramework().GetSession(typeof(AclCacheHierarchy)));

            session.CreateQuery(hqlHierarchies).ExecuteUpdate();

            session.Flush();
        }

        /// <summary>
        /// Borra la jerarquía del contenido
        /// </summary>
        /// <param name="content">Contenido a partir del que borrar cachés</param>
        /// <param name="deleteAllHierarchie"> Indica si borra sólo la jerárquía hacia arriba, o si la borra también hacia abajo </param>
        public void DeleteAndCreateHierarchies(StaticContent content, bool deleteAllHierarchie, List<Guid> parents)
        {
            this.logger.Info("Borrando jerarquía para el contenido {0}.", content.Code);

            var childs = this.StaticContentRepository.FindBySpec(new {Parent = content}, new {Code = true}).Select( x => x.Id).ToList();

            // Para mejora de performance hacemos un borrado directamente con hql, 
            // de modo que borramos todas las entradas con una única consulta en lugar de hacer un delete para cada entrada
            var dbSession = new BurrowDbSession();

            dbSession.OpenDbSession();

            if (childs.Count > 0)
            {
                var numeroDeHijosdelContenido = childs.Count();

                const int maxNumberOfContents = 100;

                //2000 porque es una limitación de hibernate, en realidad es 2100, pero para no ir tan justos
                decimal div1 = ((decimal)numeroDeHijosdelContenido) / maxNumberOfContents;

                var iter = Math.Ceiling(div1);

                for (int numPage = 0; numPage < iter; numPage++)
                {
                    var longRange = numPage == iter - 1
                        ? numPage > 0
                            ? numeroDeHijosdelContenido - (numPage*maxNumberOfContents)
                            : numeroDeHijosdelContenido
                        : maxNumberOfContents;

                    var paginacionDeLaJerarquiaDelContenido = childs.GetRange(numPage * maxNumberOfContents, longRange);

                    var contentsToDeleteChildHierarchies = String.Join("','", paginacionDeLaJerarquiaDelContenido);

                    var hqlHierarchies = string.Format("delete from AclCacheHierarchy where childId IN ('{0}')",
                        contentsToDeleteChildHierarchies);

                    var session = (new BurrowFramework().GetSession(typeof (AclCacheHierarchy)));

                    session.CreateQuery(hqlHierarchies).ExecuteUpdate();

                    session.Flush();

                    foreach (var parent in parents)
                    {
                        var parentObj = session.Load<StaticContent>(parent);
                        foreach (var contents in paginacionDeLaJerarquiaDelContenido)
                        {
                            var childObj = session.Load<StaticContent>(contents);
                            var aclCacheHierarchy = new AclCacheHierarchy
                            {
                                Parent = parentObj,
                                Child = childObj
                            };

                            session.SaveOrUpdate(aclCacheHierarchy);
                        }
                    }

                    session.Flush();
                }
            }
            else
            {
                var hqlHierarchies = string.Format("delete from AclCacheHierarchy where childId = '{0}'", content.Id);

                var session = (new BurrowFramework().GetSession(typeof(AclCacheHierarchy)));

                session.CreateQuery(hqlHierarchies).ExecuteUpdate();

                session.Flush();

                RebuildHierarchie(content);
            }
        }

        /// <summary>
        /// Obtiene el nivel de permisos de un role sobre una colección de permisos.
        /// </summary>
        /// <param name="permissions"></param>
        /// <returns></returns>
        public ContentPermissionLevel GetContentPermissionLevel(StaticPermissionCollection permissions)
        {
            if (permissions.Count == 0)
            {
                return ContentPermissionLevel.Inherit;
            }

            if (permissions.Count == 1)
            {
                if (permissions[0].View && permissions[0].Edit && permissions[0].Delete)
                {
                    return ContentPermissionLevel.Total;
                }

                if (permissions[0].View && permissions[0].Edit && !permissions[0].Delete)
                {
                    return ContentPermissionLevel.Modify;
                }

                if (permissions[0].View && !permissions[0].Edit && !permissions[0].Delete)
                {
                    return ContentPermissionLevel.Access;
                }
            }

            return ContentPermissionLevel.None;
        }

        public ContentPermissionLevel GetContentPermissionLevel(Role role, StaticContent content)
        {
            var permissions = this.GetStaticPermission(content, role);

            return this.GetContentPermissionLevel(permissions);
        }

        public ContentPermissionLevel GetPermissionLevel(IEntity<Guid> entity, INode node)
        {
            var permissionCollection = GetPermisions(entity, node as StaticContent);

            // Esto funciona solo con un permiso si tiene mas de uno, manda None (Esto se daño en el commit 2280), no se toca por si tiene otra afectación
            var permissionLevel = GetContentPermissionLevelV2(permissionCollection);

            if (permissionLevel == ContentPermissionLevel.Inherit)
            {
                var inheritedPermissions = GetInheritedPermissions(entity, node);

                permissionLevel = GetContentPermissionLevelV2(inheritedPermissions);

                if (permissionLevel == ContentPermissionLevel.Inherit)
                {
                    permissionLevel = ContentPermissionLevel.None;
                }
            }

            return permissionLevel;
        }

        /// <summary>
        /// Obtiene el nivel de permisos de un role sobre una colección de permisos.
        /// La v1 no esta funcionando bien desde el commit 2280 y no hay ticket relacionado para hacerle seguimiento. Esta versión esta basada en como se verifican los permisos en el método CheckStaticAccess(string permission, IPrincipal principal, INode node)
        /// </summary>
        /// <param name="permissions"></param>
        /// <returns></returns>
        private ContentPermissionLevel GetContentPermissionLevelV2(StaticPermissionCollection permissions)
        {
            if (permissions.Count == 0)
            {
                return ContentPermissionLevel.Inherit;
            }

            var staticPermissionInfo = new StaticPermissionInfo();

            foreach (var p in permissions)
            {
                staticPermissionInfo.View = staticPermissionInfo.View || p.View;
                staticPermissionInfo.Edit = staticPermissionInfo.Edit || p.Edit;
                staticPermissionInfo.Delete = staticPermissionInfo.Delete || p.Delete;

            }

            if (staticPermissionInfo.View)
            {
                if (staticPermissionInfo.Edit)
                {
                    return staticPermissionInfo.Delete ? ContentPermissionLevel.Total : ContentPermissionLevel.Modify;
                }
                else
                {
                    return ContentPermissionLevel.Access;
                }
            }
            else
            {
                return ContentPermissionLevel.None;
            }
        }

        public StaticPermissionCollection GetInheritedPermissions(IEntity<Guid> entity, INode node)
        {
            var entityType = entity.GetType();


            if (entity.GetType().IsAssignableFrom(typeof(User)) || entityType.IsSubclassOf(typeof(User)))
            {
                var roles = new List<string>();

                var user = entity as User;

                if (user != null)
                {
                    roles.AddRange(user.Roles.Select(rol => rol.Code));
                }

                roles.Add(Role.All);
                roles.Add(Role.Registered);

                return GetInheritedStaticPermissions(node, roles.ToArray());
            }

            if (entity.GetType().IsAssignableFrom(typeof(Organization)) || entityType.IsSubclassOf(typeof(Organization)))
            {
                var roles = new List<string>();

                var organization = entity as Organization;

                var hiddenOrganizationRole = this.RoleRepository.GetBySpec(new { Code = "o" + organization.Id });

                if (hiddenOrganizationRole == null)
                {
                    return new StaticPermissionCollection();
                }

                roles.Add(hiddenOrganizationRole.Code);

                return GetInheritedStaticPermissions(node, roles.ToArray());
            }

            if (entity.GetType().IsAssignableFrom(typeof(Role)) || entityType.IsSubclassOf(typeof(Role)))
            {
                return GetInheritedStaticPermissions(node, (entity as Role).Code);
            }

            throw new ArgumentException("No es una entidad valida para evaluar permisos");
        }

        public StaticPermissionCollection GetPermisions(IEntity<Guid> entity, INode node)
        {
            var entityType = entity.GetType();

            if (entityType.IsAssignableFrom(typeof(User)) || entityType.IsSubclassOf(typeof(User)))
            {
                var roles = new List<string>();

                var user = entity as User;

                if (user != null)
                {
                    roles.AddRange(user.Roles.Select(rol => rol.Code));
                }

                roles.Add(Role.All);
                roles.Add(Role.Registered);

                return GetAllStaticPermissions(node, roles.ToArray());
            }

            if (entity.GetType().IsAssignableFrom(typeof(Organization)) || entityType.IsSubclassOf(typeof(Organization)))
            {
                var roles = new List<string>();

                var organization = entity as Organization;

                var hiddenOrganizationRole = this.RoleRepository.GetBySpec(new { Code = "o" + organization.Id });

                if (hiddenOrganizationRole == null)
                {
                    return new StaticPermissionCollection();
                }

                roles.Add(hiddenOrganizationRole.Code);

                return GetAllStaticPermissions(node, roles.ToArray());
            }

            if (entity.GetType().IsAssignableFrom(typeof(Role)) || entityType.IsSubclassOf(typeof(Role)))
            {
                return GetAllStaticPermissions(node, ((Role)entity).Code);
            }

            throw new ArgumentException("No es una entidad valida para evaluar permisos");
        }

        public void SetStaticPermission(bool view, bool edit, bool delete, StaticContent content, Role role)
        {
            INode sc = content;

            INodePermission staticPermission = this.GetStaticPermissionByNodeAndRole(sc, role);

            if (staticPermission == null)
            {
                staticPermission = new ContentPermission
                {
                    ViewPermission = view,
                    EditPermission = edit,
                    DeletePermission = delete,
                    Role = role,
                    StaticContent = content
                };
            }
            else
            {
                staticPermission.ViewPermission = view;
                staticPermission.EditPermission = edit;
                staticPermission.DeletePermission = delete;
            }

            this.SaveStaticPermission(staticPermission);
        }

        public IList<Role> FindAllRolesWithPermissions(IList<StaticContent> contents)
        {
            var roles = new List<Role>();

            foreach (var content in contents)
            {
                foreach (var aclEntry in content.AclEntries)
                {
                    if (!roles.Contains(aclEntry.Role))
                    {
                        roles.Add(aclEntry.Role);
                    }
                }
            }

            return roles;
        }

        /// <summary>
        /// Determina si el usuario tiene acceso para accedar al sito web indicado
        /// </summary>
        public bool HasSiteViewPermission(IPrincipal user, SiteView siteView)
        {
            if (siteView == null)
            {
                return false;
            }

            // Si el siteView es visible por Todos...
            if (siteView.Roles.Any(x => x.Code == Role.All))
            {
                return true;
            }

            if (user.Identity.IsAuthenticated)
            {
                if (siteView.Roles.Any(x => x.Code == Role.Registered))
                {
                    return true;
                }

                // Si el usuario actual es super o partner...
                if (user.IsInRole(Role.SuperUser) || user.IsInRole(Role.Partner))
                {
                    return true;
                }

                // Si algún rol del usuario tiene permisos...
                if (siteView.Roles.Any(role => user.IsInRole(role.Code)))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Obtiene todos los usuarios que tienen acceso a un contenido.
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        public IEnumerable<User> FindAllowedUsersForContent(StaticContent content)
        {
            var roles = new List<Role>();
            var contentPermissions = GetStaticAcl(content);

            // Obtenemos todos los roles que tienen permiso para ver el documento
            foreach (var contentPermission in contentPermissions)
            {
                if (!roles.Contains(contentPermission.Role) && contentPermission.ViewPermission)
                {
                    roles.Add(contentPermission.Role);
                }

                if (roles.Contains(contentPermission.Role) && !contentPermission.ViewPermission)
                {
                    roles.Remove(contentPermission.Role);
                }
            }

            return new List<User>();
        }

        public void GenerateXMLToRebuildBatchPermissions(StaticContent content)
        {
            var ruta = System.IO.Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Data"), string.Format(@"Logs\RebuildPermissions\{0}", content.Id.ToString()));
            System.IO.DirectoryInfo di = new System.IO.DirectoryInfo(ruta);
            if (!System.IO.Directory.Exists(ruta))
            {
                di = System.IO.Directory.CreateDirectory(ruta);
            }            

            foreach (System.IO.FileInfo file in di.GetFiles())
            {
                file.Delete();
            }

            XDocument doc = new XDocument(new XDeclaration("1.0", "utf-8", null));
            XElement xml = new XElement("xml", null);
            doc.Add(xml);

            var maxRowsByBatch = HttpContext.Current.Request.Params["maxRowsByBatch"];

            contForRebuildBatchPermissions = 0;
            limitForRebuildBatchPermissions = string.IsNullOrEmpty(maxRowsByBatch) ? 200 : Int32.Parse(maxRowsByBatch);
            loteForRebuildBatchPermissions = 1;

            xml = GenerateXMLToRebuildBatchPermissionsForChildren(content.Id, xml, ruta);

            if (xml.Descendants("child").Any()) {
                xml.Document.Save(ruta + "//" + loteForRebuildBatchPermissions + "_GUIDRP.xml");
            }
            else
            {
                loteForRebuildBatchPermissions--;
                contForRebuildBatchPermissions = contForRebuildBatchPermissions + limitForRebuildBatchPermissions;
            }

            xml.RemoveNodes();
            XElement section = new XElement("section", null);
            xml.Add(section);
            XElement author = new XElement("author", HttpContext.Current.User != null ? HttpContext.Current.User.Identity.Name : "external user");
            section.Add(author);
            XElement creationDate = new XElement("creationDate", DateTime.Now.ToUniversalTime());
            section.Add(creationDate);
            XElement modificationDate = new XElement("modificationDate", DateTime.Now.ToUniversalTime());
            section.Add(modificationDate);
            XElement contentId = new XElement("contentId", content.Id.ToString());
            section.Add(contentId);
            XElement numberLots = new XElement("numberLots", loteForRebuildBatchPermissions);
            section.Add(numberLots);
            XElement childLimit = new XElement("childLimit", limitForRebuildBatchPermissions);
            section.Add(childLimit);
            XElement lastLot = new XElement("lastLot", 0);
            section.Add(lastLot);
            XElement result = new XElement("result", (limitForRebuildBatchPermissions*(loteForRebuildBatchPermissions-1))+contForRebuildBatchPermissions);
            section.Add(result);
            XElement isCompleted = new XElement("isCompleted", false);
            section.Add(isCompleted);
            xml.Document.Save(ruta + "//summaryRP.xml");
        }
        private XElement GenerateXMLToRebuildBatchPermissionsForChildren(Guid contentId, XElement docXml, string ruta)
        {
            var childs = ContentService.GetChildren(contentId).Select(x => x.Id);
            if (childs.Count() >  0)
            {
                var folderChildren = new List<Guid>();
                XElement section = new XElement("section", null);
                docXml.Add(section);
                XElement parent = new XElement("parent", contentId.ToString());
                section.Add(parent);
                foreach (var _childId in childs.AsEnumerable())
                {
                    if (ContentService.GetChildren(_childId).Count() > 0) folderChildren.Add(_childId);
                    XElement child = new XElement("child", _childId.ToString());
                    section.Add(child);
                    contForRebuildBatchPermissions++;
                    if (contForRebuildBatchPermissions == limitForRebuildBatchPermissions)
                    {                        
                        docXml.Document.Save(ruta + "//" + loteForRebuildBatchPermissions + "_GUIDRP.xml");
                        loteForRebuildBatchPermissions++;
                        contForRebuildBatchPermissions = 0;

                        XDocument doc = new XDocument(new XDeclaration("1.0", "utf-8", null));
                        XElement xml = new XElement("xml", null);
                        doc.Add(xml);
                        XElement _section = new XElement("section", null);
                        xml.Add(_section);
                        XElement _parent = new XElement("parent", contentId.ToString());
                        _section.Add(_parent);

                        docXml = xml;
                        section = _section;

                    }
                }
                foreach (var folderChild in folderChildren)
                {
                    docXml = GenerateXMLToRebuildBatchPermissionsForChildren(folderChild, docXml, ruta);                    
                }                
            }
            return docXml;
        }
        public object RebuildBatchPermissions(StaticContent content)
        {
            var ruta = System.IO.Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Data"), string.Format(@"Logs\RebuildPermissions\{0}", content.Id.ToString()));

            var docSummary = XDocument.Load(System.IO.Path.Combine(ruta, "summaryRP.xml"));
            var sectionSummary = docSummary.Element("xml").Element("section");
            var isCompleted = sectionSummary.Element("isCompleted") != null ? sectionSummary.Element("isCompleted").Value : string.Empty;
            if (isCompleted == "true") return new { text = "El recálculo ya ha sido completado. Intente de nuevo y reinicie el recálculo.", completed = true };

            var numberLots = sectionSummary.Element("numberLots") != null ? Int32.Parse(sectionSummary.Element("numberLots").Value) : 1;
            var lastLot = sectionSummary.Element("lastLot") != null ? Int32.Parse(sectionSummary.Element("lastLot").Value) : 0;
            var result = sectionSummary.Element("result") != null ? Int32.Parse(sectionSummary.Element("result").Value) : 0;            

            var cont = 0;
            lastLot++;
            var contentsList = new List<StaticContent>();
            var outToConsole = string.Empty;

            var doc = XDocument.Load(System.IO.Path.Combine(ruta, lastLot + "_GUIDRP.xml"));
            var sections = doc.Element("xml").Elements();
            foreach (var section in sections)
            {
                var childrem = section.Descendants("child");
                foreach (var child in childrem)
                {                    
                    if (Guid.TryParse(child.Value, out var guidId))
                    {
                        try
                        {
                            var contentChild = ContentService.GetContent(guidId);
                            if (contentChild == null) continue;
                            this.DeletePermissionCacheOnlyContent(contentChild);
                            this.DeleteHierarchie(contentChild, false);
                            this.RebuildHierarchie(contentChild);
                            this.RebuildPermissionCacheOnlyContent(contentChild);
                            ContentService.SaveContent(contentChild);
                            contentsList.Add(contentChild);
                        }
                        catch (Exception e)
                        {
                            outToConsole += string.Format("Error in ID content \"{0}\": {1}.\n\n", guidId, e.Message);
                        }
                                               
                    }

                    cont++;
                }
            }
            SearchService.SimpleRebuildIndexs("RebuildPermissions", contentsList, lastLot, cont);

            sectionSummary.Element("lastLot").SetValue(lastLot);
            sectionSummary.Element("modificationDate").SetValue(DateTime.Now.ToUniversalTime());
            sectionSummary.Element("isCompleted").SetValue(lastLot == numberLots);
            sectionSummary.Document.Save(System.IO.Path.Combine(ruta, "summaryRP.xml"));

            return new { text = "Lote #" + lastLot + "/" + numberLots + " (" + Decimal.Round((decimal)lastLot/numberLots*100) + "%)" +" con " + cont + " hijos recalculados.", completed = lastLot == numberLots, console = outToConsole };
        }
        public string AssignRiskPermission(StaticContent content, bool _Inherit)
        {
            string message = "";
            bool Fails = false;
            bool IsActiveExecute = false;
            bool DeleteLocalPermission = false;
            
            try
            {
                var EntityName = content.GetType().Name;
                if (content.IsAssingPermission)
                {
                    var XmlPath = GetPathAssignPermission("AssignPermission");
                    switch (XmlPath)
                    {
                        case "1":
                            Fails = true;
                            message += "Ardvertencia : No existen entradas de configuración";
                            break;
                        case "2":
                            Fails = true;
                            message += "Ardvertencia : No existe una entrada de configuración en appSettings.config para la clave AssignPermission";
                            break;
                        case "3":
                            Fails = true;
                            message += "Ardvertencia : El fichero de configuración no existe";
                            break;
                        default:
                            XmlDocument XmlAssignPermission = ReadXmlAssignPermission(XmlPath);
                            if (XmlAssignPermission != null)
                            {
                                var Entitys = LoadXmlAssignPermission(XmlAssignPermission);
                                XmlNodeList AllEntity = ((XmlElement)Entitys[0]).GetElementsByTagName("Entity");
                                if (AllEntity != null)
                                {

                                    var hasPermissionModified = false;
                                    foreach (XmlElement Entity in AllEntity)
                                    {
                                        if (Entity.GetAttribute("Name") == EntityName)
                                        {
                                            XmlNodeList AllLevelRisk = Entity.GetElementsByTagName("LevelRisk");
                                            if (AllLevelRisk != null)
                                            {
                                                foreach (XmlElement LevelRisk in AllLevelRisk)
                                                {
                                                    if (LevelRisk.GetAttribute("Code") == (content.RiskLevelInformation ?? "0"))
                                                    {
                                                        bool.TryParse(LevelRisk.GetAttribute("Inherit"), out bool Inherit);
                                                        if (Inherit)
                                                        {
                                                            hasPermissionModified = true;
                                                            ContentService.NotInheritPermissionsStaticContent(content);
                                                        }
                                                        bool.TryParse(LevelRisk.GetAttribute("DeleteLocalPermission"), out DeleteLocalPermission);
                                                        if (DeleteLocalPermission)
                                                        {
                                                            this.DeleteLocalStaticPermissions(content);
                                                        }
                                                        
                                                        XmlNodeList allRoles = LevelRisk.GetElementsByTagName("Role");
                                                        XmlNodeList allOrganizations = LevelRisk.GetElementsByTagName("Organization");
                                                        XmlNodeList allUsers = LevelRisk.GetElementsByTagName("User");
                                                        XmlNodeList allRoleLinkMetadatas = LevelRisk.GetElementsByTagName("RoleLinkMetadata");

                                                        if (allRoles != null)
                                                        {
                                                            foreach (XmlElement role in allRoles)
                                                            {
                                                                if (!string.IsNullOrWhiteSpace(role.InnerText))
                                                                {
                                                                    IsActiveExecute = true;
                                                                    var AllRol = role.InnerText.Replace(" ", "").TrimEnd(',').Split(',');
                                                                    bool.TryParse(role.GetAttribute("View"), out bool View);
                                                                    bool.TryParse(role.GetAttribute("Edit"), out bool Edit);
                                                                    bool.TryParse(role.GetAttribute("Delete"), out bool Delete);

                                                                    if (AllRol != null && AllRol.Any())
                                                                    {
                                                                        foreach (var Rol in AllRol)
                                                                        {
                                                                            try
                                                                            {
                                                                                var RolID = userService.FindAllRoles().Where(x => x.Code == Rol);
                                                                                if (RolID.Any())
                                                                                {
                                                                                    foreach (Role OneRol in RolID)
                                                                                    {
                                                                                        this.SetStaticPermission(View, Edit, Delete, content, OneRol);
                                                                                        hasPermissionModified = true;
                                                                                    }
                                                                                }
                                                                                else
                                                                                {
                                                                                    message += string.Format("Se Presento un problema al Asignar los permisos al siguiente Rol: {0}", Rol);
                                                                                }
                                                                            }
                                                                            catch (Exception)
                                                                            {
                                                                                Fails = true;
                                                                                message += string.Format("Se Presento un problema al Asignar los permisos al siguiente Rol: {0}", Rol);
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                        if (allOrganizations != null)
                                                        {
                                                            foreach (XmlElement Organizations in allOrganizations)
                                                            {
                                                                if (Organizations.InnerText != "")
                                                                {
                                                                    IsActiveExecute = true;
                                                                    var AllOrganization = Organizations.InnerText.Replace(" ", "").TrimEnd(',').Split(',');
                                                                    bool.TryParse(Organizations.GetAttribute("View"), out bool View);
                                                                    bool.TryParse(Organizations.GetAttribute("Edit"), out bool Edit);
                                                                    bool.TryParse(Organizations.GetAttribute("Delete"), out bool Delete);
                                                                    if (AllOrganization != null)
                                                                    {
                                                                        foreach (var Organization in AllOrganization)
                                                                        {
                                                                            try
                                                                            {
                                                                                var OrganizationID = userService.FindAllOrganizations().Where(x => x.Code == Organization);
                                                                                if (OrganizationID.Any())
                                                                                {
                                                                                    foreach (Organization OneOrganization in OrganizationID)
                                                                                    {
                                                                                        Role RolOrganization = userService.GetOrCreateHiddenRoleForOrganization(OneOrganization);
                                                                                        this.SetStaticPermission(View, Edit, Delete, content, RolOrganization);
                                                                                        hasPermissionModified = true;
                                                                                    }
                                                                                }
                                                                                else
                                                                                {
                                                                                    message += string.Format("Se Presento un problema al Asignar los permisos al siguiente Rol: {0}", Organization);
                                                                                } 
                                                                            }
                                                                            catch (Exception)
                                                                            {
                                                                                Fails = true;
                                                                                message += string.Format("Se Presento un problema al Asignar los permisos al siguiente Rol: {0}", Organization);
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                        if (allUsers != null)
                                                        {
                                                            foreach (XmlElement Users in allUsers)
                                                            {
                                                                if (Users.InnerText != "")
                                                                {
                                                                    IsActiveExecute = true;
                                                                    var AllUser = Users.InnerText.Replace(" ", "").TrimEnd(',').Split(',');
                                                                    bool.TryParse(Users.GetAttribute("View"), out bool View);
                                                                    bool.TryParse(Users.GetAttribute("Edit"), out bool Edit);
                                                                    bool.TryParse(Users.GetAttribute("Delete"), out bool Delete);
                                                                    if (AllUser != null)
                                                                    {
                                                                        foreach (var User in AllUser)
                                                                        {
                                                                            try
                                                                            {
                                                                                var UserID = userService.FindAllUsers().Where(x => x.UserName == User);
                                                                                if (UserID.Any())
                                                                                {
                                                                                    foreach (User OneUser in UserID)
                                                                                    {
                                                                                        Role UserRole = userService.GetOrCreateHiddenRoleForUser(OneUser);
                                                                                        this.SetStaticPermission(View, Edit, Delete, content, UserRole);
                                                                                        hasPermissionModified = true;
                                                                                    }
                                                                                }
                                                                                else
                                                                                {
                                                                                    message += string.Format("Se Presento un problema al Asignar los permisos al siguiente Rol: {0}", User);
                                                                                }
                                                                            }
                                                                            catch (Exception)
                                                                            {
                                                                                Fails = true;
                                                                                message += string.Format("Se Presento un problema al Asignar los permisos al siguiente Rol: {0}", User);
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                        if (allRoleLinkMetadatas != null)
                                                        {
                                                            foreach (XmlElement RoleLinkMetadatas in allRoleLinkMetadatas)
                                                            {
                                                                if (RoleLinkMetadatas.InnerText != "")
                                                                {
                                                                    IsActiveExecute = true;
                                                                    var AllRoleLinkMetadata = RoleLinkMetadatas.InnerText.Replace(" ", "").Split(',');
                                                                    bool.TryParse(RoleLinkMetadatas.GetAttribute("View"), out bool View);
                                                                    bool.TryParse(RoleLinkMetadatas.GetAttribute("Edit"), out bool Edit);
                                                                    bool.TryParse(RoleLinkMetadatas.GetAttribute("Delete"), out bool Delete);


                                                                    if (AllRoleLinkMetadata != null)
                                                                    {
                                                                        foreach (var RoleLinkMetadata in AllRoleLinkMetadata)
                                                                        {
                                                                            try
                                                                            {
                                                                                var RolLink = content.GetFieldValue(RoleLinkMetadata)?.Value;
                                                                                if (RolLink != null)
                                                                                {
                                                                                    var RolLinkMetadata = RolLink.Split(',');
                                                                                    Role rol = null;
                                                                                    foreach (var RolMetadata in RolLinkMetadata)
                                                                                    {
                                                                                        try
                                                                                        {
                                                                                            if (RolMetadata.Contains("r_"))
                                                                                            {
                                                                                                var y = RolMetadata.Replace("r_", "");
                                                                                                var RolID = userService.FindAllRoles().Where(x => x.Id == Guid.Parse(y));
                                                                                                if (RolID.Any())
                                                                                                {
                                                                                                    foreach (Role OneRol in RolID)
                                                                                                    {
                                                                                                        hasPermissionModified = true;
                                                                                                        this.SetStaticPermission(View, Edit, Delete, content, OneRol);
                                                                                                        rol = OneRol;
                                                                                                    }
                                                                                                }
                                                                                            }
                                                                                            if (RolMetadata.Contains("o_"))
                                                                                            {
                                                                                                var y = RolMetadata.Replace("o_", "");
                                                                                                var OrganizationID = userService.FindAllOrganizations().Where(x => x.Id == Guid.Parse(y));
                                                                                                if (OrganizationID.Any())
                                                                                                {
                                                                                                    foreach (Organization OneOrganization in OrganizationID)
                                                                                                    {
                                                                                                        hasPermissionModified = true;
                                                                                                        Role RolOrganization = userService.GetOrCreateHiddenRoleForOrganization(OneOrganization);
                                                                                                        this.SetStaticPermission(View, Edit, Delete, content, RolOrganization);
                                                                                                        rol = RolOrganization;
                                                                                                    }
                                                                                                }
                                                                                            }
                                                                                            if (RolMetadata.Contains("u_"))
                                                                                            {
                                                                                                var y = RolMetadata.Replace("u_", "");
                                                                                                var UserID = userService.FindAllUsers().Where(x => x.Id == Guid.Parse(y));
                                                                                                if (UserID.Any())
                                                                                                {
                                                                                                    foreach (User OneUser in UserID)
                                                                                                    {
                                                                                                        hasPermissionModified = true;
                                                                                                        Role UserRole = userService.GetOrCreateHiddenRoleForUser(OneUser);
                                                                                                        this.SetStaticPermission(View, Edit, Delete, content, UserRole);
                                                                                                        rol = UserRole;
                                                                                                    }
                                                                                                }
                                                                                            }
                                                                                        }
                                                                                        catch (Exception)
                                                                                        {
                                                                                            message += "Se Presento un problem al asignarle permisos al siguiente RolLinkMetadata: " + RolMetadata;
                                                                                        }
                                                                                    }
                                                                                }
                                                                            }
                                                                            catch (Exception)
                                                                            {
                                                                                message += "Se Presento un problem al asignarle permisos al siguiente RolLinkMetadata: " + RoleLinkMetadata;
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                Fails = true;
                                                message += string.Format("La Etiqueta {0} de la Entidad {1} no existe en el Fichero", "LevelRisk", EntityName);
                                            }
                                        }
                                    }
                                    if (hasPermissionModified && _Inherit)
                                    {
                                        RebuildPermissionCache(content, _Inherit);
                                    }

                                }
                                else
                                {
                                    Fails = true;
                                    message += string.Format("La Etiqueta {0} de la Entidad {1} no existe en el Fichero", "Entity", EntityName);
                                }
                            }
                            else
                            {
                                Fails = true;
                                message += "No se pudo leer el fichero Xml";
                            }
                            break;
                    }
                    if (Fails)
                    {
                        message += "No se Pudieron asignar los permisos, Se presento un problema";
                        return "false,"+message;
                    }
                    else
                    {

                        if (content != null)
                        {
                            int addYear = 0;
                            var NumberRiskInformation = content.MotiveRiskInformation.Split('ß').First();
                            if (!string.IsNullOrEmpty(NumberRiskInformation))
                            {
                                int.TryParse(NumberRiskInformation, out addYear);
                                content.ExpiryDateRiskInformation = DateTime.Now.AddYears(addYear).ToString("dd/MM/yyyy");
                            }
                        }
                       

                        if (IsActiveExecute)
                        {
                           
                            content.IsExecutePermission = true;
                            this.DeleteInheritPermissionCache(content);
                            this.RebuildPermissionCache(content);
                            ContentService.SaveContent(content);
                            message += "Se han asignado los permisos Correctamente";
                            return "true," + message;
                        }
                        else
                        {
                            return "false,No se asignaron permisos al documento";
                        }
                        

                        
                    }
                }
                else
                {
                    message += "False";
                    return "false,"+message;
                }
            }
            catch (Exception)
            {
                return "false," + message;
            }
        }
        public string QuitRisKPermission(StaticContent Static)
        {
            var message = "";
            try
            {
                var EntityName = Static.GetType().Name;
                bool Fails = false;
                var XmlPath = GetPathAssignPermission("AssignPermission");
                switch (XmlPath)
                {
                    case "1":
                        Fails = true;
                        message += "Ardvertencia : No existen entradas de configuración";
                        break;
                    case "2":
                        Fails = true;
                        message += "Ardvertencia : No existe una entrada de configuración en appSettings.config para la clave AssignPermission";
                        break;
                    case "3":
                        Fails = true;
                        message += "Ardvertencia : El fichero de configuración no existe";
                        break;
                    default:
                        XmlDocument XmlAssignPermission = ReadXmlAssignPermission(XmlPath);
                        if (XmlAssignPermission != null)
                        {
                            var Entitys = LoadXmlAssignPermission(XmlAssignPermission);
                            XmlNodeList AllEntity = ((XmlElement)Entitys[0]).GetElementsByTagName("Entity");
                            if (AllEntity != null)
                            {
                                foreach (XmlElement Entity in AllEntity)
                                {
                                    if (Entity.GetAttribute("Name") == EntityName)
                                    {
                                        XmlNodeList AllLevelRisk = Entity.GetElementsByTagName("LevelRisk");
                                        if (AllLevelRisk != null)
                                        {
                                            foreach (XmlElement LevelRisk in AllLevelRisk)
                                            {
                                                if (LevelRisk.GetAttribute("Code") == (Static.RiskLevelInformation ?? "0"))
                                                {
                                                    XmlNodeList AllRoles = LevelRisk.GetElementsByTagName("Role");
                                                    XmlNodeList AllOrganizations = LevelRisk.GetElementsByTagName("Organization");
                                                    XmlNodeList AllUsers = LevelRisk.GetElementsByTagName("User");
                                                    XmlNodeList AllRoleLinkMetadatas = LevelRisk.GetElementsByTagName("RoleLinkMetadata");
                                                    if (AllRoles != null)
                                                    {
                                                        foreach (XmlElement Role in AllRoles)
                                                        {
                                                            if (Role.InnerText != "")
                                                            {
                                                                var AllRol = Role.InnerText.Replace(" ", "").TrimEnd(',').Split(',');
                                                                if (AllRol != null)
                                                                {
                                                                    foreach (var Rol in AllRol)
                                                                    {
                                                                        try
                                                                        {
                                                                            var RolID = userService.FindAllRoles().Where(x => x.Code == Rol);
                                                                            if (RolID.Any())
                                                                            {
                                                                                foreach (Role OneRol in RolID)
                                                                                {
                                                                                    this.DeleteLocalStaticPermissions(Static, OneRol);
                                                                                }
                                                                            }
                                                                            
                                                                        }
                                                                        catch (Exception)
                                                                        {
                                                                            Fails = true;
                                                                            message += string.Format("Se Presento un problema al Eliminar los permisos al siguiente Rol: {0}", Rol);
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                    if (AllOrganizations != null)
                                                    {
                                                        foreach (XmlElement Organizations in AllOrganizations)
                                                        {
                                                            
                                                            if (Organizations.InnerText != "")
                                                            {
                                                                var AllOrganization = Organizations.InnerText.Replace(" ", "").TrimEnd(',').Split(',');
                                                                if (AllOrganization != null)
                                                                {
                                                                    foreach (var Organization in AllOrganization)
                                                                    {
                                                                        try
                                                                        {
                                                                            var OrganizationID = userService.FindAllOrganizations().Where(x => x.Code == Organization);
                                                                            if (OrganizationID.Any())
                                                                            {
                                                                                foreach (Organization OneOrganization in OrganizationID)
                                                                                {
                                                                                    Role RolOrganization = userService.GetOrCreateHiddenRoleForOrganization(OneOrganization);
                                                                                    this.DeleteLocalStaticPermissions(Static, RolOrganization);
                                                                                }
                                                                            }
                                                                        }
                                                                        catch (Exception)
                                                                        {
                                                                            Fails = true;
                                                                            message += string.Format("Se Presento un problema al Eliminar los permisos al siguiente Rol: {0}", Organization);
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                    if (AllUsers != null)
                                                    {
                                                        foreach (XmlElement Users in AllUsers)
                                                        {
                                                            if (Users.InnerText != "")
                                                            {
                                                                var AllUser = Users.InnerText.Replace(" ", "").TrimEnd(',').Split(',');
                                                                if (AllUser != null)
                                                                {
                                                                    foreach (var User in AllUser)
                                                                    {
                                                                        try
                                                                        {
                                                                            var UserID = userService.FindAllUsers().Where(x => x.UserName == User);
                                                                            if (UserID.Any())
                                                                            {
                                                                                foreach (User OneUser in UserID)
                                                                                {
                                                                                    Role UserRole = userService.GetOrCreateHiddenRoleForUser(OneUser);
                                                                                    this.DeleteLocalStaticPermissions(Static, UserRole);
                                                                                }
                                                                            }
                                                                        }
                                                                        catch (Exception)
                                                                        {
                                                                            Fails = true;
                                                                            message += string.Format("Se Presento un problema al Eliminar los permisos al siguiente Rol: {0}", User);
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                    if (AllRoleLinkMetadatas != null)
                                                    {
                                                        foreach (XmlElement RoleLinkMetadatas in AllRoleLinkMetadatas)
                                                        {
                                                            if (RoleLinkMetadatas.InnerText != "")
                                                            {
                                                                var AllRoleLinkMetadata = RoleLinkMetadatas.InnerText.Replace(" ", "").Split(',');
                                                                var a = RoleLinkMetadatas.GetAttribute("View");
                                                                bool.TryParse(RoleLinkMetadatas.GetAttribute("View"), out bool View);
                                                                bool.TryParse(RoleLinkMetadatas.GetAttribute("Edit"), out bool Edit);
                                                                bool.TryParse(RoleLinkMetadatas.GetAttribute("Delete"), out bool Delete);
                                                                if (AllRoleLinkMetadata != null)
                                                                {
                                                                    foreach (var RoleLinkMetadata in AllRoleLinkMetadata)
                                                                    {
                                                                        try
                                                                        {
                                                                            var RolLink = Static.GetFieldValue(RoleLinkMetadata)?.Value;
                                                                            if (RolLink != null)
                                                                            {
                                                                                var RolLinkMetadata = RolLink.Split(',');
                                                                                foreach (var RolMetadata in RolLinkMetadata)
                                                                                {
                                                                                    try
                                                                                    {
                                                                                        if (RolMetadata.Contains("r_"))
                                                                                        {
                                                                                            var y = RolMetadata.Replace("r_", "");
                                                                                            var RolID = userService.FindAllRoles().Where(x => x.Id == Guid.Parse(y));
                                                                                            if (RolID.Any())
                                                                                            {
                                                                                                foreach (Role OneRol in RolID)
                                                                                                {
                                                                                                    this.DeleteLocalStaticPermissions(Static, OneRol);
                                                                                                }
                                                                                            } 
                                                                                        }
                                                                                        if (RolMetadata.Contains("o_"))
                                                                                        {
                                                                                            var y = RolMetadata.Replace("o_", "");
                                                                                            var OrganizationID = userService.FindAllOrganizations().Where(x => x.Id == Guid.Parse(y));
                                                                                            if (OrganizationID.Any())
                                                                                            {
                                                                                                foreach (Organization OneOrganization in OrganizationID)
                                                                                                {
                                                                                                    Role RolOrganization = userService.GetOrCreateHiddenRoleForOrganization(OneOrganization);
                                                                                                    this.DeleteLocalStaticPermissions(Static, RolOrganization);
                                                                                                }
                                                                                            } 
                                                                                        }
                                                                                        if (RolMetadata.Contains("u_"))
                                                                                        {
                                                                                            var y = RolMetadata.Replace("u_", "");
                                                                                            var UserID = userService.FindAllUsers().Where(x => x.Id == Guid.Parse(y));
                                                                                            if (UserID.Any())
                                                                                            {
                                                                                                foreach (User OneUser in UserID)
                                                                                                {
                                                                                                    Role UserRole = userService.GetOrCreateHiddenRoleForUser(OneUser);
                                                                                                    this.DeleteLocalStaticPermissions(Static, UserRole);
                                                                                                }
                                                                                            } 
                                                                                        }
                                                                                    }
                                                                                    catch (Exception)
                                                                                    {
                                                                                        message += "Se Presento un problem al asignarle permisos al siguiente RolLinkMetadata: " + RolMetadata;
                                                                                    }
                                                                                }
                                                                            }
                                                                        }
                                                                        catch (Exception)
                                                                        {
                                                                            message += "Se Presento un problem al asignarle permisos al siguiente RolLinkMetadata: " + RoleLinkMetadata;
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            Fails = true;
                                            message += string.Format("La Etiqueta {0} de la Entidad {1} no existe en el Fichero", "LevelRisk", EntityName);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                Fails = true;
                                message += string.Format("La Etiqueta {0} de la Entidad {1} no existe en el Fichero", "Entity", EntityName);
                            }
                        }
                        else
                        {
                            Fails = true;
                            message += "No se pudo leer el fichero Xml";
                        }
                        break;
                }
                if (Fails)
                {
                    return "false,"+message;
                }
                else
                {
                    ContentService.InheritPermissionsStaticContent(Static);
                    this.DeleteInheritPermissionCache(Static);
                    this.RebuildPermissionCache(Static);
                    ContentService.SaveContent(Static);
                    return "true,"+message;
                }
            }
            catch (Exception)
            {
                return "false," + message;
            }
        }
        public string GetAssignPermissionsColor(StaticContent Static)
        {
            var EntityName = Static.GetType().Name;
            var XmlPath = GetPathAssignPermission("AssignPermission");
            switch (XmlPath)
            {
                case "1":
                    break;
                case "2":
                    break;
                case "3":
                    break;
                default:
                    XmlDocument XmlAssignPermission = ReadXmlAssignPermission(XmlPath);
                    if (XmlAssignPermission != null)
                    {
                        var Entitys = LoadXmlAssignPermission(XmlAssignPermission);
                        XmlNodeList AllEntity = ((XmlElement)Entitys[0]).GetElementsByTagName("Entity");
                        if (AllEntity != null)
                        {
                            foreach (XmlElement Entity in AllEntity)
                            {
                                if (Entity.GetAttribute("Name") == EntityName)
                                {
                                    XmlNodeList AllLevelRisk = Entity.GetElementsByTagName("LevelRisk");
                                    if (AllLevelRisk != null)
                                    {
                                        foreach (XmlElement LevelRisk in AllLevelRisk)
                                        {
                                            if (LevelRisk.GetAttribute("Code") == (Static.RiskLevelInformation ?? "0"))
                                            {
                                                return LevelRisk.GetAttribute("Color");
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    break;
            }
            return "";
        }
        public string GetAssignPermissionsColor(string LevelRiskCode, string Type)
        {
            var EntityName = Type;
            var XmlPath = GetPathAssignPermission("AssignPermission");
            switch (XmlPath)
            {
                case "1":
                    break;
                case "2":
                    break;
                case "3":
                    break;
                default:
                    XmlDocument XmlAssignPermission = ReadXmlAssignPermission(XmlPath);
                    if (XmlAssignPermission != null)
                    {
                        var Entitys = LoadXmlAssignPermission(XmlAssignPermission);
                        XmlNodeList AllEntity = ((XmlElement)Entitys[0]).GetElementsByTagName("Entity");
                        if (AllEntity != null)
                        {
                            foreach (XmlElement Entity in AllEntity)
                            {
                                if (Entity.GetAttribute("Name") == EntityName)
                                {
                                    XmlNodeList AllLevelRisk = Entity.GetElementsByTagName("LevelRisk");
                                    if (AllLevelRisk != null)
                                    {
                                        foreach (XmlElement LevelRisk in AllLevelRisk)
                                        {
                                            if (LevelRisk.GetAttribute("Code") == (LevelRiskCode ?? "0"))
                                            {
                                                return LevelRisk.GetAttribute("Color");
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    break;
            }
            return "";
        }
        public string GetLevelRiskAssign(StaticContent Static)
        {
            var EntityName = Static.GetType().Name;
            var XmlPath = GetPathAssignPermission("AssignPermission");
            switch (XmlPath)
            {
                case "1":
                    break;
                case "2":
                    break;
                case "3":
                    break;
                default:
                    XmlDocument XmlAssignPermission = ReadXmlAssignPermission(XmlPath);
                    if (XmlAssignPermission != null)
                    {
                        var Entitys = LoadXmlAssignPermission(XmlAssignPermission);
                        XmlNodeList AllEntity = ((XmlElement)Entitys[0]).GetElementsByTagName("Entity");
                        if (AllEntity != null)
                        {
                            foreach (XmlElement Entity in AllEntity)
                            {
                                if (Entity.GetAttribute("Name") == EntityName)
                                {
                                    XmlNodeList AllLevelRisk = Entity.GetElementsByTagName("LevelRisk");
                                    if (AllLevelRisk != null)
                                    {
                                        foreach (XmlElement LevelRisk in AllLevelRisk)
                                        {
                                            if (LevelRisk.GetAttribute("Code") == (Static.RiskLevelInformation ?? "0"))
                                            {
                                                return LevelRisk.GetAttribute("Name");
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    break;
            }
            return "";
        }
        public string GetLevelRiskAssign(string type,string code)
        {
            var EntityName = type;
            var XmlPath = GetPathAssignPermission("AssignPermission");
            switch (XmlPath)
            {
                case "1":
                    break;
                case "2":
                    break;
                case "3":
                    break;
                default:
                    XmlDocument XmlAssignPermission = ReadXmlAssignPermission(XmlPath);
                    if (XmlAssignPermission != null)
                    {
                        var Entitys = LoadXmlAssignPermission(XmlAssignPermission);
                        XmlNodeList AllEntity = ((XmlElement)Entitys[0]).GetElementsByTagName("Entity");
                        if (AllEntity != null)
                        {
                            foreach (XmlElement Entity in AllEntity)
                            {
                                if (Entity.GetAttribute("Name") == EntityName)
                                {
                                    XmlNodeList AllLevelRisk = Entity.GetElementsByTagName("LevelRisk");
                                    if (AllLevelRisk != null)
                                    {
                                        foreach (XmlElement LevelRisk in AllLevelRisk)
                                        {
                                            if (LevelRisk.GetAttribute("Code") == (code  ?? "0"))
                                            {
                                                return LevelRisk.GetAttribute("Name");
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    break;
            }
            return "";
        }

        private XmlDocument ReadXmlAssignPermission(string file)
        //---------------------------------Funcion que lee el archivo de configuracion y lo devuelve cargado en un XmlDocument--------------------------------  
        {
            try
            {
                var xmlDocument = new XmlDocument();
                xmlDocument.XmlResolver = null;
                var xmlReaderSettings = new XmlReaderSettings();
                xmlReaderSettings.IgnoreComments = true;
                var xmlReader = XmlReader.Create(file, xmlReaderSettings);
                xmlDocument.Load(xmlReader);
                return xmlDocument;
            }
            catch (Exception)
            {
                return null;
            }

        }
        private XmlNodeList LoadXmlAssignPermission(XmlDocument xmlDocument)
        {
            try
            {
                return xmlDocument.GetElementsByTagName("Entities");
            }
            catch (Exception)
            {
                return null;
            }
        }
        public XmlElement GetForEntity(string Entity)
        {

            return null;
        }
        private static string GetPathAssignPermission(string Key)
        //------------------------------------Retorna la ruta del fichero de configuracion de la llave anteriormente ingresa------------------------------------------------------------------------------------------

        {
            var appSettings = ConfigurationManager.AppSettings;
            if (!appSettings.HasKeys())
            {
                return "1";
            }
            var keyvalues = appSettings.GetValues(Key);
            if (keyvalues == null)
            {
                return "2";
            }
            var customSetting = keyvalues[0];
            if (customSetting == null)
            {
                return "2";
            }
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var fileRoute = Path.Combine(baseDirectory, customSetting);
            if (!System.IO.File.Exists(fileRoute))
            {
                return "3";
            }
            return fileRoute;
        }
    }
}