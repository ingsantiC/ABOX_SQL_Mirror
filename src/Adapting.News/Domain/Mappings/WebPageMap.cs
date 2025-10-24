namespace Adapting.News.Domain.Mappings
{
    using Adapting.Common.Culture;
    using FluentNHibernate.Mapping;

    public class WebPageMap : SubclassMap<WebPage>
    {
        public WebPageMap()
        {
            Table("WebPages");
            KeyColumn("webPageId");

            Map(x => x.Title).CustomType(typeof(CultureStringUserType)).Column("Title").Not.Nullable();
            Map(x => x.Body).CustomType(typeof(CultureStringUserType)).Column("Body").Not.Nullable();
            Map(x => x.BodyBackup).CustomType(typeof(CultureStringUserType)).Column("BodyBackup").Nullable();

            Map(x => x.WorkflowStateDate);
            Map(x => x.WorkflowState).Length(255);
            
            Map(x => x.IsArchived).Not.Nullable().Default("0");

            Map(x => x.HasFriendlyUrl).Default("0");

            References(x => x.EntityType).Not.LazyLoad().Not.Nullable().Column("webPageTypeId");

            HasMany(x => x.ContentRelations).Cascade.Delete().Table("WebPageContents").KeyColumn("webPageId");

            References(x => x.Banner).Column("banner");
        }

    }
}
