namespace Adapting.Document.Tests
{
    using System.Collections.Generic;
    using Castle.MicroKernel.Registration;
    using Document.Services;
    using Binders;
    using Core.TestHelpers.Web;
    using Core.Web.Binding;
    using NUnit.Framework;
    using Document.Domain;
    using TestServices;

    public abstract class DocumentBaseControllerFixture : BaseControllerFixture
    {
        protected IDocumentService DocumentService;

        protected IList<Document> documents;

        [SetUp]
        public virtual void DocumentBaseControllerFixtureSetup()
        {
            DocumentService = new TestDocumentService();
            
            Container.Kernel.Register(Component.For<IDocumentService>().Instance(DocumentService));

            Container.Register(Component.For<IFilteredModelBinder>().ImplementedBy<DocumentFormViewModelBinder>());

            documents = new List<Document>();

            CreateTestData();
        }


        private void CreateTestData()
        {
            // Para el DocumentService utilizamos los datos definidos en TestDocumentService
        }

        [TearDown]
        public void Teardown()
        {
            // Do nothing because of X and Y.
        }
    }
}
