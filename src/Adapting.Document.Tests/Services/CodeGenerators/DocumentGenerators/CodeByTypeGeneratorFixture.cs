namespace Adapting.Document.Tests.Services.CodeGenerators.DocumentGenerators
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Document.Domain;
    using Document.Services.CodeGenerators.Context;
    using Document.Services.CodeGenerators.DocumentGenerators;
    using Common.Culture;
    using NUnit.Framework;
    using Rhino.Mocks;
    using Adapting.Core.Metadata;

    [TestFixture]
    public class CodeByTypeGeneratorFixture : BaseCodeGeneratorFixture
    {
        private DocumentCodeByTypeGenerator DocumentCodeByTypeGenerator;

        [SetUp]
        public void Setup()
        {
            DocumentCodeByTypeGenerator = new DocumentCodeByTypeGenerator();            
        }

        [Test]
        public void GenerateDocumentCodeByType()
        {
            var folder1 = new Folder {Name = "Carpeta 1", Code = "c1"};
            var type1 = new DocumentType { Name = new CultureString("es","type 1"), Code = "03" };
            var type2 = new DocumentType { Name = new CultureString("es","type 2"), Code = "FA09" };
            var doc1 = new Document { Code = "03.00001", EntityType = type1, DateCreated = DateTime.Now.AddDays(1), IsActiveVersion = true };
            var doc2 = new Document { Code = "03.00002", EntityType = type1, DateCreated = DateTime.Now.AddDays(2), IsActiveVersion = true };
            var doc3 = new Document { Code = "03.00004", EntityType = type1, DateCreated = DateTime.Now.AddDays(3), IsActiveVersion = true };
            var doc4 = new Document { Code = "FA09.JAN", EntityType = type2, DateCreated = DateTime.Now.AddDays(4), IsActiveVersion = true };
            var doc5 = new Document { Code = "FA09.453A", EntityType = type2, DateCreated = DateTime.Now.AddDays(5), IsActiveVersion = true };
            var documents = new List<Document> { doc1, doc2, doc3, doc4, doc5 };

            using (Mock.Record())
            {
                Expect.Call(DocumentService.FindAllDocuments()).IgnoreArguments().Return(documents.AsQueryable()).Repeat.Any();
            }

            using (Mock.Playback())
            {
                var clase = new Class();
                var context = new DocumentCodeGenerationContext(type1, folder1, null,clase);

                var nextCodeType1 = DocumentCodeByTypeGenerator.Generate(context);

                Assert.AreEqual("03.00005", nextCodeType1);

                context.DocumentType = type2;

                var expectedCodeType2 = DocumentCodeByTypeGenerator.Generate(context);

                Assert.That(expectedCodeType2.StartsWith("FA09."));
            }
        }
    }
}
