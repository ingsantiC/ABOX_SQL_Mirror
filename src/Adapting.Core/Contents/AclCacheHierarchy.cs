namespace Adapting.Core.Contents
{
    using System;

    /// <summary>
    /// Representa una relación entre dos contenidos que estan en la cache (indica que están en la misma rama, un contenido es hijo del otro)
    /// Esta clase se crea para aligerar el proceso de borrado de la cache de un contenido y su jerarquía
    /// </summary>
    public class AclCacheHierarchy
    {
        public virtual Guid Id { get; set; }

        public virtual StaticContent Parent { get; set; }

        public virtual StaticContent Child { get; set; }
    }
}
