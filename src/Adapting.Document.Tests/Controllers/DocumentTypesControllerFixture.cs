namespace Adapting.Document.Tests.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Threading;
    using System.Web.Mvc;
    using Castle.MicroKernel.Registration;
    using Common.Providers;
    using Core.Membership;
    using Core.Template;
    using Core.TestHelpers.Web;
    using Document.Controllers;
    using Core.Contents;
    using Core.TestHelpers.Services;
    using Core.Web.ActionResults;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Workflow;
    using Document.Domain;
    using Models;
    using NUnit.Framework;
    using Rhino.Mocks;
    using System.Web.Routing;

    [TestFixture]
    public class DocumentTypesControllerFixture : DocumentBaseControllerFixture
    {
        private DocumentTypesController Controller;

        public IDocumentSettings DocumentSettings { get; set; }

        private IWorkflowService WorkflowService { get; set; }
        private ITemplateService TemplateService { get; set; }

        [SetUp]
        public void DocumentTypeControllerFixtureSetup()
        {
            RepositoryService = new TestRepositoryService();

            Container.Kernel.Register(Component.For<IRepositoryService>().Instance(RepositoryService));

            DocumentSettings = Mocks.StrictMock<IDocumentSettings>();

            Container.Kernel.Register(Component.For<IDocumentSettings>().Instance(this.DocumentSettings));

            WorkflowService = new TestWorkflowService();

            Container.Kernel.Register(Component.For<IWorkflowService>().Instance(WorkflowService));

            TemplateService = Mocks.DynamicMock<ITemplateService>();
            Container.Kernel.Register(Component.For<ITemplateService>().Instance(TemplateService));

            Container.Register(Component.For<DocumentTypesController>());

            FileRepositoryRegistry.AddRepository("Data", string.Empty);

            //SetupResult
            //    .For(ConfigurationServiceMock.GetConfigurationEntry(string.Empty, string.Empty))
            //    .IgnoreArguments()
            //    .Return(new ConfigurationEntry() { Value = "1" });

            //// Para que no falle al obtener el DocumentTypesController
            //Mocks.Replay(ConfigurationServiceMock);

            Controller = Container.Resolve<DocumentTypesController>();

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            Builder.HttpContext.User = principal;

            Builder.InitializeController(Controller);

            Controller.Url = new UrlHelper(new RequestContext(Controller.HttpContext, new RouteData()), new RouteCollection());

            Controller.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void NewDocumentTypeActionTest()
        {
            using (Mocks.Record())
            {
                Expect.Call(TemplateService.FindAllTemplatesByEntityAndType(TemplateEntity.Document, TemplateType.List))
                    .IgnoreArguments().Return(new List<Template>());
            }

            using (Mocks.Playback())
            {
                var result = Controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(DocumentTypeFormViewModel)));
            }
        }

        [Test]
        public void EditDocumentTypeActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new DocumentTypeFormViewModel
            {
                Id = guid
            };

            using (Mocks.Record())
            {
                Expect.Call(TemplateService.FindAllTemplatesByEntityAndType(TemplateEntity.Document, TemplateType.List))
                    .IgnoreArguments().Return(new List<Template>());
            }

            using (Mocks.Playback())
            {
                var result = Controller.Edit(model) as ViewResult;

                Assert.IsNotNull(result);
                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(DocumentTypeFormViewModel)));
                Assert.That((result.ViewData.Model as DocumentTypeFormViewModel).Item.Name.ToString(Thread.CurrentThread.CurrentCulture.Name), Is.EqualTo("Document Type 1"));
            }
        }

        [Test]
        public void SaveDocumentTypeActionTest()
        {
            var guid = Guid.NewGuid();
            
            var model = new DocumentTypeFormViewModel
            {
                Id = guid,
                Item = DocumentService.GetDocumentType(Guid.Empty)
                
            };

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
        public void DeleteDocumentTypeTest()
        {
            var model = new DocumentTypeFormViewModel
            {
                Id = Guid.NewGuid()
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
        public void ShowDocumentTypeActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new DocumentTypeFormViewModel
            {
                Id = guid
            };

            using (Mocks.Record())
            {
                Expect.Call(TemplateService.FindAllTemplatesByEntityAndType(TemplateEntity.Document, TemplateType.List)).IgnoreArguments().Return(new List<Template>());
                Expect.Call(DocumentSettings.HasDocumentWorkflow).IgnoreArguments().Return(false);
            }

            using (Mocks.Playback())
            {
                var result = Controller.Show(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(DocumentTypeFormViewModel)));
                Assert.That((result.ViewData.Model as DocumentTypeFormViewModel).Item.Name.ToString(Thread.CurrentThread.CurrentCulture.Name), Is.EqualTo("Document Type 1"));
            }
        }

        [Test]
        public void ListDocumentTypeActionTest()
        {
            var rootDocumentType = DocumentService.GetDocumentType(DocumentType.RootCode);

            using (Mocks.Record())
            {
                Expect.Call(DocumentSettings.OrderDocumentTypesByName).IgnoreArguments().Return(true);
            }

            using (Mocks.Playback())
            {
                var result = Controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(DocumentTypeListViewModel)));
                Assert.That((result.ViewData.Model as DocumentTypeListViewModel).Items.ToList(), Is.EqualTo(DocumentService.FindAllDocumentTypes().Except(new[] { rootDocumentType })));
            }
        }

        [Test]
        public void CanExportDocumentTypeListToCsv()
        {
            using (Mocks.Record())
            {
                Expect.Call(DocumentSettings.OrderDocumentTypesByName).IgnoreArguments().Return(true);
            }

            using (Mocks.Playback())
            {
                var result = Controller.List(new ListInfo { Format = ListFormat.Csv }) as CsvResult;

                Assert.IsNotNull(result);
                Assert.That(result, Is.TypeOf(typeof(CsvResult)));
            }
        }
    }
}
