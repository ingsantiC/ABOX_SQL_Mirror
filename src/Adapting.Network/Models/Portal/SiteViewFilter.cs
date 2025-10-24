namespace Adapting.Network.Models.Portal
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;
    using Core.Portal;
    using Common.Util;

    public class SiteViewFilter: IViewFilter<SiteView>
    {
        public string FilterString { get; set; }

        public int PageSize { get; set; }

        public void Validate()
        {
            
        }

        public IEnumerable<SiteView> Apply(IEnumerable<SiteView> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection =
                    collection.Where(
                        x => x.Name.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()));
            }

            return collection;
        }

        public bool IsActive
        {
            get { return !(string.IsNullOrEmpty(FilterString)); }
        }
    }
}
