// <copyright file="IRepository.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-11-12</date>
// <summary>Common repository interface</summary>

namespace Adapting.Common.Data
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;
    using System.Linq.Expressions;
    using NHibernate;

    /// <summary>
    /// Repository interface to deal with common data access scenarios.
    /// </summary>
    /// <typeparam name="T">Type managed by the repository.</typeparam>
    [SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix")]
    public interface IRepository<T> : IQueryable<T>
    {
        /// <summary>
        /// Gets the object with the specified id or returns null if the object with that id doe not exist.
        /// </summary>
        /// <param name="id">The id of the object.</param>
        /// <returns>The object with that id.</returns>
        [SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Get")]
        T Get(object id);

        /// <summary>
        /// Loads the object with the specified id assuming that it exists. Will fail if the object is not found.
        /// </summary>
        /// <param name="id">The id of the object.</param>
        /// <returns>The object with that id.</returns>
       
        T Load(object id);

        /// <summary>
        /// Saves the specified entity. The entity identifier should not be initialized.
        /// </summary>
        /// <param name="entity">The entity to save.</param>
        /// <returns>The saved entity.</returns>
        [Obsolete("Usar SaveOrUpdate")]
        T Save(T entity);

        /// <summary>
        /// Updates the specified entity. If it does not have an identifier will throw an exception.
        /// </summary>
        /// <param name="entity">The entity to update.</param>
        /// <returns>The updated entity.</returns>
        T Update(T entity);

        /// <summary>
        /// Saves or updates the specified entity. If it does not have an identifier will do the
        /// same as Save.
        /// </summary>
        /// <param name="entity">The entity to save or update.</param>
        /// <returns>The updated entity.</returns>
        T SaveOrUpdate(T entity);

        /// <summary>
        /// Deletes the specified entity.
        /// </summary>
        /// <param name="entity">The entity.</param>
        void Delete(T entity);

        /// <summary>
        /// Persiste los cambios pendientes en la base de datos.
        /// </summary>
        /// <remarks>
        /// En general el flush se hace de forma automática cuando es necesario (por lo menos hasta la v2.2)
        /// pero al usar las funciones XXXBySpec, se desactiva el flush automático y si se vuelven a usar en
        /// la misma sesión, devolverán datos incrorrectos a menos que se haga flush.
        /// </remarks>
        void Flush();

        /// <summary>
        /// Finds one entity with the given expression. If more than on is found, an error will be
        /// thrown.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns>The searched entity.</returns>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        T FindOne(Expression<Func<T, bool>> expression);

        /// <summary>
        /// Finds all entities.
        /// </summary>
        /// <returns>An <see cref="IQueryable"/> collection to perform delayed queries using Linq. Use Transaction ReadUnCommitted</returns>
        IQueryable<T> FindAll();
        /// <summary>
        /// Finds all entities.
        /// </summary>
        /// <returns>An <see cref="IQueryable"/> collection to perform delayed queries using Linq. Use Transaction ReadUnCommitted</returns>
        IQueryable<T> FindAll(bool IsReadUncommit = false);

        /// <summary>
        /// Finds all the entities matching the specified expression.
        /// </summary>
        /// <param name="expression">The expression to filter the query.</param>
        /// <returns>An <see cref="IQueryable"/> collection to perform delayed queries using Linq.</returns>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        [Obsolete("Usar FindAll() simple con un .Where() o con LINQ.")]
        IQueryable<T> FindAll(Expression<Func<T, bool>> expression);
        /// <summary>
        /// Finds all the entities matching the specified expression.
        /// </summary>
        /// <param name="expression">The expression to filter the query.</param>
        /// /// <param name="IsReadUncommit">The expression to filter the query.</param>
        /// <returns>An <see cref="IQueryable"/> collection to perform delayed queries using Linq.</returns>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        [Obsolete("Usar FindAll() simple con un .Where() o con LINQ.")]
        IQueryable<T> FindAll(Expression<Func<T, bool>> expression, bool IsReadUncommit = false);

        /// <summary>
        /// Finds all entities within the pagination constraints.
        /// </summary>
        /// <param name="maxRows">Maximum number of elements to return.</param>
        /// <param name="startIndex">Index of the first element to return.</param>
        /// <returns>An <see cref="IQueryable"/> collection to perform delayed queries using Linq.</returns>
        [Obsolete("Usar FindAll() simple con un .Where() o con LINQ y especificar un .Take(maxRows) y .Skip(startIndex)")]
        IQueryable<T> FindAll(int maxRows, int startIndex);
        /// <summary>
        /// Finds all entities within the pagination constraints.
        /// </summary>
        /// <param name="maxRows">Maximum number of elements to return.</param>
        /// <param name="startIndex">Index of the first element to return.</param>
        /// /// <param name="IsReadUncommit">Index of the first element to return.</param>
        /// <returns>An <see cref="IQueryable"/> collection to perform delayed queries using Linq.</returns>
        [Obsolete("Usar FindAll() simple con un .Where() o con LINQ y especificar un .Take(maxRows) y .Skip(startIndex)")]
        IQueryable<T> FindAll(int maxRows, int startIndex, bool IsReadUncommit = false);

        /// <summary>
        /// Finds all entities within the pagination constraints.
        /// </summary>
        /// <param name="maxRows">Maximum number of elements to return.</param>
        /// <param name="startIndex">Index of the first element to return.</param>
        /// /// <param name="orderby">Column to order by.</param>
        /// <returns>An <see cref="IQueryable"/> collection to perform delayed queries using Linq.</returns>
        IQueryable<T> FindAll(int maxRows, int startIndex, string orderby);
        IQueryable<T> FindAll(int maxRows, int startIndex, string orderby, bool IsReadUncommit = false);
        IQueryable<T> FindAll(int maxRows, int startIndex, string orderby, DateTime? fromDate, DateTime? toDate);
        IQueryable<T> FindAll(int maxRows, int startIndex, string orderby, DateTime? fromDate, DateTime? toDate, bool IsReadUcommit=false);
        /// <summary>
        /// Finds all entities within the pagination constraints and the given filter.
        /// </summary>
        /// <param name="expression">The expression to filter the query.</param>
        /// <param name="firstIndex">Index of the first element to return.</param>
        /// <param name="maxResults">Maximum number of results to return.</param>
        /// <returns>An <see cref="IQueryable"/> collection to perform delayed queries using Linq.</returns>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        IQueryable<T> FindAll(Expression<Func<T, bool>> expression, int firstIndex, int maxResults);
        IQueryable<T> FindAll(Expression<Func<T, bool>> expression, int firstIndex, int maxResults, bool IsReadUcommit = false);

        /// <summary>
        /// Obtiene una entidad a partir de los parámetros pasados como ejemplo. El objeto que se pasa
        /// debe ser una colección del tipo { clave = "valor", clave2 = "valor2" }
        /// </summary>
        /// <param name="parameters">Colección anónima de pares clave valor</param>
        /// <returns>La entidad buscada o null si no se encuentra.</returns>
        T GetBySpec(object parameters);

        /// <summary>
        /// Obtiene una colección a partir de los parámetros pasados como ejemplo. El objeto que se pasa
        /// debe ser una colección del tipo { clave = "valor", clave2 = "valor2" }
        /// </summary>
        /// <remarks>
        /// No se debe usar esta función para obtener grandes cantidades de datos.
        /// Además, se debe tener mucho cuidado al mezclar esta función con otras que modifiquen la base de datos
        /// porque no se verá afectado el resultado a menos que se haga un flush.
        /// </remarks>
        /// <param name="parameters">Colección anónima de pares clave valor</param>
        /// <returns>Una lista con los elementos buscados.</returns>
        IList<T> FindBySpec(object parameters);

        /// <summary>
        /// Obtiene una colección a partir de los parámetros pasados como ejemplo. El objeto que se pasa
        /// debe ser una colección del tipo { clave = "valor", clave2 = "valor2" }
        /// Lo mismo para el orden, con el segundo valor siendo un bool que indica si se ordena ascendente
        /// o no (true es ascendente).
        /// </summary>
        /// <remarks>
        /// No se debe usar esta función para obtener grandes cantidades de datos.
        /// Además, se debe tener mucho cuidado al mezclar esta función con otras que modifiquen la base de datos
        /// porque no se verá afectado el resultado a menos que se haga un flush.
        /// </remarks>
        /// <param name="parameters">Colección anónima de pares clave valor</param>
        /// <param name="order">Colección anónima de pares clave-valor boolean.</param>
        /// <returns>Una lista con los elementos buscados.</returns>
        IList<T> FindBySpec(object parameters, object order);

        /// <summary>
        /// Obtiene el número de elementos encontrados a partir de los parámetros pasados
        /// como ejemplo. El objeto que se pasa debe ser una colección del
        /// tipo { clave = "valor", clave2 = "valor2" }
        /// </summary>
        /// <param name="parameters">Colección anónima de pares clave valo.r</param>
        /// <returns>El número de elementos encontrados.</returns>
        int CountBySpec(object parameters);

        /// <summary>
        /// Obtiene todos las entidades para q se filtren por sentencias QueryOver
        /// http://nhforge.org/blogs/nhibernate/archive/2009/12/17/queryover-in-nh-3-0.aspx
        /// </summary>
        /// <returns></returns>
        IQueryOver<T, T> FindAllQueryOver();
        IQueryOver<T, T> FindAllQueryOver(bool IsReadUncommit = false);
        bool IsReadUnCommit();
    }
}