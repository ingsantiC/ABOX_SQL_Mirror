namespace Adapting.Core.Web.Syndication
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.ServiceModel.Syndication;
    using System.Web.Mvc;
    using System.Xml;

    /// <summary>
    /// Obtenido de http://www.developerzen.com/2009/01/11/aspnet-mvc-rss-feed-action-result/
    /// </summary>
    public class RssResult : ActionResult
    {
        public SyndicationFeed Feed { get; set; }

        public RssResult(IEnumerable<RssItem> items)
        {
            var feedItems = from i in items select i.ToSyndicationItem();

            this.Feed = new SyndicationFeed(feedItems);
        }
        
        public RssResult(string title, string description, string alternateLink, IEnumerable<RssItem> items)
        {
            var feedItems = from i in items select i.ToSyndicationItem();

            this.Feed = new SyndicationFeed(title, description, RssItem.GetFullUri(alternateLink), feedItems);
        }

        public override void ExecuteResult(ControllerContext context)
        {
            context.HttpContext.Response.ContentType = "application/rss+xml";

            var rssFormatter = new Rss20FeedFormatter(Feed);
            
            using (var writer = XmlWriter.Create(context.HttpContext.Response.Output))
            {
                if (writer != null)
                {
                    rssFormatter.WriteTo(writer);
                }
            }
        }
    }
}
