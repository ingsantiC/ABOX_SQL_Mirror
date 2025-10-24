namespace Adapting.Document.Tests.Controllers
{
    using System;
    using System.Linq;
    using System.Security.Principal;
    using System.Threading;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Adapting.Core.Workflow;
    using Adapting.Document.Controllers;
    using Adapting.Document.Domain;
    using Adapting.Document.Models;
    using Castle.MicroKernel.Registration;
    using NUnit.Framework;
    using Rhino.Mocks;
    using System.Web.Routing;

    [TestFixture]
    public class FolderTypeControllerFixture : DocumentBaseControllerFixture
    {
        private FolderTypesController controller;

        private IWorkflowService WorkflowService { get; set; }

        [SetUp]
        public void CaseFolderTypeControllerFixtureSetup()
        {
            WorkflowService = Mocks.DynamicMock<IWorkflowService>();
            
            Container.Kernel.Register(Component.For<IWorkflowService>().Instance(this.WorkflowService));
            
            Container.Register(Component.For<FolderTypesController>());

            controller = Container.Resolve<FolderTypesController>();

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            Builder.HttpContext.User = principal;

            Builder.InitializeController(controller);

            controller.Url = new UrlHelper(new RequestContext(controller.HttpContext, new RouteData()), new RouteCollection());

            controller.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void NewFolderTypeActionTest()
        {
            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.FindAllWorkflows()).IgnoreArguments().Return(new System.Collections.Generic.List<Workflow>());
            }

            using (Mocks.Playback())
            {
                var result = controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(FolderTypeFormViewModel)));
            }
        }

        [Test]
        public void EditFolderTypeActionTest()
        {
            var model = new FolderTypeFormViewModel
            {
                Id = Guid.NewGuid()
            };

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.FindAllWorkflows()).IgnoreArguments().Return(new System.Collections.Generic.List<Workflow>());
            }

            using (Mocks.Playback())
            {
                var result = controller.Edit(model) as ViewResult;

                Assert.IsNotNull(result);
                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(FolderTypeFormViewModel)));
                Assert.That((result.ViewData.Model as FolderTypeFormViewModel).Item.Name.ToString(Thread.CurrentThread.CurrentCulture.Name), Is.EqualTo("tipo carpeta 1"));
            }
        }

        [Test]
        public void SaveFolderTypeActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new FolderTypeFormViewModel
            {
                Id = guid,
                Item = DocumentService.GetFolderType(guid)
            };

            using (Mocks.Record())
            {
                
            }

            using (Mocks.Playback())
            {
                var result = controller.Save(model) as RedirectToRouteResult;

                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(controller.TempData["success"], controller.Resource("Messages, EditOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void DeleteFolderTypeTest()
        {
            var guid = Guid.NewGuid();
            var model = new FolderTypeFormViewModel
            {
                Id = guid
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
        public void ShowFolderTypeActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new FolderTypeFormViewModel
            {
                Id = guid
            };

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.FindAllWorkflows()).IgnoreArguments().Return(new System.Collections.Generic.List<Workflow>());
            }

            using (Mocks.Playback())
            {
                var result = controller.Show(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(FolderTypeFormViewModel)));
                Assert.That((result.ViewData.Model as FolderTypeFormViewModel).Item.Name.ToString(Thread.CurrentThread.CurrentCulture.Name), Is.EqualTo("tipo carpeta 1"));
            }
        }

        [Test]
        public void ListFolderTypesActionTest()
        {
            var rootFolderType = DocumentService.GetFolderType(FolderType.RootCode);

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var result = controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(FolderTypeListViewModel)));
                Assert.That((result.ViewData.Model as FolderTypeListViewModel).Items.ToList(), Is.EqualTo(DocumentService.FindAllFolderTypes().ToList()));
            }
        }
    }
}
