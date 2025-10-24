namespace Adapting.Web.Tests.Helpers
{
    using System.Globalization;
    using System.IO;
    using System.Threading;
    using System.Web;
    using System.Web.Hosting;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Core.TestHelpers;
    using Core.TestHelpers.Web;
    using Core.Web.Helpers;
    using Core.Web.Settings;
    using Network.Web.Controllers;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class LocalizationHelpersFixture : ComplexTestBase
    {
        [SetUp]
        public void Init()
        {
            TextWriter tw = new StringWriter();
            HttpWorkerRequest wr = new SimpleWorkerRequest("/", "c:\\Lab\\ecm-web\\trunk\\src\\Adapting.Network.Web\\", "default.aspx", "", tw);
            HttpContext.Current = new HttpContext(wr);
        }

        [Test]
        [Ignore("No encuentra App_GlobalResources")]
        public void CanGetResource()
        {
            var mocks = new MockRepository();

            var controller = new HomeController(null);

            var context = mocks.FakeHttpContext("~/");
            mocks.SetFakeControllerContext(controller);

            var routeData = new RouteData();

            routeData.Values.Add("action", "index");
            routeData.Values.Add("controller", "Home");

            controller.RouteData.Values.Add("controller", "Home");
            
            var view = mocks.Stub<IView>();

            var viewContext = mocks.Stub<ViewContext>(context, routeData, controller, view, new ViewDataDictionary(), new TempDataDictionary());
            var viewDataContainer = mocks.Stub<IViewDataContainer>();

            var helper = new HtmlHelper(viewContext, viewDataContainer);

            // TODO :: Solucionar esto

            //var result = Resources.Core.Undefined;

            //Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void InitializeCultureTest()
        {
            var mocks = new MockRepository();

            var container = mocks.DynamicMock<ICookieContainer>();

            string currentCulture = null;

            using (mocks.Record())
            {
                container.Expect(x => x.GetValue(SettingKeys.Culture)).Return(Thread.CurrentThread.CurrentUICulture.Name).Repeat.Any();
            }

            using (mocks.Playback())
            {
                LocalizationHelpers.InitializeCulture(container, string.Empty, string.Empty);

                currentCulture = container.GetValue(SettingKeys.Culture);
            }

            Assert.AreEqual(Thread.CurrentThread.CurrentUICulture, new CultureInfo(currentCulture), "El idioma actual no se corresponde con la cookie guardada.");

            mocks.VerifyAll();
        }
    }
}
