namespace Adapting.Core.Tests.Contents
{
    using Castle.MicroKernel.Registration;
    using Common.Providers;
    using Core.Contents;
    using Core.TestHelpers;
    using NUnit.Framework;
    using Rhino.Mocks;


    [TestFixture]
    public class StaticContentCodeGeneratorTest : ComplexTestBase
    {
        protected MockRepository Mocks { get; private set; }
        protected IContentService ContentService;
        protected CodeGenerationProvider CodeGenerationProvider;
        protected StaticContentCodeGenerator StaticContentCodeGenerator;

        [SetUp]
        public void Setup()
        {
            //TODO: Terminar los tests de esta clase que es importante.
            this.Mocks = new MockRepository();

            ContentService = Mocks.DynamicMock<IContentService>();

            Container.Kernel.Register(Component.For<IContentService>().Instance(this.ContentService));
        }
    }
}
