namespace Adapting.Network.Models
{
    using Core.Banners;
    using Core.Web.Models;

    public class BannerFileListViewModel : ListViewModel<BannerFile>
    {
        public Banner Banner { get; set; }
    }
}
