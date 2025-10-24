// <copyright file="LinqHelpers.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-09-10</date>
// <summary>Helpers for LINQ</summary>

namespace Adapting.Common.Util
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;

    /// <summary>
    /// Helpers for LINQ
    /// </summary>
    public static class LinqHelpers
    {
        /// <summary>
        /// Orders the collection by the specified property name.
        /// </summary>
        /// <typeparam name="TSource">The type of the source.</typeparam>
        /// <param name="source">The collection to order.</param>
        /// <param name="column">The property name to order by.</param>
        /// <returns>An ordered collection by the specified criteria.</returns>
        public static IEnumerable<TSource> OrderBy<TSource>(this IEnumerable<TSource> source, string column)
        {
            return source.OrderBy(column, false);
        }

        /// <summary>
        /// Orders the collection by the specified property name and sort direction.
        /// </summary>
        /// <typeparam name="TSource">The type of the source.</typeparam>
        /// <param name="source">The collection to order.</param>
        /// <param name="column">The property name to order by.</param>
        /// <param name="descending">if set to <c>true</c> the collection is ordered in descending order.</param>
        /// <returns>An ordered collection by the specified criteria.</returns>
        public static IEnumerable<TSource> OrderBy<TSource>(this IEnumerable<TSource> source, string column, bool descending)
        {
            return source.AsQueryable().OrderBy(column, descending);
        }

        /// <summary>
        /// Orders the collection by the specified property name and sort direction.
        /// </summary>
        /// <typeparam name="TSource">The type of the source.</typeparam>
        /// <param name="source">The collection to order.</param>
        /// <param name="column">The property name to order by.</param>
        /// <param name="descending">if set to <c>true</c> the collection is ordered in descending order.</param>
        /// <returns>An ordered collection by the specified criteria.</returns>
        public static IQueryable<TSource> OrderBy<TSource>(this IQueryable<TSource> source, string column, bool descending)
        {
            var columns = column.Split('.');

            Expression<Func<TSource, object>> sortExpression;

            if (columns.Length == 1)
            {
                var param = Expression.Parameter(typeof(TSource), "item");

                sortExpression =
                    Expression.Lambda<Func<TSource, object>>(
                        Expression.Convert(Expression.Property(param, columns[0]), typeof(object)), param);
            }
            else
            {
                throw new NotImplementedException("No se permite anidación de más de 1 miembros. Haga el miembro IComparable. Para comparaciones sencillas basta con sobreescribir el método ToString()");
            }

            return descending
                       ? source.OrderByDescending(sortExpression)
                       : source.OrderBy(sortExpression);
        }
    }
}