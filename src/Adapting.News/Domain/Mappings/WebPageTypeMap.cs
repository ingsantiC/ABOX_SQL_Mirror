namespace Adapting.News.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class WebPageTypeMap: SubclassMap<WebPageType>
    {
        public WebPageTypeMap()
        {
            DiscriminatorValue("webPage");

            References(x => x.Parent).Column("parentId").Not.Insert().Not.Update();

            HasMany(x => x.Children).Table("EntityTypes").KeyColumn("parentId").Not.LazyLoad();
        }
    }
}
