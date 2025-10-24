namespace Adapting.Core.Membership
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Diagnostics.CodeAnalysis;
    using System.Runtime.Serialization;

    /// <summary>
    /// Representa una colección de permisos.
    /// Las claves son los nombres de los permisos y los valores si son positivos o negativos.
    /// Si la clave no está contenida, habría que recurrir a la política global de la aplicación
    /// para determinar si por defecto es positivo o negativo.
    /// </summary>
    [Serializable]
    [SuppressMessage("Microsoft.Naming", "CA1711:IdentifiersShouldNotHaveIncorrectSuffix")]
    public class StaticPermissionCollection : List<StaticPermissionInfo>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PermissionCollection"/> class.
        /// </summary>
        public StaticPermissionCollection()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermissionCollection"/> class.
        /// </summary>
        /// <param name="permissionList">Listado de nombres de permisos a asignar.</param>
        public StaticPermissionCollection(string permissionList)
        {
            foreach (var s in permissionList.Split(','))
            {
                if (!string.IsNullOrEmpty(s))
                {
                    this.Add(new StaticPermissionInfo(true, true, true));
                }
            }
        }

        public StaticPermissionCollection(StaticPermissionCollection sourcePermission)
        {
            foreach (var permission in sourcePermission)
            {
                this.Add(permission);
            }
        }

    }

    /// <summary>
    /// Representa una colección de permisos.
    /// Las claves son los nombres de los permisos y los valores si son positivos o negativos.
    /// Si la clave no está contenida, habría que recurrir a la política global de la aplicación
    /// para determinar si por defecto es positivo o negativo.
    /// </summary>
    [Serializable]
    [SuppressMessage("Microsoft.Naming", "CA1711:IdentifiersShouldNotHaveIncorrectSuffix")]
    public class PermissionCollection : Dictionary<string, PermissionInfo>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PermissionCollection"/> class.
        /// </summary>
        public PermissionCollection()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermissionCollection"/> class.
        /// </summary>
        /// <param name="permissionList">Listado de nombres de permisos a asignar.</param>
        public PermissionCollection(string permissionList)
        {
            foreach (var s in permissionList.Split(','))
            {
                if (!string.IsNullOrEmpty(s))
                {
                    this.Add(s, new PermissionInfo(true));
                }
            }
        }

        public PermissionCollection(PermissionCollection source)
        {
            foreach (var pair in source)
            {
                this.Add(pair.Key, pair.Value);
            }
        }

        public override string ToString()
        {
            return string.Join(",", this.ToArray());
        }

        protected PermissionCollection(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        private string[] ToArray()
        {
            var array = new string[Keys.Count];

            Keys.CopyTo(array, 0);

            return array;
        }
    }

    [DebuggerDisplay("View = {View}, Edit= {Edit}, Delete = {Delete}, Level = {Level}")]
    public class StaticPermissionInfo
    {
        public StaticPermissionInfo()
        {
            
        }
        
        public StaticPermissionInfo(bool view, bool edit, bool delete)
        {
            this.View = view;
            this.Edit = edit;
            this.Delete = delete;

            this.Level = 1;
        }

        public StaticPermissionInfo(bool view, bool edit, bool delete, int level)
        {
            this.View = view;
            this.Edit = edit;
            this.Delete = delete;

            this.Level = level;
        }

        public bool View { get; set; }
        public bool Edit { get; set; }
        public bool Delete { get; set; }

        public int Level { get; set; }
    }

    [DebuggerDisplay("Allow = {Allow}, Level = {Level}")]
    public class PermissionInfo
    {
        public PermissionInfo(bool allow)
        {
            this.Allow = allow;
            this.Level = 1;
        }

        public PermissionInfo(bool allow, int level)
        {
            this.Allow = allow;
            this.Level = level;
        }

        public bool Allow { get; set; }
        public int Level { get; set; }
    }
}