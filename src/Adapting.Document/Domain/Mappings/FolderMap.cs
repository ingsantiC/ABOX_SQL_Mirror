namespace Adapting.Document.Domain.Mappings
{
    using Common.Culture;
    using FluentNHibernate.Mapping;

    public class FolderMap : SubclassMap<Folder>
    {
        public FolderMap()
        {
            Table("Folders");
            KeyColumn("folderId");

            Map(x => x.Title).CustomType(typeof(CultureStringUserType)).Column("Title").Not.Nullable();
            Map(x => x.IsProtected).Not.Nullable();
            Map(x => x.IsClosed).Not.Nullable();
            Map(x => x.IsArchived).Not.Nullable();
            Map(x => x.Author).Length(255).Not.Nullable();

            Map(x => x.Description).CustomType(typeof(CultureStringUserType)).Column("Description");

            // Datos record
            Map(x => x.IsRecord).Not.Nullable();
            Map(x => x.RecordAuthor).Length(255);
            Map(x => x.RecordDateCreated).Nullable();
            Map(x => x.RecordDateHashChecked).Nullable();
            Map(x => x.AllowEditTrd);

            References(x => x.RecordFile).Column("RecordFile").Nullable();

            References(x => x.EntityType).Not.LazyLoad();

            HasManyToMany(x => x.Keywords).Table("KeywordsFolders").ForeignKeyConstraintNames("folderId", "keywordId");
        }
    }
}
