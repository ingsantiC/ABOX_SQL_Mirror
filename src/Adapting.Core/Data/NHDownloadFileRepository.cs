namespace Adapting.Core.Data
{
    using Common.Data;
    using Contents;
    using Membership;

    using NHibernate.Criterion;

    public class NHDownloadFileRepository : NHContentRepository<DownloadFile>
    {
        public NHDownloadFileRepository(IRepository<Role> roleRepository, IRepository<AclCacheEntry> aclCacheEntryRepository)
            : base(roleRepository, aclCacheEntryRepository)
        {
            projectionProperties = Projections.ProjectionList();

            projectionProperties.Add(Projections.Property<DownloadFile>(x => x.Id).As("Id"));
            projectionProperties.Add(Projections.Property<DownloadFile>(x => x.Title).As("Title"));
            projectionProperties.Add(Projections.Property<DownloadFile>(x => x.DateCreated).As("DateCreated"));
            projectionProperties.Add(Projections.Property<DownloadFile>(x => x.MimeType).As("MimeType"));
            projectionProperties.Add(Projections.Property<DownloadFile>(x => x.Size).As("Size"));
            projectionProperties.Add(Projections.Property<DownloadFile>(x => x.Parent).As("Parent"));
            projectionProperties.Add(Projections.Property<DownloadFile>(x => x.FileType).As("FileType"));
            projectionProperties.Add(Projections.Property<DownloadFile>(x => x.Alt).As("Alt"));
        }
    }
}
