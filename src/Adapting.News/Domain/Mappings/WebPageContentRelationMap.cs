namespace Adapting.News.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class WebPageContentRelationMap : SubclassMap<WebPageContentRelation>
    {
        public WebPageContentRelationMap()
        {
            Table("WebPageContents");
            KeyColumn("webPageRelationId");

            Map(x => x.Area).CustomType(typeof(WebPageAreaType)).Column("WebPageArea").Nullable();

        }
    }
}
