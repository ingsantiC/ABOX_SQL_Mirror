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
    public class AccessLogFilterModelBinderTests : BaseModelBinderFixture
    {
        public ISiteService SiteService { get; set; }

        [SetUp]
        public override void Init()
        {
            SiteService = Mocks.DynamicMock<ISiteService>();

            Binder = new AccessLogFilterModelBinder { UserService = new TestUserService(), SiteService = SiteService };

            Context = new ModelBindingContext
            {
                ModelName = "filter",
                ModelState = Controller.ModelState,
                ModelMetadata = ModelMetadataProviders.Current.GetMetadataForType(null, typeof(AccessLogFilter)),
                ValueProvider = this.ValueProvider
            };
        }

        [Test]
        public void CorrectAssignation()
        {
            Assert.IsTrue(Binder.IsMatch(typeof(AccessLogFilter)));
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
                var filter = (AccessLogFilter) Binder.BindModel(Controller.ControllerContext, Context);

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
                ValueProvider.Add("organization", new ValueProviderResult("25B510B4-22DB-4C7B-AADE-7827C4029BBA", "25B510B4-22DB-4C7B-AADE-7827C4029BBA", CultureInfo.CurrentCulture));
                ValueProvider.Add("userGroup", new ValueProviderResult("0AF3B8E8-ECB8-41C9-8362-5B212922D79F", "0AF3B8E8-ECB8-41C9-8362-5B212922D79F", CultureInfo.CurrentCulture));

                var filter = (AccessLogFilter) Binder.BindModel(Controller.ControllerContext, Context);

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
