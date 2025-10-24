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
    public class RoleListModelBinderTests : BaseModelBinderFixture
    {

        [Test]
        public void CanBindRoleList()
        {
            var binder = new RoleListViewModelBinder { UserService = new TestUserService() };

            var fakeController = new MvcContrib.TestHelper.TestControllerBuilder().CreateController<TestController>();
            var valueProvider = new TestValueProvider();

            var bc = new ModelBindingContext
                         {
                             ModelName = "roles",
                             ModelState = fakeController.ModelState,
                             ModelMetadata = ModelMetadataProviders.Current.GetMetadataForType(null, typeof(IList<Role>)),
                             ValueProvider = valueProvider
                         };

            valueProvider.Add("roles", new ValueProviderResult(new[] { "CFA1E787-E581-4035-A91E-CA30E9E1B85F", "2B1192A0-48A2-48E8-85BD-24D5C7A0EEAD" }, "CFA1E787-E581-4035-A91E-CA30E9E1B85F,2B1192A0-48A2-48E8-85BD-24D5C7A0EEAD", CultureInfo.CurrentCulture));

            var roles = (IList<Role>) binder.BindModel(fakeController.ControllerContext, bc);

            Assert.IsNotNull(roles);
            Assert.AreEqual(2, roles.Count);
        }
    }
}
