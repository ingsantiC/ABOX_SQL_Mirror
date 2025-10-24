namespace Adapting.Network.Tests.Services
{
    using Adapting.Core.Application;
    using Adapting.Core.Banners;
    using Adapting.Core.Contents;
    using Adapting.Core.TestHelpers;
    using Common.Culture;
    using Common.Data;
    using Network.Services;
    using Rhino.Mocks;
    using NUnit.Framework;

    public class BannerServiceFixture : ComplexTestBase
    {
        private MockRepository mock;
        private IRepository<Banner> bannerRepository;
        private IRepository<DownloadFile> downloadFileRepository; 
        private IBannerService bannerService;

        [SetUp]
        public void Setup()
        {
            mock = new MockRepository();
            bannerRepository = mock.StrictMock<IRepository<Banner>>();
            downloadFileRepository = mock.StrictMock<IRepository<DownloadFile>>();
            bannerService = new BannerService(bannerRepository,downloadFileRepository,null);
        }

        [Test]

        public void CanSaveAndGetBanners()
        {
            var banner1 = new Banner
            {
                Title = new CultureString("es", "Primer banner"),
                Code = "ban-01"
             };
            
            using (mock.Record())
            {
                Expect.Call(bannerRepository.SaveOrUpdate(banner1)).IgnoreArguments().Return(banner1);
                Expect.Call(bannerRepository.Get(banner1.Id)).IgnoreArguments().Return(banner1);
            }

            using (mock.Playback())
            {
                var ban1 = bannerService.SaveBanner(banner1);
                var ban2 = bannerService.GetBanner(banner1.Id);
                Assert.AreEqual(ban1, ban2);
            }
        }
    }
}
