namespace Adapting.Document.Tests.Services.CodeGenerators.FolderGenerators
{
    using Castle.Windsor;
    using Common.Culture;
    using Common.Windsor;
    using Document.Domain;
    using Document.Services;
    using Document.Services.CodeGenerators.Context;
    using Document.Services.CodeGenerators.FolderGenerators;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class FolderBasicCodeGeneratorFixture : BaseCodeGeneratorFixture
    {
        private FolderBasicCodeGenerator generator;

        [SetUp]
        public void Setup()
        {          
            generator = new FolderBasicCodeGenerator();
        }

        [Test]
        public void Generate_FolderCodeWithRootParentFolder_Code()
        {
            var rootFolder = new Folder { Title = new CultureString("es", "Root"), Code = Folder.RootCode };

            using (Mock.Record())
            {
                Expect.Call(DocumentService.GetFolder(Folder.RootCode)).Return(rootFolder);
                Expect.Call(DocumentService.GetNextChildStaticContentCode(rootFolder)).IgnoreArguments().Return("04");
                Expect.Call(DocumentService.GetFolder("04")).Return(null);
            }
            using (Mock.Playback())
            {                
                var context = new FolderCodeGenerationContext(rootFolder);

                var code = generator.Generate(context);

                Assert.AreEqual("04", code);
            }
        }

        [Test]
        public void Generate_FolderCodeWithNullParentFolder_Code()
        {
            var rootFolder = new Folder { Title = new CultureString("es", "Root"), Code = Folder.RootCode };

            using (Mock.Record())
            {
                Expect.Call(DocumentService.GetFolder(Folder.RootCode)).Return(rootFolder);
                Expect.Call(DocumentService.GetNextChildStaticContentCode(rootFolder)).IgnoreArguments().Return("04");
                Expect.Call(DocumentService.GetFolder("04")).Return(null);
            }

            using (Mock.Playback())
            {                
                var context = new FolderCodeGenerationContext(null);

                var code = generator.Generate(context);

                Assert.AreEqual("04", code);                                
            }
        }

        [Test]
        public void Generate_FolderExistingCodeWithRootFolderParent_GenerateAnotherCode()
        {
            var rootFolder = new Folder { Title = new CultureString("es", "Root"), Code = Folder.RootCode };

            var existingFolder = new Folder() {Title = new CultureString("es", "Exist"), Code = "04"};

            using (Mock.Record())
            {
                Expect.Call(DocumentService.GetFolder(Folder.RootCode)).Return(rootFolder);
                Expect.Call(DocumentService.GetNextChildStaticContentCode(rootFolder)).IgnoreArguments().Return("04");
                Expect.Call(DocumentService.GetFolder("04")).Return(existingFolder);
                Expect.Call(DocumentService.GetFolder("05")).Return(null);
            }

            using (Mock.Playback())
            {
                var context = new FolderCodeGenerationContext(rootFolder);

                var code = generator.Generate(context);

                Assert.AreEqual("05", code);
            }
        }

        [Test]
        public void Generate_FolderExistingCodeWithNoRootFolderParent_GenerateAnotherCode()
        {
            var parentFolder = new Folder { Title = new CultureString("es", "Root"), Code = "01.03.04" };

            var existingFolder = new Folder() { Title = new CultureString("es", "Exist"), Code = "04" };

            using (Mock.Record())
            {                
                Expect.Call(DocumentService.GetNextChildStaticContentCode(parentFolder)).IgnoreArguments().Return("04");
                Expect.Call(DocumentService.GetFolder("01.03.04.04")).Return(existingFolder);
                Expect.Call(DocumentService.GetFolder("01.03.04.05")).Return(null);
            }

            using (Mock.Playback())
            {
                var context = new FolderCodeGenerationContext(parentFolder);

                var code = generator.Generate(context);

                Assert.AreEqual("01.03.04.05", code);
            }
        }

        [Test]
        public void Generate_FolderCodeWithNoRootFolderParent_Code()
        {
            var parentFolder = new Folder { Title = new CultureString("es", "Class 2"), Code = "02" };

            using (Mock.Record())
            {                
                Expect.Call(DocumentService.GetNextChildStaticContentCode(parentFolder)).IgnoreArguments().Return("04");
                Expect.Call(DocumentService.GetFolder("02.04")).Return(null);
            }

            using (Mock.Playback())
            {
                var context = new FolderCodeGenerationContext(parentFolder);
                
                var code = generator.Generate(context);                

                Assert.AreEqual("02.04", code);
            }
        }
    }
}