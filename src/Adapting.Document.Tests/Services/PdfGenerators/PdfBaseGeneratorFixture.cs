namespace Adapting.Document.Tests.Services.PdfGenerators
{
    using Castle.Windsor;
    using Common.Windsor;
    using Document.Controllers;
    using Document.Services;
    using Microsoft.Practices.ServiceLocation;
    using MvcContrib.TestHelper;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class PdfBaseGeneratorFixture
    {
        protected IServiceLocator Locator { get; set; }

        protected IWindsorContainer Container { get; private set; }

        public MockRepository Mock { get; set; }

        public IDocumentService DocumentService { get; set; }

        protected TestControllerBuilder Builder { get; set; }

        [SetUp]
        public void SetUpBase()
        {
            this.Container = new WindsorContainer();

            this.Locator = new WindsorServiceLocator(this.Container);

            ServiceLocator.SetLocatorProvider(() => this.Locator);

            Mock = new MockRepository();            

            DocumentService = Mock.DynamicMock<IDocumentService>();

            Builder = new TestControllerBuilder();
        }
    }
}
