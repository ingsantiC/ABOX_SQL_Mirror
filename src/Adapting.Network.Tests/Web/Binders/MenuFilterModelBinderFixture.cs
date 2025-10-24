namespace Adapting.Network.Tests.Web.Binders
{
    using System.Globalization;
    using System.Web.Mvc;
    using Adapting.Core.Portal;
    using Adapting.Core.TestHelpers.Web;
    using Network.Models.Portal;
    using Network.Web.Binders;
    using NUnit.Framework;
    using Rhino.Mocks;
    using TestServices;

    [TestFixture]
    public class MenuFilterModelBinderFixture : BaseModelBinderFixture
    {
        [SetUp]
        public override void Init()
        {
            Binder = new MenuFilterModelBinder { SiteService = new TestSiteService() };
            Controller = new MvcContrib.TestHelper.TestControllerBuilder().CreateController<TestController>();

            Context = new ModelBindingContext
            {
                ModelName = "filter",
                ModelState = Controller.ModelState,
                ModelMetadata = ModelMetadataProviders.Current.GetMetadataForType(null, typeof(MenuFilter)),
                ValueProvider = ValueProvider
            };
        }

        [Test]
        public void CorrectAssignation()
        {
            Assert.IsTrue(Binder.IsMatch(typeof(MenuFilter)));
        }

        [Test]
        public void CanBindEmptyMenuFilter()
        {
            using (Mocks.Record())
            {
                Expect.Call(SessionContainer.HasValue("")).IgnoreArguments().Return(false);
            }
            using (Mocks.Playback())
            {
                var filter = (MenuFilter) Binder.BindModel(Controller.ControllerContext, Context);

                Assert.IsNotNull(filter);
            }
        }

        [Test]
        public void CanBindFillAccessLogFilter()
        {
            using (Mocks.Record())
            {
                Expect.Call(SessionContainer.HasValue("")).IgnoreArguments().Return(false);
            }
            using (Mocks.Playback())
            {
                ValueProvider.Add("filterString",
                                          new ValueProviderResult("filter", "filter", CultureInfo.CurrentCulture));
                ValueProvider.Add("siteView", new ValueProviderResult(1, "1", CultureInfo.CurrentCulture));

                var filter = (MenuFilter) Binder.BindModel(Controller.ControllerContext, Context);

                Assert.IsNotNull(filter);
                Assert.AreEqual("filter", filter.FilterString);
                Assert.IsInstanceOf(typeof (SiteView), filter.SiteView);
            }
        }
    }
}
