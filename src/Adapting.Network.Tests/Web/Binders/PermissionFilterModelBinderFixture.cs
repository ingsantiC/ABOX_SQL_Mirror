namespace Adapting.Network.Tests.Web.Binders
{
    using System.Globalization;
    using System.Web.Mvc;
    using Adapting.Core.Portal;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Network.Web.Models.Membership;
    using Network.Web.Binders;
    using Network.Web.Models.Portal;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class PermissionFilterModelBinderFixture : BaseModelBinderFixture
    {
        public ISiteService SiteService { get; set; }

        [SetUp]
        public override void Init()
        {
            SiteService = Mocks.DynamicMock<ISiteService>();

            Binder = new PermissionFilterModelBinder() { SiteService = SiteService };
            Controller = new MvcContrib.TestHelper.TestControllerBuilder().CreateController<TestController>();

            Context = new ModelBindingContext
            {
                ModelName = "filter",
                ModelState = Controller.ModelState,
                ModelMetadata = ModelMetadataProviders.Current.GetMetadataForType(null, typeof(EventLogFilter)),
                ValueProvider = ValueProvider
            };
        }

        [Test]
        public void CorrectAssignation()
        {
            Assert.IsTrue(Binder.IsMatch(typeof(PermissionFilter)));
        }

        [Test]
        public void CanBindEmptyPermissionFilter()
        {
            using (Mocks.Record())
            {
                Expect.Call(SessionContainer.HasValue("")).IgnoreArguments().Return(false);
            }
            using (Mocks.Playback())
            {
                var filter = (PermissionFilter) Binder.BindModel(Controller.ControllerContext, Context);

                Assert.IsNotNull(filter);
            }
        }

        [Test]
        public void CanBindFillPermissionFilter()
        {
            using (Mocks.Record())
            {
                Expect.Call(SessionContainer.HasValue("")).IgnoreArguments().Return(false);
            }
            using (Mocks.Playback())
            {
                //Context.ValueProvider.Add("filterString", new ValueProviderResult("filter", "filter", CultureInfo.CurrentCulture));
                ValueProvider.Add("moduleFilter",
                                          new ValueProviderResult("Core", "Core", CultureInfo.CurrentCulture));
                ValueProvider.Add("entityFilter",
                                          new ValueProviderResult("User", "User", CultureInfo.CurrentCulture));

                var filter = (PermissionFilter) Binder.BindModel(Controller.ControllerContext, Context);

                Assert.IsNotNull(filter);
                //Assert.AreEqual("filter", filter.FilterString);
                Assert.AreEqual("Core", filter.Module);
                Assert.AreEqual("User", filter.Entity);
            }
        }
    }
}
