namespace Adapting.Network.Models.Contents
{
    using System.Web.Routing;
    using Core.Application;
    using Core.Membership;
    using Core.Web.Models;

    public class UserStaticContentsStatsViewModel : ListViewModel<StaticContentLog>
    {
        public User Item { get; set; }

        public override RouteValueDictionary GetListRouteValues()
        {
            return new RouteValueDictionary { { "Id", Item.Id } };
        }

    }
}
