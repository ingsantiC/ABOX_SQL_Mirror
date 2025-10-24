namespace Adapting.Document.Data
{
    using System;
    using System.Linq;
    using System.Linq.Expressions;
    using Common.Data;
    using Core.Contents;
    using Core.Data;
    using Core.Membership;
    using Domain;
    using NHibernate;
    using NHibernate.Criterion;
    using NHibernate.Transform;

    public class NHCaseFolderRepository : NHContentRepository<CaseFolder>
    {
        public NHCaseFolderRepository(IRepository<Role> roleRepository, IRepository<AclCacheEntry> aclCacheEntryRepository) : base(roleRepository, aclCacheEntryRepository)
        {
            projectionProperties = Projections.ProjectionList();

            projectionProperties.Add(Projections.Property<CaseFolder>(x => x.Id).As("Id"));
            projectionProperties.Add(Projections.Property<CaseFolder>(x => x.Author).As("Author"));
            projectionProperties.Add(Projections.Property<CaseFolder>(x => x.EntityType).As("EntityType"));
            projectionProperties.Add(Projections.Property<CaseFolder>(x => x.IsArchived).As("IsArchived"));
            projectionProperties.Add(Projections.Property<CaseFolder>(x => x.IsClosed).As("IsClosed"));
            projectionProperties.Add(Projections.Property<CaseFolder>(x => x.IsProtected).As("IsProtected"));
            projectionProperties.Add(Projections.Property<CaseFolder>(x => x.IsRemoved).As("IsRemoved"));
            projectionProperties.Add(Projections.Property<CaseFolder>(x => x.Name).As("Name"));
            projectionProperties.Add(Projections.Property<CaseFolder>(x => x.Parent).As("Parent"));
            projectionProperties.Add(Projections.Property<CaseFolder>(x => x.Title).As("Title"));
            projectionProperties.Add(Projections.Property<CaseFolder>(x => x.Code).As("Code"));
            projectionProperties.Add(Projections.Property<CaseFolder>(x => x.DateCreated).As("DateCreated"));
            projectionProperties.Add(Projections.Property<CaseFolder>(x => x.DateModified).As("DateModified"));
            projectionProperties.Add(Projections.Property<CaseFolder>(x => x.WorkflowState).As("WorkflowState"));
            projectionProperties.Add(Projections.Property<CaseFolder>(x => x.IsRecord).As("IsRecord"));
           
        }

        public override IQueryOver<CaseFolder, CaseFolder> FindAllFiltered(Expression<Func<CaseFolder, bool>> expression, System.Collections.Generic.IList<Role> roles, string permission)
        {
            var s = this.Session.QueryOver<CaseFolder>();
            

            var permissionNameType = (ContentPermissionType)Enum.Parse(typeof(ContentPermissionType), permission, true);
            QueryOver<AclCacheEntry, AclCacheEntry> subQuery = null;

            switch (permissionNameType)
            {
                case ContentPermissionType.Delete:
                    subQuery = QueryOver.Of<AclCacheEntry>().Where(x => x.DeletePermission).WhereRestrictionOn(x => x.Role.Id).IsIn(roles.Select(x => x.Id).ToArray())
                                                            .Select(Projections.SqlProjection("contentId", new[] { "contentId" }, new NHibernate.Type.IType[] { NHibernateUtil.Guid }));

                    s = s.WithSubquery.WhereProperty(x => x.Id).In(subQuery);
                    break;
                case ContentPermissionType.Edit:
                    subQuery = QueryOver.Of<AclCacheEntry>().Where(x => x.EditPermission).WhereRestrictionOn(x => x.Role.Id).IsIn(roles.Select(x => x.Id).ToArray())
                                                            .Select(Projections.SqlProjection("contentId", new[] { "contentId" }, new NHibernate.Type.IType[] { NHibernateUtil.Guid }));

                    s = s.WithSubquery.WhereProperty(x => x.Id).In(subQuery);
                    break;
                default:
                    subQuery = QueryOver.Of<AclCacheEntry>().Where(x => x.ViewPermission).WhereRestrictionOn(x => x.Role.Id).IsIn(roles.Select(x => x.Id).ToArray())
                                                            .Select(Projections.SqlProjection("contentId", new[] { "contentId" }, new NHibernate.Type.IType[] { NHibernateUtil.Guid }));

                    s = s.WithSubquery.WhereProperty(x => x.Id).In(subQuery);
                    break;
            }

            if (expression != null)
            {
                s.Where(expression);
            }

            s.Select(
                Projections.Distinct(projectionProperties)
            )
            .TransformUsing(Transformers.AliasToBean<CaseFolder>());
            return s;
        }

    }
}
