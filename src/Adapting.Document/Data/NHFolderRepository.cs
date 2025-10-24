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

    public class NHFolderRepository : NHContentRepository<Folder>
    {
        

        public NHFolderRepository(IRepository<Role> roleRepository, IRepository<AclCacheEntry> aclCacheEntryRepository) : base(roleRepository, aclCacheEntryRepository)
        {
            projectionProperties = Projections.ProjectionList();

            projectionProperties.Add(Projections.Property<Folder>(x => x.Id).As("Id"));
            projectionProperties.Add(Projections.Property<Folder>(x => x.Author).As("Author"));
            projectionProperties.Add(Projections.Property<Folder>(x => x.EntityType).As("EntityType"));
            projectionProperties.Add(Projections.Property<Folder>(x => x.IsArchived).As("IsArchived"));
            projectionProperties.Add(Projections.Property<Folder>(x => x.IsClosed).As("IsClosed"));
            projectionProperties.Add(Projections.Property<Folder>(x => x.IsProtected).As("IsProtected"));
            projectionProperties.Add(Projections.Property<Folder>(x => x.IsRemoved).As("IsRemoved"));
            projectionProperties.Add(Projections.Property<Folder>(x => x.Name).As("Name"));
            projectionProperties.Add(Projections.Property<Folder>(x => x.Parent).As("Parent"));
            projectionProperties.Add(Projections.Property<Folder>(x => x.Title).As("Title"));
            projectionProperties.Add(Projections.Property<Folder>(x => x.Code).As("Code"));
            projectionProperties.Add(Projections.Property<Folder>(x => x.DateCreated).As("DateCreated"));
            projectionProperties.Add(Projections.Property<Folder>(x => x.DateModified).As("DateModified"));
            projectionProperties.Add(Projections.Property<Folder>(x => x.IsRecord).As("IsRecord"));

        }


        public override IQueryOver<Folder, Folder> FindAllFiltered(Expression<System.Func<Folder, bool>> expression, System.Collections.Generic.IList<Role> roles, string permission)
        {
            var s = this.Session.QueryOver<Folder>();
            

            var permissionNameType = (ContentPermissionType)Enum.Parse(typeof(ContentPermissionType), permission, true);

            switch (permissionNameType)
            {
                case ContentPermissionType.Delete:
                    s.JoinQueryOver<AclCacheEntry>(x => x._AclEntries).Where(x => x.DeletePermission).JoinQueryOver(x => x.Role).WhereRestrictionOn(x => x.Id).IsIn(roles.Select(x => x.Id).ToArray());
                    break;
                case ContentPermissionType.Edit:
                    s.JoinQueryOver<AclCacheEntry>(x => x._AclEntries).Where(x => x.EditPermission).JoinQueryOver(x => x.Role).WhereRestrictionOn(x => x.Id).IsIn(roles.Select(x => x.Id).ToArray());
                    break;
                default:
                    s.JoinQueryOver<AclCacheEntry>(x => x._AclEntries).Where(x => x.ViewPermission).JoinQueryOver(x => x.Role).WhereRestrictionOn(x => x.Id).IsIn(roles.Select(x => x.Id).ToArray());
                    break;
            }
            
            if (expression != null)
            {
                s.Where(expression);
            }

            s.Select(
                Projections.Distinct(projectionProperties)
            )
            .TransformUsing(Transformers.AliasToBean<Folder>());
            return s;
        }
    }
}
