namespace Adapting.News.Tests.Controllers
{
    using Adapting.Network.Services.Application;
    using Adapting.News.Services;
    using Adapting.News.Tests.TestServices;    
    using Castle.Windsor;
    using Network.Tests.Controllers;

    public abstract class NewsBaseControllerFixture : NetworkBaseControllerFixture
    {
        protected INewsService NewsService { get; set; }

        protected override void AddLocalServices(IWindsorContainer container)
        {
            this.NewsService = new TestNewsService();
            this.AuditService = Mocks.StrictMock<IAuditService>();

            Container.Kernel.AddComponentInstance<INewsService>(this.NewsService);
        }
    }
}
