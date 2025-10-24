namespace Adapting.Network.Tests.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Tasks;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Castle.MicroKernel.Registration;
    using Common.Culture;
    using Models.Membership;
    using Network.Controllers;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class RolesControllerFixture : NetworkBaseControllerFixture
    {
        private RolesController controller;

        [SetUp]
        public void SetupFixture()
        {
            Container.Register(Component.For<RolesController>());
            
            var urlHelper = WebTestHelpers.CreateUrlHelper(new ViewDataDictionary());
            
            controller = Container.Resolve<RolesController>();
            
            controller.Url = urlHelper;

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            Builder.HttpContext.User = principal;

            Builder.InitializeController(controller);

            controller.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void CreateRoleActionTest()
        {
            var userType = new UserType {Code = "CLI", Name = new CultureString("es","Cliente")};
            var role = new Role {Name = "Role test", Code = "test01", UserTypes = new List<UserType> {userType}};
            
            var model = new RoleFormViewModel
            {
                Item = role
            };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Save(model) as RedirectToRouteResult;

                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(controller.TempData["success"], controller.Resource("Messages, NewOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void NewRoleActionTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(RoleFormViewModel)));
            }
        }

        [Test]
        public void EditRoleActionTest()
        {
            var model = new RoleFormViewModel
            {
                Id = new Guid("CFA1E787-E581-4035-A91E-CA30E9E1B85F")
            };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Edit(model) as ViewResult;

                Assert.IsNotNull(result);
                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(RoleFormViewModel)));
                Assert.That((result.ViewData.Model as RoleFormViewModel).Item.Code, Is.EqualTo(Role.All));
            }
        }

        [Test]
        public void UpdateRoleActionTest()
        {
            var role = UserService.GetRole(Role.All);

            var model = new RoleFormViewModel
                            {
                                Id = role.Id,                                
                                Item = role
                            };

            using (Mocks.Record())
            {
               
            }

            using (Mocks.Playback())
            {
                var result = controller.Save(model);

                Assert.IsNotNull(result, "Resultado esperado");
                Assert.AreEqual(controller.TempData["success"], controller.Resource("Messages, EditOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void DeleteRoleTest()
        {
            var model = new RoleFormViewModel
                            {
                                Id = new Guid("CFA1E787-E581-4035-A91E-CA30E9E1B85F")
                            };

            using (Mocks.Record())
            {
                Expect.Call(TaskService.FindAllTasks()).Return(new List<Task>().AsQueryable());
            }

            using (Mocks.Playback())
            {
                var result = controller.Delete(model) as ViewResult;

                Assert.That(result, Is.EqualTo(null));
            }
        }

        [Test]
        public void ShowRoleActionTest()
        {
   
            var model = new RoleFormViewModel
                            {
                                Id = new Guid("CFA1E787-E581-4035-A91E-CA30E9E1B85F")
                            };

            using (Mocks.Record())
            {
                
            }

            using (Mocks.Playback())
            {
                var result = controller.Show(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(RoleFormViewModel)));
                Assert.That((result.ViewData.Model as RoleFormViewModel).Item.Code, Is.EqualTo(Role.All));
            }
        }

        [Test]
        public void ListRoleActionTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(RoleListViewModel)));
            }
        }
    }
}
