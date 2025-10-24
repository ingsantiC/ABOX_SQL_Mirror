namespace Adapting.Common.Interfaces
{
    using System.Collections.Generic;

    /// <summary>
    /// Representa una interfaz a ser implementada por aquellas entidades que puedan implementar una jerarquía
    /// </summary>
    /// <typeparam name="T">Tipo de los elementos de la composición.</typeparam>
    public interface IComposite<T>
    {
        /// <summary>
        /// Gets the parent.
        /// </summary>
        /// <value>The parent.</value>
        T Parent { get; set; }

        /// <summary>
        /// Gets the children.
        /// </summary>
        /// <value>The children.</value>
        IList<T> Children { get; }

        /// <summary>
        ///  Adds a item to the Children collection and establishes the parent-child
        /// relationship properly.
        /// </summary>
        /// <param name="item">The item</param>
        void AddChildren(T item);

        /// <summary>
        ///  Removes a item to the Children collection and establishes the parent-child
        /// relationship properly.
        /// </summary>
        /// <param name="item">The item</param>
        void RemoveChildren(T item);
    }
}