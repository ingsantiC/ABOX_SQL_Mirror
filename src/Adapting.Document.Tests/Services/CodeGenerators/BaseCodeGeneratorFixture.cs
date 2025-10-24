namespace Adapting.Document.Tests.Services.CodeGenerators
{
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Windsor;
    using Document.Services;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class BaseCodeGeneratorFixture
    {
        public IServiceLocator Locator { get; set; }

        public IWindsorContainer Container { get; private set; }

        public MockRepository Mock { get; set; }

        public IDocumentService DocumentService { get; set; }

        [SetUp]
        public void BaseSetup()
        {
            Container = new WindsorContainer();

            Locator = new WindsorServiceLocator(Container);

            ServiceLocator.SetLocatorProvider(() => Locator);

            Mock = new MockRepository();

            DocumentService = Mock.DynamicMock<IDocumentService>();

            Container.Kernel.Register(Component.For<IDocumentService>().Instance(DocumentService));
        }
    }
}
