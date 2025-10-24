namespace Adapting.Document.Tests.Domain
{
    using Document.Domain;
    using NUnit.Framework;

    [TestFixture]
    public class DocumentFixture
    {
        [Test]
        public void EmptyDocumentsAreEqual()
        {
            var doc1 = new Document();
            var doc2 = new Document();

            Assert.AreEqual(doc1, doc2);
        }
    }
}
