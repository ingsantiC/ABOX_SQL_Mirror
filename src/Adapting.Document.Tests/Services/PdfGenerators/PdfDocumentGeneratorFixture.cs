namespace Adapting.Document.Tests.Services.PdfGenerators
{
    using System;
    using System.Collections.Generic;
    using Castle.MicroKernel.Registration;
    using Common.Culture;
    using Document.Controllers;
    using Document.Services.PdfGenerators;
    using NUnit.Framework;
    using Document.Domain;
    using Rhino.Mocks;

    [TestFixture]
    public class PdfDocumentGeneratorFixture : PdfBaseGeneratorFixture
    {
        public Document Document { get; set; }

        public DocumentsController Controller { get; set; }

        [SetUp]
        public void SetUp()
        {
            var documentType = new DocumentType {Code = "Facturas", Name = new CultureString("es-ES", "Facturas")};

            var document = new Document
                               {
                                   Code = "testCode",
                                   Title = new CultureString("es-ES", "Titulo del documento"),
                                   Author = "super",
                                   DateCreated = DateTime.Now,
                                   DateModified = DateTime.Now,
                                   EntityType = documentType,
                                   Folder = new Folder { Code = "FolderCode", Name = "FolderName" },
                                   WorkflowState = "Pending",
                                   Description = new CultureString("es-ES", "descripción del documento"),
                                   VersionLabel = "1.0",
                                   VersionSerieId = new Guid("D1CA8720-8877-4F2A-B2AE-2114CDB5CF5B")
                               };

            this.Document = document;            

            Container.Register(Component.For<DocumentsController>());

            Controller = Container.Resolve<DocumentsController>();

            Builder.InitializeController(Controller);
        }

        [Test]
        public void GeneratePdfByteArray_ValidData_Ok()
        {
            var relatedDocument1 = new Document {Title = new CultureString("es-ES", "Document relationed title")};

            var versionDocument1 = new Document { Title = new CultureString("es-ES", "Document version title"), VersionLabel = "2.0", VersionSerieId = new Guid("D1CA8720-8877-4F2A-B2AE-2114CDB5CF5B") };

            using (Mock.Record())
            {
                Expect.Call(DocumentService.GetRelatedDocuments(Document)).Return(new List<Document> {relatedDocument1});
                Expect.Call(DocumentService.GetVersionDocuments(Document.VersionSerieId)).Return(new List<Document> {versionDocument1});
            }
            using (Mock.Playback())
            {
                var pdfDocumentGenerator = new PdfDocumentGenerator(DocumentService, Document, Controller);

                Assert.IsNotNull(pdfDocumentGenerator.PdfByteArray);

                Assert.Greater(pdfDocumentGenerator.PdfByteArray.Length, 0);
            }
        }
    }

}