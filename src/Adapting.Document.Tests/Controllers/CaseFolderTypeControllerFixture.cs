using System.Web.Routing;

namespace Adapting.Document.Tests.Controllers
{
    using System;
    using System.Linq;
    using System.Security.Principal;
    using System.Threading;
    using System.Web.Mvc;
    using Castle.MicroKernel.Registration;
    using Core.Membership;
    using Core.TestHelpers.Services;
    using Core.TestHelpers.Web;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Workflow;
    using Document.Controllers;
    using Document.Domain;
    using Models;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class CaseFolderTypeControllerFixture : DocumentBaseControllerFixture
    {
        private CaseFolderTypesController controller;

        public IDocumentSettings DocumentSettings { get; set; }

        private IWorkflowService WorkflowService { get; set; }
            
        [SetUp]
        public void CaseFolderTypeControllerFixtureSetup()
        {                        
            WorkflowService = new TestWorkflowService();

            Container.Kernel.Register(Component.For<IWorkflowService>().Instance(this.WorkflowService));

            DocumentSettings = Mocks.StrictMock<IDocumentSettings>();

            Container.Kernel.Register(Component.For<IDocumentSettings>().Instance(this.DocumentSettings));

            Container.Register(Component.For<CaseFolderTypesController>());

            controller = Container.Resolve<CaseFolderTypesController>();

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            Builder.HttpContext.User = principal;

            Builder.InitializeController(controller);

            controller.Url = new UrlHelper(new RequestContext(controller.HttpContext, new RouteData()), new RouteCollection());

            controller.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void NewCaseFolderTypeActionTest()
        {
            using (Mocks.Record())
            {
                //Expect.Call()
            }

            using (Mocks.Playback())
            {
                var result = controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(CaseFolderTypeFormViewModel)));
            }
        }

        [Test]
        public void EditCaseFolderTypeActionTest()
        {
            var model = new CaseFolderTypeFormViewModel
                            {
                                Id = Guid.NewGuid()
                            };

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var result = controller.Edit(model) as ViewResult;

                Assert.IsNotNull(result);
                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(CaseFolderTypeFormViewModel)));
                Assert.That((result.ViewData.Model as CaseFolderTypeFormViewModel).Item.Name.ToString(Thread.CurrentThread.CurrentCulture.Name), Is.EqualTo("tipo expediente 1"));
            }
        }

        [Test]
        public void SaveCaseFolderTypeActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new CaseFolderTypeFormViewModel
            {
                Id = guid,
                Item = DocumentService.GetCaseFolderType(guid)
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
        public void DeleteCaseFolderTypeTest()
        {
            var guid = Guid.NewGuid();
            var model = new CaseFolderTypeFormViewModel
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
        public void ShowCaseFolderTypeActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new CaseFolderTypeFormViewModel
            {
                Id = guid
            };

            using (Mocks.Record())
            {
                Expect.Call(DocumentSettings.HasCaseFolderWorkflow).IgnoreArguments().Return(false);
            }

            using (Mocks.Playback())
            {
                var result = controller.Show(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(CaseFolderTypeFormViewModel)));
                Assert.That((result.ViewData.Model as CaseFolderTypeFormViewModel).Item.Name.ToString(Thread.CurrentThread.CurrentCulture.Name), Is.EqualTo("tipo expediente 1"));
            }
        }

        [Test]
        public void ListCaseFolderTypesActionTest()
        {
            var rootCaseFolderType = DocumentService.GetCaseFolderType(CaseFolderType.RootCode);

            using (Mocks.Record())
            {
                Expect.Call(DocumentSettings.OrderDocumentTypesByName).IgnoreArguments().Return(true);
            }

            using (Mocks.Playback())
            {
                var result = controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(CaseFolderTypeListViewModel)));
                Assert.That((result.ViewData.Model as CaseFolderTypeListViewModel).Items.ToList(), Is.EqualTo(DocumentService.FindAllCaseFolderTypes().Except(new[] { rootCaseFolderType })));
            }
        }
    }
}
