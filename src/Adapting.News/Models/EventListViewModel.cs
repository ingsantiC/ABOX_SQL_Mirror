namespace Adapting.News.Models
{
    using System;
    using System.Web.Routing;
    using Core.Web.Models;
    using Domain;

    public class EventListViewModel: ListViewModel<Event>
    {
        public Guid id { get; set; }
        public Article Article { get; set; }


        public override RouteValueDictionary GetListRouteValues()
        {
            return new RouteValueDictionary { { "itemId", this.Article.Id } };
        }
    }
}
