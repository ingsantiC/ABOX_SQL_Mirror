namespace Adapting.Web.Tests
{
    using System.Web.Routing;
    using MvcContrib.TestHelper;
    using Network.Web.Controllers;
    using NUnit.Framework;

    [TestFixture]
    public class RouteTests
    {
        [SetUp]
        public void Setup()
        {
            RouteTable.Routes.Clear();

            new BootStrapper(null).RegisterRoutes(RouteTable.Routes);
        }

        [TearDown]
        public void TearDown()
        {
            RouteTable.Routes.Clear();
        }

        [Test]
        public void Favicon_Should_Be_Ignored()
        {
            "~/favicon.ico".ShouldBeIgnored();
        }

        [Test]
        public void Axds_Should_Be_Ignored()
        {
            "~/elmah.axd".ShouldBeIgnored();
            "~/assets.axd".ShouldBeIgnored();
            "~/xyz.axd".ShouldBeIgnored();
        }

        [Test]
        public void DefaultRoute_Should_Be_Home()
        {
            "~/".ShouldMapTo<HomeController>(x => x.Index());
        }
    }
}
