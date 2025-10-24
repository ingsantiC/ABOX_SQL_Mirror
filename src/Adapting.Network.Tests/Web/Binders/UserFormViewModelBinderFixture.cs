namespace Adapting.Network.Tests.Web.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.TestHelpers.Services;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Binding;
    using Network.Web.Binders;
    using Network.Web.Models.Membership;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class UserFormViewModelBinderFixture : BaseModelBinderFixture
    {
        private IFilteredModelBinder binder;
        private Controller controller;
        private ModelBindingContext context;
        private TestValueProvider valueProvider;

        [SetUp]
        public void Init()
        {
            var mocks = new MockRepository();

            binder = new UserFormViewModelBinder { UserService = new TestUserService(), CustomFieldService = mocks.DynamicMock<ICustomFieldService>() };
            controller = new MvcContrib.TestHelper.TestControllerBuilder().CreateController<TestController>();
            valueProvider = new TestValueProvider();

            controller.ValueProvider = valueProvider;

            context = new ModelBindingContext
            {
                ModelName = "user",
                ModelState = controller.ModelState,
                              ModelMetadata = ModelMetadataProviders.Current.GetMetadataForType(null, typeof(User)),
                              ValueProvider = valueProvider
            };


        }

        [Test]
        public void CorrectAssignation()
        {
            Assert.IsTrue(binder.IsMatch(typeof(UserFormViewModel)));
        }

        [Test]
        public void CanBindEmptyUserFormViewModel()
        {
            var user = (UserFormViewModel)binder.BindModel(controller.ControllerContext, context);

            Assert.IsNotNull(user);
        }

        [Test]
        public void CanBindFullUserFormViewModel()
        {
            valueProvider.Add("firstName", new ValueProviderResult("firstname", "firstname", CultureInfo.CurrentCulture));
            valueProvider.Add("lastName", new ValueProviderResult("lastname", "lastname", CultureInfo.CurrentCulture));
            valueProvider.Add("userName", new ValueProviderResult("username", "username", CultureInfo.CurrentCulture));
            valueProvider.Add("password", new ValueProviderResult("password", "password", CultureInfo.CurrentCulture));
            valueProvider.Add("email", new ValueProviderResult("email@server.com", "email@server.com", CultureInfo.CurrentCulture));
            valueProvider.Add("enabled", new ValueProviderResult(new[] { "true", "false" }, "true,false", CultureInfo.CurrentCulture));
            valueProvider.Add("logOnExpirationDate", new ValueProviderResult(new DateTime(2000, 1, 1), "01/01/2000", CultureInfo.CurrentCulture));
            valueProvider.Add("roles", new ValueProviderResult("7C2727A5-03D2-44D8-BA89-90B9EC951BA7,C8E1CB4D-0C8A-44E0-9752-98A594A3A30D,", "7C2727A5-03D2-44D8-BA89-90B9EC951BA7,C8E1CB4D-0C8A-44E0-9752-98A594A3A30D", CultureInfo.CurrentCulture));
            valueProvider.Add("organizations", new ValueProviderResult("23811026-B2B4-4DCD-9A71-BA6010775658,C8EC6624-120A-4FBF-80D1-D4D4D00B28AB,", "23811026-B2B4-4DCD-9A71-BA6010775658,C8EC6624-120A-4FBF-80D1-D4D4D00B28AB", CultureInfo.CurrentCulture));
            valueProvider.Add("userGroups", new ValueProviderResult(new[] { "6B06C194-B213-40AC-91C7-969EF489F9BD", "228E6528-4D62-4E6C-A3DC-82A610060F60" }, "6B06C194-B213-40AC-91C7-969EF489F9BD,228E6528-4D62-4E6C-A3DC-82A610060F60", CultureInfo.CurrentCulture));
            valueProvider.Add("userType", new ValueProviderResult(Guid.Empty, Guid.Empty.ToString(), CultureInfo.CurrentCulture));
            //valueProvider.Add("userContent", new ValueProviderResult(Guid.Empty, Guid.Empty.ToString(), CultureInfo.CurrentCulture));

            var model = (UserFormViewModel)binder.BindModel(controller.ControllerContext, context);

            Assert.IsNotNull(model);
            Assert.IsNotNull(model.Item);
            Assert.AreEqual("firstname", model.Item.FirstName);
            Assert.AreEqual("lastname", model.Item.LastName);
            Assert.AreEqual("username", model.Item.UserName);
            Assert.IsNotNullOrEmpty(model.Item.Password);
            Assert.IsNullOrEmpty(model.Item.Salt);
            Assert.AreEqual("email@server.com", model.Item.Email);
            Assert.AreEqual(true, model.Item.Enabled);
            Assert.AreEqual(new DateTime(2000, 1, 1), model.Item.LogOnExpirationDate);
            Assert.IsInstanceOf(typeof(IList<Role>), model.Item.Roles);
            Assert.IsInstanceOf(typeof(IList<Organization>), model.Item.Organizations);
            Assert.IsInstanceOf(typeof(IList<UserGroup>), model.Item.UserGroups);
            Assert.IsInstanceOf(typeof(UserType), model.Item.UserType);
            //Assert.IsInstanceOf(typeof(UserContent), model.Item.Content);
        }
    }
}
