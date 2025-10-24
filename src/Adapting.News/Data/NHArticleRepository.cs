namespace Adapting.News.Data
{
    using Common.Data;
    using Core.Contents;
    using Core.Data;
    using Core.Membership;
    using Domain;
    using NHibernate.Criterion;

    public class NHArticleRepository : NHContentRepository<Article>
    {
        public NHArticleRepository(IRepository<Role> roleRepository, IRepository<AclCacheEntry> aclCacheEntryRepository)
            : base(roleRepository, aclCacheEntryRepository)
        {
            projectionProperties = Projections.ProjectionList();

            projectionProperties.Add(Projections.Property<Article>(x => x.Id).As("Id"));
            projectionProperties.Add(Projections.Property<Article>(x => x.EntityType).As("EntityType"));
            projectionProperties.Add(Projections.Property<Article>(x => x.IsArchived).As("IsArchived"));
            projectionProperties.Add(Projections.Property<Article>(x => x.Name).As("Name"));
            projectionProperties.Add(Projections.Property<Article>(x => x.Parent).As("Parent"));
            projectionProperties.Add(Projections.Property<Article>(x => x.Title).As("Title"));
            projectionProperties.Add(Projections.Property<Article>(x => x.Code).As("Code"));
            projectionProperties.Add(Projections.Property<Article>(x => x.DateCreated).As("DateCreated"));
            projectionProperties.Add(Projections.Property<Article>(x => x.DateModified).As("DateModified"));
            projectionProperties.Add(Projections.Property<Article>(x => x.WorkflowState).As("WorkflowState"));
            projectionProperties.Add(Projections.Property<Article>(x => x.PublishDate).As("PublishDate"));
            projectionProperties.Add(Projections.Property<Article>(x => x.ExpirationDate).As("ExpirationDate"));

            projectionProperties.Add(Projections.Property<Article>(x => x.IsArchived).As("IsArchived"));

        }

    }
}
