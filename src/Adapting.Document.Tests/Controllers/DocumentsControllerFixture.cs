using System.Web.Routing;
using Adapting.Core.Workflow.Actions;
using Adapting.Document.Domain;
using Adapting.Document.Tests.Workflow.Guards;

namespace Adapting.Document.Tests.Controllers
{
    using System;
    using System.Linq;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Adapting.Common.Data;
    using Adapting.Common.Interfaces;
    using Adapting.Common.Messaging;
    using Adapting.Core.Application;
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Adapting.Core.Template;
    using Adapting.Core.TestHelpers.Services;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.ActionResults;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Adapting.Core.Web.Settings;
    using Adapting.Core.Workflow;
    using Adapting.Document.Controllers;
    using Adapting.Document.Models;
    using Adapting.Network.Services;

    using Castle.MicroKernel.Registration;
    using Core.Portal;
    using NUnit.Framework;

    using Rhino.Mocks;

    public class DocumentsControllerFixture : DocumentBaseControllerFixture
    {
        private DocumentsController DocumentController;

        protected IAuditService AuditServiceMock { get; set; }

        protected WorkflowService WorkflowService { get; set; }

        protected ITemplateService TemplateService { get; set; }

        private IContentService ContentService { get; set; }

        private IRepository<WorkflowLog> WorkflowLogRepository { get; set; }

        private IRepository<Workflow> WorkflowRepository { get; set; }

        private IDocumentSettings DocumentSettings { get; set; }
        
        private ICoreSettings CoreSettings { get; set; }

        private IMessagingService messagingService { get; set; }

        private IAuthenticationService AuthenticationService { get; set; }

        private ISiteService SiteService { get; set; }

        private IUserService UserService { get; set; }

        private ISessionContainer sessionContainer { get; set; }

        private IPersistentUtil PersistentUtil;

        [SetUp]
        public void DocumentControllerFixtureSetup()
        {
            DocumentSettings = Mocks.StrictMock<IDocumentSettings>();

            Container.Kernel.Register(Component.For<IDocumentSettings>().Instance(this.DocumentSettings));

            CoreSettings = Mocks.StrictMock<ICoreSettings>();

            Container.Kernel.Register(Component.For<ICoreSettings>().Instance(this.CoreSettings));

            PersistentUtil = Mocks.DynamicMock<IPersistentUtil>();

            Container.Kernel.Register(Component.For<IPersistentUtil>().Instance(PersistentUtil));

            RepositoryService = new TestRepositoryService();

            WorkflowLogRepository = Mocks.DynamicMock<IRepository<WorkflowLog>>();

            WorkflowRepository = Mocks.DynamicMock<IRepository<Workflow>>();

            messagingService = Mocks.DynamicMock<IMessagingService>();

            WorkflowService = new WorkflowService(
                RepositoryService, WorkflowLogRepository, WorkflowRepository, null, null, null, null)
                {
                    PersistentUtil = PersistentUtil 
                };

            TemplateService = Mocks.DynamicMock<ITemplateService>();

            ContentService = Mocks.DynamicMock<IContentService>();

            AuthenticationService = Mocks.DynamicMock<IAuthenticationService>();

            SiteService = Mocks.DynamicMock<ISiteService>();

            UserService = Mocks.DynamicMock<IUserService>();

            Container.Kernel.Register(Component.For<IWorkflowService>().Instance(this.WorkflowService));

            Container.Kernel.Register(Component.For<IRepositoryService>().Instance(this.RepositoryService));

            Container.Kernel.Register(Component.For<IMessagingService>().Instance(this.messagingService));

            Container.Kernel.Register(Component.For<IUserService>().Instance(this.UserService));

            Container.Kernel.Register(Component.For<ITemplateService>().Instance(this.TemplateService));

            Container.Kernel.Register(Component.For<IAuthenticationService>().Instance(this.AuthenticationService));

            Container.Kernel.Register(Component.For<IContentService>().Instance(this.ContentService));

            Container.Kernel.Register(Component.For<ISiteService>().Instance(this.SiteService));

            Container.Kernel.Register(Component.For(typeof(IWorkflowAction)).ImplementedBy(typeof(TestTrueGuard)).Named("TestTrueGuard"));

            sessionContainer = Mocks.DynamicMock<ISessionContainer>();

            Container.Kernel.Register(Component.For<ISessionContainer>().Instance(this.sessionContainer));

            Container.Register(Component.For<DocumentsController>());

            DocumentController = Container.Resolve<DocumentsController>();

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            Builder.HttpContext.User = principal;

            Builder.InitializeController(DocumentController);

            DocumentController.Url = new UrlHelper(new RequestContext(DocumentController.HttpContext, new RouteData()), new RouteCollection());

            DocumentController.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void NewDocumentActionTest()
        {
            using (Mocks.Record())
            {
                Expect.Call(CoreSettings.Culture).IgnoreArguments().Return("es-ES");
            }

            using (Mocks.Playback())
            {
                var result = DocumentController.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(DocumentFormViewModel)));
            }
        }

        [Test]
        public void EditDocumentActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new DocumentFormViewModel
            {
                Id = guid
            };

            using (Mocks.Record())
            {
                Expect.Call(CoreSettings.Culture).IgnoreArguments().Return("es-ES");
                Expect.Call(DocumentSettings.HasRelations).IgnoreArguments().Return(false);
                Expect.Call(DocumentSettings.HasVersions).IgnoreArguments().Return(false);
                Expect.Call(DocumentSettings.HasTasks).Return(false).Repeat.Times(1);
                Expect.Call(DocumentSettings.HasDocumentWorkflow).IgnoreArguments().Return(true).Repeat.Times(3);
            }

            using (Mocks.Playback())
            {
                var result = DocumentController.Edit(model) as ViewResult;

                Assert.IsNotNull(result);
                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(DocumentFormViewModel)));
                Assert.That((result.ViewData.Model as DocumentFormViewModel).Item.Title.SingleString, Is.EqualTo("Documento 1"));
            }
        }

        [Test]
        public void SaveDocumentActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new DocumentFormViewModel
            {
                Id = guid,
                Item = DocumentService.GetDocument(Guid.Empty)
            };

            using (Mocks.Record())
            {
                Expect.Call(DocumentSettings.HasRecords).Return(false);
            }

            using (Mocks.Playback())
            {
                var result = DocumentController.Save(model) as RedirectToRouteResult;

                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(DocumentController.TempData["success"], DocumentController.Resource("Messages, EditOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void DeleteDocumentTest()
        {
            var model = new DocumentFormViewModel
            {
                Id = Guid.NewGuid()
            };

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var result = DocumentController.Delete(model) as ViewResult;

                Assert.That(result, Is.EqualTo(null));
            }
        }

        [Test]
        public void ShowDocumentActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new DocumentFormViewModel
            {
                Id = guid
            };

            using (Mocks.Record())
            {
                Expect.Call(DocumentSettings.HasTasks).IgnoreArguments().Return(false);
                Expect.Call(DocumentSettings.HasRelations).IgnoreArguments().Return(false);
                Expect.Call(DocumentSettings.HasVersions).IgnoreArguments().Return(false);
                Expect.Call(DocumentSettings.ShowDocumentRenderViewFormOptions).IgnoreArguments().Return(true);
                Expect.Call(DocumentSettings.HasDocumentWorkflow).IgnoreArguments().Return(true).Repeat.Times(3);                
                Expect.Call(DocumentSettings.HasRecords).IgnoreArguments().Return(false);
                Expect.Call(CoreSettings.Culture).IgnoreArguments().Return("es-ES");
            }

            using (Mocks.Playback())
            {
                var result = DocumentController.Show(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(DocumentFormViewModel)));
                Assert.That((result.ViewData.Model as DocumentFormViewModel).Item.Title.SingleString, Is.EqualTo("Documento 1"));
            }
        }

        [Test]
        public void ListDocumentActionTest()
        {
            using (Mocks.Record())
            {
                Expect.Call(DocumentSettings.ShowDocumentRenderViewFormOptions).IgnoreArguments().Return(false);
            }

            using (Mocks.Playback())
            {
                var result = DocumentController.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(DocumentListViewModel)));
            }
        }

        [Test]
        public void CopyDocumentsTest()
        {
            var currentfolder = DocumentService.GetFolder("1.1.1.2.2");

            var model = new DocumentListViewModel
            {
                Items = currentfolder.Documents,
                DestinationFolder = DocumentService.GetFolder("1.1.1.2.1")
            };

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var result = DocumentController.CopyTo(model) as RedirectToRouteResult;

                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(DocumentController.TempData["success"], DocumentController.Resource("Messages, CopyOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void MoveDocumentTest()
        {
            var folder = DocumentService.GetFolder("1.1.1.2.2");
            var Numdocuments = folder.Documents.Count;

            var model = new DocumentListViewModel
            {
                Items = folder.Documents,
                DestinationFolder = DocumentService.GetFolder("1.1.1.2.1"),
                CurrentFolder = folder
            };

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var result = DocumentController.MoveTo(model) as RedirectToRouteResult;
                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(DocumentController.TempData["success"], DocumentController.Resource("Messages, MoveOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void MoveDocumentToLinkHolderTest()
        {
            var casefolder = DocumentService.GetCaseFolder("exp 02");
            //var holder = casefolder != null && casefolder.CaseFolderHolders != null ? casefolder.CaseFolderHolders.FirstOrDefault() : null;

            var model = new DocumentListViewModel
            {
                DocumentToLink = DocumentService.GetDocument(Guid.Empty),
                Holder = true,
                CaseFolderId = casefolder.Id,
                CurrentFolder = casefolder
            };

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var result = DocumentController.MoveToLinkHolder(model) as RedirectToRouteResult;
                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(DocumentController.TempData["success"], DocumentController.Resource("Messages, MoveOK"), "Mensaje esperado");

            }
        }

        [Test]
        public void CanExportDocumentListToCsv()
        {
            using (Mocks.Record())
            {
                Expect.Call(() => ContentService.BeforeShowListDropDownActionsEvent(typeof(Document.Domain.Document), new EventArgs())).IgnoreArguments();
                Expect.Call(DocumentSettings.ShowDocumentRenderViewFormOptions).IgnoreArguments().Return(false);
            }

            using (Mocks.Playback())
            {
                var result = DocumentController.List(new ListInfo { Format = ListFormat.Csv }) as CsvResult;

                Assert.IsNotNull(result);
                Assert.That(result, Is.TypeOf(typeof(CsvResult)));
            }
        }



    }


}
