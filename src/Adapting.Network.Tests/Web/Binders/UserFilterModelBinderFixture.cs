namespace Adapting.Network.Tests.Web.Binders
{
    using System;
    using System.Globalization;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Portal;
    using Adapting.Core.TestHelpers.Services;
    using Adapting.Core.TestHelpers.Web;    
    using Network.Binders;
    using Network.Web.Models.Membership;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class UserFilterModelBinderFixture : BaseModelBinderFixture
    {
        public ISiteService SiteService { get; set; }
       
        [SetUp]
        public override void Init()
        {
            SiteService = Mocks.DynamicMock<ISiteService>();

            Binder = new UserFilterModelBinder { UserService = new TestUserService(), SiteService = SiteService};
            
            Context = new ModelBindingContext
            {
                ModelName = "filter",
                ModelState = Controller.ModelState,
                              ModelMetadata = ModelMetadataProviders.Current.GetMetadataForType(null, typeof(UserFilter)),
                              ValueProvider = this.ValueProvider
            };
        }

        [Test]
        public void CorrectAssignation()
        {
            Assert.IsTrue(Binder.IsMatch(typeof(UserFilter)));
        }

        [Test]
        public void CanBindEmptyUserFilter()
        {
            using (Mocks.Record())
            {
                Expect.Call(SessionContainer.HasValue("")).IgnoreArguments().Return(false);
            }
            using (Mocks.Playback())
            {
                var filter = (UserFilter) Binder.BindModel(Controller.ControllerContext, Context);

                Assert.IsNotNull(filter);
            }
        }

        [Test]
        public void CanBindFillUserFilter()
        {
            using (Mocks.Record())
            {
                Expect.Call(SessionContainer.HasValue("")).IgnoreArguments().Return(false);
            }
            using (Mocks.Playback())
            {
                ValueProvider.Add("filterString",
                                          new ValueProviderResult("filter", "filter", CultureInfo.CurrentCulture));
                ValueProvider.Add("userType",
                                          new ValueProviderResult(Guid.Empty, Guid.Empty.ToString(),
                                                                  CultureInfo.CurrentCulture));
                ValueProvider.Add("role", new ValueProviderResult("2B1192A0-48A2-48E8-85BD-24D5C7A0EEAD", "2B1192A0-48A2-48E8-85BD-24D5C7A0EEAD", CultureInfo.CurrentCulture));
                ValueProvider.Add("organization", new ValueProviderResult("ACB62091-8521-4950-B403-AF20BE606156", "ACB62091-8521-4950-B403-AF20BE606156", CultureInfo.CurrentCulture));
                ValueProvider.Add("userGroup", new ValueProviderResult("0ACC1F83-58EE-4B52-A7B3-FB218D4C146C", "0ACC1F83-58EE-4B52-A7B3-FB218D4C146C", CultureInfo.CurrentCulture));

                var filter = (UserFilter) Binder.BindModel(Controller.ControllerContext, Context);

                Assert.IsNotNull(filter);
                Assert.AreEqual("filter", filter.FilterString);
                Assert.IsInstanceOf(typeof (UserType), filter.UserType);
                Assert.IsInstanceOf(typeof (Role), filter.Role);
                Assert.IsInstanceOf(typeof (Organization), filter.Organization);
                Assert.IsInstanceOf(typeof (UserGroup), filter.UserGroup);
            }
        }
    }
}
