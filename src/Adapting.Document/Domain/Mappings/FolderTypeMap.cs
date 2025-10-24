namespace Adapting.Document.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class FolderTypeMap : SubclassMap<FolderType>
    {
        public FolderTypeMap()
        {
            DiscriminatorValue("folder");

            Map(x => x.FolderAutomatismDocuments).Default("false");

            Map(x => x.FolderAutomatismCasefolders).Default("false");

            References(x => x.Parent).Column("parentId").Not.Insert().Not.Update();

            HasMany(x => x.Children).Table("EntityTypes").KeyColumn("parentId").Not.LazyLoad();
        }
    }
}
