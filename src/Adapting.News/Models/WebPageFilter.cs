namespace Adapting.News.Models
{
    using Common.Interfaces;
    using Common.Util;
    using Core.Contents;
    using Domain;
    using System.Collections.Generic;
    using System.Linq;

    public class WebPageFilter : IViewFilter<WebPage>
    {
        public string FilterString { get; set; }
        public StaticContentCategory Category { get; set; }

        public IList<StaticContentCategory> Categories { get; set; } 
        public bool IsArchived { get; set; }
        public int PageSize { get; set; }

        public void Validate()
        {

        }

        public IEnumerable<WebPage> Apply(IEnumerable<WebPage> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection = collection.Where(x => x.Title.SingleString.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()) || 
                    x.Code.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()));
            }

            if (this.IsArchived == false)
            {
                collection = collection.Where(x => !x.IsArchived);
            }

            if (this.Category!=null)
            {
                collection = collection.Where(x => x.Parent == Category);
            }

            return collection;
        }

        public bool IsActive
        {
            get { return !(string.IsNullOrEmpty(FilterString) && !IsArchived && Category==null); }
        }
    }
}
