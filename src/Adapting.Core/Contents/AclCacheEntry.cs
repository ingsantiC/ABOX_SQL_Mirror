namespace Adapting.Core.Contents
{
    using System;
    using Common;
    using Membership;
    using Common.Attributes;


    /// <summary>
    /// Representa el premiso de acceso que tiene un determinado rol sobre un contenido después de la evaluación de la 
    /// herencia de permisos de la jerarquía a la que pertenece el contenido.
    /// </summary>
    [RegistryEntity(IsExportable = true, IsImportable = true, IsAjaxImportable = true)]
    public class AclCacheEntry : PersistentObjectWithTypedId<Guid>
    {
        public virtual StaticContent Content { get; set; }
        /// <summary>
        /// Establece el role que tiene el permiso sobre el contenido
        /// </summary>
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

        /// <summary>
        /// Indica si es registro fue eliminado, esto con el objetivo de eliminar el registro en horas no concurrentes
        /// </summary>
        public virtual bool IsRemoved { get; set; }
    }
}
