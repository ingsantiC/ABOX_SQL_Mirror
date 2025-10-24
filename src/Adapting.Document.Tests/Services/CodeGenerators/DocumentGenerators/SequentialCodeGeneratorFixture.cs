namespace Adapting.Document.Tests.Services.CodeGenerators.DocumentGenerators
{
    using Castle.MicroKernel.Registration;
    using Document.Services.CodeGenerators.Context;
    using NUnit.Framework;
    using Rhino.Mocks;
    using Document.Domain;
    using Document.Services.CodeGenerators.DocumentGenerators;
    using Adapting.Core.Metadata;

    [TestFixture]
    public class SequentialCodeGeneratorFixture : BaseCodeGeneratorFixture
    {
        public SequentialCodeGenerator Generator { get; set; }

        public IDocumentSettings DocumentSettings { get; set; }

        [SetUp]
        public void Setup()
        {
            DocumentSettings = Mock.DynamicMock<IDocumentSettings>();

            Container.Kernel.Register(Component.For<IDocumentSettings>().Instance(DocumentSettings));

            Generator = new SequentialCodeGenerator();                     
        }

        [Test]
        public void Generate_WithoutLastCode_FirstCode()
        {
            using(Mock.Record())
            {
                Expect.Call(DocumentSettings.LastDocumentCode).Return(null);                
            }

            using(Mock.Playback())
            {
                var clase = new Class();
                var context = new DocumentCodeGenerationContext(null, null, DocumentRegistryMode.Normal,clase);                

                var code = Generator.Generate(context);

                Assert.AreEqual("DOC0001", code);
            }
        }

        [Test]
        public void Generate_WithLastCodeAvailable_NextCode()
        {
            using (Mock.Record())
            {
                Expect.Call(DocumentSettings.LastDocumentCode).Return("DOC0125");               
            }

            using (Mock.Playback())
            {
                var clase = new Class();
                var context = new DocumentCodeGenerationContext(null, null, DocumentRegistryMode.Normal,clase);

                var code = Generator.Generate(context);

                Assert.AreEqual("DOC0126", code);
            }
        }

        [Test]
        public void Generate_NotWellFormatCode_NewCode()
        {
            using (Mock.Record())
            {
                Expect.Call(DocumentSettings.LastDocumentCode).Return("elDoc05");               
            }

            using (Mock.Playback())
            {
                var clase = new Class();
                var context = new DocumentCodeGenerationContext(null, null, DocumentRegistryMode.Normal,clase);

                var code = Generator.Generate(context);

                Assert.AreEqual("DOC0001", code);
            }
        }
    }
}
