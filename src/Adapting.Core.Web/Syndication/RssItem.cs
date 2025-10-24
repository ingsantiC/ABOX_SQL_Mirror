namespace Adapting.Core.Web.Syndication
{
    using System;
    using System.ServiceModel.Syndication;
    using System.Web;

    public class RssItem
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public Uri AlternateLink { get; set; }
        public string Id { get; set; }
        public DateTimeOffset LastUpdatedTime { get; set; }

        public RssItem(string title, string content, string alternateLink, string id, DateTimeOffset lastUpdatedTime)
        {
            this.Title = title;
            this.Content = content;

            this.AlternateLink = GetFullUri(alternateLink);

            this.Id = id;
            this.LastUpdatedTime = lastUpdatedTime;
        }

        public RssItem(string title, string content, Uri alternateLink, string id, DateTimeOffset lastUpdatedTime)
        {
            this.Title = title;
            this.Content = content;
            this.AlternateLink = alternateLink;
            this.Id = id;
            this.LastUpdatedTime = lastUpdatedTime;
        }

        public SyndicationItem ToSyndicationItem()
        {
            return new SyndicationItem(this.Title, this.Content, this.AlternateLink, this.Id, this.LastUpdatedTime);
        }

        internal static Uri GetFullUri(string link)
        {
            if (link.StartsWith("http"))
            {
                return new Uri(link);
            }

            var request = HttpContext.Current.Request;

            var url = string.Format("{0}://{1}{2}", request.Url.Scheme, request.Url.Authority, link);    
  
            return new Uri(url);
        }
    }
}
