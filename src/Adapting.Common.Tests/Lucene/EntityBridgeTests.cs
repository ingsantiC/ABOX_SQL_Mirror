namespace Adapting.Common.Tests.Lucene
{
    using System;
    using Common.Lucene;
    using global::Lucene.Net.Documents;
    using Interfaces;
    using NUnit.Framework;

    [TestFixture]
    public class EntityBridgeTests
    {


        [Test]
        public void Set_WithEntityWithIntId_StoresValue()
        {
            // Setup data
            var csb = new EntityBridge();
            var document = new Document();
            var cs = new IntEntity();

            // Exercise
            csb.Set("name", cs, document, Field.Store.YES, Field.Index.TOKENIZED, 0);

            Assert.IsNotNull(document.GetFields("name"));
        }

        [Test]
        public void Set_WithEntityWithGuidId_StoresValue()
        {
            // Setup data
            var csb = new EntityBridge();
            var document = new Document();
            var cs = new GuidEntity();

            // Exercise
            csb.Set("name", cs, document, Field.Store.YES, Field.Index.TOKENIZED, 0);

            Assert.IsNotNull(document.GetFields("name"));
        }

        [Test]
        public void Set_WithArtibraryObject_DoesntFail()
        {
            // Setup data
            var csb = new EntityListBridge();
            var document = new Document();
            var cs = new object();  

            // Exercise
            csb.Set("name", cs, document, Field.Store.YES, Field.Index.TOKENIZED, 0);

            //Assert.IsNull(document.GetFields("name"));
            Assert.That(document.GetFields("name"), Is.Empty);
        }
        private class IntEntity : IEntity<int>
        {
            public DateTime DateCreated { get; set; }

            public DateTime DateModified { get; set; }

            public int Id
            {
                get { return 0; }
            }

            public string Name
            {
                get { return "Test"; }
            }
        }

        private class GuidEntity : IEntity<Guid>
        {
            public DateTime DateCreated { get; set; }

            public DateTime DateModified { get; set; }

            public Guid Id
            {
                get { return Guid.NewGuid(); }
            }

            public string Name
            {
                get { return "Test"; }
            }
        }
    }
}
