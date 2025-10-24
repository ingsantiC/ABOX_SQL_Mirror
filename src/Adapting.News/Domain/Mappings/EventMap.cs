namespace Adapting.News.Domain.Mappings
{
    using Common.Culture;
    using FluentNHibernate.Mapping;

    public class EventMap : SubclassMap<Event>
    {
        public EventMap()
        {
            Table("Events");
            KeyColumn("eventId");

            Map(x => x.Title).CustomType(typeof(CultureStringUserType)).Column("Title").Not.Nullable();
            Map(x => x.Description).CustomType(typeof(CultureStringUserType)).Column("Description");

            Map(x => x.StartDate);
            Map(x => x.EndDate);
            
            Map(x => x.Location).CustomSqlType("nvarchar(max)");

            Map(x => x.Contact);
            Map(x => x.Email);
            Map(x => x.Schedule);
            Map(x => x.Position);

            References(x => x.Article).Column("articleId");
        }
    }
}
