namespace Adapting.News.Models
{
    using System;
    using System.Collections.Generic;
    using Core.Contents;
    using Core.Web.Models;
    using Core.Web.Util;
    using Domain;


    public class WebPageContentsListViewModel : BaseViewModel
    {
        public Guid Id { get; set; }
        public IList<StaticContent> Contents { get; set; }
        public WebPage Item { get; set; }

        public IList<ContentPresentation> NoneAreaContents { get; set; }
        public IDictionary<WebPageArea, IList<ContentPresentation>> GroupedContents { get; set; }
        public IList<ContentPresentation> ContentsPresentation { get; set; }

        public IList<WebPageContentRelation> ContentRelations { get; set; }
        
        public bool Preview { get; set; }

    }
}
