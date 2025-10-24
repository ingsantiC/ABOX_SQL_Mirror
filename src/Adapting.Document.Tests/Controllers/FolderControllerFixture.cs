namespace Adapting.Document.Tests.Controllers
{
    using System;
    using System.Linq;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Castle.MicroKernel.Registration;
    using Core.Contents;
    using Core.TestHelpers.Web;
    using Document.Controllers;
    using Core.Application;
    using Core.Web.ActionResults;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Document.Domain;
    using Document.Services;
    using Models;
    using NUnit.Framework;
    using Rhino.Mocks;
    using System.Web.Routing;

    [TestFixture]
    public class FolderControllerFixture : DocumentBaseControllerFixture
    {
        private FoldersController controller;

        private IDocumentSettings DocumentSettings { get; set; }

        private IFolderService FolderService { get; set; }

        private IContentService ContentService { get; set; }

        protected FileRepository TempRepository;

        [SetUp]
        public void DocumentControllerFixtureSetup()
        {
            DocumentSettings = Mocks.StrictMock<IDocumentSettings>();
            Container.Kernel.Register(Component.For<IDocumentSettings>().Instance(DocumentSettings));

            ContentService = Mocks.StrictMock<IContentService>();
            Container.Kernel.Register(Component.For<IContentService>().Instance(ContentService));
            
            RepositoryService = Mocks.StrictMock<IRepositoryService>();
            Container.Kernel.Register(Component.For<IRepositoryService>().Instance(RepositoryService));

            FolderService = Mocks.StrictMock<IFolderService>();
            Container.Kernel.Register(Component.For<IFolderService>().Instance(FolderService));
            
            Container.Register(Component.For<FoldersController>());

            TempRepository = Mocks.Stub<FileRepository>(string.Empty, Environment.CurrentDirectory);

            SetupResult.For(RepositoryService.GetRepository(DocumentModule.DocumentRepository)).IgnoreArguments().Return(TempRepository);


            SetupResult
                .For(ConfigurationServiceMock.GetConfigurationEntry(string.Empty, string.Empty))
                .IgnoreArguments()
                .Return(new ConfigurationEntry { Value = "1" });

            // Para que no falle al obtener el FoldersController
            Mocks.Replay(ConfigurationServiceMock);

            controller = Container.Resolve<FoldersController>();

            var principal = new GenericPrincipal(new GenericIdentity("user1"), null);

            Builder.HttpContext.User = principal;

            Builder.InitializeController(controller);

            controller.ValueProvider = new TestValueProvider();

            controller.Url = new UrlHelper(new RequestContext(controller.HttpContext, new RouteData()),new RouteCollection());
            controller.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void NewFolderActionTest()
        {
            using (Mocks.Record())
            {
                //Expect.Call(AuthorizationServiceMock.CheckStaticAccess())
            }

            using (Mocks.Playback())
            {
                var result = controller.New() as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                //Assert.That(result.ViewData.Model, Is.TypeOf(typeof(FolderFormViewModel)));
            }
        }


        [Test]
        public void EditFolderActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new FolderFormViewModel
            {
                Id = guid
            };

            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var result = controller.Edit(model) as ViewResult;

                Assert.IsNotNull(result);
                Assert.That(result.ViewName, Is.EqualTo("Edit"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(FolderFormViewModel)));
                Assert.That((result.ViewData.Model as FolderFormViewModel).Item.Title.SingleString, Is.EqualTo("Folder 1"));
            }
        }

        [Test]
        public void SaveFolderActionTest()
        {
            var guid = Guid.NewGuid();

            var model = new FolderFormViewModel
            {
                Id = guid,
                Item = DocumentService.GetFolder(Guid.Empty)
            };

            model.Item.GetType().GetProperty("Id").SetValue(model.Item, guid, null);

            using (Mocks.Record())
            {
                Expect.Call(ContentService.GetContentByCode("Code")).IgnoreArguments().Return(null);
            }

            using (Mocks.Playback())
            {
                var result = controller.Save(model) as RedirectToRouteResult;

                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(controller.TempData["success"], controller.Resource("Messages, EditOK"), "Mensaje esperado");
            }
        }

        [Test]
        public void DeleteFolderTest()
        {
            var model = new FolderFormViewModel
            {
                Id = Guid.NewGuid()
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
        public void ShowFolderActionTest()
        {
            var guid = Guid.NewGuid();
            var model = new FolderFormViewModel
            {
                Id = guid
            };

            using (Mocks.Record())
            {
                Expect.Call(() => ContentService.BeforeShowFormRelatedActionsEvent(null, new EventArgs())).IgnoreArguments();
            }

            using (Mocks.Playback())
            {
                var result = controller.Show(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("View"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(FolderFormViewModel)));
                Assert.That((result.ViewData.Model as FolderFormViewModel).Item.Title.SingleString, Is.EqualTo("Folder 1"));
            }
        }

        [Test]
        public void ListFolderActionTest()
        {
            using (Mocks.Record())
            {
                Expect.Call(() => ContentService.BeforeShowListDropDownActionsEvent(typeof(Folder), new EventArgs())).IgnoreArguments();
            }

            using (Mocks.Playback())
            {
                var result = controller.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(FolderListViewModel)));
                Assert.That((result.ViewData.Model as FolderListViewModel).Items.ToList(), Is.EqualTo(DocumentService.FindAllFolders().OrderBy(x => x.Name)));
            }
        }

        [Test]
        public void CanExportFolderListToCsv()
        {
            using (Mocks.Record())
            {
                Expect.Call(() => ContentService.BeforeShowListDropDownActionsEvent(typeof(Folder), new EventArgs())).IgnoreArguments();
            }

            using (Mocks.Playback())
            {
                var result = controller.List(new ListInfo { Format = ListFormat.Csv }) as CsvResult;

                Assert.IsNotNull(result);
                Assert.That(result, Is.TypeOf(typeof(CsvResult)));
            }
        }

        [Test]
        public void CreateAnnexesZipFixture()
        {
            var guid = Guid.NewGuid();
            var model = new FolderFormViewModel
            {
                Id = guid
            };

            System.IO.Directory.CreateDirectory("Test 2");

            using (Mocks.Record())
            {
                Expect.Call(FolderService.GenerateFolderWithAnnexes(new Folder(), string.Empty)).IgnoreArguments().Return(TempRepository.RootPath + "\\Test 2");
            }

            using (Mocks.Playback())
            {
                var result = controller.CreateAnnexesZip(model);

                Assert.IsNotNull(result);
                Assert.That(result, Is.TypeOf(typeof(FileStreamResult)));
            }
        }
    }
}
