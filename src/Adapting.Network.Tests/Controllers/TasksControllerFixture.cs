namespace Adapting.Network.Tests.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Tasks;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Adapting.Core.Web.Models.Tasks;
    using Castle.MicroKernel.Registration;
    using Common.Culture;
    using Common.Util;
    using Network.Controllers;
    using NUnit.Framework;
    using Rhino.Mocks;
    using System.Security.Principal;

    [TestFixture]
    public class TasksControllerFixture : NetworkBaseControllerFixture
    {
        private TasksController controller;
        private IPrincipal _principal;

        [SetUp]
        public void SetupFixture()
        {
            _principal = new GenericPrincipal(new GenericIdentity("test1"), new[] { Role.Partner, Role.Registered });
            Builder.HttpContext.User = _principal;

            Container.Register(Component.For<TasksController>());

            var urlHelper = WebTestHelpers.CreateUrlHelper(new ViewDataDictionary());

            controller = Container.Resolve<TasksController>();

            controller.Url = urlHelper;

            Builder.InitializeController(controller);

            controller.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void CreateTaskActionTest()
        {
            var task = new Task
                {
                    Name = new CultureString("es-ES", "Task test"),
                    Roles = new List<Role> { new Role { Code = Role.All } },
                    Description = new CultureString("tarea test")
                };

            var model = new TaskFormViewModel
            {
                Item = task
            };

            using (Mocks.Record())
            {
                Expect.Call(TaskService.SaveTask(model.Item)).IgnoreArguments().Return(task);                
            }

            using (Mocks.Playback())
            {
                var result = controller.Save(model) as RedirectToRouteResult;

                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(controller.TempData[MessageType.Success], controller.Resource("Messages, NewOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void NewTaskActionTest()
        {
            using (Mocks.Record())
            {
                Expect.Call(TaskService.FindAllCategories()).Return(new List<TaskCategory>().AsQueryable());
            }

            using (Mocks.Playback())
            {
                var result = controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(TaskFormViewModel)));
            }
        }

        [Test]
        public void EditTaskActionTest()
        {
            var model = new TaskFormViewModel
            {
                Id = Guid.NewGuid()
            };

            var task = new Task
                           {
                               Name = new CultureString("Task1"),
                               Description = new CultureString("test task"),
                               Roles = new List<Role>() { new Role() { Code = Role.All } }
                           };

            using (Mocks.Record())
            {
                Expect.Call(TaskService.GetTask(model.Id)).IgnoreArguments().Return(task);
                Expect.Call(TaskService.FindAllCategories()).Return(new List<TaskCategory>().AsQueryable());
            }

            using (Mocks.Playback())
            {
                var result = controller.Edit(model) as ViewResult;

                Assert.IsNotNull(result);
                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(TaskFormViewModel)));               
            }
        }

        [Test]
        public void DeleteTaskTest()
        {
            var model = new TaskFormViewModel
            {
                Id = Guid.NewGuid()
            };

            var task = new Task
            {
                Name = new CultureString("Task1"),
                Description = new CultureString("test task"),
                Roles = new List<Role>() { new Role() { Code = Role.All } }
            };

            using (Mocks.Record())
            {
                Expect.Call(TaskService.GetTask(model.Id)).IgnoreArguments().Return(task);
                Expect.Call(() => TaskService.DeleteTask(model.Item)).IgnoreArguments();
            }

            using (Mocks.Playback())
            {
                var result = controller.Delete(model) as ViewResult;

                Assert.That(result, Is.EqualTo(null));
            }
        }

        [Test]
        public void ShowTaskActionTest()
        {

            var model = new TaskFormViewModel
            {
                Id = Guid.NewGuid()
            };

            var task = new Task
            {
                Name = new CultureString("es-ES", "Task1"),
                Description = new CultureString("es-ES", "test task"),
                Roles = new List<Role>() { new Role() { Code = Role.All } }
            };

            using (Mocks.Record())
            {
                Expect.Call(TaskService.GetTask(model.Id)).IgnoreArguments().Return(task);
                Expect.Call(TaskService.HasPermissionToViewTask(task, _principal)).IgnoreArguments().Return(true).Repeat.Times(2);
                Expect.Call(TaskService.FindAllCategories()).Return(new List<TaskCategory>().AsQueryable());
            }

            using (Mocks.Playback())
            {
                var result = controller.Show(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(TaskFormViewModel)));
            }
        }

        [Test]
        public void ListTaskActionTest()
        {
            using (Mocks.Record())
            {
                Expect.Call(TaskService.GetTasks(new User())).IgnoreArguments().Return(new List<Task>().AsQueryable());
                Expect.Call(TaskService.FindAllCategories()).Return(new List<TaskCategory>().AsQueryable());
            }

            using (Mocks.Playback())
            {
                var result = controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(TasksListViewModel)));
            }
        }

        [Test]
        public void NotifyTaskActionTest()
        {
            var model = new TaskFormViewModel
            {
                Id = Guid.NewGuid()
            };

            var task = new Task
            {
                Name = new CultureString("es-ES", "Task1"),
                Description = new CultureString("es-ES", "test task"),
                Roles = new List<Role>() { new Role() { Code = Role.Admin } }
            };

            var notificationResult = new TaskNotificationsResult()
                {
                    Message = "Ok",
                    NotificationResults =
                        new List<TaskNotificationResult>()
                            {
                                new TaskNotificationResult()
                                    {
                                        IsSuccess = true,
                                        Message = "Notificación enviada",
                                        Recipient = "c.millan@adapting.com"
                                    }
                            }
                };

            using (Mocks.Record())
            {
                Expect.Call(TaskService.GetTask(model.Id)).IgnoreArguments().Return(task);
                Expect.Call(TaskService.SendTaskNotifications("Notificando...", (new List<Task>(){ task }).AsQueryable())).IgnoreArguments().Return(notificationResult);   
            }

            using (Mocks.Playback())
            {
               controller.NotifyTask(model);                
            }
        }
    }
}
