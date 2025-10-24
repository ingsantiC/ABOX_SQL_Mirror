namespace Adapting.Common.Interfaces
{
    using System.Collections.Generic;

    ///<summary>
    /// Interfaz a implementar por aquellas clases que representen objetos ordenables
    /// </summary>
    public interface ISortable
    {
        /// <summary>
        /// Obtienen o establece el orden
        /// </summary>
        int Position { get; set; }

        /// <summary>
        /// Indica si es el primer elemento de la lista
        /// </summary>
        /// <param name="elements"></param>
        /// <returns></returns>
        bool IsFirst(IEnumerable<ISortable> elements);

        /// <summary>
        /// Indica si es el último elemento de la lista
        /// </summary>
        /// <param name="elements"></param>
        /// <returns></returns>
        bool IsLast(IEnumerable<ISortable> elements);
    }
}
