namespace Adapting.Document.Tests.Services.CodeGenerators.DocumentTypeGenerators
{
    using System.Collections.Generic;
    using Core.Metadata;
    using Document.Services;
    using Document.Services.CodeGenerators.Context;
    using Document.Services.CodeGenerators.DocumentTypeGenerators;
    using Common.Culture;
    using Common.Data;
    using NUnit.Framework;
    using Rhino.Mocks;
    using Document.Domain;

    [TestFixture]
    public class DocumentTypeBasicCodeGeneratorFixture : BaseCodeGeneratorFixture
    {
        private DocumentTypeBasicCodeGenerator generator;

        [SetUp]
        public void Setup()
        {           
            generator = new DocumentTypeBasicCodeGenerator();
        }

        [Test]
        public void CodeForADocumentTypeWithoutParent()
        {
            var rootDocumentType = new DocumentType { Code = DocumentType.RootCode, Name = new CultureString("es","RootType"), Children = new List<EntityTypeBase>()};
            var childRootDocumentType1 = new DocumentType {Code = "01", Name = new CultureString("es","child root type")};
            var childRootDocumentType2 = new DocumentType { Code = "xy", Name = new CultureString("es","child root type") };

            rootDocumentType.AddChildren(childRootDocumentType1);
            rootDocumentType.AddChildren(childRootDocumentType2);

            using (Mock.Record())
            {
                Expect.Call(DocumentService.GetDocumentType(DocumentType.RootCode)).IgnoreArguments().Return(rootDocumentType).Repeat.Twice();                
            }

            using (Mock.Playback())
            {
                // Test 1
                var context = new DocumentTypeCodeGenerationContext(null);

                var nextDocumentTypeCode = generator.Generate(context);

                Assert.AreEqual("02", nextDocumentTypeCode);

                // Test 2
                childRootDocumentType1.Code = "04";
                childRootDocumentType2.Code = "xy";
                
                context = new DocumentTypeCodeGenerationContext(rootDocumentType);

                nextDocumentTypeCode = generator.Generate(context);

                Assert.AreEqual("05", nextDocumentTypeCode);
            }
        }

        [Test]
        public void CodeForADocumentTypeWithParent()
        {            
            using (Mock.Record())
            {                
            }

            using (Mock.Playback())
            {
                // Test 1
                var parentDocumentType = new DocumentType { Code = "02", Name = new CultureString("es","ParentType"), Children = new List<EntityTypeBase>() }; 

                var context = new DocumentTypeCodeGenerationContext(parentDocumentType);

                var nextDocumentTypeCode = generator.Generate(context);

                Assert.AreEqual("02.01", nextDocumentTypeCode);


                // Test 2
                parentDocumentType.Code = "02";
                var childRootDocumentType1 = new DocumentType { Code = "02.01", Name = new CultureString("es","child root type") };
                var childRootDocumentType2 = new DocumentType { Code = "02.02", Name = new CultureString("es","child root type") };

                parentDocumentType.AddChildren(childRootDocumentType1);
                parentDocumentType.AddChildren(childRootDocumentType2);

                context = new DocumentTypeCodeGenerationContext(parentDocumentType);

                nextDocumentTypeCode = generator.Generate(context);

                Assert.AreEqual("02.03", nextDocumentTypeCode);

                // Test 3
                parentDocumentType.Code = "02";
                childRootDocumentType1.Code = "02.04";
                childRootDocumentType2.Code = "02.xy";

                parentDocumentType.AddChildren(childRootDocumentType1);
                parentDocumentType.AddChildren(childRootDocumentType2);

                context = new DocumentTypeCodeGenerationContext(parentDocumentType);

                nextDocumentTypeCode = generator.Generate(context);

                Assert.AreEqual("02.05", nextDocumentTypeCode);                
            }
        }      
    }
}
