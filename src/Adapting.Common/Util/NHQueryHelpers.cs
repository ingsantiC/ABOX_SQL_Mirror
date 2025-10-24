namespace Adapting.Common.Util
{
    using System;
    using System.Linq.Expressions;
    using MvcContrib.Pagination;
    using NHibernate;
    using NHibernate.Criterion;
    using System.Linq;

    using Expression = System.Linq.Expressions.Expression;

    /// <summary>
    /// Contiene funciones comunes para trabajar con QueryOver
    /// </summary>
    public static class NHQueryHelpers
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="column"></param>
        /// <param name="descending"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static IQueryOver<T, T> OrderBy<T>(this IQueryOver<T, T> criteria, string column, bool descending)
        {

            var columns = column.Split('.');

            Expression<Func<T, object>> sortExpression;

            if (columns.Length == 1)
            {
                var param = Expression.Parameter(typeof(T), "item");

                sortExpression =
                    Expression.Lambda<Func<T, object>>(
                        Expression.Convert(Expression.Property(param, columns[0]), typeof(object)), param);
            }
            else
            {
                throw new NotImplementedException("No se permite anidación de más de 1 miembros. Haga el miembro IComparable. Para comparaciones sencillas basta con sobreescribir el método ToString()");
            }

            return descending
                       ? criteria.OrderBy(sortExpression).Desc
                       : criteria.OrderBy(sortExpression).Asc;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static IPagination<T> AsPagination<T>(this IQueryOver<T> criteria, int pageIndex, int pageSize, int total)
        {
            var firstResult = (pageIndex - 1) * pageSize;

            //Colección q vas a mostrar paginada (select top.... )
            var vals = criteria.Skip(firstResult)
                .Take(pageSize).Future<T>();

            return new CustomPagination<T>(vals, pageIndex, pageSize, total);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static IPagination<T> AsPagination<T>(this IQueryOver<T, T> criteria, int pageIndex, int pageSize)
        {
            var c = criteria.Cacheable();
            var countQuery = c.ToRowCountQuery();
            var totalCount = countQuery.FutureValue<int>();

            return AsPagination<T>(criteria, pageIndex, pageSize, totalCount.Value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static IPagination<T> AsPagination<T>(this IQueryable<T> criteria, int pageIndex, int pageSize)
        {
            return new LazyPagination<T>(criteria, pageIndex, pageSize);
        }


        /// <summary>
        /// Cuenta los elementos de la query que son diferentes. Para los paginadores de los listados.
        /// </summary>
        /// <param name="criteria"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static int TotalCount<T>(this IQueryOver<T, T> criteria)
        {
            var countCriteria = criteria.Clone();

            var countDistinct = countCriteria.Select(Projections.ProjectionList().Add(Projections.CountDistinct("Id")));;

            var totalCount = countDistinct.FutureValue<int>().Value;

            return totalCount;
        }
        
    }
}
