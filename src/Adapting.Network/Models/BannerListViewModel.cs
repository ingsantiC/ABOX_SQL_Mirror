namespace Adapting.Network.Models
{
    using Core.Application;
    using Core.Banners;
    using Core.Web.Models;

    public class BannerListViewModel : ListViewModel<Banner>
    {
        public Banner Banner { get; set; }
    }
}
