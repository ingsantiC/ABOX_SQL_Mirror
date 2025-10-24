using System.Web.Routing;
using Adapting.Network.Services;

namespace Adapting.Document.Tests.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Castle.MicroKernel.Registration;
    using Core.TestHelpers.Web;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Core.Web.Models;
    using Document.Controllers;
    using Common.Culture;
    using Common.Data;
    using Core.Application;
    using Core.Contents;
    using Core.Membership;
    using Core.TestHelpers.Services;
    using Core.Workflow;
    using Document.Domain;
    using Document.Services;
    using Models;
    using MvcContrib.Pagination;
    using NHibernate;
    using NHibernate.Criterion.Lambda;
    using NUnit.Framework;
    using Rhino.Mocks;
    using Adapting.Common.Util;

    [SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1600:ElementsMustBeDocumented", Justification = "Es una clase de test")]
    [TestFixture]
    public class CaseFolderControllerFixture : DocumentBaseControllerFixture
    {
        private CaseFoldersController controller;

        protected IWorkflowService WorkflowService { get; set; }
         
        private IRepository<WorkflowLog> WorkflowLogRepository { get; set; }

        private IRepository<Workflow> WorkflowRepository { get; set; }

        private IContentService ContentService { get; set; }
 
        private IDocumentSettings DocumentSettings { get; set; }

        private IQueryOver<CaseFolder, CaseFolder> caseFolderQuery;
        private IQueryOverOrderBuilder<CaseFolder, CaseFolder> orderedCaseFolderQuery;
  
        private IPagination<CaseFolder> pageCaseFolders;

        private IFolderService folderService;
        private IUserService userService;


        [SetUp]
        public void CaseFolderControllerFixtureSetup()
        {
            DocumentSettings = Mocks.StrictMock<IDocumentSettings>();

            Container.Kernel.Register(Component.For<IDocumentSettings>().Instance(this.DocumentSettings));

            RepositoryService = new TestRepositoryService();

            WorkflowLogRepository = Mocks.DynamicMock<IRepository<WorkflowLog>>();

            WorkflowRepository = Mocks.DynamicMock<IRepository<Workflow>>();

            // WorkflowService = new WorkflowService(RepositoryService, WorkflowLogRepository, WorkflowRepository, null, null, null, null);
            WorkflowService = Mocks.DynamicMock<IWorkflowService>();

            folderService = Mocks.DynamicMock<IFolderService>();
            userService = Mocks.DynamicMock<IUserService>();

            ContentService = Mocks.DynamicMock<IContentService>();

            Container.Kernel.Register(Component.For<IContentService>().Instance(this.ContentService));

            Container.Kernel.Register(Component.For<IWorkflowService>().Instance(this.WorkflowService));

            
            Container.Kernel.Register(Component.For<IRepositoryService>().Instance(this.RepositoryService));
            Container.Kernel.Register(Component.For<IFolderService>().Instance(this.folderService));
            Container.Kernel.Register(Component.For<IUserService>().Instance(this.userService));

            Container.Register(Component.For<CaseFoldersController>());

            controller = Container.Resolve<CaseFoldersController>();

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            Builder.HttpContext.User = principal;

            Builder.InitializeController(controller);

            controller.ValueProvider = new TestValueProvider();

            controller.Url = new UrlHelper(new RequestContext(controller.HttpContext, new RouteData()), new RouteCollection());

            caseFolderQuery = Mocks.DynamicMock<IQueryOver<CaseFolder, CaseFolder>>();
            pageCaseFolders = Mocks.DynamicMock<IPagination<CaseFolder>>();
        }

        [Test]
        public void NewCaseFolderActionTest()
        {
            using (Mocks.Record())
            {
                Expect.Call(this.WorkflowService.GetAllPossibleInitialStates(new CaseFolder())).IgnoreArguments().Return(new List<StateInfo>());
            }

            using (Mocks.Playback())
            {
                var result = controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(CaseFolderFormViewModel)));
            }
        }

        [Test]
        public void EditCaseFolderActionTest()
        {
            var model = new CaseFolderFormViewModel
            {
                Id = Guid.NewGuid()
            };

            using (Mocks.Record())
            {
                Expect.Call(DocumentSettings.HasCaseFolderWorkflow).IgnoreArguments().Return(false).Repeat.Times(3);
                Expect.Call(DocumentSettings.HasCaseFolderRelations).IgnoreArguments().Return(false);
                Expect.Call(DocumentSettings.HasTasks).IgnoreArguments().Return(false).Repeat.Times(1);
            }

            using (Mocks.Playback())
            {
                var result = controller.Edit(model) as ViewResult;

                Assert.IsNotNull(result);
                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(CaseFolderFormViewModel)));
                Assert.That((result.ViewData.Model as CaseFolderFormViewModel).Item.Title.SingleString, Is.EqualTo("expediente1"));
            }
        }

        [Test]
        public void SaveNewCaseFolderActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new CaseFolderFormViewModel
                            {
                                Id = guid,
                                Item = new CaseFolder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">Exp1</value></string>"), Code = "Exp-09-00001",Author = "super",WorkflowState = "Pending", EntityType = new CaseFolderType()}
            };

            using (Mocks.Record())
            {
                Expect.Call(this.userService.GetUser("super").FullName).IgnoreArguments().Return("Auditor");

            }

            using (Mocks.Playback())
            {
                var result = controller.Save(model) as RedirectToRouteResult;

                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(controller.TempData["success"], controller.Resource("Messages, EditOK"), "Mensaje esperado");
            }
        }
        [Test]
        public void SaveCaseFolderActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new CaseFolderFormViewModel
            {
                Id = guid,
                Item = DocumentService.GetCaseFolder(guid)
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
        public void DeleteCaseFolderTest()
        {
            var guid = Guid.NewGuid();

            var model = new CaseFolderFormViewModel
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
        public void ShowCaseFolderActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new CaseFolderFormViewModel
                            {
                                Id = guid
                            };

            using (Mocks.Record())
            {
                Expect.Call(DocumentSettings.HasCaseFolderWorkflow).IgnoreArguments().Return(false).Repeat.Times(2);
                Expect.Call(DocumentSettings.HasTasks).IgnoreArguments().Return(false);
                Expect.Call(DocumentSettings.HasCaseFolderWorkflow).IgnoreArguments().Return(false);
                Expect.Call(DocumentSettings.HasCaseFolderRelations).IgnoreArguments().Return(false);
            }

            using (Mocks.Playback())
            {
                var result = controller.Show(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(CaseFolderFormViewModel)));
                Assert.That((result.ViewData.Model as CaseFolderFormViewModel).Item.Title.SingleString, Is.EqualTo("expediente1"));
            }
        }

        [Ignore("Hasta q no encuentre una forma de mockear una llamada OrderBy de IQueryOver")]
        [Test]
        public void ListCaseFoldersActionTest()
        {
            using (Mocks.Record())
            {
                Expect.Call(this.folderService.FindAllFiltered(null, "View")).IgnoreArguments().Return(
                    this.caseFolderQuery);
                Expect.Call(this.caseFolderQuery.OrderBy(x=>x.Title)).IgnoreArguments().Return(this.orderedCaseFolderQuery);
                Expect.Call(this.orderedCaseFolderQuery.Desc);
                Expect.Call(this.caseFolderQuery.AsPagination(1, 10)).Return(this.pageCaseFolders);
            }

            using (Mocks.Playback())
            {
                var result = controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;
                var dService = DocumentService.FindAllCaseFolders().Where(x=>x.Parent==DocumentService.GetFolder(Folder.RootCode));

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(CaseFolderListViewModel)));
                Assert.That((result.ViewData.Model as CaseFolderListViewModel).Items.Count(), Is.EqualTo(dService.Count()));
            }
        }
    }
}
