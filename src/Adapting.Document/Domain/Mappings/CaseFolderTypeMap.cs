namespace Adapting.Document.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class CaseFolderTypeMap : SubclassMap<CaseFolderType>
    {
        public CaseFolderTypeMap()
        {
            DiscriminatorValue("caseFolder");

            References(x => x.Parent).Column("parentId").Not.Insert().Not.Update().Not.LazyLoad();

            Map(x => x.IsStorageType).Not.Nullable().Default("false");

            Map(x => x.AreHoldersBeforeDocuments).Not.Nullable().Default("false");

            HasMany(x => x.Children).Table("EntityTypes").KeyColumn("parentId").LazyLoad();            

            HasMany(x => x.CaseFolderElements).Cascade.All().Table("CaseFolderElements").KeyColumn("caseFolderTypeId");

            References(x => x.DefaultFolder);
        }
    }
}
