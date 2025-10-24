namespace Adapting.Document.Tests.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Binders;
    using Castle.MicroKernel.Registration;
    using Core.Contents;
    using Core.Membership;
    using Core.TestHelpers.Web;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Document.Controllers;
    using Document.Domain;
    using Document.Services;
    using Models;
    using NHibernate;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class BrowserControllerFixture : DocumentBaseControllerFixture
    {
        private BrowserController controller;
        private IContentService contentsService;
        private IFolderService folderService;
        
        [SetUp]
        public void BrowserControllerFixtureSetup()
        {
            var documentSettings = Mocks.DynamicMock<IDocumentSettings>();
            Container.Kernel.Register(Component.For<IDocumentSettings>().Named("documentSettings").Instance(documentSettings));
            
            var sessionContainer = Mocks.DynamicMock<ISessionContainer>();
            Container.Kernel.Register(Component.For<ISessionContainer>().Named("sessionContainer").Instance(sessionContainer));

            folderService = Mocks.DynamicMock<IFolderService>();
            Container.Kernel.Register(Component.For<IFolderService>().Named("folderService").Instance(folderService));

            contentsService = Mocks.DynamicMock<IContentService>();
            Container.Kernel.Register(Component.For<IContentService>().Named("contentsService").Instance(contentsService));

            Container.Register(Component.For<BrowserController>());
            
            controller = Container.Resolve<BrowserController>();

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            Builder.HttpContext.User = principal;

            Builder.InitializeController(controller);

            controller.ValueProvider = new TestValueProvider();

            ModelBinders.Binders[typeof (BrowserFilter)] = new BrowserFilterModelBinder();
        }

        [Ignore("FIXME:: No se como simular una llamada a un repositorio que devuelve un IQueryOver de NHibernate.")]
        [Test]
        public void ExploreFolderFixture()
        {
            var filter = new BrowserFilter
                             {
                                 DocumentFilter = new DocumentFilter(),
                                 FolderFilter =  new FolderFilter(),
                                 CaseFolderFilter = new CaseFolderFilter(),
                                 SearchIn = "documents"
                             };

            var model = new BrowserViewModel
                            {
                                Item = DocumentService.FindAllRootFolders().FirstOrDefault(),
                                DocumentsListInfo = new ListInfo(),
                                SubFoldersListInfo = new ListInfo(),
                                Filter = filter,
                                RootFolders = DocumentService.FindAllRootFolders().ToList()
                            };

            using (Mocks.Record())
            {
                var folders =
                    (from f in model.Item.Folders select f).ToList();

                var caseFolders =
                    (from f in model.Item.CaseFolders select f).ToList();

                var documents =
                    (from f in model.Item.Documents select f).ToList();

                Expect.Call(folderService.CalculateAllParentFolders(new Folder())).IgnoreArguments().Return(new List<Folder>());
                
                Expect.Call(folderService.FindChildFoldersAndCaseFolders(model.Item)).Return(folders.Concat(caseFolders.Cast<Folder>()).AsQueryable<Folder>());
                Expect.Call(folderService.FindAllowedChildDocuments(model.Item, controller.User,"View")).Return((IQueryOver<Document,Document>)documents );

                //Expect.Call(AuthorizationServiceMock.CheckStaticAccess())
                //Expect.Call(contentsService.GetChildren(model.Item, typeof (Folder))).Return(folders);
                //Expect.Call(contentsService.GetChildren(model.Item, typeof (CaseFolder))).Return(caseFolders);
                //Expect.Call(contentsService.GetChildren(model.Item, typeof(Document))).Return(documents);
            }

            using (Mocks.Playback())
            {
                var result = controller.Explore(model) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("Browser"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(BrowserViewModel)));
            }
        }
    }
}
