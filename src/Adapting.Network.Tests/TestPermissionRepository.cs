namespace Adapting.Network.Tests
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Security.Principal;
    using Adapting.Common.Data;
    using Adapting.Core.Membership;
    using NHibernate;

    internal class TestPermissionRepository : IRepository<Permission>
    {
        private readonly IList<Permission> permissions;

        public TestPermissionRepository(IList<IPrincipal> principals, IList<Role> roles, IList<Permission> permissions)
        {
            this.permissions = permissions;
        }

        private TestPermissionRepository()
        {
        }

        public Permission Get(object id)
        {
            throw new System.NotImplementedException();
        }

        public Permission Load(object id)
        {
            throw new System.NotImplementedException();
        }

        public Permission Save(Permission entity)
        {
            throw new System.NotImplementedException();
        }

        public Permission Update(Permission entity)
        {
            throw new System.NotImplementedException();
        }

        public Permission SaveOrUpdate(Permission entity)
        {
            throw new System.NotImplementedException();
        }

        public void Delete(Permission entity)
        {
            throw new System.NotImplementedException();
        }

        public void Flush()
        {
            throw new System.NotImplementedException();
        }

        public Permission FindOne(Expression<Func<Permission, bool>> expression)
        {
            throw new System.NotImplementedException();
        }

        public IQueryable<Permission> FindAll()
        {
            return permissions.AsQueryable();
        }

        public IQueryable<Permission> FindAll(Expression<Func<Permission, bool>> expression)
        {
            return FindAll().Where(expression);
        }

        public IQueryable<Permission> FindAll(int maxRows, int startIndex)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Finds all entities within the pagination constraints.
        /// </summary>
        /// <param name="maxRows">Maximum number of elements to return.</param>
        /// <param name="startIndex">Index of the first element to return.</param>
        /// /// <param name="orderby">Column to order by.</param>
        /// <returns>An <see cref="IQueryable"/> collection to perform delayed queries using Linq.</returns>
        public IQueryable<Permission> FindAll(int maxRows, int startIndex, string orderby)
        {
            throw new NotImplementedException();
        }

        public IQueryable<Permission> FindAll(int maxRows, int startIndex, string orderby, DateTime? fromDate, DateTime? toDate)
        {
            throw new NotImplementedException();
        }

        public IQueryable<Permission> FindAll(Expression<Func<Permission, bool>> expression, int firstIndex, int maxResults)
        {
            throw new System.NotImplementedException();
        }

        public Permission GetBySpec(object parameters)
        {
            throw new System.NotImplementedException();
        }

        public IList<Permission> FindBySpec(object parameters)
        {
            throw new System.NotImplementedException();
        }

        public IList<Permission> FindBySpec(object parameters, object order)
        {
            throw new System.NotImplementedException();
        }

        public int CountBySpec(object parameters)
        {
            throw new NotImplementedException();
        }

        public IQueryOver<Permission, Permission> FindAllQueryOver()
        {
            throw new NotImplementedException();
        }

        #region Implementation of IEnumerable

        public IEnumerator<Permission> GetEnumerator()
        {
            throw new NotImplementedException();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }


        public IQueryable<Permission> FindAll(bool IsReadUncommit = false)
        {
            throw new NotImplementedException();
        }

        public IQueryable<Permission> FindAll(Expression<Func<Permission, bool>> expression, bool IsReadUncommit = false)
        {
            throw new NotImplementedException();
        }

        public IQueryable<Permission> FindAll(int maxRows, int startIndex, bool IsReadUncommit = false)
        {
            throw new NotImplementedException();
        }

        public IQueryable<Permission> FindAll(int maxRows, int startIndex, string orderby, bool IsReadUncommit = false)
        {
            throw new NotImplementedException();
        }

        public IQueryable<Permission> FindAll(int maxRows, int startIndex, string orderby, DateTime? fromDate, DateTime? toDate, bool IsReadUcommit = false)
        {
            throw new NotImplementedException();
        }

        public IQueryable<Permission> FindAll(Expression<Func<Permission, bool>> expression, int firstIndex, int maxResults, bool IsReadUcommit = false)
        {
            throw new NotImplementedException();
        }

        public IQueryOver<Permission, Permission> FindAllQueryOver(bool IsReadUncommit = false)
        {
            throw new NotImplementedException();
        }

        public bool IsReadUnCommit()
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Implementation of IQueryable

        public Expression Expression
        {
            get { throw new NotImplementedException(); }
        }

        public Type ElementType
        {
            get { throw new NotImplementedException(); }
        }

        public IQueryProvider Provider
        {
            get { throw new NotImplementedException(); }
        }

        #endregion
    }
}
