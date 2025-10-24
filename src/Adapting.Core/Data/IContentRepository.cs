namespace Adapting.Core.Data
{
    using System;
    using System.Collections.Generic;
    using System.Linq.Expressions;
    using System.Security.Principal;
    using Common.Data;
    using Contents;
    using Membership;
    using Metadata;
    using NHibernate;
    using System.Linq;

    public interface IContentRepository<T> : IRepository<T>, ISortableRepository<T> where T : StaticContent
    {
        IQueryOver<T, T> FindByFieldValue(Field field, string value);
        IQueryOver<T, T> FindAllFiltered(IList<Role> roles, string permission);
        IQueryOver<T, T> FindAllFiltered(IPrincipal principal, string permission);
        IQueryOver<T, T> FindAllFiltered(Expression<Func<T, bool>> expression, IPrincipal principal, string permission);
        IQueryOver<T, T> FindAllFiltered(Expression<Func<T, bool>> expression, IList<Role> roles, string permission);


        IQueryable<T> FindAllFilteredQueryable(IPrincipal principal, string permission);
        IQueryable<T> FindAllFilteredQueryable(Expression<Func<T, bool>> expression, IPrincipal principal, string permission);
        IQueryable<T> FindAllFilteredQueryable(Expression<Func<T, bool>> expression, IList<Role> roles, string permission);
        
        /// <summary>
        /// Guarda un StaticContent, teniendo en cuenta si su padre ha cambiado o no, para reconstruir los permisos.
        /// </summary>
        /// <param name="content"></param>
        /// <param name="rebuildHierachie"></param>
        /// <returns></returns>
        T SaveOrUpdateContent(T content, bool rebuildHierachie);

        void RebuildPermissionsCache(StaticContent content, bool view, bool edit, bool delete, Role role);
        void SetAclEntry(bool view, bool edit, bool delete, Role role, StaticContent content);
        void DeletePermissioCache(StaticContent content, Role role);
    }
}
