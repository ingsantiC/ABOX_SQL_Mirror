namespace Adapting.Network.Tests.Controllers
{
    using System;
    using System.Collections.Specialized;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Adapting.Core.Application;
    using Adapting.Core.Membership;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Extensions;
    using Castle.MicroKernel.Registration;
    using Common.Providers;
    using Network.Web.Controllers;
    using Helpers;
    using NUnit.Framework;
    using Rhino.Mocks;
    using Models.Membership;

    [TestFixture]
    public class AccountControllerFixture : NetworkBaseControllerFixture
    {
        private AccountController controller;

        [SetUp]
        public void SetupFixture()
        {
            Container.Register(Component.For<AccountController>());

            SetupResult
                .For(ConfigurationServiceMock.GetConfigurationEntry(string.Empty, string.Empty))
                .IgnoreArguments()
                .Return(new ConfigurationEntry { Value = "1" });

            var principal = new GenericPrincipal(new GenericIdentity("test1"), new[] {"role1"});

            Builder.HttpContext.User = principal;

            controller = Container.Resolve<AccountController>();
            Builder.InitializeController(controller);

            controller.ValueProvider = new TestValueProvider();

            FileRepositoryRegistry.AddRepository("Data", "C:\\Temp");
        }

        [Test]
        public void EditAccountActionTest()
        {
            var user = UserService.GetUser("test1");

            var model = new AccountFormViewModel
            {
                Id = user.Id
            };

            using (Mocks.Record())
            {
                //To do something
            }

            using (Mocks.Playback())
            {
                var result = controller.Edit(model) as ViewResult;

                Assert.IsNotNull(result);
                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(AccountFormViewModel)));
            }
        }

        [Test]
        public void UpdateAccountActionTest()
        {
            var user = UserService.GetUser("test1");

            user.Roles.Clear();
            user.Organizations.Clear();
            user.UserGroups.Clear();

            user.Roles.Add(UserService.GetRole("role2"));
            user.Organizations.Add(UserService.GetOrganization("org1"));
            user.UserGroups.Add(UserService.GetUserGroup("group1"));
            
            var model = new AccountFormViewModel
            {
                Id = user.Id,
                Item = user,
            };

            model.Item.DefaultLanguage = "es-ES";
            model.Item.Password = "password";
            model.ConfirmPassword = model.Item.Password;

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Save(model) as RedirectToRouteResult;

                Assert.IsNotNull(result, "Resultado esperado");
                Assert.AreEqual(controller.TempData["success"], controller.Resource("Messages, EditOK"), "Mensaje esperado");
            }
        }

        private User GetUser(NameValueCollection values)
        {
            var user = UserService.GetUser("user1");

            values["firstName"] = user.FirstName;
            values["lastName"] = user.LastName;
            values["userName"] = user.UserName;
            values["password"] = user.Password;
            values["email"] = user.Email;
            values["enabled"] = "true"; ////"true,false";
            values["userType"] = user.UserType.Id.ToString();
            values["userGroups"] = user.UserGroups.ToIdList<UserGroup, Guid>();
            values["roles"] = user.Roles.ToIdList<Role, Guid>();
            values["organizations"] = user.Organizations.ToIdList<Organization, Guid>();

            return user;
        }
    }
}
