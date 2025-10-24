namespace Adapting.Common.Tests.Lucene
{
    using Common.Culture;
    using Common.Lucene;
    using global::Lucene.Net.Documents;
    using NUnit.Framework;

    [TestFixture]
    public class CultureStringBridgeTests
    {
        [Test]
        public void Set_WithCultureString_StoresValue()
        {
            // Setup data
            var csb = new CultureStringBridge();
            var document = new Document();
            var cs = new CultureString("en", "Test string");
            // Exercise
            csb.Set("name", cs, document, Field.Store.YES, Field.Index.TOKENIZED, 0);
        }

        [Test]
        public void Set_WithOtherType_DoesntFail()
        {
            // Setup data
            var csb = new CultureStringBridge();
            var document = new Document();
            // Exercise
            csb.Set("name", "string", document, Field.Store.YES, Field.Index.TOKENIZED, 0);
        }
    }
}
