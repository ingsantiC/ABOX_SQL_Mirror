namespace Adapting.News.Models
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using Common.Interfaces;
    using Common.Util;
    using Domain;

    public class ArticleTypeFilter : IViewFilter<ArticleType>
    {
        public string FilterString { get; set; }

        public int PageSize { get; set; }

        public void Validate()
        {

        }

        public IEnumerable<ArticleType> Apply(IEnumerable<ArticleType> collection)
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
