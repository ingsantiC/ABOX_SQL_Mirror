using Adapting.Core.Membership;

namespace Adapting.Document.Tests.Serializers
{
    using System.ComponentModel.Composition;
    using System.ComponentModel.Composition.Hosting;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Providers;
    using Common.Windsor;
    using Core.Contents;
    using Core.Metadata;
    using Core.Web.Metadata;
    using Core.Workflow;
    using Document.Serializers;
    using Document.Services;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using Rhino.Mocks;
    using Document.Domain;
    using File = System.IO.File;

    [TestFixture]
    public class DocumentImportSerializerFixture
    {
        private CompositionContainer container;
        private CompositionBatch batch;
        private ImportProvider importProvider;

        private MockRepository mocks;

        public IDocumentService documentService;
        public ICustomFieldService customFieldService;
        public IContentService contentService;
        public IWorkflowService workflowService;
        public IRepositoryService repositoryService;
        public IUserService userService;

        private IWindsorContainer windsorContainer;

        [ImportMany]
        public IEnumerable<Lazy<IImportSerializer, ISerializerMetadata>> ImportSerializers { get; set; }

        [SetUp]
        public void Setup()
        {
            var catalog = new AggregateCatalog(new AssemblyCatalog(typeof(DocumentImportSerializer).Assembly));

            container = new CompositionContainer(catalog);

            batch = new CompositionBatch();

            batch.AddPart(this);

            batch.AddPart(container);

            importProvider = new ImportProvider();

            mocks = new MockRepository();

            windsorContainer = new WindsorContainer();

            var locator = new WindsorServiceLocator(windsorContainer);

            ServiceLocator.SetLocatorProvider(() => locator);

            documentService = mocks.DynamicMock<IDocumentService>();
            customFieldService = mocks.DynamicMock<ICustomFieldService>();
            contentService = mocks.DynamicMock<IContentService>();
            workflowService = mocks.DynamicMock<IWorkflowService>();
            repositoryService = mocks.DynamicMock<IRepositoryService>();
            userService = mocks.DynamicMock<IUserService>();
            
            windsorContainer.Kernel.Register(Component.For<IDocumentService>().Instance(documentService));
            windsorContainer.Kernel.Register(Component.For<ICustomFieldService>().Instance(customFieldService));
            windsorContainer.Kernel.Register(Component.For<IContentService>().Instance(contentService));
            windsorContainer.Kernel.Register(Component.For<IWorkflowService>().Instance(workflowService));
            windsorContainer.Kernel.Register(Component.For<IRepositoryService>().Instance(repositoryService));
            windsorContainer.Kernel.Register(Component.For<IUserService>().Instance(userService));
        }

        [Test]
        public void Compose_ImportSerilizers()
        {
            container.Compose(batch);

            Assert.That(this.ImportSerializers, Is.Not.Null);
            Assert.That(this.ImportSerializers.Count(), Is.GreaterThan(0));
        }

        [Test]
        public void GetImportSerializer_TypeofDocument_ReturnsDocumentSerializer()
        {

            container.Compose(batch);

            importProvider.ImportSerializers = this.ImportSerializers;

            var serializer = this.importProvider.GetImporter(typeof(Document));

            Assert.IsAssignableFrom(typeof(DocumentImportSerializer), serializer);
        }

        [Test]
        public void ImportDocuments_ValidXml_InsertDocuments()
        {
            container.Compose(batch);

            const string xmlPath = "TestItems/Importations/documents.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var documentType = new DocumentType { Code = DocumentType.RootCode };

            var folder = new Folder {Code = Folder.InboxCode};

            using(mocks.Record())
            {
                repositoryService.Expect(x => x.GetRepository(FileRepository.TempRepository)).Return(new FileRepository(FileRepository.TempRepository, Path.GetTempPath()));
                documentService.Expect(x => x.GetDocumentType(DocumentType.RootCode)).IgnoreArguments().Return(documentType);
                documentService.Expect(x => x.GetFolder(Folder.InboxCode)).IgnoreArguments().Return(folder);
                workflowService.Expect(x => x.GetAllPossibleInitialStates(new Document())).IgnoreArguments().Return(new List<StateInfo> {new StateInfo {IsInitial = true, StateName = "Pending"}});                
                documentService.Expect(x => x.GetKeyword(string.Empty)).IgnoreArguments().Return(new Keyword()).Repeat.Any();
                userService.Expect(x => x.GetUser("amoreno")).Return(new User() { UserName = "amoreno" });
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(Document));

                var importResult = serializer.Deserialize(xmlStream, false, string.Empty, 0, 0);

                Assert.IsNotNull(importResult);

                Assert.AreEqual(1, importResult.WarningMessages.Count);

                Assert.IsTrue(importResult.WarningMessages[0].StartsWith("Se han importado un total de 1 documentos"));
            }
        }

        [Test]
        public void ImportDocuments_MainFilePathIsADirectory_ImportClonedDocuments()
        {
            container.Compose(batch);

            const string xmlPath = "TestItems/Importations/documents_cloneDocuments.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var documentType = new DocumentType { Code = DocumentType.RootCode };

            var folder = new Folder { Code = Folder.InboxCode };

            var tempImportDirectory = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "Import_Test\\documents\\clonedocuments"));

            var file1 = File.Create(Path.Combine(tempImportDirectory.FullName, "doc1.txt"));
            var file2 = File.Create(Path.Combine(tempImportDirectory.FullName, "doc2.txt"));
            var file3 = File.Create(Path.Combine(tempImportDirectory.FullName, "doc3.txt"));            
            file1.Close();
            file2.Close();
            file3.Close();

            var tempRepository = new FileRepository("Temp", Path.GetTempPath());

            using (mocks.Record())
            {
                repositoryService.Expect(x => x.GetRepository(FileRepository.TempRepository)).Return(tempRepository);
                documentService.Expect(x => x.GetDocumentType(DocumentType.RootCode)).IgnoreArguments().Return(documentType);
                documentService.Expect(x => x.GetFolder(Folder.InboxCode)).IgnoreArguments().Return(folder);
                workflowService.Expect(x => x.GetAllPossibleInitialStates(new Document())).IgnoreArguments().Return(new List<StateInfo> { new StateInfo { IsInitial = true, StateName = "Pending" } });
                repositoryService.Expect(x => x.GetRepository(DocumentModule.DocumentRepository)).Return(new FileRepository(DocumentModule.DocumentRepository, Path.GetTempPath()));
                documentService.Expect(x => x.GetKeyword(string.Empty)).IgnoreArguments().Return(new Keyword()).Repeat.Any();
                userService.Expect(x => x.GetUser("amoreno")).Return(new User() { UserName = "amoreno" });
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(Document));

                var importResult = serializer.Deserialize(xmlStream, false, "Test", 0, 0);

                Assert.IsNotNull(importResult);

                Assert.AreEqual(1, importResult.WarningMessages.Count);

                Assert.IsTrue(importResult.WarningMessages[0].StartsWith("Se han importado un total de 3 documentos"));
            }
        }

        [Test]
        public void ImportDocuments_DocumentTypeNotFoundAndFolderNotFound_Error()
        {
            container.Compose(batch);

            const string xmlPath = "TestItems/Importations/documentsWithErrors.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            using (mocks.Record())
            {
                repositoryService.Expect(x => x.GetRepository(FileRepository.TempRepository)).Return(new FileRepository(FileRepository.TempRepository, Path.GetTempPath()));
                documentService.Expect(x => x.GetDocumentType(string.Empty)).IgnoreArguments().Return(null);                
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(Document));

                var importResult = serializer.Deserialize(xmlStream, false, string.Empty, 0, 0);

                Assert.IsNotNull(importResult);

                Assert.AreEqual(3, importResult.WarningMessages.Count);

                Assert.IsTrue(importResult.WarningMessages[importResult.WarningMessages.Count - 1].StartsWith("Se han importado un total de 0 documentos"));
            }
        }

        [Test]
        public void ImportDocuments_NewDocumentWithEmptyTitle_Error()
        {
            container.Compose(batch);

            const string xmlPath = "TestItems/Importations/documents_emptyTitle.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var inboxFolder = new Folder {Code = Folder.InboxCode};
            var rootDocumentType = new DocumentType {Code = DocumentType.RootCode};
            
            var field = new StringField { Code = "testCode" };            

            using (mocks.Record())
            {
                repositoryService.Expect(x => x.GetRepository(FileRepository.TempRepository)).Return(new FileRepository(FileRepository.TempRepository, Path.GetTempPath()));
                documentService.Expect(x => x.GetDocumentType(string.Empty)).IgnoreArguments().Return(rootDocumentType);
                documentService.Expect(x => x.GetFolder(Folder.InboxCode)).IgnoreArguments().Return(inboxFolder);
                customFieldService.Expect(x => x.GetField("code")).IgnoreArguments().Return(field).Repeat.Any();                
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(Document));

                var importResult = serializer.Deserialize(xmlStream, false, string.Empty, 0, 0);

                Assert.IsNotNull(importResult);

                Assert.AreEqual(2, importResult.WarningMessages.Count);

                Assert.IsTrue(importResult.WarningMessages[importResult.WarningMessages.Count - 1].StartsWith("Se han importado un total de 0 documentos"));
            }
        }

        [Test]
        public void ImportDocuments_KeywordNotFound_Error()
        {
            container.Compose(batch);

            const string xmlPath = "TestItems/Importations/documents_invalidKeyword.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var documentType = new DocumentType { Code = DocumentType.RootCode };

            var folder = new Folder { Code = Folder.InboxCode };

            var currentCulture = Thread.CurrentThread.CurrentUICulture.Name;
            var keyword1 = new Keyword { Word = new CultureString(currentCulture, "ASFA") };
            var keyword2 = new Keyword { Word = new CultureString(currentCulture, "ATC") };

            using (mocks.Record())
            {
                repositoryService.Expect(x => x.GetRepository(FileRepository.TempRepository)).Return(new FileRepository(FileRepository.TempRepository, Path.GetTempPath()));
                documentService.Expect(x => x.GetDocumentType(DocumentType.RootCode)).IgnoreArguments().Return(documentType);
                documentService.Expect(x => x.GetFolder(Folder.InboxCode)).IgnoreArguments().Return(folder);                                
                documentService.Expect(x => x.GetKeyword("ASFA")).Return(keyword1);
                documentService.Expect(x => x.GetKeyword("ATC")).Return(keyword2);
                documentService.Expect(x => x.GetKeyword("InvalidKeyword")).Return(null);
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(Document));

                var importResult = serializer.Deserialize(xmlStream, false, string.Empty, 0, 0);

                Assert.IsNotNull(importResult);

                Assert.AreEqual(2, importResult.WarningMessages.Count);

                Assert.IsTrue(importResult.WarningMessages[1].StartsWith("Se han importado un total de 0 documentos"));
            }
        }

        [Test]
        public void ImportDocuments_UpdateDocumentWichTypeIsNotAChildType_Error()
        {
            container.Compose(batch);

            const string xmlPath = "TestItems/Importations/documents_typeIsNotAChildrenType.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var inboxFolder = new Folder { Code = Folder.InboxCode };
            var rootDocumentType = new DocumentType { Code = DocumentType.RootCode };

            var factura = new DocumentType {Code = "subfactura"};
            var albaran = new DocumentType {Code = "albaran"};

            rootDocumentType.AddChildren(factura);

            var document1 = new Document { Code = "1234", EntityType = rootDocumentType};
            var document2 = new Document { Code = "4567", EntityType = rootDocumentType};

            var field = new StringField { Code = "testCode" };

            using (mocks.Record())
            {
                repositoryService.Expect(x => x.GetRepository(FileRepository.TempRepository)).Return(new FileRepository(FileRepository.TempRepository, Path.GetTempPath()));
                documentService.Expect(x => x.GetDocument("DOC-0017")).Return(document1);
                documentService.Expect(x => x.GetDocumentType("subfactura")).Return(factura);
                documentService.Expect(x => x.GetFolder(Folder.InboxCode)).IgnoreArguments().Return(inboxFolder);
                documentService.Expect(x => x.GetDocument("DOC-0016")).Return(document2);
                documentService.Expect(x => x.GetDocumentType("albaran")).Return(albaran);                
                customFieldService.Expect(x => x.GetField("code")).IgnoreArguments().Return(field).Repeat.Any();                
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(Document));

                var importResult = serializer.Deserialize(xmlStream, true, string.Empty, 0, 0);

                Assert.IsNotNull(importResult);

                Assert.AreEqual(2, importResult.WarningMessages.Count);

                Assert.IsTrue(importResult.WarningMessages[0].Contains("DOC-0016"));

                Assert.IsTrue(importResult.WarningMessages[importResult.WarningMessages.Count - 1].StartsWith("Se han importado/actualizado un total de 1 documentos"));
            }
        }
    }
}
