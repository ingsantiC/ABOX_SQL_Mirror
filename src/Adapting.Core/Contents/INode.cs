namespace Adapting.Core.Contents
{
    using System;
    using System.Collections.Generic;
    using Common.Interfaces;

    public interface INode : IEntity<Guid>, IComposite<INode>
    {
        string Reference { get; }

        /// <summary>
        /// Obtiene el número de hijos de cualquier tipo de forma recursiva si así se especifica.
        /// </summary>
        /// <param name="recursive">Si se pasa <c>true</c> el recuento se hará recursivamente.</param>
        /// <returns>Número de hijos</returns>
        int GetChildCount(bool recursive);

        /// <summary>
        /// Obtiene el número de hijos de cualquier tipo de forma recursiva si así se especifica.
        /// </summary>
        /// <typeparam name="T">El tipo de contenido a buscar. Sólo se tendrán en cuenta los contenidos que
        /// hereden de este tipo.</typeparam>
        /// <param name="recursive">Si se pasa <c>true</c> el recuento se hará recursivamente.</param>
        /// <returns>Número de hijos</returns>
        int GetChildCount<T>(bool recursive) where T : class, INode;

        IList<AclCacheEntry> AclEntries { get; set; }
    }
}
