namespace Adapting.Core.Membership
{
    using System;
    using System.Collections.Generic;
    using System.Linq;    
    using System.Security.Principal;

    using Adapting.Core.Portal;

    using Common.Interfaces;
    using Contents;    

    public interface IAuthorizationService : IService
    {
        /// <summary>
        /// Comprueba el acceso de un elemento como principal a un conjunto de permisos.
        /// </summary>
        /// <param name="principal">El principal.</param>
        /// <param name="permissions">Los permissions.</param>
        /// <returns>True si el usuario tiene acceso a esos permisos, false en csao contrario.</returns>
        bool CheckAccess(IPrincipal principal, string[] permissions);

        /// <summary>
        /// Comprueba el acceso de un elemento como principal a un conjunto de permisos.
        /// </summary>
        /// <param name="principal">El principal.</param>
        /// <param name="permissions">Los permissions.</param>
        /// <param name="accessCheckOperator">Tipo de verificacion a realizar (and, or)</param>
        /// <returns>True si el usuario tiene acceso a esos permisos, false en csao contrario.</returns>
        bool CheckAccess(IPrincipal principal, string[] permissions, AccessCheckOperators accessCheckOperator);

        bool CheckAccess(string username, string[] permissions);

        /// <summary>
        /// Comprueba el acceso de un principal a un contenido estático con un permission en concreto
        /// </summary>
        /// <param name="permission">Permiso a comprobar</param>
        /// <param name="principal">Entidad de la que obtenemos los roles</param>
        /// <param name="node">Contenido estático</param>
        /// <returns>True si el usuario tiene acceso a ese permiso, false en caso contrario.</returns>
        bool CheckStaticAccess(string permission, IPrincipal principal, INode node);
        /// <summary>
        /// Comprueba el acceso de un principal a un contenido estático con un permission en concreto
        /// </summary>
        /// <param name="permission">Permiso a comprobar</param>
        /// <param name="principal">Entidad de la que obtenemos los roles</param>
        /// <param name="node">Contenido estático</param>
        /// /// <param name="IsAuthor">Es Author del contenido?</param>
        /// <returns>True si el usuario tiene acceso a ese permiso, false en caso contrario.</returns>
        bool CheckStaticAccess(string permission, IPrincipal principal, INode node, out bool IsAuthor);

        /// <summary>
        /// Permite a un rol realizar la acción determinada por el permiso.
        /// </summary>
        /// <param name="role">El rol.</param>
        /// <param name="permissionName">El nombre del permiso.</param>
        /// <param name="moduleName">El nombre del module.</param>
        /// <returns>Un objeto permiso con la nueva relación.</returns>
        IPermission Allow(Role role, PermissionValue permissionName, string moduleName);

        /// <summary>
        /// Guarda una instancia de <see cref="staticPermission" />.
        /// 
        /// <remarks>
        /// No actualiza cachés ni borra nada en cascada, eso se deja
        /// a instancia del que llama, por lo que se debe tener cuidado de no dejar datos
        /// obsoletos.
        /// Se recomienda llamar a DeletePermissionCache tras las llamadas a esta función.
        /// </remarks>
        /// </summary>
        /// <param name="staticPermission">El <see cref="staticPermission" />.</param>
        /// <returns>El permiso guardado.</returns>
        INodePermission SaveStaticPermission(INodePermission staticPermission);

        /// <summary>
        /// Obtiene un permiso estático.
        /// </summary>
        /// <param name="node">Contenido del permiso.</param>
        /// <param name="role">Rol del permiso.</param>
        /// <returns>Devuelve un permiso estático si existe y sino devuelve <c>null</c>.</returns>
        INodePermission GetStaticPermissionByNodeAndRole(INode node, Role role);

        /// <summary>
        /// Elimina todos los permisos de acciones del rol indicado para una determinada entidad.
        /// </summary>
        /// <param name="role">El rol a borrar permisos.</param>
        /// <param name="entityName">Nombre de la entidad a borrar permisos</param>
        void DeleteAllPermissions(Role role, string entityName);

        /// <summary>
        /// Elimina todos los permisos de acción del rol indicado
        /// </summary>
        /// <param name="role">
        /// El rol a borrar permisos.
        /// </param>
        void DeleteAllActionPermissions(Role role);

        /// <summary>
        /// Elimina todos los permisos estáticos de un rol determinado a un contenido.
        /// </summary>
        /// <param name="node">Contenido estático.</param>
        /// <param name="role">Rol a borrar permisos.</param>
        void DeleteLocalStaticPermissions(INode node, Role role);

        /// <summary>
        /// Elimina todos los permisos estáticos de un rol determinado.
        /// </summary>
        /// <param name="role">Rol a borrar permisos.</param>
        void DeleteAllStaticPermissionsByRole(Role role);

        /// <summary>
        /// Obtiene los permisos sobre acciones de un determinado rol
        /// </summary>
        /// <param name="role">Rol del que se van a obtener los permisos</param>
        IList<Permission> FindAllPermissionsByRole(Role role);

        /// <summary>
        /// Copia los permisos sobre acciones de un rol a un nuevo rol
        /// </summary>
        /// <param name="origenRol">Rol del que se copia los permisos</param>
        /// <param name="destinationRol">Rol al que se le copia los permisos del rol origen</param>
        void CopyPermissionsFromRoleToRole(Role origenRol, Role destinationRol);

        /// <summary>
        /// Obtiene los permisos estáticos locales al contenido para el rol indicado.
        /// </summary>
        /// <param name="node">Contenido estático.</param>
        /// <param name="role">Código del rol a consultar.</param>
        /// <returns>Permiso</returns>
        StaticPermissionCollection GetLocalStaticPermission(INode node, Role role);

        /// <summary>
        /// Obtiene todos los permisos estáticos, tanto locales como heredados al contenido
        /// para el rol indicado.
        /// </summary>
        /// <param name="node">Contenido estático.</param>
        /// <param name="role">Código del rol a consultar.</param>
        /// <returns>Colección de permisos.</returns>
        StaticPermissionCollection GetAllStaticPermissions(INode node, params string[] role);

        /// <summary>
        /// Obtiene todos los permisos estáticos, tanto locales como heredados al contenido
        /// para el rol indicado.
        /// </summary>
        /// <param name="node">Contenido estático.</param>
        /// <param name="roles">Listado de roles que consultar.</param>
        /// <returns>Permiso Final</returns>
        StaticPermissionCollection GetAllStaticPermissions(INode node, IList<Role> roles);

        /// <summary>
        /// Obtiene todos los permisos estáticos, tanto locales como heredados al contenido
        /// para un usuario indicado.
        /// </summary>
        /// <param name="node"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        StaticPermissionCollection GetAllStaticPermissions(INode node, User user);

        /// <summary>
        /// Obtiene los permisos estáticos heredados al contenido para el rol indicado.
        /// </summary>
        /// <param name="node">Nodo a comprobar.</param>
        /// <param name="roles">Rol a consultar.</param>
        /// <returns>Colección de permisos.</returns>
        StaticPermissionCollection GetInheritedStaticPermissions(INode node, params string[] roles);

        /// <summary>
        /// Obtiene los permisos estáticos heredados al contenido para el usuario indicado.
        /// </summary>
        /// <param name="node"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        StaticPermissionCollection GetInheritedStaticPermissions(INode node, User user);
        
        /// <summary>
        /// Obtiene la lista de permisos para un determinado <see cref="Role" />.
        /// </summary>
        /// <param name="role">El rol a consultar.</param>
        /// <returns>Diccionario con el permiso como clave y si tiene o no acceso como valor. Si no
        /// se indica nada es que no tiene permiso.</returns>
        PermissionCollection GetPermissions(Role role);

        /// <summary>
        /// Obtiene la lista de permisos para un determinado <see cref="Role" /> sobre una entidad.
        /// </summary>
        /// <param name="role">El rol a consultar.</param>
        /// <param name="entity"></param>
        /// <returns>Diccionario con el permiso como clave y si tiene o no acceso como valor. Si no
        /// se indica nada es que no tiene permiso.</returns>
        PermissionCollection GetPermissions(Role role, string entity);

        /// <summary>
        /// Obtiene el listado de permisos para un usuario concreto.
        /// </summary>
        /// <param name="principal">El usuario a consultar.</param>
        /// <returns>Un listado de los nombres de los permisos.</returns>
        IQueryable<Permission> GetPermissions(IPrincipal principal);

        /// <summary>
        /// Obtiene los permisos a contenidos estáticos para un determinado Rol a un Contenido.
        /// </summary>
        /// <param name="node">El contenido a consultar.</param>
        /// <param name="role">El rol a consultar.</param>
        /// <returns>Diccionario con el permiso como clave y si tiene o no acceso como valor. Si no
        /// se indica nada es que no tiene permiso.</returns>
        StaticPermissionCollection GetStaticPermission(INode node, Role role);


        /// <summary>
        /// Obtiene todas las entradas de AclCacheEntries del nodo, y de los padres del nodo
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        IList<ContentPermission> GetStaticAcl(INode node);


        /// <summary>
        /// Obtiene los módulos sobre los que el usuario tiene algún permiso
        /// </summary>
        /// <param name="principal"></param>
        /// <returns></returns>
        IList<string> GetAllowedModulesByUser(IPrincipal principal);

        /// <summary>
        /// Obtiene todos los permisos para todos los roles
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        IQueryable<ContentPermission> FindAllContentPermissions(StaticContent content);

        /// <summary>
        /// Duplica los permisos propios de un staticContent a otro (los heredados se continuarán heredando igual)
        /// </summary>
        /// <param name="source">StaticContent origen</param>
        /// <param name="target">StaticContent destino</param> 
        void DuplicateContentPermissions(StaticContent source, StaticContent target);

        /// <summary>
        /// Determina si el usuario definido por el parametro <paramref name="user"/> tiene acceso total
        /// a toda la aplicación.
        /// </summary>
        /// <param name="user">Usuario referencia para validar.</param>
        /// <returns>
        ///   <c>true</c> en caso que el usuario tenga acceso total; de lo contrario, <c>false</c>.
        /// </returns>
        bool IsAllAccessUser(IPrincipal user);

        /// <summary>
        /// Reconstruye la caché de permisos propios a partir de un nodo, aplicándose a todos sus subnodos. Este método es recomendable llamarlo luego del DeletePermissionCache.
        /// </summary>
        /// <param name="baseContent">Contenido a partir del que recrear la caché.</param>
        /// <param name="recursive">Indica si se reconstruyen los permisos propios de los hijos también</param>
        int RebuildPermissionCache(StaticContent baseContent, bool recursive);

        void RebuildPermissionCacheOnlyContent(StaticContent baseContent);

        /// <summary>
        /// Reconstruye la caché de permisos a partir de un nodo, aplicándose a todos sus subnodos.
        /// </summary>
        /// <param name="baseContent">Contenido a partir del que recrear la caché.</param>
        void RebuildPermissionCache(StaticContent baseContent);

        /// <summary>
        /// Reconstruye la caché de permisos a partir de un nodo.
        /// </summary>
        /// <param name="baseContent">Contenido a partir del que recrear la caché.</param>
        void RebuildPermissionCacheChildren(StaticContent baseContent, bool permissionCacheChildren);

        ///// <summary>
        ///// Reconstruye la caché de permisos a partir de un nodo, aplicándose a todos sus subnodos.
        ///// </summary>
        ///// <param name="baseContent">Contenido a partir del que recrear la caché.</param>

        /// <summary>
        /// Reconstruye la cache que hubiera para los permisos del listado que se está pasando.
        /// Así se ahorra tiempo de computación, y al modificar los permisos de un contenido a un determinado rol
        /// sólo se modifican los permisos que han cambiado, y no to do el aclCacheentry como hasta ahora
        /// </summary>
        /// <param name="nodePermissions">Colección de permisos que se le está cambiando al nodo, para reconstruir su cache</param>
        void RebuildPermissionCacheNode(ContentPermission nodePermissions);
        void RebuildPermissionCacheNode(ContentPermission nodePermissions, bool rebuildPermissionsCache);

        /// <summary>
        /// Realiza el SetAclEntry y guarda el contenido
        /// </summary>
        /// <param name="nodePermissions"></param>
        void SaveAclEntry(ContentPermission nodePermissions);

        /// <summary>
        /// Reconstruye la jerarquía del nodo
        /// </summary>
        /// <param name="baseContent">nodo del cual se va a reconstruir la jerarquía</param>
        void RebuildHierarchie(StaticContent baseContent);

        void DeleteAndCreateHierarchies(StaticContent content, bool deleteAllHierarchie, List<Guid> parents);

        /// <summary>
        /// Borra la jerarquía del contenido estático
        /// </summary>
        /// <param name="baseContent"></param>
        void DeleteHierarchie(StaticContent baseContent);

        /// <summary>
        /// Borra la jerarquía del contenido estático
        /// </summary>
        /// <param name="content"></param>
        /// <param name="deleteAllHierarchie">Indica que tipo de borrado de jerarquía se va a relaizar.. True-->borra toda la jerarquía. False-->borra la jerarquía hacia arriba </param>
        void DeleteHierarchie(StaticContent content, bool deleteAllHierarchie);

        /// <summary>
        /// Borra la jerarquía del contenido
        /// </summary>
        /// <param name="content">Contenido a partir del que borrar cachés</param>
        /// <param name="deleteAllHierarchie"> Indica si borra sólo la jerárquía hacia arriba, o si la borra también hacia abajo </param>
        /// <param name="deleteChildHierarchie">Borra la jerarquía de los hijos del contentido (content)</param>
        void DeleteHierarchie(StaticContent content, bool deleteAllHierarchie, bool deleteChildHierarchie);

        /// <summary>
        /// Borra toda la caché de permisos para el nodo especificado y todos sus hijos.
        /// </summary>
        /// <param name="content">Contenido a partir del que borrar cachés</param>
        void DeletePermissionCache(IContent content);

        /// <summary>
        /// Borra toda la caché de permisos EN BASE DE DATOS para el nodo especificado y todos sus hijos.
        /// </summary>
        /// <param name="content">Contenido a partir del que borrar cachés</param>
        void DeletePermissionCacheInBD(IContent content);

        void DeletePermissionCacheOnlyContent(IContent content);

        /// <summary>
        /// Borra la caché de permisos para el nodo especificado y todos sus hijos que no tengan permisos locales y hereden permisos del padre.
        /// </summary>
        /// <param name="content">Contenido a partir del que borrar cachés</param>
        void DeleteInheritPermissionCache(StaticContent content);

        /// <summary>
        /// Borra la caché de permisos para el nodo especificado y todos sus hijos que no tengan permisos locales y hereden permisos del padre.
        /// </summary>
        /// <param name="content">Contenido a partir del que borrar cachés</param>
        void DeleteInheritPermissionCacheChildren(StaticContent content, bool permissionCacheChildren);

        /// <summary>
        /// Borra toda la caché de permisos para el rol especificado. Utilizada cuando se está borrando un rol (user, organization o role) 
        /// </summary>
        /// <param name="role">Contenido a partir del que borrar cachés</param>
        void DeletePermissionCache(Role role);

        /// <summary>
        /// Borra toda la caché de permisos de un contenido (y su jerarquía) para el rol especificado. 
        /// Utilizada cuando se quitan permisos de un contenido raiz
        /// </summary>
        /// <param name="content">Contenido del que se va a borrar su cache, y el de la jerarquía</param>
        /// <param name="role">Rol del que se va a borrar la caché</param>
        void DeletePermissionCache(StaticContent content, Role role);


        /// <summary>
        /// Obtiene el nivel de permisos de un role sobre una colección de permisos.
        /// </summary>
        /// <param name="permissions"></param>
        /// <returns></returns>
        ContentPermissionLevel GetContentPermissionLevel(StaticPermissionCollection permissions);

        ContentPermissionLevel GetContentPermissionLevel(Role role, StaticContent content);

        /// <summary>
        /// Obtiene el nivel de permisos de una entidad. Se usa para el informe de permisos.
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="node"></param>
        /// <returns></returns>
        ContentPermissionLevel GetPermissionLevel(IEntity<Guid> entity, INode node);

        /// <summary>
        /// Evalua el permiso estatico de un usuario para una colección de contenidos
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collection"></param>
        /// <param name="principal"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        IQueryable<T> CheckStaticAccess<T>(IQueryable<T> collection, IPrincipal principal, string permission)
            where T : StaticContent;

        IQueryable<AclCacheEntry> FindAllAclCacheEntries();
        IQueryable<AclCacheEntry> FindAllAclCacheEntriesByRole(Role rol);
        void DeleteAclCacheEntry(AclCacheEntry aclCacheEntry);

        /// <summary>
        /// Obtiene todos los roles que tienen algún permiso sobre el contenido o contenidos indicados
        /// </summary>
        IList<Role> FindAllRolesWithPermissions(IList<StaticContent> contents);

        /// <summary>
        /// Guarda o actualiza un permiso concreto de un contenido
        /// </summary>
        /// <param name="delete">Asigna permiso para borrar </param>
        /// <param name="content">Contenido al que aplica el permiso</param>
        /// <param name="role">Rol al que aplica el permiso</param>
        /// <param name="view">Asigna permiso para ver </param>
        /// <param name="edit"> Asigna permiso para editar</param>
        void SetStaticPermission(bool view, bool edit, bool delete, StaticContent content, Role role);

        /// <summary>
        /// Determina si el usuario actual tiene permisos para acceder al sitio web indicado
        /// </summary>
        /// <param name="user"></param>
        /// <param name="siteView"></param>
        /// <returns></returns>
        bool HasSiteViewPermission(IPrincipal user, SiteView siteView);

        /// <summary>
        /// Obtiene todos los usuarios que tienen acceso a un contenido.
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        IEnumerable<User> FindAllowedUsersForContent(StaticContent node);

        void GenerateXMLToRebuildBatchPermissions(StaticContent content);
        object RebuildBatchPermissions(StaticContent content);

        /// <summary>
        /// Asigna nivel de riesgo a los contenidos.
        /// </summary>
        /// <param name="Static"></param>
        /// <param name="_Inherit"></param>
        /// <returns></returns>
        string AssignRiskPermission(StaticContent Static,bool _Inherit);

        /// <summary>
        /// Quita el nivel de riesgo a los contenidos.
        /// </summary>
        /// <param name="Static"></param>
        /// <returns></returns>
        string QuitRisKPermission(StaticContent Static);

        /// <summary>
        /// Obtiene el color del nivel de riesgo del contenido.
        /// </summary>
        /// <param name="Static"></param>
        /// <returns></returns>
        string GetAssignPermissionsColor(StaticContent Static);
        /// <summary>
        /// Obtiene el color del nivel de riesgo del contenido.
        /// </summary>
        /// <param name="Code"></param>
        /// <param name="Type"></param>
        /// <returns></returns>
        string GetAssignPermissionsColor(string LevelRiskCode, string Type);
        /// <summary>
        /// Obtiene el nivel de riesgo del contenido.
        /// </summary>
        /// <param name="Static"></param>
        /// <returns></returns>
        string GetLevelRiskAssign(StaticContent Static);
        /// <summary>
        /// Obtiene el nivel de riesgo del contenido.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        string GetLevelRiskAssign(string type, string code);

    }
}