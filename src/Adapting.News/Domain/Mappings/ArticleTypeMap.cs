namespace Adapting.News.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class ArticleTypeMap : SubclassMap<ArticleType>
    {
        public ArticleTypeMap()
        {
            DiscriminatorValue("article");

            References(x => x.Parent).Not.Update().Not.Insert();

            HasMany(x => x.Children).Not.Inverse().Not.LazyLoad().KeyColumn("parentId");

            HasMany(x => x.Articles).Inverse().KeyColumn("idArticleType");
        }
    }
}
