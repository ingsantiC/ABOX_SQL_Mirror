namespace Adapting.Document.Tests.Services.CodeGenerators.CaseFolderTypeGenerators
{
    using System.Collections.Generic;
    using Common.Culture;
    using Core.Metadata;
    using Document.Domain;
    using Document.Services.CodeGenerators.CaseFolderTypeGenerators;
    using Document.Services.CodeGenerators.Context;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class CaseFolderTypeBasicCodeGeneratorFixture : BaseCodeGeneratorFixture
    {
        private CaseFolderTypeBasicCodeGenerator generator;

        [SetUp]
        public void Setup()
        {          
            generator = new CaseFolderTypeBasicCodeGenerator();
        }

        [Test]
        public void CodeForACaseFolderTypeWithoutParent()
        {
            var rootCaseFolderType = new CaseFolderType { Code = CaseFolderType.RootCode, Name = new CultureString("es","RootType"), Children = new List<EntityTypeBase>() };
            var childRootCaseFolderType1 = new CaseFolderType { Code = "01", Name = new CultureString("es","child root type") };
            var childRootCaseFolderType2 = new CaseFolderType { Code = "xy", Name = new CultureString("es","child root type") };

            rootCaseFolderType.AddChildren(childRootCaseFolderType1);
            rootCaseFolderType.AddChildren(childRootCaseFolderType2);

            using (Mock.Record())
            {
                Expect.Call(DocumentService.GetCaseFolderType(CaseFolderType.RootCode)).IgnoreArguments().Return(rootCaseFolderType).Repeat.Twice();
            }

            using (Mock.Playback())
            {
                // Test 1
                var context = new CaseFolderTypeCodeGenerationContext(null);

                var nextCaseFolderTypeCode = generator.Generate(context);

                Assert.AreEqual("02", nextCaseFolderTypeCode);

                // Test 2
                childRootCaseFolderType1.Code = "04";
                childRootCaseFolderType2.Code = "xy";

                context = new CaseFolderTypeCodeGenerationContext(rootCaseFolderType);

                nextCaseFolderTypeCode = generator.Generate(context);

                Assert.AreEqual("05", nextCaseFolderTypeCode);
            }
        }

        [Test]
        public void CodeForACaseFolderTypeWithParent()
        {
            using (Mock.Record())
            {
            }

            using (Mock.Playback())
            {
                // Test 1
                var parentCaseFolderType = new CaseFolderType { Code = "02", Name = new CultureString("es","ParentType"), Children = new List<EntityTypeBase>() };

                var context = new CaseFolderTypeCodeGenerationContext(parentCaseFolderType);

                var nextCaseFolderTypeCode = generator.Generate(context);

                Assert.AreEqual("02.01", nextCaseFolderTypeCode);


                // Test 2
                parentCaseFolderType.Code = "02";
                var childRootCaseFolderType1 = new CaseFolderType { Code = "02.01", Name = new CultureString("es","child root type") };
                var childRootCaseFolderType2 = new CaseFolderType { Code = "02.02", Name = new CultureString("es","child root type") };

                parentCaseFolderType.AddChildren(childRootCaseFolderType1);
                parentCaseFolderType.AddChildren(childRootCaseFolderType2);

                context = new CaseFolderTypeCodeGenerationContext(parentCaseFolderType);

                nextCaseFolderTypeCode = generator.Generate(context);

                Assert.AreEqual("02.03", nextCaseFolderTypeCode);

                // Test 3
                parentCaseFolderType.Code = "02";
                childRootCaseFolderType1.Code = "02.04";
                childRootCaseFolderType2.Code = "02.xy";

                parentCaseFolderType.AddChildren(childRootCaseFolderType1);
                parentCaseFolderType.AddChildren(childRootCaseFolderType2);

                context = new CaseFolderTypeCodeGenerationContext(parentCaseFolderType);

                nextCaseFolderTypeCode = generator.Generate(context);

                Assert.AreEqual("02.05", nextCaseFolderTypeCode);
            }
        }
    }
}
