namespace Adapting.Network.Models.Portal
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Interfaces;
    using Core.Portal;
    using Common.Util;

    public class MenuFilter: IViewFilter<Menu>
    {
        public string FilterString { get; set; }

        public int PageSize { get; set; }

        public SiteView SiteView { get; set; }

        public SelectList SiteViews { get; set; }

        public void Validate()
        {
            
        }

        public IEnumerable<Menu> Apply(IEnumerable<Menu> collection)
        {
           return collection;
        }

        public bool IsActive
        {
            get { return false; }
        }
    }
}
