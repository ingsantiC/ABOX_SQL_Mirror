namespace Adapting.Document.Tests.Repositories.NHibernate
{
    using System;
    using System.Linq;
    using System.Threading;
    using Castle.MicroKernel.Registration;
    using Common.Providers;
    using Core.Data;
    using Core.Membership;
    using Core.Registrars;
    using Document.Domain;
    using Common.Culture;
    using Common.Data;
    using Core.Contents;
    using Core.Template;
    using Core.TestHelpers;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Core.Workflow;
    using Network.Services;

    [Category("NHibernate")]
    [TestFixture]
    public class NHDocumentRepositoryFixture : RepositoryFixtureBase
    {
        protected IRepository<DocumentType> documentTypeRepository;
        protected IRepository<Document> documentRepository;
        protected IContentRepository<Folder> folderRepository;

        private IRepository<CaseFolderType> caseFolderTypeRepository;
        protected IRepository<CaseFolder> caseFolderRepository;
        private IRepository<CaseFolderElement> caseFolderElementRepository;
        private IRepository<CaseFolderHolder> caseFolderHolderRepository;
        private IRepository<Workflow> workflowRepository;
        private IRepository<Keyword> keywordRepository;
        private IRepository<Template> templateRepository;

        public IRepository<Permission> PermissionRepository;
        public IRepository<ContentPermission> ContentPermissionRepository;
        public IRepository<Role> RoleRepository;
        public IRepository<User> UserRepository;
        public ModuleRepository ModuleRepository;
        public IRepository<AclCacheHierarchy> AclCacheHierarchyRepository;
        public IRepository<AclCacheEntry> AclCacheEntryRepository;
        public IContentRepository<StaticContent> StaticContentRepository;


        public AuthorizationService AuthorizationService;
        private IRepository<File> fileRepository;

        protected Guid folderId1, folderId2, folderId3, caseFolderId1;
        protected Guid documentId1, documentId2, documentId3;
        private Guid templateId1;
        private Guid keyWordId1;
        protected Guid documentTypeId;

        protected override void Setup()
        {
            documentTypeRepository = ServiceLocator.Current.GetInstance<IRepository<DocumentType>>();
            documentRepository = ServiceLocator.Current.GetInstance<IRepository<Document>>();
            folderRepository = ServiceLocator.Current.GetInstance<IContentRepository<Folder>>();
            caseFolderTypeRepository = ServiceLocator.Current.GetInstance<IRepository<CaseFolderType>>();
            caseFolderRepository = ServiceLocator.Current.GetInstance<IRepository<CaseFolder>>();
            fileRepository = ServiceLocator.Current.GetInstance<IRepository<File>>();
            caseFolderElementRepository = ServiceLocator.Current.GetInstance<IRepository<CaseFolderElement>>();
            caseFolderHolderRepository = ServiceLocator.Current.GetInstance<IRepository<CaseFolderHolder>>();
            workflowRepository = ServiceLocator.Current.GetInstance<IRepository<Workflow>>();
            keywordRepository = ServiceLocator.Current.GetInstance<IRepository<Keyword>>();
            templateRepository = ServiceLocator.Current.GetInstance<IRepository<Template>>();
        }

        [TestFixtureSetUp]
        public void Prueba()
        {
            PermissionRepository = ServiceLocator.Current.GetInstance<IRepository<Permission>>();
            ContentPermissionRepository = ServiceLocator.Current.GetInstance<IRepository<ContentPermission>>();
            RoleRepository = ServiceLocator.Current.GetInstance<IRepository<Role>>();
            UserRepository = ServiceLocator.Current.GetInstance<IRepository<User>>();

            AclCacheHierarchyRepository = ServiceLocator.Current.GetInstance<IRepository<AclCacheHierarchy>>();
            AclCacheEntryRepository = ServiceLocator.Current.GetInstance<IRepository<AclCacheEntry>>();
            StaticContentRepository = ServiceLocator.Current.GetInstance<IContentRepository<StaticContent>>();

            AuthorizationService = new AuthorizationService(PermissionRepository, ContentPermissionRepository, RoleRepository, UserRepository, ModuleRepository, AclCacheHierarchyRepository, AclCacheEntryRepository, StaticContentRepository);
            Container.Register(Component.For<IAuthorizationService>().Instance(AuthorizationService));

            var reg = new StaticContentRegistrar();
            reg.Register();
        }

        [Test]
        public void TheSameDocumentIsEqual()
        {
            var doc1 = documentRepository.Get(documentId1);
            var doc2 = documentRepository.Get(documentId1);

            Assert.AreEqual(doc1, doc2);
        }

        [Test]
        public void CanGetUpdateAndDeleteDocuments()
        {
            var allDocs = documentRepository.FindAll().ToList();
            var doc1 = allDocs.FirstOrDefault();

            Assert.That(doc1.MainFile != null);

            doc1.Name = "nombre modificado";
            documentRepository.SaveOrUpdate(doc1);

            var folder = new Folder { Code = "folder1" };
            var queryDocument = documentRepository.FindAll().Where(x => x.Folder.Code == folder.Code);

            var doc = documentRepository.Get(doc1.Id);
            Assert.AreEqual(doc.Name, "nombre modificado");

            DeleteDocumentDependencies(doc);

            documentRepository.Delete(doc);
            Assert.AreEqual(allDocs.Count, documentRepository.FindAll().Count() + 1);
        }

        [Test]
        public void CanGetUpdateAndDeleteDocumentTypes()
        {
            var allDocumentTypes = documentTypeRepository.FindAll().ToList();
            var documentType1 = allDocumentTypes.FirstOrDefault();

            if (documentType1 != null)
            {
                documentType1.Name = new CultureString("es", "nombre modificado");
                documentTypeRepository.SaveOrUpdate(documentType1);


                var documentType2 = documentTypeRepository.Get(documentType1.Id);

                Assert.AreEqual(documentType2.Name.ToString(Thread.CurrentThread.CurrentCulture.Name),
                                "nombre modificado");

                // No se puede borrar si tiene documentos o caseFolderElements asociados
                var documents = documentRepository.FindAll().Where(x => x.EntityType == documentType2);
                var caseFolderElements =
                    caseFolderElementRepository.FindAll().Where(x => x.DocumentType == documentType2);
                if (documents.Count() == 0 && caseFolderElements.Count() == 0)
                {
                    documentTypeRepository.Delete(documentType2);
                    Assert.AreEqual(allDocumentTypes.Count, documentTypeRepository.FindAll().Count() + 1);
                }

                var typeWithOutDependencies = new DocumentType
                                                  {
                                                      Name = new CultureString("es", "Document Type 1"),
                                                      Versionable = false
                                                  };
                documentTypeRepository.SaveOrUpdate(typeWithOutDependencies);
                this.FlushAndEvict(typeWithOutDependencies);
                var id = typeWithOutDependencies.Id;

                documentTypeRepository.Delete(typeWithOutDependencies);
                Assert.IsNull(documentTypeRepository.Get(id));
            }
        }

        private void DeleteDocumentDependencies(Document doc)
        {
            // Antes de borrar el doc borramos los CaseFolderHolder asociados
            foreach (var holder in caseFolderHolderRepository.FindAll())
            {
                if (holder.Document.Id == doc.Id)
                {
                    caseFolderHolderRepository.Delete(holder);
                }
            }
        }

        private void DeleteDocumentTypeDependencies(Folder folder)
        {
            foreach (var type in documentTypeRepository.FindAll())
            {
                if (type.DefaultFolder != null && type.DefaultFolder.Equals(folder))
                {
                    type.DefaultFolder = null;
                    documentTypeRepository.SaveOrUpdate(type);
                }
            }
        }

        [Test]
        public void CanGetUpdateAndDeleteFolders()
        {
            var c1 = folderRepository.Get(folderId1);
            c1.Title = new CultureString("<string default=\"es\"><value lang=\"es\">carpeta modificada</value></string>");
            folderRepository.SaveOrUpdate(c1);

            var c = folderRepository.Get(folderId1);
            Assert.AreEqual(c.Name, "carpeta modificada");

            Assert.That(c1.Folders.Count, Is.GreaterThan(0));

            var numFolders = folderRepository.FindAll().ToList().Count();

            DeleteFolderDependencies(c);

            folderRepository.Delete(c);
            Assert.Greater(numFolders, folderRepository.FindAll().ToList().Count());
        }

        [Test]
        public void CanGetAndUpdateTemplates()
        {
            var t1 = templateRepository.Get(templateId1);
            t1.Name = "template modificado";
            t1.Code = "tp01";
            templateRepository.SaveOrUpdate(t1);

            var t = templateRepository.Get(templateId1);
            Assert.AreEqual(t.Name, "template modificado");
        }

        [Test]
        public void CanGetUpdateAndDeleteKeywords()
        {
            var k1 = keywordRepository.Get(keyWordId1);
            k1.Word = new CultureString("es", "Palabra modificada");
            keywordRepository.SaveOrUpdate(k1);

            var k = keywordRepository.Get(keyWordId1);
            Assert.AreEqual(k.Word, new CultureString("es", "Palabra modificada"));

            var numKeyWords = keywordRepository.FindAll().ToList().Count();

            var documents = documentRepository.FindAll().Where(x => x.Keywords.Contains(k)).ToList();

            if (documents.Count == 0)
            {
                keywordRepository.Delete(k);
                var allKeyWords = keywordRepository.FindAll();
                Assert.Greater(numKeyWords, allKeyWords.Count());
            }
        }

        private void DeleteFolderDependencies(Folder folder)
        {
            foreach (var doc in folder.Documents)
            {
                DeleteDocumentDependencies(doc);
            }

            DeleteDocumentTypeDependencies(folder);
        }

        [Test]
        public void FolderHasDocumentsWithFiles()
        {
            var folder1 = folderRepository.Get(folderId1);

            Assert.Greater(folder1.Documents.Count, 0);

            Assert.Greater(folder1.Documents[0].Files.Count, 0);
        }

        [Test]
        public void DocumentHasFiles()
        {
            var doc1 = documentRepository.Get(documentId1);

            Assert.Greater(doc1.Files.Count, 0);
        }

        [Test]
        public void CanGetAndUpdateCaseFolder()
        {
            var caseFolder = caseFolderRepository.Get(caseFolderId1);

            var name = caseFolder.Name;

            caseFolder.Title = new CultureString("<string default=\"es\"><value lang=\"es\">Another name</value></string>");

            caseFolderRepository.SaveOrUpdate(caseFolder);

            Assert.AreNotEqual(name, caseFolderRepository.Get(caseFolderId1).Name);
        }

        [Test]
        public void CaseFolderHasCaseFolderType()
        {
            var caseFolder = caseFolderRepository.Get(caseFolderId1);

            Assert.IsNotNull(caseFolder.EntityType);
        }

        [Test]
        public void CaseFolderElementHasACaseFolderType()
        {
            var caseFolderElements = caseFolderElementRepository.FindAll();

            foreach (var element in caseFolderElements)
            {
                Assert.IsNotNull(element.CaseFolderType);
            }
        }

        [Test]
        public void CaseFolderElementHasADocumentType()
        {
            var caseFolderElements = caseFolderElementRepository.FindAll();

            foreach (var element in caseFolderElements)
            {
                Assert.IsNotNull(element.DocumentType);
            }
        }


        [Test]
        public void CanGetUpdateAndDeleteCaseFolderElements()
        {
            var allCaseFolderElements = caseFolderElementRepository.FindAll().ToList();
            var element1 = allCaseFolderElements.FirstOrDefault();

            Assert.IsNotNull(element1);

            Assert.IsTrue(allCaseFolderElements.Where(x => x.Prerequisite == element1).Any());

            element1.Name = "nombre modificado";

            caseFolderElementRepository.SaveOrUpdate(element1);

            var element = caseFolderElementRepository.Get(element1.Id);
            Assert.AreEqual(element.Name, "nombre modificado");

            DeleteCaseFolderElementDependencies(element);

            caseFolderElementRepository.Delete(element);

            Assert.AreEqual(allCaseFolderElements.Count, caseFolderElementRepository.FindAll().Count() + 1);
        }

        private void DeleteCaseFolderElementDependencies(CaseFolderElement element)
        {
            foreach (var caseFolderElement in caseFolderElementRepository.FindAll().Where(x => x.Prerequisite == element))
            {
                caseFolderElement.Prerequisite = null;
                caseFolderElementRepository.SaveOrUpdate(caseFolderElement);
            }

            foreach (var holder in caseFolderHolderRepository.FindAll())
            {
                if (holder.CaseFolderElement == element)
                {
                    caseFolderHolderRepository.Delete(holder);
                }
            }
        }

        [Test]
        public void CanGetCaseFolderHolderNotEmpty()
        {
            var allCaseFolderHolders = caseFolderHolderRepository.FindAll().ToList();

            var holder1 = allCaseFolderHolders.FirstOrDefault();

            Assert.IsNotNull(holder1.Document);

            Assert.IsNotNull(holder1.CaseFolderElement);
        }

        [Test]
        public void CanGetAndSaveWorkflows()
        {
            var xmlWorkflow = new File { Code = "xml", Name = "xml", MimeType = "text/xml", RepositoryName = "Temp" };
            fileRepository.SaveOrUpdate(xmlWorkflow);
            FlushAndEvict(xmlWorkflow);

            var workflow = new Workflow
                               {
                                   DateCreated = DateTime.Now,
                                   DateModified = DateTime.Now,
                                   Name = new CultureString("es-ES", "workflow 1"),
                                   WorkflowFile = xmlWorkflow,
                                   Code = "cod1",
                                   EntityName = "Document"
                               };


            workflowRepository.SaveOrUpdate(workflow);
            FlushAndEvict(workflow);

            var workflows = workflowRepository.FindAll().ToList();

            Assert.Greater(workflows.Count(), 0);

            Assert.IsNotNull(workflows[0].WorkflowFile);
        }

        [Test]
        public void CanGetDocumentTypesThatImplementAWorkflow()
        {
            var xmlWorkflow = new File { Code = "xml", Name = "xml", MimeType = "text/xml", RepositoryName = "Temp" };
            fileRepository.SaveOrUpdate(xmlWorkflow);
            FlushAndEvict(xmlWorkflow);

            var cultureName = new CultureString("es-ES", "workflow 1");

            var dateCreated = DateTime.Now;

            var workflow = new Workflow
            {
                DateCreated = dateCreated,
                DateModified = DateTime.Now,
                Name = cultureName,
                WorkflowFile = xmlWorkflow,
                Code = "cod1",
                EntityName = "Document"
            };

            workflowRepository.SaveOrUpdate(workflow);
            FlushAndEvict(workflow);

            var documentType1 = new DocumentType { Name = new CultureString("es", "type1"), Code = "type1", Workflow = workflow };
            documentTypeRepository.SaveOrUpdate(documentType1);
            FlushAndEvict(documentType1);

            var documentType2 = new DocumentType { Name = new CultureString("es", "type2"), Code = "type2", Workflow = workflow };
            documentTypeRepository.SaveOrUpdate(documentType2);
            FlushAndEvict(documentType2);

            workflowRepository.SaveOrUpdate(workflow);
            FlushAndEvict(workflow);

            var wf = workflowRepository.FindAll().FirstOrDefault();

            Assert.AreEqual(2, wf.EntityTypes.Count());
        }

        [Test]
        public void CanAddKeywordToDocument()
        {
            var doc = documentRepository.Get(documentId1);
            var keyword = keywordRepository.Get(keyWordId1);

            Assert.IsNotNull(doc);
            Assert.IsNotNull(keyword);
            Assert.That(doc.Keywords.Contains(keyword));
        }

        [Test]
        public void DocumentTypeHasADefaultFolder()
        {
            var type = documentTypeRepository.Get(documentTypeId);

            Assert.IsNotNull(type.DefaultFolder);
        }


        protected override void CreateTestData()
        {
            FileRepositoryRegistry.FileRepositories.Clear();
            FileRepositoryRegistry.AddRepository("Temp", "C:\\Temp");

            //Setup();

            // Esquema de los datos de Test
            /* Folder1 ---> Document 1 --> File 1
             *         ---> Folder 2   --> Document 2 --> File 2
             *         ---> CaseFolder 1 --> Document 3
             */
            var mainFile1 = new File
            {
                MimeType = System.Net.Mime.MediaTypeNames.Text.Plain,
                Name = "archivo ppal1",
                Code = "file1",
                Description = "Descripción ppal1",
                RepositoryName = "Temp",
                Path = "mainfile1.pdf"
            };

            fileRepository.SaveOrUpdate(mainFile1);
            FlushAndEvict(mainFile1);

            var mainFile2 = new File
            {
                MimeType = System.Net.Mime.MediaTypeNames.Text.Plain,
                Name = "archivo ppal2",
                Code = "file2",
                Description = "Descripción ppal2",
                RepositoryName = "Temp",
                Path = "mainfile2.pdf"
            };

            fileRepository.SaveOrUpdate(mainFile2);
            FlushAndEvict(mainFile2);

            var file1 = new File
            {
                MimeType = System.Net.Mime.MediaTypeNames.Text.Plain,
                Name = "archivo1",
                Code = "file3",
                Description = "Descripción 1",
                RepositoryName = "Temp",
                Path = "file1.pdf"
            };

            fileRepository.SaveOrUpdate(file1);
            FlushAndEvict(file1);

            var file2 = new File
            {
                MimeType = System.Net.Mime.MediaTypeNames.Text.Plain,
                Name = "archivo1",
                Code = "file4",
                Description = "Descripción 2",
                RepositoryName = "Temp",
                Path = "file2.pdf"
            };

            fileRepository.SaveOrUpdate(file2);
            FlushAndEvict(file2);

            var folder1 = new Folder
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Author = "super",
                Code = "01.01",
                Title = new CultureString("<string default=\"es\"><value lang=\"es\">Folder1</value></string>"),
                Description = new CultureString("<string default=\"es\"><value lang=\"es\">Folder1</value></string>"),
                IsProtected = false
            };

            folderRepository.SaveOrUpdateContent(folder1, false);
            FlushAndEvict(folder1);

            var folder2 = new Folder
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Author = "super",
                Code = "01.02",
                Title = new CultureString("<string default=\"es\"><value lang=\"es\">Folder2</value></string>"),
                Description = new CultureString("<string default=\"es\"><value lang=\"es\">Folder2</value></string>"),
                IsProtected = false
            };
            folderRepository.SaveOrUpdate(folder2);
            FlushAndEvict(folder2);

            var docType1 = new DocumentType
            {
                DateCreated = DateTime.Now.AddYears(-1),
                DateModified = DateTime.Now.AddYears(-1),
                Name = new CultureString("es", "Document Type 1"),
                Code = "DocType1",
                Versionable = false,
                DefaultFolder = folder1,
                Image = Guid.Empty,
                IsLocked = true
            };
            documentTypeRepository.SaveOrUpdate(docType1);
            FlushAndEvict(docType1);
            documentTypeId = docType1.Id;

            var keyword1 = new Keyword { Code = "code1", Name = "es", Definition = new CultureString("es", "Primera palabra"), Word = new CultureString("es", "Palabra"), DateCreated = DateTime.Now, DateModified = DateTime.Now };
            keywordRepository.SaveOrUpdate(keyword1);
            FlushAndEvict(keyword1);
            keyWordId1 = keyword1.Id;

            var doc1 = new Document
                           {
                               Code = "doc1",
                               DateCreated = DateTime.Now.AddYears(-1),
                               DateModified = DateTime.Now.AddYears(-1),
                               Title = new CultureString("<string default=\"es\"><value lang=\"es\">Documento 1</value></string>"),
                               Author = "Carlos Millán",
                               Description = new CultureString("<string default=\"es\"><value lang=\"es\">Manual desarrollador</value></string>"),
                               EntityType = docType1,
                               MainFile = mainFile1,
                               VersionLabel = "1.0",
                               VersionSerieId = Guid.NewGuid(),
                               WorkflowState = "Aprobado",
                               WorkflowStateDate = DateTime.Now
                           };
            doc1.AddChildren(file1);
            doc1.AddKeyWord(keyword1);
            documentRepository.SaveOrUpdate(doc1);
            FlushAndEvict(doc1);
            documentId1 = doc1.Id;

            var doc2 = new Document
                           {
                               Code = "doc2",
                               DateCreated = DateTime.Now.AddYears(-1),
                               DateModified = DateTime.Now.AddYears(-1),
                               Name = "Documento 2",
                               Title = new CultureString("<string default=\"es\"><value lang=\"es\">Documento 2</value></string>"),
                               Author = "Carlos Millán",
                               Description = new CultureString("<string default=\"es\"><value lang=\"es\">Manual usuario</value></string>"),
                               EntityType = docType1,
                               MainFile = mainFile2,
                               VersionLabel = "1.0",
                               VersionSerieId = Guid.NewGuid(),
                               WorkflowState = "Aprobado",
                               WorkflowStateDate = DateTime.Now
                           };
            doc2.AddChildren(file2);
            documentRepository.SaveOrUpdate(doc2);
            FlushAndEvict(doc2);
            documentId2 = doc2.Id;

            var doc3 = new Document
                           {
                               Code = "doc3",
                               DateCreated = DateTime.Now.AddYears(-1),
                               DateModified = DateTime.Now.AddYears(-1),
                               Name = "Documento 3",
                               Title = new CultureString("<string default=\"es\"><value lang=\"es\">Documento 3</value></string>"),
                               Author = "Carlos Millán3",
                               Description = new CultureString("<string default=\"es\"><value lang=\"es\">Manual usuario3</value></string>"),
                               EntityType = docType1,
                               VersionLabel = "1.0",
                               VersionSerieId = Guid.NewGuid(),
                               WorkflowState = "Aprobado",
                               WorkflowStateDate = DateTime.Now
                           };

            documentRepository.SaveOrUpdate(doc3);
            FlushAndEvict(doc3);
            documentId3 = doc3.Id;

            var caseFolderType = new CaseFolderType
                                     {
                                         Code = "caseFolderType",
                                         Name = new CultureString("es", "Tipo expediente"),
                                         IsLocked = false
                                     };

            caseFolderTypeRepository.SaveOrUpdate(caseFolderType);
            FlushAndEvict(caseFolderType);

            folder2.AddChildren(doc2);
            folderRepository.SaveOrUpdate(folder2);
            FlushAndEvict(folder2);
            folderId2 = folder2.Id;


            folder1.AddChildren(doc1);
            folder1.AddChildren(folder2);
            folderRepository.SaveOrUpdate(folder1);
            FlushAndEvict(folder1);
            folderId1 = folder1.Id;

            var template1 = new Template { Name = "Template 1", Code = "tp01" };
            templateRepository.SaveOrUpdate(template1);
            FlushAndEvict(template1);
            templateId1 = template1.Id;
            
            var caseFolderElement1 = new CaseFolderElement { Code = "01", Name = "DNI", CaseFolderType = caseFolderType, DocumentType = docType1 };
            var caseFolderElement2 = new CaseFolderElement { Code = "02", Name = "Certificado empadronamiento", CaseFolderType = caseFolderType, DocumentType = docType1, Prerequisite = caseFolderElement1 };
            caseFolderElementRepository.SaveOrUpdate(caseFolderElement1);
            FlushAndEvict(caseFolderElement1);
            caseFolderElementRepository.SaveOrUpdate(caseFolderElement2);
            FlushAndEvict(caseFolderElement2);

            var caseFolderHolder = new CaseFolderHolder { CaseFolderElement = caseFolderElement1, Document = doc1 };
            caseFolderHolderRepository.SaveOrUpdate(caseFolderHolder);
            FlushAndEvict(caseFolderHolder);

            var caseFolder1 = new CaseFolder { Code = "03", Author = "super", Title = new CultureString("<string default=\"es\"><value lang=\"es\">Expediente</value></string>"), Description = new CultureString("<string default=\"es\"><value lang=\"es\">Expediente</value></string>"), Parent = folder1, EntityType = caseFolderType, WorkflowState = "Pending", WorkflowStateDate = DateTime.Now };
            caseFolder1.AddChildren(doc3);
            caseFolderRepository.SaveOrUpdate(caseFolder1);
            FlushAndEvict(caseFolder1);
            caseFolderId1 = caseFolder1.Id;
        }
    }
}
