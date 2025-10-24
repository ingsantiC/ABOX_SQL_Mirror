namespace Adapting.Network.Web.Models.Portal
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Core.Portal;
    using Core.Web.Models;


    public class MenuViewModel : ViewModel<Menu>
    {
        public SiteView SiteView { get; set; }
        public IEnumerable<SiteView> SiteViews { get; set; }

        public SelectList ControllerNames { get; set; }

        public string SelectedAction { get; set; }


        
    }    
}
