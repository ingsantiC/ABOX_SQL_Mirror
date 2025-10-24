namespace Adapting.Core.Data
{
    using NHibernate;
    using Adapting.Core.Contents;

    /// <summary>
    /// Representa un repositorio donde la ordenación de los ítems de hacen de forma personalizada para los contenidos.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface ISortableRepository<T> where T : StaticContent
    {
        /// <summary>
        /// Ordena por una propiedad del <see cref="StaticContent"/>, si no existe la columna en el listado de projections se ordena por código
        /// </summary>
        /// <param name="c"></param>
        /// <param name="column"></param>
        /// <param name="descending"></param>
        /// <returns></returns>
        IQueryOver<T, T> OrderQueryBy(IQueryOver<T, T> c, string column, bool descending);
    }
}
