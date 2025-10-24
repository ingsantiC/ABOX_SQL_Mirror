namespace Adapting.Network.Tests.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Castle.MicroKernel.Registration;
    using Network.Web.Controllers;
    using Network.Web.Models.Membership;
    using NUnit.Framework;

    [TestFixture]
    public class UserGroupsControllerFixture : NetworkBaseControllerFixture
    {
        private UserGroupsController controller;

        [SetUp]
        public void SetupFixture()
        {
            Container.Register(Component.For<UserGroupsController>());

            controller = Container.Resolve<UserGroupsController>();

            Builder.InitializeController(controller);

            controller.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void CreateActionTest()
        {
            var userGroup = this.UserService.GetUserGroup("userGroup1");
            userGroup.Code = "newGroup";

            var model = new UserGroupFormViewModel()
                            {
                                Id = Guid.Empty,
                                Item = userGroup
                            };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Save(model);

                Assert.IsNotNull(result, "Resultado esperado");
                Assert.AreEqual(controller.TempData["success"], controller.Resource("Messages, NewOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void NewActionTest()
        {
            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(UserGroupFormViewModel)));
            }
        }

        [Test]
        public void EditActionTest()
        {
            var model = new UserGroupFormViewModel()
                            {
                                Id = Guid.NewGuid()
                            };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Edit(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(UserGroupFormViewModel)));                
            }
        }

        [Test]
        public void UpdateActionTest()
        {
            UserGroup userGroup = UserService.GetUserGroup("group1");

            var model = new UserGroupFormViewModel()
                            {
                                Id = Guid.NewGuid(),
                                Item = userGroup
                            };
            
            using (Mocks.Record())
            {
                //Expect.Call(userGroupRepository.FindAll()).IgnoreArguments().Return(null);
            }

            using (Mocks.Playback())
            {
                var result = controller.Save(model);

                Assert.IsNotNull(result, "Resultado esperado");
                Assert.AreEqual(controller.TempData["success"], controller.Resource("Messages, EditOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void DeleteUserGroupTest()
        {
            var model = new UserGroupFormViewModel()
            {
                Id = Guid.NewGuid(),
            };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Delete(model) as ViewResult;

                Assert.That(result, Is.EqualTo(null));                
            }
        }        

        [Test]
        public void ShowActionTest()
        {
            var model = new UserGroupFormViewModel()
            {
                Id = Guid.NewGuid(),
            };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.Show(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(UserGroupFormViewModel)));
            }
        }

        [Test]
        public void ListActionTest()
        {
            IList<UserGroup> expected = UserService.FindAllUserGroups();

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = controller.List(new ListInfo() { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(UserGroupListViewModel)));
                Assert.That(((UserGroupListViewModel)result.ViewData.Model).Items, Is.EqualTo(expected));
            }
        }
    }
}
