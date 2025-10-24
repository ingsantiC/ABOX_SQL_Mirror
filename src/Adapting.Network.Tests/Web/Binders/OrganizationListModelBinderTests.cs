namespace Adapting.Network.Tests.Web.Binders
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.TestHelpers.Services;
    using Adapting.Core.TestHelpers.Web;
    using Network.Web.Binders;
    using NUnit.Framework;

    [TestFixture]
    public class OrganizationListModelBinderTests
    {
        [Test]
        public void CanBindOrganizationList()
        {
            var binder = new OrganizationListModelBinder { UserService = new TestUserService() };

            var fakeController = new MvcContrib.TestHelper.TestControllerBuilder().CreateController<TestController>();
            var valueProvider = new TestValueProvider();

            var bc = new ModelBindingContext
                         {
                             ModelName = "organizations",
                             ModelState = fakeController.ModelState,
                             ModelMetadata = ModelMetadataProviders.Current.GetMetadataForType(null, typeof(IList<Organization>)),
                             ValueProvider = valueProvider
                         };

            valueProvider.Add("organizations", new ValueProviderResult(new[] { "9D04E9E8-8596-4296-962C-F1B161741986", "D7483B12-F658-4946-B843-F6728B3DAC46" }, "9D04E9E8-8596-4296-962C-F1B161741986,D7483B12-F658-4946-B843-F6728B3DAC46", CultureInfo.CurrentCulture));

            var organizations = (IList<Organization>)binder.BindModel(fakeController.ControllerContext, bc);

            Assert.IsNotNull(organizations);
            Assert.AreEqual(2, organizations.Count);
        }
    }
}
