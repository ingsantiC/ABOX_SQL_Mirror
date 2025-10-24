using Adapting.Core.Membership;

namespace Adapting.Document.Tests.Services
{
    using System;
    using System.IO;
    using Castle.MicroKernel.Registration;
    using Common.Culture;
    using Common.Data;
    using Core.Contents;
    using Core.Data;
    using Core.Metadata;
    using Core.Registrars;
    using Core.TestHelpers;
    using Core.Web.Metadata;
    using Core.Workflow;
    using Document.Domain;
    using Document.Services;
    using NUnit.Framework;
    using Rhino.Mocks;
    using File=Core.Contents.File;

    [TestFixture]
    public class FolderServiceFixture : ComplexTestBase
    {
        private MockRepository Mocks;

        private FolderService FolderService;
        private IRepositoryService RepositoryService;
        private IDocumentService DocumentService;
        private IContentService ContentsService;
        private IWorkflowService WorkflowService;
        private IUserService UserService;
        private IAuthorizationService AuthorizationService;
        private ICustomFieldService customFieldService;

        protected IContentRepository<File> FileRepository;
        protected IContentRepository<Folder> FolderRepository;
        protected IContentRepository<CaseFolder> CaseFolderRepository;
        protected IContentRepository<Document> DocumentRepository;
        protected IRepository<CaseFolderHolder> CaseFolderHolderRepository { get; set; }

        protected IDocumentSettings DocumentSettings { get; set; }

        protected FileRepository TempRepository;

        private FolderType rootFolderType;

        [SetUp]
        public void Setup()
        {
            Mocks = new MockRepository();

            DocumentService = Mocks.StrictMock<IDocumentService>();
            ContentsService = Mocks.DynamicMock<IContentService>();
            WorkflowService = Mocks.DynamicMock<IWorkflowService>();
            UserService = Mocks.StrictMock<IUserService>();
            AuthorizationService = Mocks.StrictMock<IAuthorizationService>();

            FolderRepository = Mocks.DynamicMock<IContentRepository<Folder>>();
            CaseFolderRepository = Mocks.DynamicMock<IContentRepository<CaseFolder>>();
            DocumentRepository = Mocks.DynamicMock<IContentRepository<Document>>();
            CaseFolderHolderRepository = Mocks.DynamicMock<IRepository<CaseFolderHolder>>();

            DocumentSettings = Mocks.DynamicMock<IDocumentSettings>();
            customFieldService = Mocks.DynamicMock<ICustomFieldService>();

            Container.Kernel.Register(Component.For<IDocumentSettings>().Instance(DocumentSettings));
            Container.Kernel.Register(Component.For<ICustomFieldService>().Instance(customFieldService));

            rootFolderType = new FolderType{Code = FolderType.RootCode};

            FolderService = new FolderService(FolderRepository, CaseFolderRepository, DocumentRepository, CaseFolderHolderRepository);

            TempRepository = Mocks.Stub<FileRepository>(string.Empty, Environment.CurrentDirectory + "\\TestItems");

            RepositoryService = Mocks.DynamicMock<IRepositoryService>();

            SetupResult.For(RepositoryService.GetRepository(DocumentModule.DocumentRepository)).Return(TempRepository);

            FolderService.RepositoryService = RepositoryService;
            FolderService.DocumentService = DocumentService;
            FolderService.ContentsService = ContentsService;
            FolderService.WorkflowService = WorkflowService;
            FolderService._userService = UserService;
            FolderService.AuthorizationService = AuthorizationService;
            FolderService.CustomFieldService = customFieldService;

            var reg = new StaticContentRegistrar();

            reg.Register();

        }

        [Test]
        public void GenerateFolderWithAnnexesFixture()
        {
            var folder = new Folder { Name = "Test 3", Code =  "T3"};

            folder.AddChildren(new Document { Code = "c1", Title = new CultureString("es-ES", "Documento 1"), MainFile = new File { Path = "testForm.docx" } });

            using (Mocks.Record())
            {
                SetupResult.For(DocumentSettings.WriteFolderNameInCreateZipFolder).Return(false);
            }

            using (Mocks.Playback())
            {
                var result = FolderService.GenerateFolderWithAnnexes(folder, Environment.CurrentDirectory);

                Assert.IsNotNull(result);
                Assert.AreEqual(Directory.GetFiles(result).Length,1);
                Assert.AreEqual(Directory.GetFiles(result)[0], string.Format("{0}\\{1}-{2}{3}",result,folder.Documents[0].Code,folder.Documents[0].VersionLabel, Path.GetExtension(folder.Documents[0].MainFile.Path)));
            }
        }

        [Test]
        public void Archive_FolderWithDocuments_ArchiveAll()
        {
            var doc1 = new Document {Code = "01", IsArchived = false};
            var doc2 = new Document {Code = "02", IsArchived = false};

            var folder1 = new Folder {Code = "f1", IsArchived = false};
            
            folder1.AddChildren(doc1);
            folder1.AddChildren(doc2);

            using (Mocks.Record())
            {
                Expect.Call(() => DocumentService.ArchiveDocument(doc1)).WhenCalled(invocation => doc1.IsArchived = true);
                Expect.Call(() => DocumentService.ArchiveDocument(doc2)).WhenCalled(invocation => doc2.IsArchived = true);
            }

            using (Mocks.Playback())
            {
                FolderService.Archive(folder1);

                Assert.IsTrue(folder1.IsArchived);

                foreach (var document in folder1.Documents)
                {
                    Assert.IsTrue(document.IsArchived);    
                }                
            }
        }

        [Test]
        public void CreateFolderHierarchyFromOrganization_OrganizationWithoutParent_OneFolderLevel()
        {
            var organization = new Organization {Code = "1234", Name = "organization1"};

            var expectedFolder = new Folder {Code = "f1", Name = organization.Name, Title = new CultureString("es-ES", organization.Name)};

            var organizationId = new Guid();

            using (Mocks.Record())
            {
                Expect.Call(UserService.GetOrganization(organizationId)).Return(organization);
                
                // Validación de que no exista la carpeta
                Expect.Call(DocumentService.GetFolder(null)).IgnoreArguments().Return(null);
                Expect.Call(DocumentService.GetFolderType(FolderType.RootCode)).Return(rootFolderType);
                Expect.Call(DocumentService.SaveFolder(null,false)).IgnoreArguments().Return(expectedFolder);

                SetupResult.For(DocumentSettings.OrganizationFieldCode).Return("orgField");
                //Expect.Call(this.DocumentSettings.OrganizationFieldCode).Return("orgField");
                Expect.Call(this.customFieldService.GetField("orgField")).Return(new OrganizationField());

                // Validación de que no existe el rol interno para la organización
                Expect.Call(UserService.GetRole(null)).IgnoreArguments().Return(null);
                Expect.Call(UserService.SaveRole(null)).IgnoreArguments().Return(null);

                // Guardamos permisos
                Expect.Call(AuthorizationService.SaveStaticPermission(null)).IgnoreArguments().Return(null);
                Expect.Call(()=>AuthorizationService.RebuildPermissionCache(null)).IgnoreArguments();
                Expect.Call(() => AuthorizationService.RebuildHierarchie(null)).IgnoreArguments();
            }

            using (Mocks.Playback())
            {
                var result = FolderService.CreateFolderHierarchyFromOrganization(organizationId);   

                Assert.IsTrue(result);
            }
        }

        [Test]
        public void CreateFolderHierarchyFromOrganization_OrganizationWithParent_TwoFolderLevel()
        {
            var organization = new Organization { Code = "root", Name = "rootOrganization" };
            var organization_1 = new Organization { Parent = organization, Code = "org1", Name = "organization1" };

            var expectedFolderRoot = new Folder { Code = "f1", Name = organization.Name, Title = new CultureString("es-ES", organization.Name) };
            //var expectedFolder1 = new Folder { Parent = expectedFolderRoot, Code = "f1", Name = organization.Name, Title = new CultureString("es-ES", organization.Name) };

            var organizationId = new Guid();

            using (Mocks.Record())
            {
                Expect.Call(UserService.GetOrganization(organizationId)).Return(organization_1);

                /** ITERACIÓN 1 **/
                // Validación de que no exista la carpeta
                SetupResult.For(DocumentSettings.OrganizationFieldCode).Return("orgField");
                Expect.Call(this.customFieldService.GetField("orgField")).Return(new OrganizationField()).Repeat.Times(2);
                Expect.Call(DocumentService.GetFolder(null)).IgnoreArguments().Return(null).Repeat.Twice();
                Expect.Call(DocumentService.GetFolderType(FolderType.RootCode)).Return(rootFolderType).Repeat.Twice();
                Expect.Call(DocumentService.SaveFolder(null,false)).IgnoreArguments().Return(expectedFolderRoot).Repeat.Twice();

                // Validación de que no existe el rol interno para la organización
                Expect.Call(UserService.GetRole(null)).IgnoreArguments().Return(null);
                Expect.Call(UserService.SaveRole(null)).IgnoreArguments().Return(null);

                // Guardamos permisos
                Expect.Call(AuthorizationService.SaveStaticPermission(null)).IgnoreArguments().Return(null).Repeat.Times(2);

                /** ITERACIÓN 2 **/
                // Validación de que no existe el rol interno para la organización
                Expect.Call(UserService.GetRole(null)).IgnoreArguments().Return(null);
                Expect.Call(UserService.SaveRole(null)).IgnoreArguments().Return(null);

                // Guardamos permisos
               Expect.Call(()=>AuthorizationService.RebuildPermissionCache(null)).IgnoreArguments().Repeat.Times(2);
               Expect.Call(() => AuthorizationService.RebuildHierarchie(null)).IgnoreArguments().Repeat.Twice();
            }

            using (Mocks.Playback())
            {
                var result = FolderService.CreateFolderHierarchyFromOrganization(organizationId);

                Assert.IsTrue(result);
            }
        }
    }
}
