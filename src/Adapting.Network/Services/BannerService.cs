namespace Adapting.Network.Services
{
    using System;
    using System.Linq;
    using Common.Data;
    using Common.Events;
    using Common.Exceptions;
    using Common.Providers;
    using Core.Application;
    using Core.Banners;
    using Core.Contents;
    using Core.Contexts.CodeGenerators;
    using Core.Web.Settings;

    public class BannerService : IBannerService
    {
        private IRepository<Banner> BannerRepository { get; set; }
        private IRepository<DownloadFile> DownloadFileRepository { get; set; }
        private IRepository<BannerFile> BannerFilesRepository { get; set; }

        public CodeGenerationProvider CodeGenerationProvider { get; set; }

        public BannerService(IRepository<Banner> bannerRepository, IRepository<DownloadFile> downloadFileRepository, IRepository<BannerFile> bannerFilesRepository)
        {
            this.BannerRepository = bannerRepository;
            this.DownloadFileRepository = downloadFileRepository;
            this.BannerFilesRepository = bannerFilesRepository;
        }


        public void Initialize()
        {

        }

        public Banner GetBanner(Guid id)
        {
            return BannerRepository.Get(id);
        }

        public Banner GetBanner(string code)
        {
            return BannerRepository.FindAll().Where(x => x.Code == code).FirstOrDefault();
        }

        public Banner SaveBanner(Banner banner)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingBanner(banner, e);

            if (!e.Cancel)
            {
                var savedWebPage = BannerRepository.SaveOrUpdate(banner);

                OnAfterSavingBanner(banner, e);

                return savedWebPage;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public void DeleteBanner(Banner banner)
        {
            var e = new DeleteEventArgs();

            OnDeletingBannerValidation(banner, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingBanner(banner, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            BannerRepository.Delete(banner);
        }

        public IQueryable<Banner> FindAllBanners()
        {
            return BannerRepository.FindAll();
        }

        public IQueryable<Banner> FindBannersByCodeExceptActualBanner(string code, Guid Id)
        {
            return BannerRepository.FindAll().Where(x => x.Code == code && x.Id != Id);
        }

        public IQueryable<DownloadFile> FindAllFilesNotInBanner(Banner banner)
        {
            //return DownloadFileRepository.FindAll().Where(x => !banner.Files.Contains(x))
            throw new NotImplementedException();
        }


        public IQueryable<Banner> FindAllBannersByFile(DownloadFile file)
        {

            return BannerRepository.FindAll().Where(x => x.Files.Where(z => z.DownloadFile == file).Count() > 0);
        }

        public IQueryable<BannerFile> FindAllBannerFiles(Banner banner)
        {
            var banerfiles = this.BannerFilesRepository.FindAll().Where(x => x.Banner == banner);

            return banerfiles;
        }

        public BannerFile GetBannerFile(Guid id)
        {
            return this.BannerFilesRepository.Get(id);
        }

        public BannerFile SaveBannerFile(BannerFile bannerFile)
        {
            return this.BannerFilesRepository.SaveOrUpdate(bannerFile);
        }

        public void DeleteBannerFile(BannerFile bannerFile)
        {


            this.BannerFilesRepository.Delete(bannerFile);
        }

        public string GenerateBannerCode()
        {
            var code = string.Empty;

            var generator = CodeGenerationProvider.GetGenerator(typeof(Banner), GlobalSettings.Current.BannersCodeGenerator);

            var context = new BannerCodeGenerationContext(this);

            if (generator != null)
            {
                code = generator.Generate(context);
            }

            return code;
        }

        public bool IsBannerCodeEditable()
        {
            var generator = this.CodeGenerationProvider.GetGenerator(typeof(Banner), GlobalSettings.Current.BannersCodeGenerator);

            return generator != null && generator.IsEditable();
        }

        #region Eventos

        public static event EventHandler<DeleteEventArgs> DeletingBannerValidation;

        public void OnDeletingBannerValidation(Banner banner, DeleteEventArgs e)
        {
            if (DeletingBannerValidation != null)
            {
                DeletingBannerValidation(banner, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> BeforeDeletingBanner;

        public void OnBeforeDeletingBanner(Banner banner, DeleteEventArgs e)
        {
            if (BeforeDeletingBanner != null)
            {
                BeforeDeletingBanner(banner, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingBanner;

        public void OnBeforeSavingBanner(Banner banner, SaveEventArgs e)
        {
            if (BeforeSavingBanner != null)
            {
                BeforeSavingBanner(banner, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingBanner;

        public void OnAfterSavingBanner(Banner banner, SaveEventArgs e)
        {
            if (AfterSavingBanner != null)
            {
                AfterSavingBanner(banner, e);
            }
        }
        #endregion
    }
}
