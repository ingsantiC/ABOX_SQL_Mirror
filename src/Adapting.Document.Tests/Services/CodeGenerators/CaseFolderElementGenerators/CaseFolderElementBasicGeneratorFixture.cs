namespace Adapting.Document.Tests.Services.CodeGenerators.CaseFolderElementGenerators
{
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Windsor;
    using Document.Domain;
    using Document.Services;
    using Document.Services.CodeGenerators.CaseFolderElementGenerators;
    using Document.Services.CodeGenerators.Context;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Rhino.Mocks;
    using System.Collections.Generic;

    [TestFixture]
    public class CaseFolderElementBasicGeneratorFixture
    {
        private MockRepository mock;
        private IDocumentService DocumentService;
        private CaseFolderElementBasicCodeGenerator generator;

        protected IWindsorContainer Container { get; private set; }


        protected IServiceLocator Locator { get; set; }

        [SetUp]
        public void Setup()
        {
            this.Container = new WindsorContainer();

            mock = new MockRepository();

            DocumentService = mock.StrictMock<IDocumentService>();

            Container.Kernel.Register(Component.For<IDocumentService>().Instance(DocumentService));

            this.Locator = new WindsorServiceLocator(this.Container);

            ServiceLocator.SetLocatorProvider(() => this.Locator);

            generator = new CaseFolderElementBasicCodeGenerator();
        }

        [Test]
        public void Generate_NextCode_Code04()
        {
            var caseFolderElement1 = new CaseFolderElement { Code = "01.item01" };
            var caseFolderElement2 = new CaseFolderElement { Code = "01.item02" };
            var caseFolderElement3 = new CaseFolderElement { Code = "01.item03" };

            var caseFolderType = new CaseFolderType { Code = "01", CaseFolderElements = new List<CaseFolderElement> { caseFolderElement1, caseFolderElement2, caseFolderElement3 } };

            using (mock.Record())
            {

            }
            using (mock.Playback())
            {
                var context = new CaseFolderElementCodeGenerationContext(caseFolderType);

                var code = generator.Generate(context);

                Assert.AreEqual("01.item04", code);
            }
        }

        [Test]
        public void Generate_NextCode_Code01()
        {
            var caseFolderType = new CaseFolderType { Code = "01", CaseFolderElements = new List<CaseFolderElement>() };

            using (mock.Record())
            {

            }
            using (mock.Playback())
            {
                var context = new CaseFolderElementCodeGenerationContext(caseFolderType);

                var code = generator.Generate(context);

                Assert.AreEqual("01.item01", code);
            }
        }

        [Test]
        public void Generate_NextCode_Code11()
        {
            var caseFolderElement1 = new CaseFolderElement { Code = "01.item04" };
            var caseFolderElement2 = new CaseFolderElement { Code = "01.item10" };
            var caseFolderElement3 = new CaseFolderElement { Code = "01.item06" };

            var caseFolderType = new CaseFolderType { Code = "01", CaseFolderElements = new List<CaseFolderElement> { caseFolderElement1, caseFolderElement2, caseFolderElement3 } };

            using (mock.Record())
            {

            }
            using (mock.Playback())
            {
                var context = new CaseFolderElementCodeGenerationContext(caseFolderType);

                var code = generator.Generate(context);

                Assert.AreEqual("01.item11", code);
            }
        }

        [Test]
        public void Generate_NextCode_Code100()
        {
            var caseFolderElement1 = new CaseFolderElement { Code = "01.item04" };
            var caseFolderElement2 = new CaseFolderElement { Code = "01.item99" };
            var caseFolderElement3 = new CaseFolderElement { Code = "01.item06" };

            var caseFolderType = new CaseFolderType { Code = "01", CaseFolderElements = new List<CaseFolderElement> { caseFolderElement1, caseFolderElement2, caseFolderElement3 } };

            using (mock.Record())
            {

            }
            using (mock.Playback())
            {
                var context = new CaseFolderElementCodeGenerationContext(caseFolderType);

                var code = generator.Generate(context);

                Assert.AreEqual("01.item100", code);
            }
        }

        [Test]
        public void Generate_NextCode2_Code01()
        {
            var caseFolderElement1 = new CaseFolderElement { Code = "01.itemaa" };
            var caseFolderElement2 = new CaseFolderElement { Code = "01.itemb" };
            var caseFolderElement3 = new CaseFolderElement { Code = "01.itemc" };

            var caseFolderType = new CaseFolderType { Code = "01", CaseFolderElements = new List<CaseFolderElement> { caseFolderElement1, caseFolderElement2, caseFolderElement3 } };

            using (mock.Record())
            {

            }
            using (mock.Playback())
            {
                var context = new CaseFolderElementCodeGenerationContext(caseFolderType);

                var code = generator.Generate(context);

                Assert.AreEqual("01.item01", code);
            }
        }
    }
}
