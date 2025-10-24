namespace Adapting.Common.Tests.Lucene
{
    using System;
    using System.Collections.Generic;
    using Common.Lucene;
    using Interfaces;
    using NUnit.Framework;
    using global::Lucene.Net.Documents;

    [TestFixture]
    public class EntityListBridgeTests
    {
        [Test]
        public void Set_WithEntityListWithIntId_StoresValue()
        {
            // Setup data
            var csb = new EntityListBridge();
            var document = new Document();
            var cs = new List<IntEntity>() { new IntEntity() };

            // Exercise
            csb.Set("name", cs, document, Field.Store.YES, Field.Index.TOKENIZED, 0);
        }

        [Test]
        public void Set_WithEntityListWithGuidId_StoresValue()
        {
            // Setup data
            var csb = new EntityListBridge();
            var document = new Document();
            var cs = new List<GuidEntity>() { new GuidEntity() };

            // Exercise
            csb.Set("name", cs, document, Field.Store.YES, Field.Index.TOKENIZED, 0);
        }

        [Test]
        public void Set_WithArtibraryList_DoesntFail()
        {
            // Setup data
            var csb = new EntityListBridge();
            var document = new Document();
            var cs = new List<string>() { "One", "Two" };

            // Exercise
            csb.Set("name", cs, document, Field.Store.YES, Field.Index.TOKENIZED, 0);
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
