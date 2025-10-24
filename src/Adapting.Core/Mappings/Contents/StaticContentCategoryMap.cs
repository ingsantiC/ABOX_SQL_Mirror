namespace Adapting.Core.Mappings.Contents
{
    using Common.Culture;
    using Core.Contents;
    using FluentNHibernate.Mapping;

    public class StaticContentCategoryMap : SubclassMap<StaticContentCategory>
    {
        public StaticContentCategoryMap()
        {
            Table("StaticContentCategories");
            KeyColumn("categoryId");
            
            
            Map(x => x.Title).CustomType(typeof (CultureStringUserType)).Column("Title").Not.Nullable();
            Map(x => x.Description).CustomType(typeof (CultureStringUserType)).Column("Description");
            Map(x => x.IsProtected).Not.Nullable();
            Map(x => x.Entity).Not.Nullable();
        }
    }
}
