namespace Adapting.Core.Tests.Integration
{
    using System.Linq;
    using Banners;
    using Common.Culture;
    using Common.Data;
    using Core.Application;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;

    public class BannerRepositoryFixture : CoreRepositoryFixtureBase
    {
        public IRepository<Banner> BannerRepository { get; set; }

        protected override void Setup()
        {
            this.BannerRepository = ServiceLocator.Current.GetInstance<IRepository<Banner>>();
        }

         [Test]
        public void CanGetUpdateAndDeleteBanners()
        {
            var banners = BannerRepository.FindAll();
            var numBanners = banners.Count();
            Assert.Greater(numBanners, 0);

            var banner1 = BannerRepository.FindOne(x => x.Title == new CultureString("es-ES","Primer Banner"));
            banner1.Title = new CultureString("es-ES","Primer Banner modificado");
            BannerRepository.SaveOrUpdate(banner1);

            var modifiedBanner = BannerRepository.Get(banner1.Id);
            Assert.AreEqual("Primer Banner modificado", modifiedBanner.Title.SingleString);

            BannerRepository.Delete(modifiedBanner);
            Assert.Greater(numBanners, BannerRepository.FindAll().Count());
        }
        
        protected override void CreateTestData()
        {
            var banner1 = new Banner
                            {
                               Code = "ban-01",
                               Title = new CultureString("es-ES","Primer Banner")
                            };

            BannerRepository.SaveOrUpdate(banner1);
            FlushAndEvict(banner1);
        }
    }
}
