using Adapting.Core.Interfaces;

namespace Adapting.Document.WebServices.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;    
    using System.Linq;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Culture;
    using Common.Messaging;
    using Common.Windsor;
    using Common.XmlRpc.Tools;
    using Core.Application;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.Metadata;
    using Core.Web.Settings;
    using Core.Workflow;
    using Domain;
    using Impl;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Network.Services;
    using Rhino.Mocks;
    using Services;
    using File = Core.Contents.File;

    [TestFixture]
    public class LegacyDocumentApiTests
    {
        private ILegacyDocumentApi api;
        private MockRepository mocks;
        private WindsorContainer container;
        private IDocumentService documentService;
        private IUserService userService;
        private IWorkflowService workflowService;
        private IContentService contentService;
        private IRepositoryService repositoryService;
        private ICustomFieldService customFieldService;
        private IMessagingService messagingService;
        private IConfigurationService configurationService;
        private IAuthorizationService authorizationService;
        private ICommonWebServices commonWebServices;

        private IDocumentSettings DocumentSettings { get; set; }
        private IGlobalSettings GlobalSettings { get; set; }
        private IMailSettings MailSettings { get; set; }

        private const string ValidCreateToken = "2242ae1d13484623958066e6f2b014cf";
        private const string ValidUpdateToken = "f08414d71eb04fc7a3387e8f45f7fd7f"; // TEST_CODE
        //private const string ValidQueryToken = "4821898ba722494489c1d42fab7f0f82";

        [SetUp]
        public void Setup()
        {
            mocks = new MockRepository();

            container = new WindsorContainer();

            var locator = new WindsorServiceLocator(container);

            ServiceLocator.SetLocatorProvider(() => locator);

            DocumentSettings = mocks.StrictMock<IDocumentSettings>();
            
            container.Kernel.Register(Component.For<IDocumentSettings>().Instance(this.DocumentSettings));

            GlobalSettings = mocks.StrictMock<IGlobalSettings>();

            container.Kernel.Register(Component.For<IGlobalSettings>().Instance(this.GlobalSettings));

            MailSettings = mocks.StrictMock<IMailSettings>();

            container.Kernel.Register(Component.For<IMailSettings>().Instance(this.MailSettings));

            documentService = mocks.StrictMock<IDocumentService>();
            userService = mocks.DynamicMock<IUserService>();
            workflowService = mocks.DynamicMock<IWorkflowService>();
            contentService = mocks.DynamicMock<IContentService>();
            repositoryService = mocks.DynamicMock<IRepositoryService>();
            customFieldService = mocks.StrictMock<ICustomFieldService>();
            messagingService = mocks.StrictMock<IMessagingService>();
            configurationService = mocks.StrictMock<IConfigurationService>();
            authorizationService = mocks.StrictMock<IAuthorizationService>();
            commonWebServices = mocks.StrictMock<ICommonWebServices>();

            container.Kernel.Register(Component.For<ICommonWebServices>().Instance(this.commonWebServices));
            
            container.Kernel.Register(Component.For<IDocumentService>().Instance(this.documentService));
            container.Kernel.Register(Component.For<IUserService>().Instance(this.userService));
            container.Kernel.Register(Component.For<IWorkflowService>().Instance(this.workflowService));
            container.Kernel.Register(Component.For<IContentService>().Instance(this.contentService));
            container.Kernel.Register(Component.For<IRepositoryService>().Instance(this.repositoryService));
            container.Kernel.Register(Component.For<ICustomFieldService>().Instance(this.customFieldService));
            container.Kernel.Register(Component.For<IMessagingService>().Instance(this.messagingService));
            container.Kernel.Register(Component.For<IConfigurationService>().Instance(this.configurationService));
            container.Kernel.Register(Component.For<IAuthorizationService>().Instance(this.authorizationService));

            api = new LegacyDocumentApi();           
        }

        

        [Test]
        public void TiposDocumentalesDisponibles_WithValidCredentials_DocumentTypes()
        {
            var folder = new Folder {Code = "folderCode"};

            var documentType = new DocumentType { Name = new CultureString("es", "nombre"), Code = "0123", Parent = null, DefaultFolder = folder};
            using (mocks.Record())
            {                
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new [] {"DocumentType_View"})).IgnoreArguments().Return(true);
                documentService.Expect(x => x.FindAllDocumentTypes()).Return(new List<DocumentType> { documentType }.AsQueryable());
            }
            using (mocks.Playback())
            {                
                var types = api.TiposDocumentalesDisponibles(ValidCreateToken);

                Assert.IsNotNull(types);

                Assert.IsNotNullOrEmpty(types.exitvalue);

                Assert.IsTrue(types.exitvalue.Contains(folder.Code));
            }
        }

        [Test]
        public void FindAllEntityTypes_FolderEntity_FolderTypes()
        {            
            var parentFolderType = new FolderType { Name = new CultureString("es", "parent"), Code = "0123parent", Parent = null };

            var folderType = new FolderType { Name = new CultureString("es", "nombre"), Code = "0123", Parent = parentFolderType };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "FolderType_View" })).IgnoreArguments().Return(true);
                documentService.Expect(x => x.FindAllFolderTypes()).Return(new List<FolderType> { folderType }.AsQueryable());
            }
            using (mocks.Playback())
            {
                var types = api.FindAllEntityTypes(ValidCreateToken, Folder.EntityName);

                Assert.IsNotNull(types);

                Assert.IsNotNullOrEmpty(types.exitvalue);

                Assert.IsTrue(types.exitvalue.Contains(folderType.Code));
            }
        }

        [Test]
        public void FindAllEntityTypes_DocumentEntity_DocumentTypes()
        {
            var parentDocumentType = new DocumentType { Name = new CultureString("es", "parent"), Code = "0123parent", Parent = null };

            var documentType = new DocumentType { Name = new CultureString("es", "nombre"), Code = "0123", Parent = parentDocumentType };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "DocumentType_View" })).IgnoreArguments().Return(true);
                documentService.Expect(x => x.FindAllDocumentTypes()).Return(new List<DocumentType> { documentType }.AsQueryable());
                customFieldService.Expect(x => x.FindAllSchemas(documentType)).Return(new List<Schema> { });
            }
            using (mocks.Playback())
            {
                var types = api.FindAllEntityTypes(ValidCreateToken, Document.EntityName);

                Assert.IsNotNull(types);

                Assert.IsNotNullOrEmpty(types.exitvalue);

                Assert.IsTrue(types.exitvalue.Contains(documentType.Code));

                Assert.IsTrue(types.exitvalue.Contains(parentDocumentType.Code));
            }
        }

        [Test]
        public void FindAllEntityTypes_DocumentEntity_CaseFolderTypes()
        {
            var parentCaseFolderType = new CaseFolderType { Name = new CultureString("es", "parent"), Code = "0123parent", Parent = null };

            var caseFolderType = new CaseFolderType { Name = new CultureString("es", "nombre"), Code = "0123", Parent = parentCaseFolderType };

            var caseFoldersList = new List<CaseFolderType> {caseFolderType};

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "CaseFolderType_View" })).IgnoreArguments().Return(true);
                documentService.Expect(x => x.FindAllCaseFolderTypes()).Return(caseFoldersList.AsQueryable());
            }
            using (mocks.Playback())
            {
                var types = api.FindAllEntityTypes(ValidCreateToken, CaseFolder.EntityName);

                Assert.IsNotNull(types);

                Assert.IsNotNullOrEmpty(types.exitvalue);

                Assert.IsTrue(types.exitvalue.Contains(caseFolderType.Code));

                Assert.IsTrue(types.exitvalue.Contains(parentCaseFolderType.Code));
            }
        }

        [Test]
        public void CarpetasDisponibles_WithValidCredentials_Folders()
        {
            var folder = new Folder { Name = "Facturas", Code = "0123", Parent = null };
            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");
                documentService.Expect(x => x.FindAllFolders()).Return(new List<Folder> { folder }.AsQueryable());
            }
            using (mocks.Playback())
            {
                var carpetas = api.CarpetasDisponibles(ValidCreateToken);

                Assert.IsNotNull(carpetas);

                Assert.IsNotNullOrEmpty(carpetas.exitvalue);
            }
        }

        [Test]
        public void CarpetasDisponibles_WithValidCredentials_ContainCaseFolders()
        {
            var folder = new Folder { Name = "Facturas", Code = "0123", Parent = null };
            var caseFolder = new CaseFolder { Name = "expediente 01", Code = "exp" };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");
                documentService.Expect(x => x.FindAllFolders()).Return(new List<Folder> { folder, caseFolder }.AsQueryable());
            }
            using (mocks.Playback())
            {                
                var carpetas = api.CarpetasDisponibles(ValidCreateToken);

                Assert.IsNotNull(carpetas);

                Assert.IsNotNullOrEmpty(carpetas.exitvalue);
            }
        }

        [Test]
        public void GetDocumentInfo_WithValidCredentials_DocumentInfo()
        {
            var document = new Document
                               {
                                   DateCreated = DateTime.Now,
                                   DateModified = DateTime.Now,
                                   Title = new CultureString("es-ES", "title"),
                                   Description = new CultureString("es-ES", "description"),
                                   WorkflowStateDate = DateTime.Now,
                                   EntityType = new DocumentType { Name = new CultureString("es-ES", "Factura") }
                               };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");                
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Document_View" })).IgnoreArguments().Return(true);
                documentService.Expect(x => x.GetDocument("code_test")).Return(document);
            }
            using (mocks.Playback())
            {
               var result = api.GetDocumentInfo(ValidCreateToken, "code_test");

                Assert.IsNotNull(result);

                Assert.IsNotNullOrEmpty(result.exitvalue);
            }
        }

        [Test]
        public void GetCaseFolderInfo_WithValidCredentials_CaseFolderInfo()
        {
            var caseFolderType = new CaseFolderType { Name = new CultureString("es-ES", "Factura") };

            var caseFolderElement = new CaseFolderElement() { Code = "holder0123" };

            caseFolderType.CaseFolderElements = new List<CaseFolderElement>()
                {
                    caseFolderElement
                };

            var caseFolder = new CaseFolder
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Title = new CultureString("es-ES", "title"),
                Description = new CultureString("es-ES", "description"),
                WorkflowStateDate = DateTime.Now,
                EntityType = caseFolderType,
                CaseFolderHolders = new List<CaseFolderHolder>(){ new CaseFolderHolder()
                    {
                        CaseFolderElement = caseFolderElement
                    }}

            };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "CaseFolder_View" })).IgnoreArguments().Return(true);
                documentService.Expect(x => x.GetCaseFolder("code_test")).Return(caseFolder);
            }
            using (mocks.Playback())
            {
                var result = api.GetCaseFolderInfo(ValidCreateToken, "code_test");

                Assert.IsNotNull(result);

                Assert.IsNotNullOrEmpty(result.exitvalue);

                Assert.IsTrue(result.exitvalue.Contains("<title>title</title>"));

                Assert.IsTrue(result.exitvalue.Contains("<code>holder0123"));
            }
        }

        [Test]
        public void GetDocumentInfo_WithInvalidCode_Error()
        {
            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Document_View" })).IgnoreArguments().Return(true);                
                documentService.Expect(x => x.GetDocument("code_test")).Return(null);
            }
            using (mocks.Playback())
            {
                var result = api.GetDocumentInfo(ValidCreateToken, "code_test");

                Assert.IsNotNull(result);

                Assert.AreEqual("-11", result.exitvalue);
            }
        }

        [Test]
        public void SaveOrUpdateDocument_WithNewDocument_CreatesDocument()
        {
            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");
                userService.Expect(x => x.GetUser("admin")).Return(new User { UserName = "admin", DefaultLanguage = "es-ES" });
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Document_Edit" })).IgnoreArguments().Return(true);                

                documentService.Expect(x => x.GetDocumentType(DocumentType.RootCode)).Return(new DocumentType());
                documentService.Expect(x => x.GenerateDocumentCode(null, null, DocumentRegistryMode.Normal, true)).IgnoreArguments().Return("CODE_TEST");
                documentService.Expect(x => x.GetFolder(Folder.RootCode)).Return(new Folder());

                customFieldService.Expect(x => x.GetField("captureIp")).Return(null);
                customFieldService.Expect(x => x.GetField("captureMac")).Return(null);
                customFieldService.Expect(x => x.GetField("codeGenerator")).Return(null);
                customFieldService.Expect(x => x.GetField("registryDevice")).Return(null);

                documentService.Expect(x => x.GetKeyword("keyword1")).IgnoreArguments().Return(new Keyword()).Repeat.Twice();

                //documentService.Expect(x => x.SaveDocument(null,false)).IgnoreArguments().Do(returnArg);
                documentService.Expect(x => x.SaveDocument(null, false)).IgnoreArguments().Return(new Document { Code = "TEST_CODE", Title = new CultureString("es-ES", "título español1") });

                commonWebServices.Expect(x => x.SetCurrentUserNameLog("test", "test")).IgnoreArguments();
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidCreateToken), Is.EqualTo(ClientCache.AccessLevel.Create));

                var documentCode = api.SaveOrUpdateDocument(ValidCreateToken, "Prueba", string.Empty, DocumentType.RootCode, "RootFolder", "Prueba descripción", "keyword1,keyword2");

                Assert.That(documentCode.exitvalue, Is.Not.Empty);
            }
        }

        [Test]
        public void SaveOrUpdateDocument_WithIncorrectDocumentType_Error()
        {
            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");
                userService.Expect(x => x.GetUser("admin")).Return(new User { UserName = "admin", DefaultLanguage = "es-ES" });
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Document_Edit" })).IgnoreArguments().Return(true);                

                documentService.Expect(x => x.GetDocumentType("None")).Return(null);
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidCreateToken), Is.EqualTo(ClientCache.AccessLevel.Create));

                var result = api.SaveOrUpdateDocument(ValidCreateToken, "Prueba", string.Empty, "None", "RootFolder", "Prueba descripción", "keyword1,keyword2,");

                Assert.That(result.exitvalue, Is.Not.Empty);

                Assert.IsNotNullOrEmpty(result.exitvalue);
            }
        }

        /// <summary>
        /// Si no se indica el tipo de carpeta se asignará el tipo genérico
        /// </summary>
        [Test]
        public void SaveOrUpdateFolder_WithoutFolderType_OkWithRootFolderType()
        {            
            var folderType = new FolderType { Name = new CultureString("es-ES", "Tipo1") };

            var folder = new Folder { EntityType = folderType, Code = "01234" };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");
                userService.Expect(x => x.GetUser("admin")).Return(new User { UserName = "admin", DefaultLanguage = "es-ES" });
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Folder_Edit" })).IgnoreArguments().Return(true);                

                documentService.Expect(x => x.GetFolderType(FolderType.RootCode)).Return(folderType);

                documentService.Expect(x => x.GetFolder(Folder.RootCode)).Return(folder);

                documentService.Expect(x => x.GenerateFolderCode(folder)).IgnoreArguments().Return("01234");

                documentService.Expect(x => x.GetKeyword("keyword1")).IgnoreArguments().Return(new Keyword()).Repeat.Twice();

                documentService.Expect(x => x.SaveFolder(null, false)).IgnoreArguments().Return(folder);
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidCreateToken), Is.EqualTo(ClientCache.AccessLevel.Create));

                var result = api.SaveOrUpdateFolder(ValidCreateToken, "Prueba", string.Empty, string.Empty, string.Empty, "Prueba descripción", "keyword1,keyword2");

                Assert.That(result.exitvalue, Is.Not.Empty);

                Assert.IsNotNullOrEmpty(result.exitvalue);
            }
        }

        /// <summary>
        /// Si no se indica carpeta y el tipo documental indicado NO tiene carpeta por defecto, se asignará a Inbox
        /// </summary>
        [Test]
        public void SaveOrUpdateDocument_WithoutFolderAndDocumentTypeHasNoDefaultFolder_OkWithInboxFolder()
        {
            var inboxFolder = new Folder { Code = "inbox", Name = "Inbox folder" };

            var documentType = new DocumentType { Code = "1234", Name = new CultureString("es-ES", "Tipo1") };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");
                userService.Expect(x => x.GetUser("admin")).Return(new User { UserName = "admin", DefaultLanguage = "es-ES" });
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Document_Edit" })).IgnoreArguments().Return(true);                
                
                documentService.Expect(x => x.GetDocumentType("1234")).Return(documentType);

                documentService.Expect(x => x.GetFolder(Folder.InboxCode)).Return(inboxFolder);

                documentService.Expect(x => x.GenerateDocumentCode(null, null, DocumentRegistryMode.Normal, true)).IgnoreArguments().Return("01234");
               
                customFieldService.Expect(x => x.GetField("captureIp")).Return(null);
                customFieldService.Expect(x => x.GetField("captureMac")).Return(null);
                customFieldService.Expect(x => x.GetField("codeGenerator")).Return(null);
                customFieldService.Expect(x => x.GetField("registryDevice")).Return(null);

                documentService.Expect(x => x.GetKeyword("keyword1")).IgnoreArguments().Return(new Keyword()).Repeat.Twice();

                documentService.Expect(x => x.SaveDocument(null, false)).IgnoreArguments().Return(new Document { Code = "TEST_CODE", Title = new CultureString("es-ES", "título español1") });

                commonWebServices.Expect(x => x.SetCurrentUserNameLog("test", "test")).IgnoreArguments();
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidCreateToken), Is.EqualTo(ClientCache.AccessLevel.Create));

                var result = api.SaveOrUpdateDocument(ValidCreateToken, "Prueba", string.Empty, "1234", string.Empty, "Prueba descripción", "keyword1,keyword2,");

                Assert.That(result.exitvalue, Is.Not.Empty);

                Assert.IsNotNullOrEmpty(result.exitvalue);
            }
        }

        /// <summary>
        /// Si no se indica carpeta y el tipo documental indicado SI tiene carpeta por defecto, se asignará a ella
        /// </summary>
        [Test]
        public void SaveOrUpdateDocument_WithoutFolderAndDocumentTypeHasDefaultFolder_OkWithDefaultFolder()
        {
            var defaultFolder = new Folder { Code = "folder1", Name = "folder" };

            var documentType = new DocumentType { DefaultFolder = defaultFolder, Code = "1234", Name = new CultureString("es-ES", "Tipo1") };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");
                userService.Expect(x => x.GetUser("admin")).Return(new User { UserName = "admin", DefaultLanguage = "es-ES" });
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Document_Edit" })).IgnoreArguments().Return(true);                

                documentService.Expect(x => x.GetDocumentType("1234")).Return(documentType);

                documentService.Expect(x => x.GenerateDocumentCode(null, null, DocumentRegistryMode.Normal, true)).IgnoreArguments().Return("01234");                

                customFieldService.Expect(x => x.GetField("captureIp")).Return(null);
                customFieldService.Expect(x => x.GetField("captureMac")).Return(null);
                customFieldService.Expect(x => x.GetField("codeGenerator")).Return(null);
                customFieldService.Expect(x => x.GetField("registryDevice")).Return(null);

                documentService.Expect(x => x.SaveDocument(null, false)).IgnoreArguments().Return(new Document { Code = "TEST_CODE", Title = new CultureString("es-ES", "título español1") });

                commonWebServices.Expect(x => x.SetCurrentUserNameLog("test", "test")).IgnoreArguments();
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidCreateToken), Is.EqualTo(ClientCache.AccessLevel.Create));

                var result = api.SaveOrUpdateDocument(ValidCreateToken, "Prueba", string.Empty, "1234", string.Empty, "Prueba descripción", "");

                Assert.That(result.exitvalue, Is.Not.Empty);

                Assert.IsNotNullOrEmpty(result.exitvalue);
            }
        }

        [Test]
        public void SaveOrUpdateDocument_WithExistingDocument_UpdatesDocument()
        {
            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidUpdateToken, "admin", ClientCache.AccessLevel.Update, "TEST_CODE");
                userService.Expect(x => x.GetUser("admin")).Return(new User { UserName = "admin", DefaultLanguage = "es-ES" });
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Document_Edit" })).IgnoreArguments().Return(true);                

                documentService.Expect(x => x.GetDocument("TEST_CODE")).Return(new Document { Code = "TEST_CODE", Title = new CultureString("es-ES", "título español1") });
                documentService.Expect(x => x.SaveDocument(null, false, true)).IgnoreArguments().Return(new Document { Code = "TEST_CODE", Title = new CultureString("es-ES", "título español1") });

                commonWebServices.Expect(x => x.SetCurrentUserNameLog("test", "test")).IgnoreArguments();
            }

            using (mocks.Playback())
            {
                var documentCode = api.SaveOrUpdateDocument(ValidUpdateToken, "Prueba", string.Empty, DocumentType.RootCode, "RootFolder", "Prueba descripción", string.Empty);

                Assert.That(documentCode.exitvalue, Is.EqualTo("TEST_CODE"));
            }
        }

        [Test]
        public void SaveOrUpdateDocument_ToACaseFolderHolder_CreateDocumentAndFillHolder()
        {
            var caseFolder = new CaseFolder() { Code = "expdte01" };

            var caseFolderElement = new CaseFolderElement() { Code = "01.02" };

            var caseFolderHolder = new CaseFolderHolder(){CaseFolder = caseFolder, CaseFolderElement = caseFolderElement, Document = null};

            var caseFolderHolders = new List<CaseFolderHolder>()
                {
                    caseFolderHolder
                };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");
                userService.Expect(x => x.GetUser("admin")).Return(new User { UserName = "admin", DefaultLanguage = "es-ES" });
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Document_Edit" })).IgnoreArguments().Return(true);

                documentService.Expect(x => x.GetDocumentType(DocumentType.RootCode)).Return(new DocumentType());
                documentService.Expect(x => x.GenerateDocumentCode(null, null, DocumentRegistryMode.Normal, true)).IgnoreArguments().Return("CODE_TEST");
                documentService.Expect(x => x.GetFolder("expdte01")).Return(caseFolder);

                customFieldService.Expect(x => x.GetField("captureIp")).Return(null);
                customFieldService.Expect(x => x.GetField("captureMac")).Return(null);
                customFieldService.Expect(x => x.GetField("codeGenerator")).Return(null);
                customFieldService.Expect(x => x.GetField("registryDevice")).Return(null);

                documentService.Expect(x => x.GetKeyword("keyword1")).IgnoreArguments().Return(new Keyword()).Repeat.Twice();

                //documentService.Expect(x => x.SaveDocument(null,false)).IgnoreArguments().Do(returnArg);
                documentService.Expect(x => x.SaveDocument(null, false)).IgnoreArguments().Return(new Document { Code = "TEST_CODE", Title = new CultureString("es-ES", "título español1") });

                commonWebServices.Expect(x => x.SetCurrentUserNameLog("test", "test")).IgnoreArguments();

                documentService.Expect(x => x.FindAllCaseFoldeHolders()).IgnoreArguments().Return(caseFolderHolders.AsQueryable());
                documentService.Expect(x => x.SaveCaseFolderHolder(caseFolderHolder)).IgnoreArguments().Return(new CaseFolderHolder());
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidCreateToken), Is.EqualTo(ClientCache.AccessLevel.Create));

                var documentCode = api.SaveOrUpdateDocument(ValidCreateToken, "Prueba para rellenar un hueco", string.Empty, DocumentType.RootCode, "expdte01#01.02", "Prueba descripción", "keyword1,keyword2");

                Assert.That(documentCode.exitvalue, Is.Not.Empty);
            }
        }

        [Test]
        public void SaveOrUpdateFolder_WithExistingFolder_UpdatesFolder()
        {
            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidUpdateToken, "admin", ClientCache.AccessLevel.Update, "TEST_CODE");      
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Folder_Edit" })).IgnoreArguments().Return(true);
                userService.Expect(x => x.GetUser("admin")).Return(new User { UserName = "admin", DefaultLanguage = "es-ES" });

                documentService.Expect(x => x.GetFolder("TEST_CODE")).Return(new Folder { Code = "TEST_CODE", Title = new CultureString("es-ES", "título español1") });
                documentService.Expect(x => x.SaveFolder(null, false)).IgnoreArguments().Return(new Folder { Code = "TEST_CODE", Title = new CultureString("es-ES", "título español1") });
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidUpdateToken), Is.EqualTo(ClientCache.AccessLevel.Update));

                var folderCode = api.SaveOrUpdateFolder(ValidUpdateToken, "Prueba", string.Empty, FolderType.RootCode, string.Empty, "Prueba descripción", string.Empty);

                Assert.That(folderCode.exitvalue, Is.EqualTo("TEST_CODE"));
            }
        }

        [Test]
        public void SaveOrUpdateFolder_WithIncorrectFolderType_Error()
        {
            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidUpdateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");      
                userService.Expect(x => x.GetUser("admin")).Return(new User { UserName = "admin", DefaultLanguage = "es-ES" });
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Folder_Edit" })).IgnoreArguments().Return(true);

                documentService.Expect(x => x.GetFolderType("None")).Return(null);
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidCreateToken), Is.EqualTo(ClientCache.AccessLevel.Create));

                var result = api.SaveOrUpdateFolder(ValidCreateToken, "Prueba", string.Empty, "None", "RootFolder", "Prueba descripción", "keyword1,keyword2,");

                Assert.That(result.exitvalue, Is.Not.Empty);

                Assert.AreEqual("-37", result.exitvalue);
            }
        }


        [Test]
        public void SaveOrUpdateFolder_WithNewFolder_CreateFolder()
        {
            using (mocks.Record())
            {
                var expectedFolderType = new FolderType {Code = FolderType.RootCode};

                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");      
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Folder_Edit" })).IgnoreArguments().Return(true);
                userService.Expect(x => x.GetUser("admin")).Return(new User { UserName = "admin", DefaultLanguage = "es-ES" });

                documentService.Expect(x => x.GetFolderType(FolderType.RootCode)).Return(expectedFolderType);
                documentService.Expect(x => x.GenerateFolderCode(new Folder { EntityType = expectedFolderType })).IgnoreArguments().Return("CODE_TEST");

                documentService.Expect(x => x.GetFolder("TEST_CODE")).IgnoreArguments().Return(new Folder { Title = new CultureString("es-ES", "título español1") });
                documentService.Expect(x => x.SaveFolder(null, false)).IgnoreArguments().Return(new Folder { Title = new CultureString("es-ES", "título español1"), Code = "CODE_TEST" });
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidCreateToken), Is.EqualTo(ClientCache.AccessLevel.Create));

                var folderCode = api.SaveOrUpdateFolder(ValidCreateToken, "Prueba", string.Empty, FolderType.RootCode, string.Empty, "Prueba descripción", string.Empty);

                Assert.That(folderCode.exitvalue, Is.Not.Empty);
            }
        }

        [Test]
        public void GetMetadata_WithExistingMetadata_UpdateValues()
        {
            var field = new StringField { Code = "Field1" };

            var fieldValue1 = new FieldValue { Field = field, Value = "valor1" };

            var document = new Document
                               {
                                   Code = "doc1",
                                   FieldValues = new List<FieldValue> { fieldValue1 }
                               };

            using (mocks.Record())
            {

                ClientCache.Instance.AddSession(ValidUpdateToken, "admin", ClientCache.AccessLevel.Update, "TEST_CODE");                

                customFieldService.Expect(x => x.GetField("Field1")).Return(field);
            }

            using (mocks.Playback())
            {                
                var internalApi = api as LegacyDocumentApi;

                ClientCache.Instance.AddFieldValue(ValidUpdateToken, "Field1", "nuevo valor");

                internalApi.GetMetadata(ValidUpdateToken, document);

                Assert.AreEqual(document.FieldValues.Count, 1);

                Assert.AreEqual(document.FieldValues[0].Value, "nuevo valor");
            }
        }

        [Test]
        public void GetMetadata_WithNewMetadata_AddValues()
        {
            var field = new StringField { Code = "Field1" };

            var field2 = new StringField { Code = "Field2" };

            var fieldValue1 = new FieldValue { Field = field, Value = "valor1" };

            var document = new Document
            {
                Code = "doc1",
                FieldValues = new List<FieldValue> { fieldValue1 }
            };

            using (mocks.Record())
            {
                ClientCache.Instance.RemoveSession(ValidUpdateToken);
                ClientCache.Instance.AddSession(ValidUpdateToken, "admin", ClientCache.AccessLevel.Update, "TEST_CODE");      
                
                
                customFieldService.Expect(x => x.GetField("Field1")).Return(field);
                customFieldService.Expect(x => x.GetField("Field2")).Return(field2);
            }

            ClientCache.Instance.AddFieldValue(ValidUpdateToken, "Field1", "valor1");
            ClientCache.Instance.AddFieldValue(ValidUpdateToken, "Field2", "nuevo valor");

            using (mocks.Playback())
            {
                var internalApi = api as LegacyDocumentApi;                

                internalApi.GetMetadata(ValidUpdateToken, document);

                Assert.AreEqual(document.FieldValues.Count, 2);

                Assert.AreEqual(document.FieldValues[0].Value, "valor1");
                Assert.AreEqual(document.FieldValues[1].Value, "nuevo valor");
            }

            ClientCache.Instance.RemoveFieldValue(ValidUpdateToken, "Field1");
            ClientCache.Instance.RemoveFieldValue(ValidUpdateToken, "Field2");
        }

        [Test]
        public void AnexarArchivo_ToDocumentWithMainFile_AddFileToAnnexes()
        {
            var file = new File { Size = 4000, Name = "Test.doc" };

            var document = new Document { MainFile = file };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");                      
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Document_Edit" })).IgnoreArguments().Return(true);

                documentService.Expect(x => x.GetDocument("TEST_CODE")).Return(document);

                repositoryService.Expect(x => x.GetRepository(DocumentModule.DocumentRepository)).IgnoreArguments().Return(new FileRepository(DocumentModule.DocumentRepository, "Document"));

                Expect.Call(GlobalSettings.MaxFileSize).Return(5000);

                Expect.Call(DocumentSettings.SupportedDocumentExtensions).Return(new[] { "doc", "docx" });

                contentService.Expect(x => x.SaveFile(file, true)).IgnoreArguments().Return(file);

                documentService.Expect(x => x.SaveDocument(document, true)).IgnoreArguments().Return(document);               
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidCreateToken), Is.EqualTo(ClientCache.AccessLevel.Create));

                var result = api.AnexarArchivo(ValidCreateToken, "TEST_CODE", "Informe453.docx", string.Empty, new byte[55]);

                Assert.AreEqual(0, result.exitvalue);
            }
        }

        [Test]
        public void AnexarArchivo_WithExceededMaxSize_Error()
        {
            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");                      
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Document_Edit" })).IgnoreArguments().Return(true);

                documentService.Expect(x => x.GetDocument("TEST_CODE", "2.1")).Return(new Document());

                Expect.Call(GlobalSettings.MaxFileSize).Return(5000).Repeat.Any();
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidCreateToken), Is.EqualTo(ClientCache.AccessLevel.Create));

                var result = api.AnexarArchivo(ValidCreateToken, "TEST_CODE#version2.1", "Informe453.docv", string.Empty, new byte[8000]);

                Assert.AreEqual(-22, result.exitvalue);
            }
        }

        [Test]
        public void AnexarArchivo_WithIncorrectFileExtension_Error()
        {
            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");      
                
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Document_Edit" })).IgnoreArguments().Return(true);

                documentService.Expect(x => x.GetDocument("TEST_CODE")).Return(new Document());

                Expect.Call(GlobalSettings.MaxFileSize).Return(5000).Repeat.Any();

                Expect.Call(DocumentSettings.SupportedDocumentExtensions).Return(new[] { "doc", "docx" });
            }

            using (mocks.Playback())
            {
                 Assert.That(ClientCache.Instance.GetSessionLevel(ValidCreateToken), Is.EqualTo(ClientCache.AccessLevel.Create));

                var result = api.AnexarArchivo(ValidCreateToken, "TEST_CODE", "Informe453.docv", string.Empty, new byte[4000]);

                Assert.AreEqual(-21, result.exitvalue);
            }
        }

        [Test]
        public void AnexarArchivo_WithInvalidFileName_SanitizeFilename()
        {
            var file = new File { Size = 4000, Name = "Test.doc" };

            var document = new Document { MainFile = file };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");      
                
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Document_Edit" })).IgnoreArguments().Return(true);

                documentService.Expect(x => x.GetDocument("TEST_CODE")).Return(document);

                repositoryService.Expect(x => x.GetRepository(DocumentModule.DocumentRepository)).IgnoreArguments().Return(new FileRepository(DocumentModule.DocumentRepository, "Document"));

                Expect.Call(GlobalSettings.MaxFileSize).Return(5000).Repeat.Any();

                Expect.Call(DocumentSettings.SupportedDocumentExtensions).Return(new[] { "doc", "docx" });

                contentService.Expect(x => x.SaveFile(file, true)).IgnoreArguments().Return(file);

                documentService.Expect(x => x.SaveDocument(document, true)).IgnoreArguments().Return(document);                
            }

            using (mocks.Playback())
            {
               
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidCreateToken), Is.EqualTo(ClientCache.AccessLevel.Create));

                var result = api.AnexarArchivo(ValidCreateToken, "TEST_CODE", "Infor*me453.doc", string.Empty, new byte[4000]);

                Assert.AreEqual(0, result.exitvalue);
            }
        }

        [Test]
        public void AnexarArchivo_ToDocumentWithoutMainFile_AddMainFile()
        {
            var file = new File();

            var document = new Document()
                {
                    EntityType = new DocumentType() { Code = "Type01", Workflow = new Workflow() { Code = "wf01"}}
                };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");      
                
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Document_Edit" })).IgnoreArguments().Return(true);

                documentService.Expect(x => x.GetDocument("TEST_CODE")).Return(document);

                Expect.Call(GlobalSettings.MaxFileSize).Return(5000).Repeat.Any();

                Expect.Call(DocumentSettings.SupportedDocumentExtensions).Return(new[] { "doc", "docx" });

                repositoryService.Expect(x => x.GetRepository(DocumentModule.DocumentRepository)).IgnoreArguments().Return(new FileRepository(DocumentModule.DocumentRepository, "Document"));

                contentService.Expect(x => x.SaveFile(file, true)).IgnoreArguments().Return(new File());

                Expect.Call(DocumentSettings.HasRecords).Return(false);

                customFieldService.Expect(x => x.GetField("originalFormat")).Return(null);

                //Desde la versión 2.7.2 se puede ejecutar el wf siendo borrador entonces no es necesario hacerlo despues
                // Al dejar de ser borrardor, se ejecuta el workflow
                //userService.Expect(x => x.GetUser("admin")).Return(new User() { UserName = "admin" });
                //workflowService.Expect(x => x.GetAllPossibleInitialStates(document)).Return(new List<StateInfo>() { new StateInfo() { IsInitial = true, StateName = "Pending" } });
                //workflowService.Expect(x => x.OnCreateItemWithWorkflow(document, new WorkflowContextBase())).IgnoreArguments().Return(new WorkflowResult(true));

                documentService.Expect(x => x.SaveDocument(document, true)).IgnoreArguments().Return(document);                
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidCreateToken), Is.EqualTo(ClientCache.AccessLevel.Create));

                var result = api.AnexarArchivo(ValidCreateToken, "TEST_CODE", "Informe453.docx", string.Empty, new byte[55]);

                Assert.AreEqual(0, result.exitvalue);
            }
        }

        [Test]
        public void AnexarArchivo_WithInvalidDocumentCode_Error()
        {
            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");      
                
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Document_Edit" })).IgnoreArguments().Return(true);

                documentService.Expect(x => x.GetDocument("unexisting_code")).Return(null);
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidCreateToken), Is.EqualTo(ClientCache.AccessLevel.Create));

                var result = api.AnexarArchivo(ValidCreateToken, "unexisting_code", "Informe453.docx", string.Empty, new byte[55]);

                Assert.AreEqual(-11, result.exitvalue);
            }
        }

        [Test]
        public void GetDocumentId_ValidUser_Id()
        {
            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");      

                documentService.Expect(x => x.GetDocument("TEST_CODE")).Return(new Document());
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidCreateToken), Is.EqualTo(ClientCache.AccessLevel.Create));

                var documentId = api.GetDocumentId(ValidCreateToken, "TEST_CODE");

                Assert.IsNotNull(documentId);

                Assert.IsNotNullOrEmpty(documentId.exitvalue);

                Assert.AreNotEqual("-1", documentId.exitvalue);
            }
        }

        [Test]
        public void SaveVersion_InvalidDocumentCode_Error()
        {
            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");                      
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Document_Edit" })).IgnoreArguments().Return(true);                
                documentService.Expect(x => x.GetDocument("1234")).Return(null);
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidCreateToken), Is.EqualTo(ClientCache.AccessLevel.Create));

                var result = api.SaveVersion(ValidCreateToken, "1234", false, string.Empty, "Test.pdf", new byte[55]);

                Assert.AreEqual("-11", result.exitvalue);
            }
        }

        [Test]
        public void SaveVersion_WithNoVersionableDocumentType_Error()
        {
            var documentType = new DocumentType { Versionable = false, Name = new CultureString("es-ES", "Factura") };

            var document = new Document { Code = "1234", EntityType = documentType };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");                      
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Document_Edit" })).IgnoreArguments().Return(true);                
                documentService.Expect(x => x.GetDocument("1234")).Return(document);
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidCreateToken), Is.EqualTo(ClientCache.AccessLevel.Create));

                var result = api.SaveVersion(ValidCreateToken, "1234", false, string.Empty, "Test.pdf", new byte[55]);

                Assert.AreEqual("-29", result.exitvalue);
            }
        }

        [Test]
        public void SaveVersion_ValidParameters_Ok()
        {
            var mainFile = new File { Code = "mainFile" };

            var documentType = new DocumentType {Code = "type1", Record = true};

            var originalDocument = new Document { MainFile = mainFile, Code = "TestCode" };

            var versionDocument = new Document { Name = "New version", EntityType = documentType};

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");                      
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Document_Edit" })).IgnoreArguments().Return(true);                

                documentService.Expect(x => x.GetDocument(originalDocument.Code)).Return(originalDocument);

                documentService.Expect(x => x.GetNewVersion(originalDocument.VersionSerieId, true, string.Empty)).IgnoreArguments().Return(versionDocument);

                repositoryService.Expect(x => x.GetRepository(DocumentModule.DocumentRepository)).IgnoreArguments().Return(new FileRepository(DocumentModule.DocumentRepository, "Document"));

                contentService.Expect(x => x.SaveFile(mainFile, true)).IgnoreArguments().Return(mainFile);

                Expect.Call(DocumentSettings.HasRecords).Return(true);

                documentService.Expect(x => x.SaveDocument(versionDocument,false)).IgnoreArguments().Return(versionDocument);
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidCreateToken), Is.EqualTo(ClientCache.AccessLevel.Create));

                var result = api.SaveVersion(ValidCreateToken, originalDocument.Code, false, string.Empty, "Test.pdf", new byte[55]);

                Assert.IsNotNull(result);

                Assert.IsNotNull(versionDocument.MainFile);
                
                Assert.IsTrue(versionDocument.IsRecord);

                Assert.AreNotEqual("-1", result.exitvalue);
            }
        }

        [Test]
        public void FindAllKeywords_WithValidCredentials_XmlKeywords()
        {
            var keyword1 = new Keyword { DateCreated = DateTime.Now, DateModified = DateTime.Now, Definition = new CultureString(CultureInfo.CurrentUICulture.Name, "def1"), Name = CultureInfo.CurrentUICulture.Name, Word = new CultureString(CultureInfo.CurrentUICulture.Name, "clave1") };
            var keyword2 = new Keyword { DateCreated = DateTime.Now, DateModified = DateTime.Now, Definition = new CultureString(CultureInfo.CurrentUICulture.Name, string.Empty), Name = CultureInfo.CurrentUICulture.Name, Word = new CultureString(CultureInfo.CurrentUICulture.Name, "clave2") };
            var keywords = new List<Keyword> { keyword1, keyword2 };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");
                
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Keywords_View" })).IgnoreArguments().Return(true);
                documentService.Expect(x => x.FindAllKeywords()).Return(keywords);
            }
            using (mocks.Playback())
            {
                var result = api.FindAllKeywords(ValidCreateToken);

                Assert.IsNotNull(result);

                Assert.IsNotNullOrEmpty(result.exitvalue);
            }
        }



        [Test]
        public void DeleteDocument_WithUnexistingDocument_Error()
        {
            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidUpdateToken, "admin", ClientCache.AccessLevel.Update, "TEST_CODE");      
                
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Document_Delete" })).IgnoreArguments().Return(true);
                
                documentService.Expect(x => x.GetDocument("Test_CODE")).IgnoreArguments().Return(null);
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidUpdateToken), Is.EqualTo(ClientCache.AccessLevel.Update));

                var result = api.DeleteDocument(ValidUpdateToken);

                Assert.AreEqual(-11, result.exitvalue);
            }
        }

        [Test]
        public void DeleteDocument_WithValidCode_Ok()
        {
            var document = new Document { Code = "Test_Document" };

            var user = new User {UserName = "admin"};            

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidUpdateToken, "admin", ClientCache.AccessLevel.Update, "TEST_CODE");      
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Document_Delete" })).IgnoreArguments().Return(true);                
                documentService.Expect(x => x.GetDocument("Test_CODE")).IgnoreArguments().Return(document);
                userService.Expect(x => x.GetUser("admin")).IgnoreArguments().Return(user);
                documentService.Expect(x => x.DeleteDocument(document, new UserPrincipal(user))).IgnoreArguments();
            }

            using (mocks.Playback())
            {
                Assert.That(ClientCache.Instance.GetSessionLevel(ValidUpdateToken), Is.EqualTo(ClientCache.AccessLevel.Update));

                var result = api.DeleteDocument(ValidUpdateToken);

                Assert.AreEqual(0, result.exitvalue);
            }
        }        

        [Test]
        public void GetWorkflowActions_WithValidDocument_ReturnsList()
        {
            var adminRole = new Role { Code = "admin", Name = "admin" };

            var user = new User { Roles = new List<Role> { adminRole } };

            var document = new Document();

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidUpdateToken, "admin", ClientCache.AccessLevel.Update, "TEST_CODE");      
                userService.Expect(x => x.GetUser("admin")).Return(user);
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Workflow_View" })).IgnoreArguments().Return(true);                                
                
                documentService.Expect(x => x.GetDocument("TEST_CODE")).Return(document);

                workflowService.Expect(
                    x => x.GetWorkflowTransitions(new UserPrincipal(user), document, new WorkflowContextBase(null, null))).
                    IgnoreArguments().Return(new List<TransitionInfo> { new TransitionInfo() });
            }

            using (mocks.Playback())
            {
                var result = api.GetWorkflowActions(ValidUpdateToken);

                Assert.That(result, Is.Not.Null);
                Assert.That(result.exitvalue.Length, Is.GreaterThan(0));
            }
        }

        [Test]
        public void ConvertDocumentToDraft_DocumentWithFile_DeleteFile()
        {
            var file = new File { Path = "Test1.docx" };
            var document = new Document { MainFile = file };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidUpdateToken, "admin", ClientCache.AccessLevel.Update, "TEST_CODE");      
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Document_Edit" })).IgnoreArguments().Return(true);                

                documentService.Expect(x => x.GetDocument("TEST_CODE")).Return(document);

                documentService.Expect(x => x.SaveDocument(document,false)).Return(document);
            }

            using (mocks.Playback())
            {
                Assert.IsNotNull(document.MainFile);

                var result = api.ConvertDocumentToDraft(ValidUpdateToken, string.Empty);

                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(result.exitvalue, 0);
            }
        }

        [Test]
        public void ConvertDocumentToDraft_DocumentIsAlreadyADraft_DoNothing()
        {
            var document = new Document { MainFile = null };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidUpdateToken, "admin", ClientCache.AccessLevel.Update, "TEST_CODE");      
                
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Document_Edit" })).IgnoreArguments().Return(true);                

                //contentService.Expect(x => x.GetContentByCode("TEST_CODE")).Return(new TestContent());
                documentService.Expect(x => x.GetDocument("TEST_CODE")).Return(document);
            }

            using (mocks.Playback())
            {
                var result = api.ConvertDocumentToDraft(ValidUpdateToken, string.Empty);

                Assert.That(result, Is.Not.Null);
                Assert.AreEqual(result.exitvalue, 0);
            }
        }

        [Test]
        public void DoWorkflowAction_WithValidAction_DoesAction()
        {
            var adminRole = new Role { Code = "admin", Name = "admin" };

            const string transitionName = "Approve";

            var user = new User { Roles = new List<Role> { adminRole } };

            var document = new Document();

            var transitionInfo = new TransitionInfo();

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidUpdateToken, "admin", ClientCache.AccessLevel.Update, "TEST_CODE");      
                userService.Expect(x => x.GetUser("admin")).Return(user);
                
                documentService.Expect(x => x.GetDocument("TEST_CODE")).Return(document);

                workflowService.Expect(x => x.GetTransitionWithCheckedGuard(transitionName, (IWorkflableContent)document, null)).IgnoreArguments().Return(transitionInfo);

                workflowService.Expect(x => x.ExecuteWorkflow((IWorkflableContent)document, null)).IgnoreArguments().Return(new WorkflowResult(true));
            }

            using (mocks.Playback())
            {
                var result = api.DoWorkflowAction(ValidUpdateToken, transitionName);

                Assert.That(result.exitvalue, Is.EqualTo(0));
            }
        }

        [Test]
        public void DoWorkflowAction_GuardFails_ReturnError()
        {
            var adminRole = new Role { Code = "admin", Name = "admin" };

            const string transitionName = "Approve";

            var user = new User { Roles = new List<Role> { adminRole } };

            var document = new Document();

            var transitionInfo = new TransitionInfo { Guard = new WorkflowGuard("", "", "", null), GuardFails = true };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidUpdateToken, "admin", ClientCache.AccessLevel.Update, "TEST_CODE");      
                userService.Expect(x => x.GetUser("admin")).Return(user);
                
                documentService.Expect(x => x.GetDocument("TEST_CODE")).Return(document);

                workflowService.Expect(x => x.GetTransitionWithCheckedGuard(transitionName, (IWorkflableContent)document, null)).IgnoreArguments().Return(transitionInfo);
            }

            using (mocks.Playback())
            {
                var result = api.DoWorkflowAction(ValidUpdateToken, transitionName);

                Assert.That(result.exitvalue, Is.Not.EqualTo(0));

                Assert.IsNotNullOrEmpty(result.errormsg);
            }
        }       

        

        [Test]
        public void GetFolders_AllLevels_AllFoldersAndCaseFolders()
        {
            var folder = DataTestForGetFolders();

            var currentUser = new User { UserName = "admin" };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");      
                userService.Expect(x => x.GetUser("admin")).Return(currentUser);
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Folder_View" })).IgnoreArguments().Return(true);                

                documentService.Expect(x => x.GetFolder("folder_code")).IgnoreArguments().Return(folder);

                authorizationService.Expect(x => x.CheckStaticAccess("View", new UserPrincipal(currentUser), folder)).IgnoreArguments().Return(true).Repeat.Any();
            }

            using (mocks.Playback())
            {
                var folders = api.GetFolders(ValidCreateToken, "parentFolder", -1);

                Assert.IsEmpty(folders.errormsg);

                Assert.AreEqual(1599, folders.exitvalue.Length);
            }
        }

        [Test]
        public void GetFolders_ZeroLevel_OneFolder()
        {
            var folder = DataTestForGetFolders();

            var currentUser = new User { UserName = "admin" };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");      
                userService.Expect(x => x.GetUser("admin")).Return(currentUser);
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Folder_View" })).IgnoreArguments().Return(true);                

                documentService.Expect(x => x.FindAllFolders()).IgnoreArguments().Return(new List<Folder> { folder }.AsQueryable());                

                authorizationService.Expect(x => x.CheckStaticAccess("View", new UserPrincipal(currentUser), folder)).IgnoreArguments().Return(true).Repeat.Any();
            }

            using (mocks.Playback())
            {
                var folders = api.GetFolders(ValidCreateToken, string.Empty, 0);

                Assert.IsEmpty(folders.errormsg);

                Assert.AreEqual(298, folders.exitvalue.Length);
            }
        }

        [Test]
        public void GetFolders_OneLevel_ThreeFoldersAndOneCaseFolder()
        {
            var folder = DataTestForGetFolders();

            var currentUser = new User { UserName = "admin" };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");      
                userService.Expect(x => x.GetUser("admin")).Return(currentUser);
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Folder_View" })).IgnoreArguments().Return(true);                

                documentService.Expect(x => x.GetFolder("folder_code")).IgnoreArguments().Return(folder);                

                authorizationService.Expect(x => x.CheckStaticAccess("View", new UserPrincipal(currentUser), folder)).IgnoreArguments().Return(true).Repeat.Any();
            }

            using (mocks.Playback())
            {
                var folders = api.GetFolders(ValidCreateToken, "parentFolder", 1);

                Assert.IsEmpty(folders.errormsg);

                Assert.AreEqual(946, folders.exitvalue.Length);
            }
        }


        [Test]
        public void GetFolders_TwoLevels_FiveFoldersAndOneCaseFolder()
        {
            var folder = DataTestForGetFolders();

            var currentUser = new User { UserName = "admin" };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");      
                userService.Expect(x => x.GetUser("admin")).Return(currentUser);
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Folder_View" })).IgnoreArguments().Return(true);

                documentService.Expect(x => x.GetFolder("folder_code")).IgnoreArguments().Return(folder);                

                authorizationService.Expect(x => x.CheckStaticAccess("View", new UserPrincipal(currentUser), folder)).IgnoreArguments().Return(true).Repeat.Any();
            }

            using (mocks.Playback())
            {
                var folders = api.GetFolders(ValidCreateToken, "parentFolder", 2);

                Assert.IsEmpty(folders.errormsg);

                Assert.AreEqual(1380, folders.exitvalue.Length);
            }
        }

        [Test]
        public void GetFolders_TwoLevelsWithoutRootFolder_FiveFoldersAndOneCaseFolder()
        {
            var folder = DataTestForGetFolders();

            var currentUser = new User { UserName = "admin" };

            using (mocks.Record())
            {
                ClientCache.Instance.AddSession(ValidCreateToken, "admin", ClientCache.AccessLevel.Create, "{Create}");      
                userService.Expect(x => x.GetUser("admin")).Return(currentUser);
                authorizationService.Expect(x => x.CheckAccess(string.Empty, new[] { "Folder_View" })).IgnoreArguments().Return(true);                

                documentService.Expect(x => x.FindAllFolders()).IgnoreArguments().Return(new List<Folder> { folder }.AsQueryable());                

                authorizationService.Expect(x => x.CheckStaticAccess("View", new UserPrincipal(currentUser), folder)).IgnoreArguments().Return(true).Repeat.Any();
            }

            using (mocks.Playback())
            {
                var folders = api.GetFolders(ValidCreateToken, string.Empty, 2);

                Assert.IsEmpty(folders.errormsg);

                Assert.AreEqual(1380, folders.exitvalue.Length);
            }
        }

        private Folder DataTestForGetFolders()
        {
            var folder = new Folder { Code = "parentFolder" };

            var folder1_1 = new Folder { Code = "folder1_1" };

            var folder1_2 = new Folder { Code = "folder1_2" };

            var caseFolder1_3 = new CaseFolder {Code = "caseFolder1_3"}; 

            var folder1_1_1 = new Folder { Code = "folder1_1_1" };

            var folder1_1_2 = new Folder { Code = "folder1_1_2" };

            var folder1_1_1_1 = new Folder {Code = "folder1_1_1_1"};

            folder.AddChildren(folder1_1);

            folder.AddChildren(folder1_2);

            folder.AddChildren(caseFolder1_3);            

            folder1_1.AddChildren(folder1_1_1);

            folder1_1.AddChildren(folder1_1_2);

            folder1_1_1.AddChildren(folder1_1_1_1);

            return folder;
        }

        [Test]
        public void ImportXml_ValidData_NoErrors()
        {

            using (mocks.Record())
            {

            }

            using (mocks.Playback())
            {

            }
        }

        [Test]
        public void UpdateMetadataValues()
        {
            var fieldSchema = new Schema { Name = new CultureString("es", "Esquema de test unitario"), Code = "CodeTest" };

            var initValue = "init";

            var stringCode = "stringField";
            var stringField = new StringField { Name = new CultureString("es", stringCode), Code = stringCode, Schema = fieldSchema };
            var stringFieldValue = new FieldValue { Field = stringField, Value = initValue };

            var boolCode = "boolField";
            var boolField = new BooleanField { Name = new CultureString("es", boolCode), Code = boolCode, Schema = fieldSchema };
            var boolFieldValue = new FieldValue { Field = boolField, Value = initValue };

            var imageCode = "imageField";
            var imageField = new ImageField { Name = new CultureString("es", imageCode), Code = imageCode, Schema = fieldSchema };
            var imageFieldValue = new FieldValue { Field = imageField, Value = initValue };

            var document = new Document
            {
                Code = "documentCode",
                FieldValues = new List<FieldValue> { stringFieldValue, boolFieldValue, imageFieldValue }
            };

            var xmlToTest = "<?xml version=\"1.0\" encoding=\"UTF - 8\" ?><metadataValues>" +
                    "<metadataValue code = \"" + stringCode + "\">{0}</metadataValue>" +
                    "<metadataValue code = \"" + boolCode + "\">{1}</metadataValue>" +
                    "<metadataValue code = \"" + imageCode + "\">{2}</metadataValue>" +
                    "</metadataValues>";

            var imageBase = "/9j/4AAQSkZJRgABAQEAYABgAAD/4UJQRXhpZgAATU0AKgAAAAgABwALAAIAAAAmAAAIbgESAAMAAAABAAEAAAExAAIAAAAmAAAIlAEyAAIAAAAUAAAIugISAAMAAAACAAIAAodpAAQAAAABAAAIzuocAAcAAAgMAAAAYgAAEXYc6gAAAAgAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAFdpbmRvd3MgUGhvdG8gRWRpdG9yIDEwLjAuMTAwMTEuMTYzODQAV2luZG93cyBQaG90byBFZGl0b3IgMTAuMC4xMDAxMS4xNjM4NAAyMDIxOjAxOjI3IDE3OjU0OjI5AAAJkAAABwAAAAQwMjIwkAMAAgAAABQAABFMkAQAAgAAABQAABFgkpEAAgAAAAM1MQAAkpIAAgAAAAM1MQAAoAEAAwAAAAEAAQAAoAIABAAAAAEAAAHgoAMABAAAAAEAAAHa6hwABwAACAwAAAlAAAAAABzqAAAACAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAMjAyMTowMToyNyAxNzo1Mzo1OQAyMDIxOjAxOjI3IDE3OjUzOjU5AAAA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bnM6eD0iYWRvYmU6bnM6bWV0YS8iPjxyZGY6UkRGIHhtbG5zOnJkZj0iaHR0cDovL3d3dy53My5vcmcvMTk5OS8wMi8yMi1yZGYtc3ludGF4LW5zIyI+PHJkZjpEZXNjcmlwdGlvbiByZGY6YWJvdXQ9InV1aWQ6ZmFmNWJkZDUtYmEzZC0xMWRhLWFkMzEtZDMzZDc1MTgyZjFiIiB4bWxuczp4bXA9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC8iPjx4bXA6Q3JlYXRvclRvb2w+V2luZG93cyBQaG90byBFZGl0b3IgMTAuMC4xMDAxMS4xNjM4NDwveG1wOkNyZWF0b3JUb29sPjx4bXA6Q3JlYXRlRGF0ZT4yMDIxLTAxLTI3VDE3OjUzOjU5LjUwNjwveG1wOkNyZWF0ZURhdGU+PC9yZGY6RGVzY3JpcHRpb24+PC9yZGY6UkRGPjwveDp4bXBtZXRhPg0KICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAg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";

            using (mocks.Record())
            {

                ClientCache.Instance.AddSession(ValidUpdateToken, "admin", ClientCache.AccessLevel.Update, "documentCode");

                Func<StaticContent, string, FieldValue> fieldValueFunction = (x, y) => x.FieldValues.Where( z => z.Field.Code == y).FirstOrDefault();
                customFieldService.Stub(x => x.GetFieldValueContent(null, null)).IgnoreArguments().Do(fieldValueFunction);
                customFieldService.Stub(x => x.SaveFieldValue(null)).IgnoreArguments().Return(null);
                contentService.Expect(x => x.GetContentByCode("documentCode")).Return(document);
                contentService.Expect(x => x.SaveFile(Arg<File>.Is.Anything, Arg<bool>.Is.Anything)).IgnoreArguments().Return(null);
                userService.Expect(x => x.GetUser("admin")).Return(new User { UserName = "admin", DefaultLanguage = "es-ES" });


                Expect.Call(GlobalSettings.MaxFileSize).Return(4194304);
                Expect.Call(GlobalSettings.SupportedImageExtensions).Return(new[] { "ico", "jpe", "jpg", "jpeg", "gif", "bmp", "tif", "tiff", "png", "pcx", "pcd", "pct", "pic", "psd" });
                //Expect.Call(GlobalSettings.SupportedExtensions).Return(new string[] { "doc", "docx", "txt", "rtf", "htm", "html", "dat", "css", "dot", "eml", "msg", "wri", "f64", "zip", "rar", "arj", "xls", "xlsx", "ppt", "pptx", "pps", "mdb", "ttf", "ttc", "vsd", "vdx", "pdf", "xml" });

                var customRepository = new FileRepository(FileRepository.CustomFileRepository, "CustomFiles");
                repositoryService.Expect(x => x.GetRepository(FileRepository.CustomFileRepository)).IgnoreArguments().Return(customRepository);
            }

            // TODO: Falta por realizarse 

            using (mocks.Playback())
            {
                Assert.AreEqual(initValue, document.GetFieldValue(stringCode).Value, "El valor de inicialización no es correcto");
                Assert.AreEqual(initValue, document.GetFieldValue(boolCode).Value, "El valor de inicialización no es correcto");
                Assert.AreEqual(initValue, document.GetFieldValue(imageCode).Value, "El valor de inicialización no es correcto");

                var result = api.UpdateMetadataValues(ValidUpdateToken, string.Format(xmlToTest, "valueString", "si", "hola.png;" + imageBase));

                Assert.AreEqual("0", result.exitvalue, result.errormsg);
                Assert.AreEqual("valueString", document.GetFieldValue(stringCode).Value, "El metadato string no esta actualizando el valor");
                Assert.AreEqual("true", document.GetFieldValue(boolCode).Value, "El metadato booleando no esta actualizando el valor");
                Assert.IsTrue(Guid.TryParse(document.GetFieldValue(imageCode).Value, out var t), "El valor del metadato imagen no es GUID");
            }
        }
    }

    internal class TestContent : StaticContent
    {
        public override string Reference { get { return string.Empty; }}
    }
}
