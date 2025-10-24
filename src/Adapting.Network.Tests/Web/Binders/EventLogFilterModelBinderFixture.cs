namespace Adapting.Network.Tests.Web.Binders
{
    using System;
    using System.Globalization;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Portal;
    using Adapting.Core.TestHelpers.Services;
    using Adapting.Core.TestHelpers.Web;
    using Network.Web.Binders;
    using Network.Web.Models.Portal;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class EventLogFilterModelBinderFixture : BaseModelBinderFixture
    {
        public ISiteService SiteService { get; set; }

        [SetUp]
        public override void Init()
        {
            SiteService = Mocks.DynamicMock<ISiteService>();

            Binder = new EventLogFilterModelBinder { UserService = new TestUserService(), SiteService = SiteService };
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
            Assert.IsTrue(Binder.IsMatch(typeof(EventLogFilter)));
        }

        [Test]
        public void CanBindEmptyAccessLogFilter()
        {
            using (Mocks.Record())
            {
                Expect.Call(SessionContainer.HasValue("")).IgnoreArguments().Return(false);
            }
            using (Mocks.Playback())
            {
                var filter = (EventLogFilter) Binder.BindModel(Controller.ControllerContext, Context);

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
                ValueProvider.Add("startDate",
                                          new ValueProviderResult(new DateTime(2000, 1, 1), "01/01/2000",
                                                                  CultureInfo.CurrentCulture));
                ValueProvider.Add("endDate",
                                          new ValueProviderResult(new DateTime(2000, 12, 31), "31/12/2000",
                                                                  CultureInfo.CurrentCulture));
                ValueProvider.Add("role", new ValueProviderResult("CFA1E787-E581-4035-A91E-CA30E9E1B85F", "CFA1E787-E581-4035-A91E-CA30E9E1B85F", CultureInfo.CurrentCulture));
                ValueProvider.Add("organization", new ValueProviderResult("13E8E82B-2E8B-4324-840B-AD6F37046979", "13E8E82B-2E8B-4324-840B-AD6F37046979", CultureInfo.CurrentCulture));
                ValueProvider.Add("userGroup", new ValueProviderResult("DF7F20ED-1961-40D8-B9C0-B5BCB5BBCD0F", "DF7F20ED-1961-40D8-B9C0-B5BCB5BBCD0F", CultureInfo.CurrentCulture));

                var filter = (EventLogFilter) Binder.BindModel(Controller.ControllerContext, Context);

                Assert.IsNotNull(filter);
                Assert.AreEqual("filter", filter.FilterString);
                Assert.AreEqual(new DateTime(2000, 1, 1), filter.StartDate);
                Assert.AreEqual(new DateTime(2000, 12, 31), filter.EndDate);
                Assert.IsInstanceOf(typeof (Role), filter.Role);
                Assert.IsInstanceOf(typeof (Organization), filter.Organization);
                Assert.IsInstanceOf(typeof (UserGroup), filter.UserGroup);
            }
        }
    }
}
