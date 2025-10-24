// <copyright file="UsersExtensions.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-09-10</date>
// <summary>Users Extensions</summary>

namespace Adapting.Core.Membership
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;

    /// <summary>
    /// Extensions to filter the collection of users.
    /// </summary>
    public static class UsersExtensions
    {
        /// <summary>
        /// Filters the collection by user name.
        /// </summary>
        /// <param name="source">User collection.</param>
        /// <param name="userName">Name of the user.</param>
        /// <returns>The filtered collection.</returns>
        public static IEnumerable<User> WithUserName(this IEnumerable<User> source, string userName)
        {
            return source.Where(x => x.UserName == userName);
        }

        /// <summary>
        /// Filters the collection by email.
        /// </summary>
        /// <param name="source">User collection.</param>
        /// <param name="email">Email of the user.</param>
        /// <returns>The filtered collection.</returns>
        public static IEnumerable<User> WithEmail(this IEnumerable<User> source, string email)
        {
            return source.Where(x => x.Email == email);
        }

        /// <summary>
        /// Orders the collection with the specified criteria.
        /// http://www.singingeels.com/Blogs/Nullable/2008/03/26/Dynamic_LINQ_OrderBy_using_String_Names.aspx
        /// </summary>
        /// <param name="source">User collection.</param>
        /// <param name="column">Email of the user.</param>
        /// <param name="descending">True if descending, otherwise false</param>
        /// <returns>The filtered collection.</returns>
        public static IEnumerable<User> OrderByDeprecated(this IEnumerable<User> source, string column, bool descending)
        {
            var param = Expression.Parameter(typeof(User), "user");
            var property = Expression.Property(param, column);

            var info = property.Member as System.Reflection.PropertyInfo;

            if (info != null && info.PropertyType == typeof(DateTime))
            {
                var expressionDate = Expression.Lambda<Func<User, DateTime>>(property, param);

                if (descending)
                {
                    return source.OrderByDescending(expressionDate.Compile());
                }

                return source.OrderBy(expressionDate.Compile());
            }

            var expression = Expression.Lambda<Func<User, object>>(property, param);

            if (descending)
            {
                return source.OrderByDescending(expression.Compile());
            }

            return source.OrderBy(expression.Compile());
        }
    }
}