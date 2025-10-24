namespace Adapting.Core.Contents
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using System.Text;
    using Membership;

    /// <summary>
    /// Contiene la caché de permisos indexada por código de Rol
    /// El contenido de cada clave es un Array de los permosisos que tiene el Rol para el Contenido.
    /// </summary>
    [Serializable]
    public class ContentPermissionCache : Dictionary<string, StaticPermissionInfo>, ICloneable
    {
        public ContentPermissionCache(string serialized) : base(DeserializeFromString(serialized))
        {
        }

        public ContentPermissionCache(IEnumerable<ContentPermission> permissions) : base(BuildPermissionDictionary(permissions))
        {
        }

        protected ContentPermissionCache(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }

        public string SerializeToString()
        {
            StringBuilder sb = new StringBuilder();

            foreach (var entry in this)
            {
                sb.Append(entry.Key);
                sb.Append(">");
                StringBuilder sb2 = new StringBuilder();
                sb2.Append(entry.Value.View ? "+View;" : "-View;");
                sb2.Append(entry.Value.Edit ? "+Edit;" : "-Edit;");
                sb2.Append(entry.Value.Delete ? "+Delete;" : "-Delete;");
                sb2.Append(";");
                sb.Append(sb2.ToString().TrimEnd(';'));
                sb.Append("#");
            }
            return sb.ToString().TrimEnd('#');
        }

        private static IDictionary<string, StaticPermissionInfo> DeserializeFromString(string value)
        {
            Dictionary<string, StaticPermissionInfo> dict = new Dictionary<string, StaticPermissionInfo>();
            if (string.IsNullOrEmpty(value))
            {
                return dict;
            }

            string[] tokens = value.Split('#');
            foreach (var token in tokens)
            {
                if (string.IsNullOrEmpty(token))
                {
                    continue;
                }

                string[] values = token.Split('>');
                string[] permissionInfo = values[1].Split(';');
                StaticPermissionInfo staticPermissionInfo = new StaticPermissionInfo();
                foreach (var s in permissionInfo)
                {
                    string permissionName = s.TrimStart(new[] {'+', '-'});
                    bool permissionAllow = s.StartsWith("+", StringComparison.Ordinal);
                    ContentPermissionType permissionNameType = (ContentPermissionType)Enum.Parse(typeof(ContentPermissionType), permissionName, true);
                    switch (permissionNameType)
                    {
                        case ContentPermissionType.Delete:
                            staticPermissionInfo.Delete=permissionAllow;
                            break;
                        case ContentPermissionType.Edit:
                            staticPermissionInfo.Edit = permissionAllow;
                            break;
                        default:
                            staticPermissionInfo.View = permissionAllow;
                            break;
                    }
                }
               dict.Add(values[0], staticPermissionInfo);
            }
            return dict;
        }

        /// <summary>
        /// Se construye un la cache de permisos en base a la lista ordenada de permisos de la jerarquida de contenidos, 
        /// donde la primera entrada de la lista es son los permisos del contenido mas cercano a la raiz.
        /// </summary>
        /// <param name="permissions"></param>
        /// <returns></returns>
        private static IDictionary<string, StaticPermissionInfo> BuildPermissionDictionary(IEnumerable<ContentPermission> permissions)
        {
            Dictionary<string, StaticPermissionInfo> dict = new Dictionary<string, StaticPermissionInfo>();
            if (permissions == null)
            {
                return dict;
            }

            //Por cada permiso de la jerarquia se van anadiendo o modificando los permisos de la cache
            foreach (ContentPermission permission in permissions)
            {
                if (dict.ContainsKey(permission.Role.Code))
                {
                    dict[permission.Role.Code].View = dict[permission.Role.Code].View && permission.ViewPermission;
                    dict[permission.Role.Code].Edit = dict[permission.Role.Code].Edit && permission.EditPermission;
                    dict[permission.Role.Code].Delete = dict[permission.Role.Code].Delete && permission.DeletePermission;
                }
                else
                {
                    // Si no existe una entrada para el role se crea.
                    dict[permission.Role.Code] = new StaticPermissionInfo
                                                     {View=permission.ViewPermission,
                                                        Edit= permission.EditPermission,
                                                        Delete = permission.DeletePermission
                                                     };
                }
            }
            return dict;
        }

        #region Implementation of ICloneable

        public object Clone()
        {
            ContentPermissionCache copy = new ContentPermissionCache(string.Empty);
            foreach (var pair in this)
            {
                copy.Add(pair.Key, pair.Value);
            }
            return copy;
        }

        #endregion

        public override bool Equals(object obj)
        {
            ContentPermissionCache cache = obj as ContentPermissionCache;
            if (cache == null)
            {
                return false;
            }
            return this.SerializeToString().Equals(cache.SerializeToString());
        }

        public override int GetHashCode()
        {
            return this.SerializeToString().GetHashCode();
        }
    }
}
