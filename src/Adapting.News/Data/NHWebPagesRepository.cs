namespace Adapting.News.Data
{
    using Common.Data;
    using Core.Contents;
    using Core.Data;
    using Core.Membership;
    using Domain;
    using NHibernate.Criterion;

    public class NHWebPagesRepository : NHContentRepository<WebPage>
    {
        public NHWebPagesRepository(IRepository<Role> roleRepository, IRepository<AclCacheEntry> aclCacheEntryRepository) : base(roleRepository, aclCacheEntryRepository)
        {
            projectionProperties = Projections.ProjectionList();

            projectionProperties.Add(Projections.Property<WebPage>(x => x.Id).As("Id"));
            projectionProperties.Add(Projections.Property<WebPage>(x => x.EntityType).As("EntityType"));
            projectionProperties.Add(Projections.Property<WebPage>(x => x.IsArchived).As("IsArchived"));
            projectionProperties.Add(Projections.Property<WebPage>(x => x.Name).As("Name"));
            projectionProperties.Add(Projections.Property<WebPage>(x => x.Parent).As("Parent"));
            projectionProperties.Add(Projections.Property<WebPage>(x => x.Title).As("Title"));
            projectionProperties.Add(Projections.Property<WebPage>(x => x.Code).As("Code"));
            projectionProperties.Add(Projections.Property<WebPage>(x => x.DateCreated).As("DateCreated"));
            projectionProperties.Add(Projections.Property<WebPage>(x => x.DateModified).As("DateModified"));
            projectionProperties.Add(Projections.Property<WebPage>(x => x.WorkflowState).As("WorkflowState"));
            projectionProperties.Add(Projections.Property<WebPage>(x => x.IsArchived).As("IsArchived"));
        }
    }
}
