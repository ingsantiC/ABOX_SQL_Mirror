namespace Adapting.Network.Tests.Controllers
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Security.Principal;
    using System.Web;
    using System.Web.Mvc;
    using Adapting.Core.Application;
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Adapting.Core.Portal;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.ActionResults;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Adapting.Core.Web.Settings;
    using Binders;
    using Castle.MicroKernel.Registration;
    using Common.Providers;
    using Network.Web.Models.Membership;
    using Common.Util;
    using MvcContrib.TestHelper;
    using Network.Controllers;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class UsersControllerFixture : NetworkBaseControllerFixture
    {
        private UsersController Controller;
        private ISessionContainer SessionContainer;

        private TestValueProvider valueProvider;

        private IList<User> users;

        [SetUp]
        public void UsersControllerFixtureSetup()
        {
            SiteService = Mocks.DynamicMock<ISiteService>();

            Container.Kernel.Register(Component.For<ISiteService>().Instance(SiteService));

            RepositoryService = Mocks.DynamicMock<IRepositoryService>();
            
            Container.Register(Component.For(typeof(IRepositoryService)).Named("RepositoryService").Instance(RepositoryService));
            
            SessionContainer = Mocks.DynamicMock<ISessionContainer>();

            Container.Kernel.Register(
                Component.For(typeof(ISessionContainer)).Named("SessionContainer").Instance(
                    SessionContainer));
            
            Container.Register(Component.For<UsersController>());

            SetupResult
                .For(ConfigurationServiceMock.GetConfigurationEntry(string.Empty, string.Empty))
                .IgnoreArguments()
                .Return(new ConfigurationEntry { Value = "1" });

            // Para que no falle al obtener el usersController
            Mocks.Replay(ConfigurationServiceMock);

            Controller = Container.Resolve<UsersController>();

            // Para que funcione el Request.File[]
            var photoFile = Mocks.DynamicMock<HttpPostedFileBase>();
            photoFile.Expect(x => x.FileName).Return("testFile").Repeat.Any();
            photoFile.Expect(x => x.ContentLength).Return(0).Repeat.Any();

            var files2 = (IWriteableHttpFileCollection)Builder.HttpContext.Request.Files;
            files2["photo"] = photoFile;

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            Builder.HttpContext.User = principal;

            Builder.InitializeController(Controller);

            valueProvider = new TestValueProvider();

            Controller.ValueProvider = valueProvider;
            
            ModelBinders.Binders[typeof(UserFilter)] = new UserFilterModelBinder { SiteService = this.SiteService };            

            FileRepositoryRegistry.AddRepository("Data", "C:\\Temp");
        }

        

        [Test]
        public void CreateUserActionTest()
        {
            var user = new User {UserType = UserService.GetUserType(UserType.PassiveCode)};

            user.Roles.Add(UserService.GetRole(Role.Passive));
            user.Organizations.Add(UserService.GetOrganization("org1"));
            user.UserName = "testX";
            user.FirstName = "Test";
            user.Password = "password";
            user.Email = "testXXX@test.com";

            var model = new UserFormViewModel
                            {
                                Item = user
                            };

            model.ConfirmPassword = model.Item.Password;

            using (Mocks.Record())
            {
                
            }

            using (Mocks.Playback())
            {
                var result = Controller.Save(model) as RedirectToRouteResult;

                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(Controller.TempData[MessageType.Success], Controller.Resource("Messages, NewOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void NewUserActionTest()
        {
            using (Mocks.Record())
            {
                
            }

            using (Mocks.Playback())
            {
                var result = Controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(UserFormViewModel)));
            }
        }

        [Test]
        public void EditUserActionTest()
        {
            var user = UserService.GetUser("test1");

            var model = new UserFormViewModel
                            {
                                Id = user.Id
                            };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = Controller.Edit(model) as ViewResult;

                Assert.IsNotNull(result);
                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(UserFormViewModel)));
                Assert.That((result.ViewData.Model as UserFormViewModel).Item.UserName, Is.EqualTo("test1"));
            }
        }

        [Test]
        public void UpdateUserActionTest()
        {
            var user = UserService.GetUser("test1");

            user.Roles.Clear();
            user.Organizations.Clear();
            user.UserGroups.Clear();

            user.Roles.Add(UserService.GetRole(Role.All));
            user.Organizations.Add(UserService.GetOrganization("org1"));
            user.UserGroups.Add(UserService.GetUserGroup("group1"));

            var model = new UserFormViewModel
                            {
                                Id = user.Id,
                                Item = user,
                            };

            model.Item.Password = "password";
            model.ConfirmPassword = model.Item.Password;

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = Controller.Save(model) as RedirectToRouteResult;

                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(Controller.TempData["success"], Controller.Resource("Messages, EditOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void DeleteUserTest()
        {
            var user = UserService.GetUser("test1");

            var model = new UserFormViewModel
                            {
                                Id = user.Id
                            };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = Controller.Delete(model) as ViewResult;

                Assert.That(result, Is.EqualTo(null));
            }
        }

        [Test]
        public void ShowUserActionTest()
        {
            var user = UserService.GetUser("test1");

            var model = new UserFormViewModel
            {
                Id = user.Id
            };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = Controller.Show(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(UserFormViewModel)));
                Assert.That((result.ViewData.Model as UserFormViewModel).Item.UserName, Is.EqualTo("test1"));
            }
        }

        [Test]
        public void ShowUserWithUserNameActionTest()
        {
            var model = new UserFormViewModel
            {
                Code = "test1"
            };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = Controller.Show(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(UserFormViewModel)));
                Assert.That((result.ViewData.Model as UserFormViewModel).Item.UserName, Is.EqualTo("test1"));
            }
        }

        [Test]
        public void ListUserActionTest()
        {
            var expected = UserService.GetUsers().ToList();

            expected = expected.Where(x => x.Enabled).ToList();

            using (Mocks.Record())
            {
                
            }

            using (Mocks.Playback())
            {
                var result = Controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(UserListViewModel)));
            }
        }

        [Test]
        public void CanExportUserListToCsv()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = Controller.List(new ListInfo { Format = ListFormat.Csv }) as CsvResult;

                Assert.IsNotNull(result);
                Assert.That(result, Is.TypeOf(typeof(CsvResult)));
            }
        }

        [Test]
        public void SearchUserWithResults()
        {
            //Datos para SearchUserWithResults
            valueProvider.Add("filterString", new ValueProviderResult("test2", "test2", new CultureInfo("es")));
            
            Controller.ValueProvider = valueProvider;

            var expected = UserService.GetUsers(false, "test2", null, null, null);

            using (Mocks.Record())
            {

                //Expect.Call(this.userfilterModelBinder.IsMatch(typeof (UserFilter))).Return(true);

                //Expect.Call(this.userfilterModelBinder.BindModel(null, null)).IgnoreArguments().Return(
                //    new UserFilter() {FilterString = "test2"});


            }

            using (Mocks.Playback())
            {
                
                var result = Controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(UserListViewModel)));
            }
        }

        [Test]
        public void MultipleDeleteTest()
        {
            // Datos para el test de MultipleDelete
            users = UserService.GetUsers(false, "test").ToList();

            valueProvider.Add("Ids_Check", new ValueProviderResult(new[] {users[0].Id.ToString(),users[2].Id.ToString()}, users[0].Id + "," + users[2].Id, new CultureInfo("es")));

            Controller.ValueProvider = valueProvider;

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = Controller.MultipleDelete() as RedirectToRouteResult;

                Assert.That(result, Is.Not.Null);
                Assert.That(UserService.GetUsers().Contains(users[0]), Is.False);
                Assert.That(UserService.GetUsers().Contains(users[2]), Is.False);
            }
        }

        [Test]
        public void MultipleEnableTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = Controller.MultipleEnable() as RedirectToRouteResult;

                Assert.That(result, Is.Not.Null);
                Assert.That(UserService.GetUsers(false).Contains(users[0]), Is.True);
            }
        }

        [Test]
        public void MultipleDisableTest()
        {
            // Datos para el test de MultipleDelete
            users = UserService.GetUsers(false, "test").ToList();            

            valueProvider.Add("Ids_Check", new ValueProviderResult(new []{users[0].Id.ToString(), users[2].Id.ToString()}, users[0].Id + "," + users[2].Id, new CultureInfo("es")));

            Controller.ValueProvider = valueProvider;

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = Controller.MultipleDisable() as RedirectToRouteResult;

                Assert.That(result, Is.Not.Null);
                Assert.That(UserService.GetUsers(true).Contains(users[0]), Is.True);
                Assert.That(UserService.GetUsers(true).Contains(users[2]), Is.True);
            }
        }

        [Test]
        public void SingleEnableAndDisableTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var user = UserService.GetUser("test1");

                var result = Controller.Enable(new UserFormViewModel { Id = user.Id });

                Assert.That(result, Is.Not.Null);
                Assert.That(user.Enabled, Is.False);
            }
        }

        [Test]
        public void ChangeUserType_ValidModel_ReturnsChangeUserTypeOK()
        {
            var empUserType = UserService.GetUserType("EMP");

            var user = UserService.GetUser("test1");

            var model = new UserFormViewModel { Id = user.Id, Item = new User { UserType = empUserType } };

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var result = Controller.ChangeUserType(model) as RedirectToRouteResult;

                Assert.IsNotNull(result);
                Assert.AreEqual(Controller.TempData[MessageType.Success], Controller.Resource("Messages, ChangeUserTypeOK"));

            }
        }

        [Test]
        public void ChangeUserType_SameType_ReturnsChangeUserTypeError()
        {
            var empUserType = UserService.GetUserType("CLI");

            var user = UserService.GetUser("test1");

            var model = new UserFormViewModel { Id = user.Id, Item = new User { UserType = empUserType } };

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var result = Controller.ChangeUserType(model) as ViewResult;

                Assert.IsNotNull(result);
                Assert.AreEqual(result.TempData[MessageType.Error], Controller.Resource("Messages, ChangeUserTypeError"));

            }
        }

        public override void RegisterLocalBinders()
        {
            //userfilterModelBinder = Mocks.DynamicMock<IFilteredModelBinder>();

            //Container.Kernel.Register(
            //    Component.For(typeof(IFilteredModelBinder)).Named("UserFilterModelBinder").Instance(
            //        userfilterModelBinder));
        }
    }
}
