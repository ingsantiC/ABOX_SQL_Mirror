namespace Adapting.Common.Interfaces
{
    using System.Collections.Generic;
    using NHibernate;

    /// <summary>
    /// Interfaz básica para los filtros de los listados.
    /// </summary>
    /// <typeparam name="T">Tipo de elemento filtrado.</typeparam>
    public interface IViewFilter<T>
    {
        /// <summary>
        /// Valida los datos del filtro.
        /// </summary>
        void Validate();

        /// <summary>
        /// Aplica el filtro a la colección especificada.
        /// </summary>
        /// <param name="collection">The collection.</param>
        /// <returns>La colección filtrada.</returns>
        IEnumerable<T> Apply(IEnumerable<T> collection);

        /// <summary>
        /// Devuelve un valor indicando si el filtro está activo.
        /// </summary>
        /// <value><c>true</c> si está activo; de lo contrario, <c>false</c>.</value>
        bool IsActive { get; }

        /// <summary>
        /// Indica el tamaño del paginador, para conservarlo tras aplicar el filtro
        /// </summary>
        int PageSize { get; set; }


    }
}