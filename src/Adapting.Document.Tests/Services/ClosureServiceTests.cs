namespace Adapting.Document.Tests.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Castle.MicroKernel.Registration;
    using Common.Culture;
    using Common.Data;
    using Core.Contents;
    using Core.Data;
    using Core.Membership;
    using Core.Metadata;
    using Core.TestHelpers;
    using Core.Web.Metadata;
    using Core.Workflow;
    using Document.Domain;
    using Document.Services;
    using NUnit.Framework;
    using Rhino.Mocks;
    using File = Core.Contents.File;

    [TestFixture]
    public class ClosureServiceTests : ComplexTestBase
    {
        private MockRepository Mocks;

        private FolderService FolderService;

        private ClosureService ClosureService;
        private IRepositoryService RepositoryService;
        private IDocumentService DocumentService;
        private IContentService ContentsService;
        private IWorkflowService WorkflowService;

        protected IRepository<File> FileRepository;         
        protected IContentRepository<Folder> FolderRepository;        
        protected IContentRepository<Document> DocumentRepository;
        protected IContentRepository<CaseFolder> CaseFolderRepository;
        protected IRepository<CaseFolderHolder> CaseFolderHolderRepository;

        protected FileRepository TempRepository;

        private Folder folder1, folder2;
        private File file, file1, file2, file3;
        private Document document1, document2, document3, document4, document5;
        private IList<Folder> folders;
        private Schema schema1;
        private DocumentType invoiceType, closeType;
        private Field field1, field2, field3, field4, field5, field6, field7, field8, field9, field10, field11, field12, field13;

        [SetUp]
        public void Setup()
        {
            Mocks = new MockRepository();

            DocumentService = Mocks.DynamicMock<IDocumentService>();
            ContentsService = Mocks.DynamicMock<IContentService>();
            WorkflowService = Mocks.DynamicMock<IWorkflowService>();

            FolderRepository = Mocks.DynamicMock<IContentRepository<Folder>>();
            CaseFolderRepository = Mocks.DynamicMock<IContentRepository<CaseFolder>>();
            DocumentRepository = Mocks.DynamicMock<IContentRepository<Document>>();
            CaseFolderHolderRepository = Mocks.DynamicMock<IRepository<CaseFolderHolder>>();


            FolderService = new FolderService(FolderRepository, CaseFolderRepository, DocumentRepository, CaseFolderHolderRepository);
            ClosureService = new ClosureService();

            TempRepository = Mocks.Stub<FileRepository>(string.Empty, Environment.CurrentDirectory + "\\TestItems");

            RepositoryService = Mocks.DynamicMock<IRepositoryService>();

            SetupResult.For(RepositoryService.GetRepository(DocumentModule.DocumentRepository)).Return(TempRepository);

            ClosureService.FolderRepository = FolderRepository;
            ClosureService.ContentsService = ContentsService;
            ClosureService.DocumentService = DocumentService;
            ClosureService.FolderService = FolderService;
            ClosureService.RepositoryService = RepositoryService;
            ClosureService.WorkflowService = WorkflowService;            

            CreateTestData();
        }

        [Test]
        public void GenerateFiscalClosureString()
        {
            var fiscalClosure = ClosureService.GenerateFiscalClosure(folders);

            string xml = ClosureService.GenerateFiscalClosureString(fiscalClosure);

            Assert.NotNull(xml);
            Assert.That(xml.Contains("<facturas>"));
            Assert.That(xml.Contains("<hash>"));

            Assert.That(xml.Contains(string.Format("codigo=\"{0}\"", document3.Code)));
            Assert.That(xml.Contains(string.Format(string.Format("<nifEmisor>{0}</nifEmisor>", document1.GetFieldValue(InvoiceFieldCodes.IssuerId).Value))));
        }

        [Test]
        public void GenerateFiscalClosureXml()
        {
            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var fiscalClosure = ClosureService.GenerateFiscalClosure(folders);
                ClosureService.GenerateFiscalClosureXml(fiscalClosure, "closure_metadata.xml");

                Assert.That(System.IO.File.Exists("TestItems\\closure_metadata.xml"), Is.True);
                Assert.That(System.IO.File.ReadAllBytes("TestItems\\closure_metadata.xml").Length, Is.GreaterThan(0));
            }

        }

        [Test]
        public void FiscalClosureTest()
        {
            using (Mocks.Record())
            {
                Expect.Call(DocumentService.GetDocumentType(ClosureService.FiscalClosureTypeCode)).IgnoreArguments().Return(closeType);
                Expect.Call(DocumentService.GenerateDocumentCode(closeType, folder1)).Return("C.01");
                Expect.Call(WorkflowService.GetAllPossibleInitialStates(new Document())).IgnoreArguments().Return(new List<StateInfo> { new StateInfo { StateName = "Pending" } });

                var settings = Mocks.DynamicMock<IDocumentSettings>();

                Expect.Call(settings.FiscalClosureDocumentStateName).Return("state");

                Container.Kernel.Register(Component.For<IDocumentSettings>().Instance(settings));
            }

            using (Mocks.Playback())
            {
                string message;
                Document fiscalClosureXml;

                var result = ClosureService.FiscalClosure(folders, new User(), "TestItems\\crt1234.pfx", "1234", "Descripción", out message, out fiscalClosureXml);

                Assert.IsTrue(result);
                Assert.AreEqual(message, "CreateFiscalClosure");
                Assert.IsNotNull(fiscalClosureXml);
            }
        }

        [Test]
        public void FindNotPossibleFiscalClosureFoldersFixture()
        {
            // folder1
            // \- folder11
            //    \- folde111
            // folder2
            // \- folder21
            //    \- folder121

            var folder1 = new Folder { Code = "folder1", Title = new CultureString("<string default=\"es\"><value lang=\"es\">Folder 1</value></string>") };
            var folder11 = new Folder { Code = "folder11", Title = new CultureString("<string default=\"es\"><value lang=\"es\">Folder 11</value></string>") };
            var folder111 = new Folder { Code = "folder111", Title = new CultureString("<string default=\"es\"><value lang=\"es\">Folder 111</value></string>"), IsClosed = true };
            var folder12 = new Folder { Code = "folder12", Title = new CultureString("<string default=\"es\"><value lang=\"es\">Folder 12</value></string>") };
            var folder121 = new Folder { Code = "folder121", Title = new CultureString("<string default=\"es\"><value lang=\"es\">Folder 121</value></string>") };

            var folder2 = new Folder { Code = "folder2", Title = new CultureString("<string default=\"es\"><value lang=\"es\">Folder 2</value></string>") };
            var folder21 = new Folder { Code = "folder21", Title = new CultureString("<string default=\"es\"><value lang=\"es\">Folder 21</value></string>"), IsClosed = true };

            folder111.AddChildren(new Document { WorkflowState = "state" });
            folder121.AddChildren(new Document { WorkflowState = "state" });

            folder1.AddChildren(folder11);
            folder1.AddChildren(folder12);

            folder12.AddChildren(folder121);
            folder11.AddChildren(folder111);

            folder2.AddChildren(folder21);

            var folders = new List<Folder> { folder1, folder2, folder11, folder12, folder121, folder111, folder21 };

            using (Mocks.Record())
            {
                Expect.Call(FolderRepository.FindAll()).Return(folders.AsQueryable());
            }

            using (Mocks.Playback())
            {
                var result = ClosureService.FindNotPossibleFiscalClosureFolders("state");

                Assert.That(result.Count, Is.EqualTo(5));
                Assert.That(result.Contains(folder1));
                Assert.That(result.Contains(folder11));
                Assert.That(result.Contains(folder111));
                Assert.That(result.Contains(folder21));
                Assert.That(result.Contains(folder2));
            }
        }

        private void CreateTestData()
        {

            folder1 = new Folder
            {
                Name = "folder1",
                Code = "F01"
            };

            folder2 = new Folder
            {
                Name = "folder2",
                Code = "F02"
            };

            file = new File
            {
                Hash = "sjhgdueryu2893472934929sndfs"
            };

            file1 = new File
            {
                Hash = "sjhgdueryu2893472934929sndfs"
            };

            file2 = new File
            {
                Hash = "sjhgdueryu2893472934929sndfs"
            };

            file3 = new File
            {
                Hash = "sjhgdueryu2893472934929sndfs"
            };

            field1 = new StringField
            {
                Code = InvoiceFieldCodes.InvoiceNumber,
                Name = new CultureString("es", "Numero factura")
            };

            field2 = new StringField
            {
                Code = InvoiceFieldCodes.ExpeditionDate,
                Name = new CultureString("es", "Fecha expedición")
            };

            field3 = new StringField
            {
                Code = InvoiceFieldCodes.IssuerName,
                Name = new CultureString("es", "Razón social emisor")
            };

            field4 = new StringField
            {
                Code = InvoiceFieldCodes.ReceiverName,
                Name = new CultureString("es", "Razón social receptor")
            };

            field5 = new StringField
            {
                Code = InvoiceFieldCodes.IssuerId,
                Name = new CultureString("es", "NIF emisor")
            };

            field6 = new StringField
            {
                Code = InvoiceFieldCodes.ReceiverId,
                Name = new CultureString("es", "NIF receptor")
            };

            field7 = new StringField
            {
                Code = InvoiceFieldCodes.IssuerAddress,
                Name = new CultureString("es", "Domicilio emisor")
            };

            field8 = new StringField
            {
                Code = InvoiceFieldCodes.ReceiverAddress,
                Name = new CultureString("es", "Domicilio receptor")
            };

            field9 = new StringField
            {
                Code = InvoiceFieldCodes.IssueDate,
                Name = new CultureString("es", "Fecha prestación servicio")
            };

            field10 = new StringField
            {
                Code = InvoiceFieldCodes.TaxValue,
                Name = new CultureString("es", "Base imponible")
            };

            field11 = new StringField
            {
                Code = InvoiceFieldCodes.OperationDescription,
                Name = new CultureString("es", "Descripción operaciones")
            };

            field12 = new StringField
            {
                Code = InvoiceFieldCodes.TipoImpositivo,
                Name = new CultureString("es", "Tipo impositivo")
            };

            field13 = new StringField
            {
                Code = InvoiceFieldCodes.CuotaTributaria,
                Name = new CultureString("es", "Cuota tributaria")
            };

            schema1 = new Schema
            {
                Code = "18",
                Name = new CultureString("es", "Datos factura")
            };

            schema1.AddField(field1);
            schema1.AddField(field2);
            schema1.AddField(field3);
            schema1.AddField(field4);
            schema1.AddField(field5);
            schema1.AddField(field6);
            schema1.AddField(field7);
            schema1.AddField(field8);
            schema1.AddField(field9);
            schema1.AddField(field10);
            schema1.AddField(field11);
            schema1.AddField(field12);
            schema1.AddField(field13);


            closeType = new DocumentType
            {
                Code = ClosureService.FiscalClosureTypeCode,
                Name = new CultureString("es", "Cierre fiscal"),
                DefaultFolder = folder1

            };

            invoiceType = new DocumentType
            {
                Code = "inv",
                Name = new CultureString("es", "factura"),

            };

            invoiceType.AddSchema(schema1);


            document1 = new Document
            {
                Title = new CultureString("es", "Documento 1"),
                Folder = folder1,
                Code = "C01",
                MainFile = file,
                EntityType = invoiceType,
                WorkflowState = "state"
            };

            document1.SetFieldValue(field1, "100");
            document1.SetFieldValue(field2, "10/02/2010");
            document1.SetFieldValue(field3, "A");
            document1.SetFieldValue(field4, "B");
            document1.SetFieldValue(field5, "58964123S");
            document1.SetFieldValue(field6, "78416598J");
            document1.SetFieldValue(field7, "C/Colón nº1");
            document1.SetFieldValue(field8, "Av Perez Galdós nº28");
            document1.SetFieldValue(field9, "05/03/2010");
            document1.SetFieldValue(field10, "25000");
            document1.SetFieldValue(field11, "Descripción");
            document1.SetFieldValue(field12, "Iva16");
            document1.SetFieldValue(field13, "25");

            document2 = new Document
            {
                Title = new CultureString("es", "Documento 2"),
                Folder = folder1,
                Code = "C02",
                MainFile = file1,
                WorkflowState = "state"
            };

            document3 = new Document
            {
                Title = new CultureString("es", "Documento 3"),
                Folder = folder2,
                Code = "C03",
                MainFile = file2,
                WorkflowState = "state"
            };

            document4 = new Document
            {
                Title = new CultureString("es", "Documento 4"),
                Folder = folder2,
                Code = "C04",
                MainFile = file3,
                WorkflowState = "state"
            };

            document5 = new Document
            {
                Title = new CultureString("es", "Documento 5"),
                Folder = folder2,
                Code = "C05",
                MainFile = file3,
                WorkflowState = "state"
            };

            folder1.AddChildren(document1);
            folder1.AddChildren(document2);

            folder2.AddChildren(document3);
            folder2.AddChildren(document4);
            folder2.AddChildren(document5);

            folders = new List<Folder> { folder1, folder2 };
        }
    }
}