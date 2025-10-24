namespace Adapting.Network.Tests.Controllers
{
    using System;
    using System.Linq;
    using System.Security.Principal;
    using System.Threading;
    using System.Web.Mvc;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Castle.MicroKernel.Registration;
    using Common.Culture;
    using Common.Util;
    using Models.Membership;
    using Network.Controllers;
    using NUnit.Framework;
    using Adapting.Core.Membership;

    public class UserTypesControllerFixture : NetworkBaseControllerFixture
    {
        public UserTypesController UserTypeController { get; set; }        

        [SetUp]
        public void SetupFixture()
        {
            Container.Register(Component.For<UserTypesController>());

            UserTypeController = Container.Resolve<UserTypesController>();

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            Builder.HttpContext.User = principal;

            Builder.InitializeController(UserTypeController);

            UserTypeController.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void NewUserTypeActionTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = UserTypeController.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(UserTypeFormViewModel)));
            }
        }

        [Test]
        public void EditUserTypeActionTest()
        {
            var model = new UserTypeFormViewModel
                            {
                                Id = new Guid("0511365F-4314-4DBE-8988-CFB05DDB1F17")
                            };

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var result = UserTypeController.Edit(model) as ViewResult;

                Assert.IsNotNull(result);
                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(UserTypeFormViewModel)));
                Assert.That((result.ViewData.Model as UserTypeFormViewModel).Item.Name.ToString(Thread.CurrentThread.CurrentCulture.Name), Is.EqualTo("Interno"));
            }
        }

        [Test]
        public void SaveUserTypeActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new UserTypeFormViewModel
            {
                Id = guid,
                Item= new UserType{Code="NLI", Name=new CultureString("es","Mi Tipo")}
            };


            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var result = UserTypeController.Save(model) as RedirectToRouteResult;

                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(UserTypeController.TempData["success"], UserTypeController.Resource("Messages, EditOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void DeleteUserTypeTest()
        {
            var model = new UserTypeFormViewModel
            {
                Id = Guid.NewGuid()
            };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = UserTypeController.Delete(model) as ViewResult;

                Assert.That(result, Is.EqualTo(null));
            }
        }

        [Test]
        public void ShowUserTypeActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new UserTypeFormViewModel
            {
                Id = guid
            };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = UserTypeController.Show(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(UserTypeFormViewModel)));
            }
        }

        [Test]
        public void ListUserTypeActionTest()
        {
            var rootUserType = UserService.GetUserType(UserType.RootCode);

            var expected = UserService.FindAllUserTypes().Except(new[] { rootUserType }).OrderBy("Name", false);

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = UserTypeController.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.IsNotNull(result);
                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(UserTypeListViewModel)));
                Assert.That((result.ViewData.Model as UserTypeListViewModel).Items.ToList(), Is.EqualTo(expected.ToList()));
            }
        }
    }
}
