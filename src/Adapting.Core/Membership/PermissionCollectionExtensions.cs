namespace Adapting.Core.Membership
{
    using System.Collections.Generic;

    /// <summary>
    /// Métodos de extensión de <see cref="PermissionCollection"/>.
    /// </summary>
    public static class PermissionCollectionExtensions
    {
        /// <summary>
        /// Intersecciona una <see cref="PermissionCollection"/> con otra. Si se marca como isMoreImportant a true, los elemenos de la colección
        /// source que estén repetidos en other se sobreescribirán, si no, se dejarán los originales.
        /// </summary>
        /// <param name="source">La colección inicial.</param>
        /// <param name="other">La colección a interseccionar.</param>
        /// <returns>Una nueva colección con la intersección.</returns>
        public static PermissionCollection IntersectWith(this PermissionCollection source, PermissionCollection other)
        {
            var permissions = new PermissionCollection(source);

            foreach (var pair in other)
            {
                if (permissions.ContainsKey(pair.Key))
                {
                    // Si el nivel es menor que el actual, se considera más importante
                    if (permissions[pair.Key].Level > pair.Value.Level)
                    {
                        permissions[pair.Key] = pair.Value;
                    }
                }
                else
                {
                    permissions.Add(pair.Key, pair.Value);
                }
            }

            return permissions;
        }

        /// <summary>
        /// Elimina los permisos negativos de una <see cref="PermissionCollection"/>.
        /// </summary>
        /// <param name="source">La colección a eliminar permisos negativos.</param>
        /// <returns>Una nueva colección sin permisos negativos.</returns>
        public static PermissionCollection RemoveNegative(this PermissionCollection source)
        {
            var permissions = new PermissionCollection();

            foreach (var permission in source)
            {
                if (permission.Value.Allow)
                {
                    permissions.Add(permission.Key, permission.Value);
                }
            }

            return permissions;
        }

        /// <summary>
        /// Añade un listado de <see cref="Permission"/> a una <see cref="PermissionCollection"/>.
        /// </summary>
        /// <param name="target">La coleccion a ser complementada.</param>
        /// <param name="permissions">Los permisos a añadir a la colección.</param>
        /// <returns>La colección original con los nuevos permisos.</returns>
        public static PermissionCollection AddPermissions(this PermissionCollection target, IEnumerable<Permission> permissions)
        {
            foreach (var p in permissions)
            {
                var actionName = p.Entity + "_" + p.Action;

                if (!target.ContainsKey(actionName))
                {
                    // Si el permiso no esta lo agrego
                    target.Add(actionName, new PermissionInfo(p.Allow));
                }
                else
                {
                    // Hago un OR con el permiso que hay (si alguno de los dos es positivo, el permiso debe ser positivo)
                    target[actionName].Allow = target[actionName].Allow || p.Allow;
                }
            }

            return target;
        }
    }
}