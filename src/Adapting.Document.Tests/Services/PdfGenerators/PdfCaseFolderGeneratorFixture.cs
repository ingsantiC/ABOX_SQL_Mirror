namespace Adapting.Document.Tests.Services.PdfGenerators
{
    using System;
    using System.Collections.Generic;
    using Castle.MicroKernel.Registration;
    using Common.Culture;
    using Document.Controllers;
    using Document.Domain;
    using Document.Services;
    using Document.Services.PdfGenerators;    
    using NUnit.Framework;

    [TestFixture]
    public class PdfCaseFolderGeneratorFixture : PdfBaseGeneratorFixture
    {
        public CaseFolder CaseFolder { get; private set; }

        public IFolderService FolderService { get; set; }

        public CaseFoldersController Controller { get; private set; }

        [SetUp]
        public void SetUp()
        {
            CreateTestData();

            Container.Register(Component.For<CaseFoldersController>());

            Controller = Container.Resolve<CaseFoldersController>();

            FolderService = Mock.DynamicMock<IFolderService>();

            Builder.InitializeController(Controller);
        }

        private void CreateTestData()
        {
            // Un expediente con dos documentos
            var caseFolderType = new CaseFolderType
                                     {
                                         Code = "CaseFolderTypeCode",
                                         Name = new CultureString("es-ES", "CaseFolder type name")
                                     };

            CaseFolder = new CaseFolder
                             {
                                 Code = "caseFolderCode",
                                 EntityType = caseFolderType,
                                 Title = new CultureString("es-ES", "Titulo del expediente"),
                                 DateCreated = DateTime.Now,
                                 DateModified = DateTime.Now,
                                 Author = "super",
                                 WorkflowState = "Pending", 
                                 CaseFolderHolders = new List<CaseFolderHolder>()
                             };

            var documentType1 = new DocumentType {Code = "Facturas1", Name = new CultureString("es-ES", "Facturas1")};

            var document1 = new Document
                                {
                                    Code = "testCode1",
                                    Title = new CultureString("es-ES", "Titulo del documento1"),
                                    Author = "super",
                                    DateCreated = DateTime.Now,
                                    DateModified = DateTime.Now,
                                    EntityType = documentType1,
                                    Folder = new Folder {Code = "FolderCode", Name = "FolderName"},
                                    WorkflowState = "Pending",
                                    Description = new CultureString("es-ES", "descripción del documento1"),
                                    VersionLabel = "1.0",
                                    VersionSerieId = new Guid("D1CA8720-8877-4F2A-B2AE-2114CDB5CF5B")
                                };

            var documentType2 = new DocumentType {Code = "Facturas2", Name = new CultureString("es-ES", "Facturas2")};

            var document2 = new Document
                                {
                                    Code = "testCode2",
                                    Title = new CultureString("es-ES", "Titulo del documento2"),
                                    Author = "super",
                                    DateCreated = DateTime.Now,
                                    DateModified = DateTime.Now,
                                    EntityType = documentType2,
                                    Folder = new Folder {Code = "FolderCode", Name = "FolderName"},
                                    WorkflowState = "Pending",
                                    Description = new CultureString("es-ES", "descripción del documento2"),
                                    VersionLabel = "1.0",
                                    VersionSerieId = new Guid("D1CA8720-8877-4F2A-B2AE-2114CDB5CF5B")
                                };

            var caseFolderElement1 = new CaseFolderElement
                                        {
                                            Cardinality = 2,
                                            CaseFolderType = caseFolderType,
                                            DocumentType = documentType1,
                                            Mandatory = true,
                                            Name = documentType1.Name.SingleString
                                        };

            var caseFolderElement2 = new CaseFolderElement
                                         {
                                             Cardinality = 1,
                                             CaseFolderType = caseFolderType,
                                             DocumentType = documentType2,
                                             Mandatory = true,
                                             Name = documentType1.Name.SingleString
                                         };

            caseFolderType.AddCaseFolderElement(caseFolderElement1);
            caseFolderType.AddCaseFolderElement(caseFolderElement2);

            var caseFolderHolder1 = new CaseFolderHolder {CaseFolderElement = caseFolderElement1, Document = document1};
            var caseFolderHolder2 = new CaseFolderHolder {CaseFolderElement = caseFolderElement2, Document = document2};

            CaseFolder.CaseFolderHolders.Add(caseFolderHolder1);
            CaseFolder.CaseFolderHolders.Add(caseFolderHolder2);
    }

        [Test]
        public void GeneratePdfByteArray_ValidData_Ok()
        {
            using (Mock.Record())
            {
                
            }

            using (Mock.Playback())
            {
                var pdfCaseFolderGenerator = new PdfCaseFolderGenerator(DocumentService, CaseFolder, Controller);

                Assert.IsNotNull(pdfCaseFolderGenerator.PdfByteArray);

                Assert.Greater(pdfCaseFolderGenerator.PdfByteArray.Length, 0);
            }
        }
    }
}
