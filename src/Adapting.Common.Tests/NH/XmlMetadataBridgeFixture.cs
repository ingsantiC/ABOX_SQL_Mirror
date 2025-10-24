namespace Adapting.Common.Tests.NH
{
    using Common.NH;
    using global::Lucene.Net.Documents;
    using NUnit.Framework;

    [TestFixture]
    public class XmlMetadataBridgeFixture
    {
        [Test]
        public void CanSetValue()
        {
            var bridge = new XmlMetadataBridge();

            var s = "<xml><property code=\"data\" format=\"text\">value</property></xml>";

            bridge.Set("data", s, new Document(), Field.Store.YES, Field.Index.NO, 1.5f);
        }
    }
}