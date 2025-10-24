namespace Adapting.Document.Domain.Mappings
{
    using Adapting.Core.Metadata;
    using FluentNHibernate.Mapping;

    public class DocumentModuleStatsMap : ClassMap<DocumentModuleStats>
    {
        public DocumentModuleStatsMap()
        {
            Table("DocumentModuleStats");
            CompositeId()
                .KeyProperty(x => x.FolderId, "FolderId")
                .KeyProperty(x => x.EntityTypeId, "EntityTypeId")
                .KeyProperty(x => x.ParentEntityTypeId, "ParentEntityTypeId")
                .KeyProperty(x => x.EventMonth, "EventMonth")
                .KeyProperty(x => x.ContentAuthor, "ContentAuthor");
            References<EntityTypeBase>(x => x.EntityType, "EntityTypeId").LazyLoad().Nullable().NotFound.Ignore();
            References<Folder>(x => x.Folder, "FolderId").LazyLoad().Nullable().NotFound.Ignore();
            Map(x => x.InsertedDocumentCount).Column("InsertedDocumentCount").Not.Nullable();
            Map(x => x.DeletedDocumentCount).Column("DeletedDocumentCount").Not.Nullable();
            Map(x => x.InsertedCaseFolderCount).Column("InsertedCaseFolderCount").Not.Nullable();
            Map(x => x.DeletedCaseFolderCount).Column("DeletedCaseFolderCount").Not.Nullable();
        }
    }
}
