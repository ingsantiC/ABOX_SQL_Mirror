namespace Adapting.News.Domain.Mappings
{
    using FluentNHibernate.Mapping;
    using Common.Culture;

    public class ArticleMap : SubclassMap<Article>
    {
        public ArticleMap()
        {
            Table("Articles");
            KeyColumn("articleId");

            Map(x => x.Title).CustomType(typeof(CultureStringUserType)).Column("Title").Not.Nullable();
            Map(x => x.Summary).CustomType(typeof(CultureStringUserType)).Column("Summary");
            Map(x => x.Body).CustomType(typeof(CultureStringUserType)).Column("body").CustomSqlType("nvarchar(max)");
            
            Map(x => x.DateCreated);
            Map(x => x.DateModified);
            Map(x => x.PublishDate);
            Map(x => x.ExpirationDate);

            Map(x => x.IsArchived).Not.Nullable().Default("0");

            References(x => x.EntityType).Not.LazyLoad().Not.Nullable().Column("articleTypeId");

            Map(x => x.HasFriendlyUrl).Default("0");

            Map(x => x.WorkflowStateDate);
            Map(x => x.WorkflowState).Length(255);
           
            HasMany(x => x.Events).Table("ArticleEvents").KeyColumn("articleId").Not.Inverse();

            // TODO :: Esto no debe estar sin lazy... pero no hay solución sencilla
            References(x => x.Image).Column("image");
        }
    }
}