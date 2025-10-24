namespace Adapting.Network.Models.Portal
{
    using Core.Portal;
    using Core.Web.Models;

    public class MenuListViewModel : ListViewModel<Menu>
    {
        public SiteView SiteView { get; set; }
    }
}
