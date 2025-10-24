namespace Adapting.Network.Models
{
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;
    using Common.Util;
    using Core.Application;
    using Core.Banners;

    public class BannerFilter : IViewFilter<Banner>
    {
        public string FilterString { get; set; }
        public int PageSize { get; set; }

        public void Validate()
        {

        }

        public IEnumerable<Banner> Apply(IEnumerable<Banner> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection = collection.Where(x => x.Title.SingleString.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()));
            }
            

            return collection;
        }

        public bool IsActive
        {
            get { return !(string.IsNullOrEmpty(FilterString)); }
        }
    }
}
