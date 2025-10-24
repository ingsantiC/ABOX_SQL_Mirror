namespace Adapting.Document.Tests.Services.CodeGenerators.DocumentGenerators
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Adapting.Core.Metadata;
    using Document.Domain;
    using Document.Services.CodeGenerators.Context;
    using Document.Services.CodeGenerators.DocumentGenerators;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class CodeByDateGeneratorFixture : BaseCodeGeneratorFixture
    {
        private DocumentCodeByDateGenerator DocumentCodeByDateGenerator;

        [SetUp]
        public void Setup()
        {
            DocumentCodeByDateGenerator = new DocumentCodeByDateGenerator();
        }

        [Test]
        public void GenerateDocumentCodeByDate()
        {
            var partialDateCode = String.Format("{0:yy.MM.}", DateTime.Now);
            var doc1 = new Document { Code = partialDateCode + "45126" };
            var doc2 = new Document { Code = partialDateCode + "78421" };
            var doc3 = new Document { Code = partialDateCode + "84515" };
            var doc4 = new Document { Code = partialDateCode + "34854" };
            var doc5 = new Document { Code = partialDateCode + "45475" };
            var documents = new List<Document> { doc1, doc2, doc3, doc4, doc5 };

            using (Mock.Record())
            {
                //Expect.Call(DocumentService.FindAllDocuments()).IgnoreArguments().Return(documents.AsQueryable());
            }

            using (Mock.Playback())
            {
                var clase = new Class();
                var context = new DocumentCodeGenerationContext(null, null,null,clase);

                var newCode = DocumentCodeByDateGenerator.Generate(context);

                Assert.That(newCode.StartsWith(partialDateCode));

                Assert.Greater(newCode.Length, partialDateCode.Length);
            }
        }
    }
}
