namespace Adapting.Core.Mappings.Portal
{
    using Core.Portal;
    using FluentNHibernate.Mapping;

    public class FriendlyRouteMap : ClassMap<FriendlyRoute>
    {
        public FriendlyRouteMap()
        {
            Table("FriendlyRoutes");

            Id(x => x.Id).GeneratedBy.GuidComb();

            Map(x => x.Culture);
            Map(x => x.Area);
            Map(x => x.Controller);
            Map(x => x.Action);
            Map(x => x.Url);
            Map(x => x.RouteValues).Column("UrlParams");

            References(x => x.Content).Column("contentId").Fetch.Join();
            References(x => x.MenuEntry).Column("menuId").Fetch.Join();


        }
    }
}
