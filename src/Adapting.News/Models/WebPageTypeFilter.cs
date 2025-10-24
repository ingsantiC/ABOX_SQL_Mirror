namespace Adapting.News.Models
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using Adapting.Common.Interfaces;
    using Adapting.Common.Util;
    using Adapting.News.Domain;

    public class WebPageTypeFilter : IViewFilter<WebPageType>
    {
        public string FilterString { get; set; }
        public int PageSize { get; set; }

        public void Validate()
        {

        }

        public IEnumerable<WebPageType> Apply(IEnumerable<WebPageType> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection = collection.Where(x => x.Name.ToString(Thread.CurrentThread.CurrentCulture.Name).RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()));
            }

            return collection;
        }

        public bool IsActive
        {
            get { return !(string.IsNullOrEmpty(FilterString)); }
        }
    }
}
