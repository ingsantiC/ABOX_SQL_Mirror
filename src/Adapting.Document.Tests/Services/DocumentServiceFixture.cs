namespace Adapting.Document.Tests.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using Castle.MicroKernel.Registration;
    using Common.Events;
    using Core.Application;
    using Core.Contents;
    using Core.Data;
    using Core.Tasks;
    using Core.Workflow.Actions;
    using Document.Services;
    using Common.Attributes;
    using Common.Culture;
    using Common.Data;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Providers;
    using Core.Membership;
    using Core.Metadata;
    using Core.TestHelpers;
    using Core.TestHelpers.Services;
    using Core.Web.Metadata;
    using Document.Controllers;
    using Document.Workflow.Actions;
    using MvcContrib.TestHelper;
    using NUnit.Framework;
    using Rhino.Mocks;
    using Document.Domain;
    using FakeHttpRequest = Core.TestHelpers.Helpers.FakeHttpRequest;

    [TestFixture]
    public class DocumentServiceFixture : ComplexTestBase
    {
        private MockRepository Mocks;
        private IRepository<Class> ClassRepository;
        private IRepository<DocumentType> DocumentTypeRepository;
        private IContentRepository<Document> DocumentRepository;
        private IContentRepository<Folder> FolderRepository;
        private IContentRepository<CaseFolder> CaseFolderRepository;
        private IRepository<CaseFolderType> CaseFolderTypeRepository;
        private IRepository<FolderType> FolderTypeRepository;
        private IRepository<CaseFolderElement> CaseFolderElementRepository;
        private IRepository<CaseFolderHolder> CaseFolderHolderRepository;
        private IRepository<ContentRelation> ContentRelationRepository;
        private IRepository<StaticContentLog> StaticContentLogRepository;
        private IRepository<FieldValue> FieldValueRepository;
        private IRepository<Field> FieldRepository;
        private IRepository<WorkflowLog> WorkflowLogRepository;
        private IRepository<Keyword> KeywordRepository;
        private IRepository<File> FileRepository;
        private IRepository<Role> RoleRepository;
        private IRepository<User> UserRepository;
        private IRepository<ServiceCasefolderState> ServiceContainerStateRepository;
        private IRepository<ContainerCaseFolder> ContainerCaseFolderRepository;
        private IRepository<EventLog> EventLogRepository;
        private IRepository<Task> TaskRepository;
        private IRepository<ConfigurationEntry> ConfigurationEntryRepository;

        private IRepository<ContentPermission> ContentPermissionRepository;

        private IRepositoryService RepositoryService { get; set; }

        private IContentService ContentService { get; set; }

        private DocumentService documentService;

        protected IDocumentSettings DocumentSettings { get; set; }

        protected IAuthorizationService AuthorizationService { get; set; }

        protected IFolderService FolderService { get; set; }

        protected TestControllerBuilder Builder { get; set; }

        protected IPrincipal principal;


        [SetUp]
        public void Setup()
        {
            Mocks = new MockRepository();

            DocumentTypeRepository = Mocks.StrictMock<IRepository<DocumentType>>();
            DocumentRepository = Mocks.StrictMock<IContentRepository<Document>>();
            FolderRepository = Mocks.StrictMock<IContentRepository<Folder>>();
            CaseFolderRepository = Mocks.StrictMock<IContentRepository<CaseFolder>>();
            CaseFolderTypeRepository = Mocks.StrictMock<IRepository<CaseFolderType>>();
            FolderTypeRepository = Mocks.StrictMock<IRepository<FolderType>>();
            CaseFolderElementRepository = Mocks.StrictMock<IRepository<CaseFolderElement>>();
            CaseFolderHolderRepository = Mocks.StrictMock<IRepository<CaseFolderHolder>>();
            ContentRelationRepository = Mocks.StrictMock<IRepository<ContentRelation>>();
            StaticContentLogRepository = Mocks.StrictMock<IRepository<StaticContentLog>>();
            FieldValueRepository = Mocks.StrictMock<IRepository<FieldValue>>();
            FieldRepository = Mocks.StrictMock<IRepository<Field>>();
            WorkflowLogRepository = Mocks.StrictMock<IRepository<WorkflowLog>>();
            KeywordRepository = Mocks.StrictMock<IRepository<Keyword>>();
            FileRepository = Mocks.StrictMock<IRepository<File>>();
            RoleRepository = Mocks.StrictMock<IRepository<Role>>();
            ServiceContainerStateRepository = Mocks.StrictMock<IRepository<ServiceCasefolderState>>();
            ContainerCaseFolderRepository = Mocks.StrictMock<IRepository<ContainerCaseFolder>>();
            UserRepository = Mocks.StrictMock<IRepository<User>>();
            EventLogRepository = Mocks.StrictMock<IRepository<EventLog>>();
            TaskRepository = Mocks.StrictMock<IRepository<Task>>();
            ConfigurationEntryRepository = Mocks.StrictMock<IRepository<ConfigurationEntry>>();

            ContentPermissionRepository = Mocks.StrictMock<IRepository<ContentPermission>>();

            DocumentSettings = Mocks.DynamicMock<IDocumentSettings>();
            Container.Kernel.Register(Component.For<IDocumentSettings>().Instance(DocumentSettings));

            RepositoryService = new TestRepositoryService();
            Container.Kernel.Register(Component.For<IRepositoryService>().Instance(RepositoryService));

            AuthorizationService = Mocks.DynamicMock<IAuthorizationService>();
            Container.Kernel.Register(Component.For<IAuthorizationService>().Instance(AuthorizationService));

            FolderService = Mocks.DynamicMock<IFolderService>();
            Container.Kernel.Register(Component.For<IFolderService>().Instance(FolderService));

            ContentService = Mocks.DynamicMock<IContentService>();
            Container.Kernel.Register(Component.For<IContentService>().Instance(ContentService));

             principal = new GenericPrincipal(new GenericIdentity("test1"), new[] { "role1" });

            var documentService = new DocumentService(DocumentRepository, FolderRepository, DocumentTypeRepository, CaseFolderRepository, CaseFolderTypeRepository, CaseFolderElementRepository, CaseFolderHolderRepository, StaticContentLogRepository, ContentRelationRepository, null, FieldRepository, FieldValueRepository, WorkflowLogRepository, RepositoryService, KeywordRepository, FileRepository, RoleRepository, UserRepository, ContentPermissionRepository, TaskRepository, EventLogRepository, ConfigurationEntryRepository, FolderTypeRepository, ClassRepository, ServiceContainerStateRepository, ContainerCaseFolderRepository);

            var codeGenerator = Mocks.DynamicMock<ICodeGenerator>();
            SetupResult.For(codeGenerator.Generate(null)).IgnoreArguments().Return("DOC0001");    

            var generators = new List<Lazy<ICodeGenerator, ICodeGeneratorMetadata>>
                                 {
                                     new Lazy<ICodeGenerator, ICodeGeneratorMetadata>(() => codeGenerator,
                                                                                      new CodeGeneratorAttribute(
                                                                                          typeof (Document))),
                                     new Lazy<ICodeGenerator, ICodeGeneratorMetadata>(() => codeGenerator,
                                                                                      new CodeGeneratorAttribute(
                                                                                          typeof (CaseFolder))),
                                     new Lazy<ICodeGenerator, ICodeGeneratorMetadata>(() => codeGenerator,
                                                                                      new CodeGeneratorAttribute(
                                                                                          typeof (Document))),
                                     new Lazy<ICodeGenerator, ICodeGeneratorMetadata>(() => codeGenerator,
                                                                                      new CodeGeneratorAttribute(
                                                                                          typeof (Folder)))
                                 };

            //documentService.CodeGenerationProvider = new CodeGenerationProvider();
            //documentService.CodeGenerationProvider.Generators = generators;

            documentService.ContentCodeGenerator = new StaticContentCodeGenerator
                                                       {
                                                           ContentService = ContentService,
                                                           CodeGenerationProvider = new CodeGenerationProvider
                                                                                        {Generators = generators}
                                                       };

            documentService.AuthorizationService = AuthorizationService;

            this.documentService = documentService;             

            Container.Register(Component.For<DocumentsController>());

            // Registramos en el contenedor todos los métodos que implementen IWorkflowMethod
            Container.Register(Component.For(typeof(IWorkflowAction)).ImplementedBy(typeof(SendMailAction)).Named("SendMailMethod"));

            FakeHttpRequest.SetHttpContextWithFakeRequest("localhost", "ecm");

        }

        [Test]
        public void CanSaveGetAndDeleteDocuments()
        {
            var document1 = new Document { Name = "Documento 1", Folder = new Folder() };
            var document2 = new Document { Name = "Documento 2", Folder = new Folder() };
            
            using (Mocks.Record())
            {
                Expect.Call(DocumentRepository.SaveOrUpdateContent(document1,false)).Return(document1);
                Expect.Call(DocumentRepository.Get(1)).IgnoreArguments().Return(document1).Repeat.Times(2);
                Expect.Call(() => DocumentRepository.Delete(document1)).Repeat.Twice();
                Expect.Call(FolderRepository.SaveOrUpdate(document1.Parent as Folder)).IgnoreArguments().Repeat.Times(3);
            }

            using (Mocks.Playback())
            {
                var doc1 = documentService.SaveDocument(document1,false);
                var doc2 = documentService.GetDocument(document2.Id);
                documentService.DeleteDocument(doc1.Id);
                documentService.DeleteDocument(doc2);

                Assert.AreEqual(doc1, document1);
                Assert.AreEqual(doc1, doc2);
            }
        }

        private void DocumentService_DeletingDocumentValidation_NoValidateDocument(object sender, DeleteEventArgs e)
        {
            e.Cancel = true;
        }


        [Test]
        [ExpectedException(typeof(OperationNotPossibleException))]
        public void DeleteDocument__WithNoAllowedDocumentToDelete()
        {
            DocumentService.DeletingDocumentValidation += DocumentService_DeletingDocumentValidation_NoValidateDocument;
            
            var doc = new Document {Code = "doc01", IsRecord = true};

            using (Mocks.Record())
            {
                SetupResult.For(DocumentSettings.HasCaseFolders).Return(false);
            }
            using (Mocks.Playback())
            {
                documentService.DeleteDocument(doc);                
            }
        }

        [Test]
        public void CanSaveAndGetFolders()
        {
            var folder1 = new Folder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">Folder 1</value></string>"), Code = "01.01", IsProtected = false };
            var folder2 = new Folder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">Folder 2</value></string>"), Code = "01.02", IsProtected = false };

            using (Mocks.Record())
            {
                Expect.Call(FolderRepository.SaveOrUpdateContent(folder1,false)).Return(folder1);
                Expect.Call(FolderRepository.Get(1)).IgnoreArguments().Return(folder1);                
                //Expect.Call(DocumentTypeRepository.FindAll()).IgnoreArguments().Return(new List<DocumentType>().AsQueryable()).Repeat.Twice();
                //Expect.Call(FormRepository.FindAll()).IgnoreArguments().Return(new List<Form>().AsQueryable()).Repeat.Twice();                
            }

            using (Mocks.Playback())
            {
                var f1 = documentService.SaveFolder(folder1);
                var f2 = documentService.GetFolder(folder2.Id);
                //documentService.DeleteFolder(f1.Id);
                //documentService.DeleteFolder(f2);

                Assert.AreEqual(folder1, f1);
                Assert.AreEqual(folder1, f2);
            }
        }

        [Test]
        public void DeleteFolder_WithSubFoldersAndCaseFoldersAndDocuments_Ok()
        {
            // Borramos una carpeta que contiene dos subcarpetas y una de ellas contiene un documento
            // El borrado debe ser recursivo, empezando de los documentos a la carpeta padre

            var parentFolder = new Folder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">Folder 1</value></string>"), Code = "01.01", IsProtected = false };
            var subFolder1 = new Folder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">subFolder 1</value></string>"), Code = "01.02", IsProtected = false };
            var subFolder2 = new Folder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">subFolder 2</value></string>"), Code = "01.03", IsProtected = false };

            var document1 = new Document {Title = new CultureString("es-ES", "Documento 1"), Code = "doc.01"};
            var document2 = new Document {Title = new CultureString("es-ES", "Documento 2"), Code = "doc.02"};

            var caseFolder1 = new CaseFolder {Title = new CultureString("es-ES", "Expediente 1"), Code = "expt1"};

            parentFolder.AddChildren(subFolder1);
            parentFolder.AddChildren(subFolder2);
            parentFolder.AddChildren(document1);

            subFolder1.AddChildren(document2);
            subFolder2.AddChildren(caseFolder1);

            using (Mocks.Record())
            {
                // Comprobación de dependencias al borrar caseFolder1
                //Expect.Call(ContentRelationRepository.FindAll()).Return(new List<ContentRelation>().AsQueryable());
                //Expect.Call(StaticContentLogRepository.FindAll()).Return(new List<StaticContentLog>().AsQueryable());
                
                //// Comprobación de dependencias al borrar document2
                //Expect.Call(CaseFolderHolderRepository.FindAll()).Return(new List<CaseFolderHolder>().AsQueryable());
                //Expect.Call(ContentRelationRepository.FindAll()).Return(new List<ContentRelation>().AsQueryable());
                //Expect.Call(StaticContentLogRepository.FindAll()).Return(new List<StaticContentLog>().AsQueryable());
                //Expect.Call(TaskRepository.FindAll()).IgnoreArguments().Return(new List<Task>().AsQueryable());

                //// Comprobación de dependencias de subfolder1
                //Expect.Call(DocumentTypeRepository.FindAll()).Return(new List<DocumentType>().AsQueryable());
                //Expect.Call(FormRepository.FindAll()).Return(new List<Form>().AsQueryable());

                //// Comprobación de dependencias al borrar document1
                //Expect.Call(CaseFolderHolderRepository.FindAll()).Return(new List<CaseFolderHolder>().AsQueryable());
                //Expect.Call(ContentRelationRepository.FindAll()).Return(new List<ContentRelation>().AsQueryable());
                //Expect.Call(StaticContentLogRepository.FindAll()).Return(new List<StaticContentLog>().AsQueryable());
                //Expect.Call(TaskRepository.FindAll()).IgnoreArguments().Return(new List<Task>().AsQueryable());

                //// Comprobación de dependencias de subfolder2
                //Expect.Call(DocumentTypeRepository.FindAll()).Return(new List<DocumentType>().AsQueryable());
                //Expect.Call(FormRepository.FindAll()).Return(new List<Form>().AsQueryable());

                //// Comprobación de dependencias de parentfolder
                //Expect.Call(DocumentTypeRepository.FindAll()).Return(new List<DocumentType>().AsQueryable());
                //Expect.Call(FormRepository.FindAll()).Return(new List<Form>().AsQueryable());

                // Borrado de parentfolder
                Expect.Call(() => FolderRepository.Delete(parentFolder));

            }
            using (Mocks.Playback())
            {
                documentService.DeleteFolder(parentFolder);
            }
        }

        [Test]
        public void CanSaveGetAndDeleteKeywords()
        {
            var keyword = new Keyword
                              {
                                  Word = new CultureString("es", "Palabra"),
                                  Definition = new CultureString("es", "Definición palabra")
                              };

            var keyword2 = new Keyword
                            {
                                Word = new CultureString("es", "Palabra dos"),
                                Definition = new CultureString("es", "Definición palabra dos")
                            };


            using (Mocks.Record())
            {
                Expect.Call(KeywordRepository.SaveOrUpdate(keyword)).Return(keyword);
                Expect.Call(KeywordRepository.Get(1)).IgnoreArguments().Return(keyword).Repeat.Times(2);
                Expect.Call(() => KeywordRepository.Delete(keyword)).Repeat.Twice();
            }

            using (Mocks.Playback())
            {
                var k1 = documentService.SaveKeyword(keyword);
                var k2 = documentService.GetKeyword(keyword2.Id);
                documentService.DeleteKeyword(k1.Id);
                documentService.DeleteKeyword(k2);

                Assert.AreEqual(keyword, keyword);
                Assert.AreEqual(keyword, k2);
            }
        }
        
        [Test]
        public void CanSaveAndGetCaseFolders()
        {
            var caseFolder1 = new CaseFolder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">Case Folder 1</value></string>"), Code = "01.01" };
            var caseFolder2 = new CaseFolder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">Case Folder 2</value></string>"), Code = "01.02" };

            using (Mocks.Record())
            {
                Expect.Call(CaseFolderRepository.SaveOrUpdateContent(caseFolder1,false)).Return(caseFolder1);
                Expect.Call(CaseFolderRepository.Get(1)).IgnoreArguments().Return(caseFolder1);                
            }

            using (Mocks.Playback())
            {
                var f1 = documentService.SaveCaseFolder(caseFolder1);
                var f2 = documentService.GetCaseFolder(caseFolder2.Id);
                
                Assert.AreEqual(caseFolder1, f1);
                Assert.AreEqual(caseFolder1, f2);
            }
        }

        [Test]
        public void CanSaveGetAndDeleteCaseFolderTypes()
        {
            var caseFolderType1 = new CaseFolderType { Name = new CultureString("es","Case Folder 1"), Code = "01.01" };
            var caseFolderType2 = new CaseFolderType { Name = new CultureString("es","Case Folder 2"), Code = "01.02" };

            using (Mocks.Record())
            {
                Expect.Call(CaseFolderTypeRepository.SaveOrUpdate(caseFolderType1)).Return(caseFolderType1);
                Expect.Call(CaseFolderTypeRepository.Get(1)).IgnoreArguments().Return(caseFolderType1).Repeat.Times(2);
                Expect.Call(() => CaseFolderTypeRepository.Delete(caseFolderType1)).Repeat.Twice();
            }

            using (Mocks.Playback())
            {
                var f1 = documentService.SaveCaseFolderType(caseFolderType1);
                var f2 = documentService.GetCaseFolderType(caseFolderType2.Id);
                documentService.DeleteCaseFolderType(f1.Id);
                documentService.DeleteCaseFolderType(f2);

                Assert.AreEqual(caseFolderType1, caseFolderType1);
                Assert.AreEqual(caseFolderType1, f2);
            }
        }

        [Test]
        public void CanSaveGetAndDeleteDocumentTypes()
        {
            var documentType1 = new DocumentType { Name = new CultureString("es","Document type 1"), Code = "01.01", Children = new List<EntityTypeBase>() };
            var documentType2 = new DocumentType { Name = new CultureString("es", "Document type 2"), Code = "01.02", Children = new List<EntityTypeBase>() };

            using (Mocks.Record())
            {
                Expect.Call(DocumentTypeRepository.SaveOrUpdate(documentType1)).Return(documentType1);
                Expect.Call(DocumentTypeRepository.Get(1)).IgnoreArguments().Return(documentType1).Repeat.Times(2);
                Expect.Call(() => DocumentTypeRepository.Delete(documentType1)).Repeat.Twice();
            }

            using (Mocks.Playback())
            {
                var f1 = documentService.SaveDocumentType(documentType1);
                var f2 = documentService.GetDocumentType(documentType2.Id);
                documentService.DeleteDocumentType(f1.Id);
                documentService.DeleteDocumentType(f2);

                Assert.AreEqual(documentType1, documentType1);
                Assert.AreEqual(documentType1, f2);
            }
        }

        [Test]
        public void CanCreateVersionCopy()
        {
            var guid = Guid.NewGuid();

            var field = new StringField { Code = "imp", Name = new CultureString("<string default=\"es\"><value lang=\"es\">Importe</value></string>") };
            
            var schema = new Schema {Name = new CultureString("es","Schema for documentType")};

            schema.Fields.Add(field);

            var type = new DocumentType { Code = "Type01" };
            
            type.Schemas.Add(schema);

            var folder = new Folder { Title = new CultureString("<string default=\"es\"><value lang=\"es\">Finanzas</value></string>"), Code = "01.01", IsProtected = false };

            var doc1 = new Document
                           {
                               Name = "doc1",
                               DateCreated = DateTime.Now,
                               Title = new CultureString("<string default=\"es\"><value lang=\"es\">doc1</value></string>"),
                               Code = "09.09.11514",
                               VersionLabel = "1.14",
                               VersionSerieId = guid,
                               IsActiveVersion = true,
                               Folder = folder,
                               EntityType = type
                           };

            doc1.FieldValues.Add(new FieldValue { Field = field, Value = "100" });

            var docs = new List<Document> { doc1 };

            using (Mocks.Record())
            {
                Expect.Call(DocumentRepository.FindAll()).Return(docs.AsQueryable()).Repeat.Any();
                Expect.Call(FieldValueRepository.SaveOrUpdate(new FieldValue())).Return(new FieldValue()).IgnoreArguments().Repeat.Any();
                Expect.Call(FieldRepository.FindOne(x => x.Code == string.Empty)).IgnoreArguments().Return(null).Repeat.Any();
                Expect.Call(DocumentRepository.SaveOrUpdate(doc1)).IgnoreArguments().Return(doc1);
                Expect.Call(ContentRelationRepository.FindAll()).IgnoreArguments().Return(new List<ContentRelation>().AsQueryable());
            }

            using (Mocks.Playback())
            {
                var newVersion = documentService.GetNewVersion(doc1.VersionSerieId, true, string.Empty);
                
                Assert.IsFalse(newVersion.IsArchived);

                Assert.Greater(newVersion.FieldValues.Count, 0);

                newVersion.FieldValues[0].Value = "200";

                Assert.AreEqual(doc1.FieldValues[0].Value, "100");
            }
        }

        [Test]
        public void GetNextVersionNumber_WithMinorVersion_ValidVersion()
        {
            var document1 = new Document { VersionLabel = "1.2", VersionSerieId = new Guid(), DateCreated = DateTime.Now};            

            using(Mocks.Record())
            {
                Expect.Call(DocumentRepository.FindAll()).IgnoreArguments().Return(new List<Document>{document1}.AsQueryable());
            }

            using (Mocks.Playback())
            {
                var version = documentService.GetNextVersionLabel(document1.VersionSerieId, false);

                Assert.AreEqual("1.3", version);
            }
        }

        [Test]
        public void GetNextVersionNumber_WithMinorVersionAndTwoDecimals_ValidVersion()
        {
            var document1 = new Document
                                {VersionLabel = "3.27", VersionSerieId = new Guid(), DateCreated = DateTime.Now};

            using (Mocks.Record())
            {
                Expect.Call(DocumentRepository.FindAll()).IgnoreArguments().Return(
                    new List<Document> {document1}.AsQueryable());
            }

            using (Mocks.Playback())
            {
                var version = documentService.GetNextVersionLabel(document1.VersionSerieId, false);

                Assert.AreEqual("3.28", version);
            }
        }


        [Test]
        public void GetNextVersionNumber_WithMajorVersion_ValidVersion()
        {
            var document1 = new Document { VersionLabel = "1.2", VersionSerieId = new Guid(), DateCreated = DateTime.Now };

            using (Mocks.Record())
            {
                Expect.Call(DocumentRepository.FindAll()).IgnoreArguments().Return(new List<Document> { document1 }.AsQueryable());
            }

            using (Mocks.Playback())
            {
                var version = documentService.GetNextVersionLabel(document1.VersionSerieId, true);

                Assert.AreEqual("2.0", version);
            }
        }

        [Test]
        public void GetNextVersionNumber_WithMajorVersionAndTwoDecimals_ValidVersion()
        {
            var document1 = new Document { VersionLabel = "3.27", VersionSerieId = new Guid(), DateCreated = DateTime.Now };

            using (Mocks.Record())
            {
                Expect.Call(DocumentRepository.FindAll()).IgnoreArguments().Return(new List<Document> { document1 }.AsQueryable());
            }

            using (Mocks.Playback())
            {
                var version = documentService.GetNextVersionLabel(document1.VersionSerieId, true);

                Assert.AreEqual("4.0", version);
            }
        }

        /// <summary>
        /// Test para comprobar que al dar de alta o modificar una carpeta no se le pueda asignar 
        /// como padre a una carpeta que desciende de ella, porque se crearía un bucle infinito
        /// </summary>
        [Test]       
        public void CanGetAllFoldersNoChildren()
        {
            var folder1 = new Folder { Code = "1", Parent = null, IsProtected = false };
            var folder11 = new Folder { Code = "1.1", Parent = folder1, IsProtected = false };
            var folder12 = new Folder { Code = "1.2", Parent = folder1, IsProtected = false };
            var folder111 = new Folder { Code = "1.1.1", Parent = folder11, IsProtected = false };
            var folder112 = new Folder { Code = "1.1.2", Parent = folder11, IsProtected = false };

            var folders = new List<Folder> {folder1, folder11, folder12, folder111, folder112};

            using (Mocks.Record())
            {
                Expect.Call(FolderRepository.FindAll()).Return(folders.AsQueryable()).Repeat.Any();                
            }

            using (Mocks.Playback())
            {
                var result1 = documentService.FindPossibleParentFolders(folder11);
                Assert.AreEqual(2, result1.Count);
                Assert.That(result1.Contains(folder1));
                Assert.That(result1.Contains(folder12));
                Assert.That(!result1.Contains(folder111));

                var result2 = documentService.FindPossibleParentFolders(folder1);
                Assert.AreEqual(0, result2.Count);
                Assert.That(!result2.Contains(folder11));

                var result3 = documentService.FindPossibleParentFolders(folder112);
                Assert.AreEqual(4, result3.Count);
                Assert.That(result3.Contains(folder1));
                Assert.That(result3.Contains(folder12));
                Assert.That(result3.Contains(folder11));
                Assert.That(result3.Contains(folder111));
                Assert.That(!result3.Contains(folder112));
            }
        }    

        [Test]
        public void CanCreateAndSaveADocumentCopyWithDifferentCode()
        {
            var file = new File {Code = "file1"};

            var folder = new Folder { Code = "01.01", Title = new CultureString("<string default=\"es\"><value lang=\"es\">folder1</value></string>"), IsProtected = false };

            var docType = new DocumentType {Code = "0915"};

            var doc1 = new Document { Code = "09.01.23154", Folder = folder, Title = new CultureString("es", "Titulo1"), EntityType = docType};
            var doc2 = new Document { Code = "09.01.23144", Folder = folder, Title = new CultureString("es", "Titulo2"), EntityType = docType};

            var relation1 = new ContentRelation {Source = doc1, Target = doc2};

            //doc1.AddChildren(file2);

            var expectedCopy = new Document { Code = "xx.xx.xxxxx", Folder = folder, Title = new CultureString("es", "Titulo1"), MainFile = file, EntityType = docType };

            using(Mocks.Record())
            {
                SetupResult.For(DocumentSettings.DocumentsCodeGenerator).Return("CodeByDateGenerator");
                //Expect.Call(DocumentRepository.FindAll()).IgnoreArguments().Return((new List<Document>() {doc1, doc2}).AsQueryable());
                Expect.Call(DocumentRepository.FindAll()).IgnoreArguments().Return((new List<Document> { doc1, doc2 }).AsQueryable()).Repeat.Any();
                Expect.Call(ContentRelationRepository.FindAll()).Return((new List<ContentRelation> { relation1}).AsQueryable());
                Expect.Call(FieldRepository.FindOne(x => x.Code == string.Empty)).IgnoreArguments().Return(null).Repeat.Any();
                Expect.Call(ContentRelationRepository.SaveOrUpdate(relation1)).IgnoreArguments().Return(relation1);
                Expect.Call(DocumentRepository.SaveOrUpdateContent(doc1,false)).IgnoreArguments().Return(expectedCopy).Repeat.Twice();
                Expect.Call(FolderRepository.SaveOrUpdate(doc1.Parent as Folder)).IgnoreArguments().Repeat.Twice();
            }
            using (Mocks.Playback())
            {
                var copy = documentService.CreateAndSaveDocumentCopy(doc1, folder, principal);

                Assert.AreNotEqual(doc1.Code, copy.Code);                
            }
        }

        [Test]
        public void CanCreateAndSaveAFolderCopy()
        {
            var docType = new DocumentType {Code = "docType"};
            var doc1 = new Document {Code = "doc1", EntityType = docType, Title = new CultureString("es", "Titulo1")};
            var doc2 = new Document {Code = "doc2", EntityType = docType, Title = new CultureString("es", "Titulo2")};

            var folderSource = new Folder { Code = "folderSource", Title = new CultureString("<string default=\"es\"><value lang=\"es\">folder source</value></string>"), IsProtected = false };
            var childFolder = new Folder { Code = "childFolder", Title = new CultureString("<string default=\"es\"><value lang=\"es\">child folder</value></string>"), IsProtected = false };
            folderSource.AddChildren(doc1);
            folderSource.AddChildren(doc2);
            folderSource.AddChildren(childFolder);

            doc1.Parent = folderSource;
            doc2.Parent = folderSource;

            var folderTarget = new Folder { Code = "folderTarget", Title = new CultureString("<string default=\"es\"><value lang=\"es\">folder target</value></string>"), IsProtected = false };
            var doc1cloned = new Document { Code = "doc1", Title = new CultureString("es", "Titulo1 (copy)"), Parent = folderTarget};
            var doc2cloned = new Document { Code = "doc2", Title = new CultureString("es", "Titulo2 (copy)"), Parent = folderTarget};

            using(Mocks.Record())
            {
                SetupResult.For(DocumentSettings.DocumentsCodeGenerator).Return("CodeByDateGenerator");
                Expect.Call(DocumentRepository.FindAll()).IgnoreArguments().Return((new List<Document> { doc1, doc2 }).AsQueryable()).Repeat.Any();

                //Expect.Call(FolderRepository.FindOne(x => x.Code == string.Empty)).IgnoreArguments().Return(null).Repeat.Twice();

                Expect.Call(DocumentRepository.SaveOrUpdateContent(doc1, false)).IgnoreArguments().Return(doc1cloned);
                Expect.Call(DocumentRepository.SaveOrUpdateContent(doc2,false)).IgnoreArguments().Return(doc2cloned);

                Expect.Call(ContentRelationRepository.FindAll()).Return(new List<ContentRelation>().AsQueryable()).Repeat.Any();

                Expect.Call(FieldRepository.FindOne(x => x.Code == string.Empty)).IgnoreArguments().Return(null).Repeat.Any();

                Expect.Call(FolderRepository.SaveOrUpdateContent(folderTarget,false)).IgnoreArguments().Return(folderTarget).Repeat.
                    Times(4);

                Expect.Call(FolderRepository.SaveOrUpdate(doc1.Parent as Folder)).IgnoreArguments().Return(folderTarget).Repeat.Twice();
            }
            using (Mocks.Playback())
            {
                var copy = documentService.CreateAndSaveFolderCopy(folderSource, folderTarget, principal);

                Assert.AreEqual(copy.AllChildren.Count(), 3);

                Assert.AreEqual(copy.Documents.Count(), 2);

                Assert.AreEqual(copy.Folders.Count(), 1);
            }
        }


        [Test]
        public void CanCreateAndSaveACaseFolderCopy()
        {
            var docType = new DocumentType { Code = "docType" };
            var folder = new Folder { Code = "Folder", Title = new CultureString("<string default=\"es\"><value lang=\"es\">folder</value></string>"), IsProtected = false };


            var doc1 = new Document { Code = "doc1", EntityType = docType,Folder = folder, Title = new CultureString("es", "Titulo1") };
            var doc2 = new Document { Code = "doc2", EntityType = docType, Title = new CultureString("es", "Titulo2") };

            var caseFolderElement = new CaseFolderElement
                                        {
                                            Cardinality = 1,
                                            CaseFolderType = new CaseFolderType {Code = "caseFolderType"},
                                            Description = "Mi descripción",
                                            DocumentType = docType,
                                            Mandatory = false,
                                            Name = "Hueco 1",
                                            Position = 1
                                        };


            var caseFolderType = new CaseFolderType {Code = "type1"};

            var caseFolderHolder1 = new CaseFolderHolder { Document = doc1,CaseFolderElement = caseFolderElement};
            var caseFolderHolder2 = new CaseFolderHolder {CaseFolderElement = caseFolderElement};

            var caseFolderSource = new CaseFolder
                                       {
                                           Code = "folderSource",
                                           EntityType = caseFolderType,
                                           Title =
                                               new CultureString(
                                               "<string default=\"es\"><value lang=\"es\">folder source</value></string>"),
                                           IsProtected = false,
                                           CaseFolderHolders =
                                               new List<CaseFolderHolder> {caseFolderHolder1, caseFolderHolder2}
                                       };


            var folderTarget = new Folder { Code = "folderTarget", Title = new CultureString("<string default=\"es\"><value lang=\"es\">folder target</value></string>"), IsProtected = false };
            var doc1cloned = new Document { Code = "doc1", Title = new CultureString("es", "Titulo1 (copy)"), Parent = folderTarget};

            using (Mocks.Record())
            {
                SetupResult.For(DocumentSettings.CaseFoldersCodeGenerator).Return("CodeByDateGenerator");
                SetupResult.For(DocumentSettings.DocumentsCodeGenerator).Return("CodeByDateGenerator");
               
                Expect.Call(CaseFolderRepository.FindAll()).IgnoreArguments().Return((new List<CaseFolder> {caseFolderSource}).AsQueryable()).Repeat.Any();

                Expect.Call(CaseFolderHolderRepository.SaveOrUpdate(caseFolderHolder1)).IgnoreArguments().Return(caseFolderHolder1).Repeat.Twice();

                Expect.Call(DocumentRepository.FindAll()).IgnoreArguments().Return((new List<Document> { doc1, doc2 }).AsQueryable()).Repeat.Any();

                Expect.Call(DocumentRepository.SaveOrUpdateContent(doc1,false)).IgnoreArguments().Return(doc1cloned);

                Expect.Call(ContentRelationRepository.FindAll()).Return(new List<ContentRelation>().AsQueryable()).Repeat.Any();

                Expect.Call(FieldRepository.FindOne(x => x.Code == string.Empty)).IgnoreArguments().Return(null).Repeat.Any();

                Expect.Call(CaseFolderRepository.SaveOrUpdateContent(caseFolderSource,false)).IgnoreArguments().Return(caseFolderSource).Repeat.Twice();

                Expect.Call(FolderRepository.SaveOrUpdate(doc1.Parent as Folder)).IgnoreArguments();

                Expect.Call(FolderService.IsChildFolder(caseFolderSource, folderTarget)).IgnoreArguments().Return(false).Repeat.Any();

            }
            using (Mocks.Playback())
            {
                var copy = documentService.CreateAndSaveCaseFolderCopy(caseFolderSource, folderTarget, principal);

                Assert.AreEqual(2, copy.CaseFolderHolders.Count());

                Assert.AreEqual(doc1, copy.CaseFolderHolders[0].Document);
            }
        }

        /// <summary>
        /// Cuenta los documentos de una carpeta, teniendo en cuenta carpetas hijas y permisos
        /// </summary>
        [Test]
        public void CanCountDocumentsFromAFolder()
        {
            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            var folder = new Folder { Code = "folder1", Title = new CultureString("<string default=\"es\"><value lang=\"es\">Folder1</value></string>") };

            var folder2 = new Folder { Code = "folder2", Title = new CultureString("<string default=\"es\"><value lang=\"es\">folder2</value></string>") };

            var document = new Document {Code = "document1", Title = new CultureString("es-ES", "title")};
            
            var document2 = new Document { Code = "document2", Title = new CultureString("es-ES", "title2") };

            folder.AddChildren(folder2);
            folder.AddChildren(document);
            folder2.AddChildren(document2);

            using (Mocks.Record())
            {
                Expect.Call(AuthorizationService.CheckStaticAccess("View", principal, document)).Return(true);
                Expect.Call(AuthorizationService.CheckStaticAccess("View", principal, document2)).Return(true);
            }
            using (Mocks.Playback())
            {
                var count = documentService.GetChildDocumentsCount(folder, principal);

                Assert.AreEqual(2, count);
            }
        }

        /// <summary>
        /// Cuenta los documentos de una carpeta, teniendo un documento sin permisos para el usuario en una carpeta hija
        /// </summary>
        [Test]
        public void CanCountDocumentsFromAFolderWithUnauthorizedDocuments()
        {
            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            var folder = new Folder { Code = "folder1", Title = new CultureString("<string default=\"es\"><value lang=\"es\">Folder1</value></string>") };

            var folder2 = new Folder { Code = "folder2", Title = new CultureString("<string default=\"es\"><value lang=\"es\">folder2</value></string>") };

            var document = new Document { Code = "document1", Title = new CultureString("es-ES", "title") };

            var document2 = new Document { Code = "document2", Title = new CultureString("es-ES", "title2") };

            folder.AddChildren(folder2);
            folder.AddChildren(document);
            folder2.AddChildren(document2);

            using (Mocks.Record())
            {
                Expect.Call(AuthorizationService.CheckStaticAccess("View", principal, document)).Return(true);
                Expect.Call(AuthorizationService.CheckStaticAccess("View", principal, document2)).Return(false);
            }
            using (Mocks.Playback())
            {
                var count = documentService.GetChildDocumentsCount(folder, principal);

                Assert.AreEqual(1, count);
            }
        }
        
        [Test]
        public void DuplicateRelations_HasThreeRelations_DuplicateAll()
        {
            var sourceDoc = new Document{ Name = "sourceDoc"};
            var targetDoc = new Document { Name = "TargetDoc", Folder = new Folder() };
            var doc1 = new Document{ Name = "doc1"};
            var doc2 = new Document{ Name = "doc2"};

            var sourceDocRelation1 = new ContentRelation {Source = sourceDoc, Target = doc1};
            var sourceDocRelation2 = new ContentRelation {Source = doc1, Target = sourceDoc};
            var sourceDocRelation3 = new ContentRelation {Source = sourceDoc, Target = doc2};

            var contentRelations = new List<ContentRelation> {sourceDocRelation1, sourceDocRelation2, sourceDocRelation3};

            var expectedTargetRelation1 = new ContentRelation {Source = targetDoc, Target = doc1};
            var expectedTargetRelation2 = new ContentRelation {Source = doc1, Target = targetDoc};
            var expectedTargetRelation3 = new ContentRelation {Source = targetDoc, Target = doc2};

            using (Mocks.Record())
            {
                Expect.Call(ContentRelationRepository.FindAll()).IgnoreArguments().Return(contentRelations.AsQueryable());

                Expect.Call(ContentRelationRepository.SaveOrUpdate(expectedTargetRelation1)).IgnoreArguments().Return(expectedTargetRelation1);
                Expect.Call(ContentRelationRepository.SaveOrUpdate(expectedTargetRelation2)).IgnoreArguments().Return(expectedTargetRelation2);
                Expect.Call(ContentRelationRepository.SaveOrUpdate(expectedTargetRelation3)).IgnoreArguments().Return(expectedTargetRelation3);

                Expect.Call(DocumentRepository.SaveOrUpdateContent(targetDoc,false)).IgnoreArguments().Return(targetDoc);

                Expect.Call(FolderRepository.SaveOrUpdate(doc1.Parent as Folder)).IgnoreArguments();
            }
            using (Mocks.Playback())
            {
                documentService.DuplicateRelations(sourceDoc, targetDoc);
            }
        }

        [Test]
        public void HasPendingPrerequisites_HolderWithCardinalityTwoAndOnlyOneFilled_True()
        {
            var caseFolderElementDni = new CaseFolderElement { Code = "Dni", Name = "DNI", Cardinality = 2 };
            var caseFolderElementCert = new CaseFolderElement { Code = "Cert", Name = "Certificado empadronamiento", Prerequisite = caseFolderElementDni };

            var caseFolder = new CaseFolder { Code = "cs.01" };

            var caseFolderHolderCert = new CaseFolderHolder { CaseFolderElement = caseFolderElementCert, CaseFolder = caseFolder, Document = null };
            var caseFolderHolderDni1 = new CaseFolderHolder { CaseFolderElement = caseFolderElementDni, CaseFolder = caseFolder, Document = new Document() };
            var caseFolderHolderDni2 = new CaseFolderHolder { CaseFolderElement = caseFolderElementDni, CaseFolder = caseFolder, Document = null };

            caseFolder.CaseFolderHolders = new List<CaseFolderHolder> { caseFolderHolderCert, caseFolderHolderDni1, caseFolderHolderDni2 };

            var result = documentService.HasPendingPrerequisites(caseFolder, caseFolderElementCert);

            Assert.IsTrue(result);
        }

        [Test]
        public void HasPendingPrerequisites_HolderWithCardinalityTwoAndTwoFilled_False()
        {
            var caseFolderElementDni = new CaseFolderElement { Code = "Dni", Name = "DNI", Cardinality = 2 };
            var caseFolderElementCert = new CaseFolderElement { Code = "Cert", Name = "Certificado empadronamiento", Prerequisite = caseFolderElementDni };

            var caseFolder = new CaseFolder { Code = "cs.01" };

            var caseFolderHolderCert = new CaseFolderHolder { CaseFolderElement = caseFolderElementCert, CaseFolder = caseFolder, Document = new Document() };
            var caseFolderHolderDni1 = new CaseFolderHolder { CaseFolderElement = caseFolderElementDni, CaseFolder = caseFolder, Document = new Document() };
            var caseFolderHolderDni2 = new CaseFolderHolder { CaseFolderElement = caseFolderElementDni, CaseFolder = caseFolder, Document = new Document() };

            caseFolder.CaseFolderHolders = new List<CaseFolderHolder> { caseFolderHolderCert, caseFolderHolderDni1, caseFolderHolderDni2 };

            var result = documentService.HasPendingPrerequisites(caseFolder, caseFolderElementCert);

            Assert.IsFalse(result);
        }

        [Test]
        public void HasPendingPrerequisites_OnePrerequisitePending_True()
        {
            var caseFolderElementDni = new CaseFolderElement { Code = "01", Name = "DNI", Cardinality = 1 };
            var caseFolderElementCert = new CaseFolderElement { Code = "02", Name = "Certificado empadronamiento", Prerequisite = caseFolderElementDni };

            var caseFolder = new CaseFolder { Code = "cs.01" };

            var caseFolderHolderDni = new CaseFolderHolder { CaseFolder = caseFolder, CaseFolderElement = caseFolderElementDni, Document = null};
            var caseFolderHolderCert = new CaseFolderHolder { CaseFolder = caseFolder, CaseFolderElement = caseFolderElementCert, Document = null };

            caseFolder.CaseFolderHolders = new List<CaseFolderHolder> { caseFolderHolderDni, caseFolderHolderCert };

            var result = documentService.HasPendingPrerequisites(caseFolder, caseFolderElementCert);

            Assert.IsTrue(result);
        }

        [Test]
        public void HasPendingPrerequisites_NoPrerequisitePending_False()
        {
            var caseFolderElement1 = new CaseFolderElement { Code = "01", Name = "DNI", };
            var caseFolderElement2 = new CaseFolderElement { Code = "02", Name = "Certificado empadronamiento", Prerequisite = caseFolderElement1 };

            var caseFolder = new CaseFolder { Code = "cs.01", CaseFolderHolders = new List<CaseFolderHolder>()};

            var caseFolderHolder1 = new CaseFolderHolder { CaseFolderElement = caseFolderElement1, CaseFolder = caseFolder, Document = new Document() };

            caseFolder.CaseFolderHolders = new List<CaseFolderHolder> { caseFolderHolder1 };

            var result = documentService.HasPendingPrerequisites(caseFolder, caseFolderElement2);

            Assert.IsFalse(result);
        }

        [Test]
        public void GetKeyword_ByWord_Keyword()
        {
            documentService.GetKeyword("AJP");
        }
    }
}

