// <copyright file="NHBaseRepository.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-06-05</date>
// <summary>Base Repository for NHibernate.</summary>

namespace Adapting.Common.Data.NH
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Configuration;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;
    using System.Linq.Expressions;
    using Events;
    using Exceptions;
    using Interfaces;
    using NHibernate;
    using NHibernate.Burrow;
    using NHibernate.Criterion;
    using NHibernate.Linq;
    using Expression = System.Linq.Expressions.Expression;

    /// <summary>
    /// Base repository to work with NHibernate.Linq
    /// </summary>
    /// <typeparam name="T">Any object to be persisted in Nhibernate.</typeparam>
    [SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix")]
    public class NHibernateBaseRepository<T> : BaseRepository<T>, IRepository<T> where T : class
    {
        /// <summary>
        /// Gets the proper current session.
        /// </summary>
        /// <value>The proper session for the type.</value>
        protected ISession Session => new BurrowFramework().GetSession(typeof(T));
        /// <summary>
        /// Gets the proper current session.
        /// </summary>
        /// <value>The proper session for the type.</value>
        protected ISession Session2 => new BurrowFramework().GetSession(typeof(T));
        /// <summary>
        /// Gets the object with the specified id or returns null if the object with that id doe not exist.
        /// </summary>
        /// <param name="id">The id of the object.</param>
        /// <returns>The object with that id.</returns>
        public T Get(object id)
        {
            return this.Session.Get<T>(id);
        }

        /// <summary>
        /// Loads the object with the specified id assuming that it exists. Will fail if the object is not found.
        /// </summary>
        /// <param name="id">The id of the object.</param>
        /// <returns>The object with that id.</returns>
        public T Load(object id)
        {
            return this.Session.Load<T>(id);
        }

        /// <summary>
        /// Saves the specified entity. The entity identifier should not be initialized.
        /// </summary>
        /// <param name="entity">The entity to save.</param>
        /// <returns>The saved entity.</returns>
        public T Save(T entity)
        {
            this.Session.Save(entity);

            return entity;
        }

        /// <summary>
        /// Updates the specified entity. If it does not have an identifier will throw an exception.
        /// </summary>
        /// <param name="entity">The entity to update.</param>
        /// <returns>The updated entity.</returns>
        public T Update(T entity)
        {
            this.Session.Update(entity);

            return entity;
        }

        /// <summary>
        /// Saves or updates the specified entity. If it does not have an identifier will do the
        /// same as Save.
        /// </summary>
        /// <param name="entity">The entity to save or update.</param>
        /// <returns>The updated entity.</returns>
        public T SaveOrUpdate(T entity)
        {
            var e = new SaveEventArgs();

            var ie = entity as IEntity<Guid>;

            if (ie != null)
            {
                e.IsNew = ie.Id == Guid.Empty;
            }

            this.Session.SaveOrUpdate(entity);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            return entity;
        }

        /// <summary>
        /// Deletes the specified entity.
        /// </summary>
        /// <param name="entity">The entity.</param>
        public void Delete(T entity)
        {
            var e = new DeleteEventArgs();

            OnBeforeDeletingEntity(entity, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            this.Session.Delete(entity);
        }

        /// <summary>
        /// Persiste los cambios pendientes en la base de datos.
        /// </summary>
        /// <remarks>
        /// En general el flush se hace de forma automática cuando es necesario (por lo menos hasta la v2.2)
        /// pero al usar las funciones XXXBySpec, se desactiva el flush automático y si se vuelven a usar en
        /// la misma sesión, devolverán datos incrorrectos a menos que se haga flush.
        /// </remarks>
        public void Flush()
        {
            this.Session.Flush();
        }

        /// <summary>
        /// Finds one entity with the given expression. If more than on is found, an error will be
        /// thrown. If none is found, will return the default value for the type.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns>The searched entity.</returns>
        public T FindOne(Expression<Func<T, bool>> expression)
        {
            var s = this.Session.Query<T>().Cacheable();

            return s.SingleOrDefault(expression);
        }

        /// <summary>
        /// Finds all the entities matching the specified expression.
        /// </summary>
        /// <param name="expression">The expression to filter the query.</param>
        /// <returns>
        /// An <see cref="IQueryable"/> collection to perform delayed queries using Linq.
        /// </returns>
        public IQueryable<T> FindAll(Expression<Func<T, bool>> expression)
        {

            using (ITransaction transaction = this.Session2.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted))
            {
                var s = this.Session2.Query<T>().Cacheable();
                transaction.Commit();
                return s.Where(expression);
            }
        }
        public IQueryable<T> FindAll(Expression<Func<T, bool>> expression,bool IsReadUncommit=false)
        {
            if (IsReadUncommit) {
                if (IsReadUnCommit())
                {
                    using (ITransaction transaction = this.Session2.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted))
                    {
                        var s = this.Session2.Query<T>().Cacheable();
                        transaction.Commit();
                        return s.Where(expression);
                    }
                }
                else
                {
                    var s = this.Session2.Query<T>().Cacheable();
                    return s.Where(expression);
                }
            }
            else
            {
                var s = this.Session2.Query<T>().Cacheable();
                return s.Where(expression);
            }

            
        }
        /// <summary>
        /// Finds all entities.
        /// </summary>
        /// <returns>
        /// An <see cref="IQueryable"/> collection to perform delayed queries using Linq.
        /// </returns>
        public IQueryable<T> FindAll()
        {
            var s = this.Session.Query<T>().Cacheable();
            return s;
        }
        /// <summary>
        /// Finds all entities.
        /// </summary>
        /// <returns>
        /// An <see cref="IQueryable"/> collection to perform delayed queries using Linq.
        /// </returns>
        public IQueryable<T> FindAll(bool IsReadUncommit = false)
        {
            if (IsReadUncommit)
            {
                if (IsReadUnCommit())
                {
                    using (ITransaction transaction = this.Session2.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted))
                    {
                        var s = this.Session2.Query<T>().Cacheable();
                        transaction.Commit();
                        return s;
                    }
                }
                else
                {
                    var s = this.Session.Query<T>().Cacheable();
                    return s;
                }
            }
            else 
            {
                var s = this.Session.Query<T>().Cacheable();
                return s;
            }
            
        }
        /// <summary>
        /// Finds all entities within the pagination constraints.
        /// </summary>
        /// <param name="maxRows">Maximum number of elements to return.</param>
        /// <param name="startIndex">Index of the first element to return.</param>
        /// <returns>
        /// An <see cref="IQueryable"/> collection to perform delayed queries using Linq.
        /// </returns>
        /// 
        public IQueryable<T> FindAll(int maxRows, int startIndex)
        {
            return this.FindAll().Skip(startIndex).Take(maxRows);
        }
        public IQueryable<T> FindAll(int maxRows, int startIndex, bool IsReadUncommit=false)
        {
            return this.FindAll(IsReadUncommit).Skip(startIndex).Take(maxRows);
        }
        /// <summary>
        /// Finds all entities within the pagination constraints.
        /// </summary>
        /// <param name="maxRows">Maximum number of elements to return.</param>
        /// <param name="startIndex">Index of the first element to return.</param>
        /// /// <param name="orderby">Column to order.</param>
        /// <returns>
        /// An <see cref="IQueryable"/> collection to perform delayed queries using Linq.
        /// </returns>
        public IQueryable<T> FindAll(int maxRows, int startIndex, string orderby)
        {
            var type = typeof(T);
            var property = type.GetProperty(orderby);
            if (property == null)
            {
                return FindAll(maxRows, startIndex);
            }
            var parameter = Expression.Parameter(type, "p");
            var propertyAccess = Expression.MakeMemberAccess(parameter, property);
            var orderByExp = Expression.Lambda(propertyAccess, parameter);
            MethodCallExpression resultExp = Expression.Call(typeof(Queryable), "OrderBy", new Type[] { type, property.PropertyType }, this.Expression, Expression.Quote(orderByExp));
            return Provider.CreateQuery<T>(resultExp).Cacheable().Skip(startIndex).Take(maxRows);
        }
        public IQueryable<T> FindAll(int maxRows, int startIndex, string orderby,bool IsReadUncommit=false)
        {
            var type = typeof(T);
            var property = type.GetProperty(orderby);
            if (property == null)
            {
                return FindAll(maxRows, startIndex, IsReadUncommit);
            }
            var parameter = Expression.Parameter(type, "p");
            var propertyAccess = Expression.MakeMemberAccess(parameter, property);
            var orderByExp = Expression.Lambda(propertyAccess, parameter);
            MethodCallExpression resultExp = Expression.Call(typeof(Queryable), "OrderBy", new Type[] { type, property.PropertyType }, this.Expression, Expression.Quote(orderByExp));
            return Provider.CreateQuery<T>(resultExp).Cacheable().Skip(startIndex).Take(maxRows);
        }
        /// <summary>
        /// Finds all entities within the pagination constraints.
        /// </summary>
        /// <param name="maxRows">Maximum number of elements to return.</param>
        /// <param name="startIndex">Index of the first element to return.</param>
        /// /// <param name="orderby">Column to order.</param>
        /// <returns>
        /// An <see cref="IQueryable"/> collection to perform delayed queries using Linq.
        /// </returns>
        public IQueryable<T> FindAll(int maxRows, int startIndex, string orderby, DateTime? fromDate, DateTime? toDate)
        {
            bool isUsingDate = fromDate != null && toDate != null;
            if (!isUsingDate)
                return FindAll(maxRows, startIndex, orderby);

            DateTime dtFrom = fromDate.Value;
            DateTime toFrom = toDate.Value;

            var propertyName = typeof(T).GetProperties().Select(x => x.Name).SingleOrDefault(x => String.Equals(x, @orderby, StringComparison.CurrentCultureIgnoreCase));
            if (propertyName == null)
            {
                propertyName = typeof(T).GetProperties().Select(x => x.Name).SingleOrDefault(x => x.ToLower() == "datecreated");
                if (propertyName == null)
                {
                    return FindAll(maxRows, startIndex, orderby);
                }
            }

            var parameterExpression = Expression.Parameter(typeof(T));
            var propertyExpression = Expression.Property(parameterExpression, propertyName);
            var fromdateExpression = Expression.Constant(dtFrom);
            var todateExpression = Expression.Constant(toFrom);

            var exp1 = Expression.GreaterThanOrEqual(propertyExpression, fromdateExpression);
            Expression<Func<T, bool>> lambdaExp1 =
                Expression.Lambda<Func<T, bool>>(
                exp1,
                new[] { parameterExpression });

            var exp2 = Expression.LessThanOrEqual(propertyExpression, todateExpression);
            Expression<Func<T, bool>> lambdaExp2 =
                Expression.Lambda<Func<T, bool>>(
                exp2,
                new[] { parameterExpression });


            var methodCallExpression1 = Expression.Call(typeof(Queryable), "Where", new[] { typeof(T) }, this.Expression, lambdaExp1);
            
            var queryresult = Provider.CreateQuery<T>(methodCallExpression1);
            
            return queryresult.Where(lambdaExp2);

        }
        public IQueryable<T> FindAll(int maxRows, int startIndex, string orderby, DateTime? fromDate, DateTime? toDate,bool IsReadUcommit)
        {
            bool isUsingDate = fromDate != null && toDate != null;
            if (!isUsingDate)
                return FindAll(maxRows, startIndex, orderby,IsReadUcommit);

            DateTime dtFrom = fromDate.Value;
            DateTime toFrom = toDate.Value;

            var propertyName = typeof(T).GetProperties().Select(x => x.Name).SingleOrDefault(x => String.Equals(x, @orderby, StringComparison.CurrentCultureIgnoreCase));
            if (propertyName == null)
            {
                propertyName = typeof(T).GetProperties().Select(x => x.Name).SingleOrDefault(x => x.ToLower() == "datecreated");
                if (propertyName == null)
                {
                    return FindAll(maxRows, startIndex, orderby,IsReadUcommit);
                }
            }

            var parameterExpression = Expression.Parameter(typeof(T));
            var propertyExpression = Expression.Property(parameterExpression, propertyName);
            var fromdateExpression = Expression.Constant(dtFrom);
            var todateExpression = Expression.Constant(toFrom);

            var exp1 = Expression.GreaterThanOrEqual(propertyExpression, fromdateExpression);
            Expression<Func<T, bool>> lambdaExp1 =
                Expression.Lambda<Func<T, bool>>(
                exp1,
                new[] { parameterExpression });

            var exp2 = Expression.LessThanOrEqual(propertyExpression, todateExpression);
            Expression<Func<T, bool>> lambdaExp2 =
                Expression.Lambda<Func<T, bool>>(
                exp2,
                new[] { parameterExpression });


            var methodCallExpression1 = Expression.Call(typeof(Queryable), "Where", new[] { typeof(T) }, this.Expression, lambdaExp1);
            
            var queryresult = Provider.CreateQuery<T>(methodCallExpression1);
            
            return queryresult.Where(lambdaExp2);

        }
        /// <summary>
        /// Finds all entities within the pagination constraints and the given filter.
        /// </summary>
        /// <param name="expression">The expression to filter the query.</param>
        /// <param name="firstIndex">Index of the first element to return.</param>
        /// <param name="maxResults">Maximum number of results to return.</param>
        /// <returns>
        /// An <see cref="IQueryable"/> collection to perform delayed queries using Linq.
        /// </returns>
        public IQueryable<T> FindAll(Expression<Func<T, bool>> expression, int firstIndex, int maxResults)
        {
            return this.FindAll(expression).Skip(firstIndex).Take(maxResults);
        }
        public IQueryable<T> FindAll(Expression<Func<T, bool>> expression, int firstIndex, int maxResults,bool IsReadUncommit=false)
        {
            return this.FindAll(expression,IsReadUncommit).Skip(firstIndex).Take(maxResults);
        }
        /// <summary>
        /// Permite especificar una serie de parámetros que sirven de plantilla para realizar 
        /// una búsqueda un elemento en NHibernate.
        /// Por ejemplo new { Code = "CODE1", Author = "a.garcia" } sería un parámetro correcto.
        /// </summary>
        /// <remarks>Este modo desactiva el modo Autoflush y activa la caché para mejor rendimiento.</remarks>
        /// <param name="parameters">Un objeto con el par clave-valor de los datos a usar como criterio.</param>
        /// <returns>Devuelve un elemento coincidente.</returns>
        public T GetBySpec(object parameters)
        {
            var dict = BuildFromParameters(parameters);

            var query = this.BuildCriteria(dict);

            query.SetCacheable(true);
            query.SetFlushMode(FlushMode.Commit);

            return query.UniqueResult<T>();
        }

        /// <summary>
        /// Permite especificar una serie de parámetros que sirven de plantilla para realizar 
        /// una búsqueda de un conjunto de elementos en NHibernate.
        /// Por ejemplo new { Code = "CODE1", Author = "a.garcia" } sería un parámetro correcto.
        /// </summary>
        /// <remarks>
        /// Este modo desactiva el modo Autoflush y activa la caché para mejor rendimiento.
        /// No se debe usar con grandes candidades de datos ya que no pagina los resultados.
        /// </remarks>
        /// <param name="parameters">Un objeto con el par clave-valor de los datos a usar como criterio.</param>
        /// <returns>Una lista con los elementos coincidentes.</returns>
        public IList<T> FindBySpec(object parameters)
        {
            return FindBySpec(parameters, null);
        }

        /// <summary>
        /// Permite especificar una serie de parámetros que sirven de plantilla para realizar 
        /// una búsqueda de un conjunto de elementos en NHibernate.
        /// En este caso además se puede especificar el orden.
        /// Por ejemplo new { Code = "CODE1", Author = "a.garcia" } sería un parámetro correcto.
        /// Para el orden, new { Code = true, Author = false } sería un parámetro correcto, indicando
        /// true y false si es ascendente o descendente.
        /// </summary>
        /// <remarks>
        /// Este modo desactiva el modo Autoflush y activa la caché para mejor rendimiento.
        /// No se debe usar con grandes candidades de datos ya que no pagina los resultados.
        /// </remarks>
        /// <param name="parameters">Un objeto con el par clave-valor de los datos a usar como criterio.</param>
        /// <param name="order"></param>
        /// <returns>Una lista con los elementos coincidentes.</returns>
        public IList<T> FindBySpec(object parameters, object order)
        {
            var dict = BuildFromParameters(parameters);
            var orders = BuildFromParameters(order);

            var query = this.BuildCriteria(dict);

            if (order != null)
            {
                AddOrder(query, orders);
            }

            query.SetCacheable(true);
            query.SetFlushMode(FlushMode.Commit);

            return query.List<T>();
        }

        /// <summary>
        /// Permite realizar un recuento de elementos especificando los criterios de NHibernate.
        /// Por ejemplo new { Code = "CODE1", Author = "a.garcia" } sería un parámetro correcto.
        /// </summary>
        /// <param name="parameters">Un objeto con el par clave-valor de los datos a usar como criterio.</param>
        /// <returns>Un entero con el recuento de elementos. (max 2^32, serán sufcientes)</returns>
        public int CountBySpec(object parameters)
        {
            var dict = BuildFromParameters(parameters);

            var query = this.BuildCriteria(dict);

            query.SetProjection(Projections.RowCount());

            query.SetCacheable(true);
            query.SetFlushMode(FlushMode.Commit);

            return (int)query.List()[0];
        }

        public IQueryOver<T, T> FindAllQueryOver()
        {
            var s = this.Session.QueryOver<T>();
            return s;
        }
        public IQueryOver<T, T> FindAllQueryOver(bool IsReadUncommit=false)
        {
            if (IsReadUncommit)
            {
                if (IsReadUnCommit())
                {
                    using (ITransaction transaction = this.Session2.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted))
                    {
                        var s = this.Session2.QueryOver<T>();
                        transaction.Commit();
                        return s;
                    }
                }
                else
                {
                    var s = this.Session.QueryOver<T>();
                    return s;
                }
            }
            else
            {
                var s = this.Session.QueryOver<T>();
                return s;
            }
        }
        private ICriteria BuildCriteria(IDictionary<string, object> parameters)
        {
            var criteria = this.Session.CreateCriteria(typeof(T));

            foreach (var pair in parameters)
            {
                if (pair.Value is ICollection)
                {
                    var collection = pair.Value as ICollection;

                    criteria.Add(Property.ForName(pair.Key).In(collection));
                }
                else
                {
                    criteria.Add(Property.ForName(pair.Key).Eq(pair.Value));
                }
            }

            return criteria;
        }

        private static void AddOrder(ICriteria query, IDictionary<string, object> parameters)
        {
            foreach (var pair in parameters)
            {
                query.AddOrder(new Order(pair.Key, (bool)pair.Value));
            }
        }

        private static IDictionary<string, object> BuildFromParameters(object parameters)
        {
            var dict = new Dictionary<string, object>();

            if (parameters != null)
            {
                foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(parameters))
                {
                    var obj = property.GetValue(parameters);

                    dict.Add(property.Name, obj);
                }
            }

            return dict;
        }

        #region Implementation of IEnumerable

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<T> GetEnumerator()
        {
            return this.Session.Query<T>().GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #endregion

        #region Implementation of IQueryable

        /// <summary>
        /// 
        /// </summary>
        public Expression Expression
        {
            get { return this.Session.Query<T>().Expression; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Type ElementType
        {
            get { return this.Session.Query<T>().ElementType; }
        }

        /// <summary>
        /// 
        /// </summary>
        public IQueryProvider Provider
        {
            get { return this.Session.Query<T>().Provider; }
        }
        /// <summary>
        /// 
        /// </summary>
        public bool IsReadUnCommit()
        {
            try
            {
                var IsReadUncommit = ConfigurationManager.AppSettings["IsolationLevelReadUnCommitt"];
                return bool.Parse(IsReadUncommit);
            }
            catch (Exception)
            {
                return false;
            }


        }
        #endregion
    }
}