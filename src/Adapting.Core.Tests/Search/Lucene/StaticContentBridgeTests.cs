using Lucene.Net.Documents;

namespace Adapting.Core.Tests.Search.Lucene
{
    using System;
    using Core.Search.Lucene;
    using TestHelpers;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public class StaticContentBridgeTests
    {

        private StaticContentBridge scb;
        private global::Lucene.Net.Documents.Document document;

        [SetUp]
        public void Setup()
        {
            scb = new StaticContentBridge();
            document = new global::Lucene.Net.Documents.Document();

        }

        [Test]
        public void Set_ContentWithParents_StoresValue()
        {

            var content = new TestContent();
            var firstLevelParent = new TestContent();
            var rootLevelParent = new TestContent();

            content.GetType().GetProperty("Id").SetValue(content, Guid.NewGuid(), null);
            firstLevelParent.GetType().GetProperty("Id").SetValue(firstLevelParent, Guid.NewGuid(), null);
            rootLevelParent.GetType().GetProperty("Id").SetValue(rootLevelParent, Guid.NewGuid(), null);

            rootLevelParent.AddChildren(firstLevelParent);
            firstLevelParent.AddChildren(content);


            scb.Set("Parent", content, document, Field.Store.YES, Field.Index.TOKENIZED, 0);

            Assert.IsNotNull(document.GetField("Parent"));
            Assert.AreEqual(2, document.GetFields("Parents").Count());
        }

        [Test]
        public void Set_ContentWithoutParents_StoresValue()
        {

            var content = new TestContent();
           

            content.GetType().GetProperty("Id").SetValue(content, Guid.NewGuid(), null);


            scb.Set("Parent", content, document, Field.Store.YES, Field.Index.TOKENIZED, 0);

            Assert.IsNotNull(document.GetField("Parent"));
            Assert.That(document.GetFields("Parents"), Is.Empty);
        }

    }
}
