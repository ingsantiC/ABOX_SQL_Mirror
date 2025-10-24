namespace Adapting.Document.Tests.Web.Models
{
    using System;
    using Castle.MicroKernel.Registration;
    using Common.Culture;
    using Common.Lucene;
    using Core.TestHelpers;
    using Document.Domain;
    using Document.Models.Search;
    using Document.Services;
    using Lucene.Net.Index;
    using Lucene.Net.Search;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class FolderCriteriaModelFixture : ComplexTestBase
    {
        private FolderCriteriaModel model;
        private IDocumentService documentService;
        private MockRepository mocks;
        private Folder folder1;

        [SetUp]
        public void Setup()
        {
            mocks = new MockRepository();

            documentService = mocks.DynamicMock<IDocumentService>();
            
            Container.Kernel.Register(Component.For<IDocumentService>().Instance(documentService));
           
            model = new FolderCriteriaModel("Folder");

            CreateTestData();
        }

        [Test]
        public void Query_WithSelectedFolder_ReturnsTerm()
        {
            var expectedTerm = new TermQuery(new Term(model.Name, folder1.Id.ToString())); 
            model.SelectedFolder = folder1;
            model.SelectedOperator = OperatorSearchType.Equal;

            var result = model.Query;

            Assert.IsAssignableFrom(typeof(TermQuery),result);
            Assert.AreEqual(expectedTerm.ToString(),result.ToString());
        }

        [Test]
        public void Query_WithoutSelectedFolder_ReturnsNull()
        {
           
            model.SelectedFolder = null;
            model.SelectedOperator = OperatorSearchType.Equal;

            var result = model.Query;
                
            Assert.IsNull(result);
        }

        private void CreateTestData()
        {
            Guid folderId = Guid.NewGuid();
            folder1 = new Folder{Title = new CultureString("es","Folder1"), Code = "1234"};
            folder1.GetType().GetProperty("Id").SetValue(folder1, folderId, null);
        }
    }
}
