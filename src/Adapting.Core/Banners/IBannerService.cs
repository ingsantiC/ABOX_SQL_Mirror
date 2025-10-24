namespace Adapting.Core.Banners
{
    using Application;
    using Common.Interfaces;
    using Contents;
    using System;
    using System.Linq;

    public interface IBannerService : IService
    {
        Banner GetBanner(Guid id);
        Banner GetBanner(string code);

        Banner SaveBanner(Banner banner);
        void DeleteBanner(Banner banner);

        IQueryable<Banner> FindAllBanners();
        IQueryable<Banner> FindBannersByCodeExceptActualBanner(string code, Guid Id);
        IQueryable<DownloadFile> FindAllFilesNotInBanner(Banner banner);
        IQueryable<Banner> FindAllBannersByFile(DownloadFile file);

        IQueryable<BannerFile> FindAllBannerFiles(Banner banner);

        BannerFile GetBannerFile(Guid id);
        BannerFile SaveBannerFile(BannerFile bannerFile);
        void DeleteBannerFile(BannerFile bannerFile);
 
        string GenerateBannerCode();
        bool IsBannerCodeEditable();
    }
}
