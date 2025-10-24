namespace Adapting.Core.Tests.Metadata
{
    using System.Collections.Generic;
    using Common.Interfaces;
    using Core.Metadata;
    using NUnit.Framework;
    using Lucene.Net.Documents;
    using Field = Lucene.Net.Documents.Field;
    using System.Linq;

    [TestFixture]
    public class EntityTypeBridgeTests
    {
        [Test]
        public void Set_WithEntityType_StoresData()
        {
            // Setup data
            var eb = new EntityTypeBridge();
            var document = new Document();
            var et = new TestEntityType {Code = "Test"};

            // Exercise
            eb.Set("name", et, document, Field.Store.YES, Field.Index.ANALYZED, 0);
        }

        [Test]
        public void Set_EntityTypeWithParents_StoresData()
        {
    
            var eb = new EntityTypeBridge();
            var document = new Document();
            var et = new TestEntityType { Code = "Test" };


            var rootType = new TestEntityType { Code = "root" };
            var fisrtLevelType = new TestEntityType { Code = "first" };
            var secondLevelType = new TestEntityType { Code = "second" };

            secondLevelType.AddChildren(et);
            fisrtLevelType.AddChildren(secondLevelType);
            rootType.AddChildren(fisrtLevelType);

            eb.Set("name", et, document, Field.Store.YES, Field.Index.ANALYZED, 0);

            Assert.IsNotNull(document.GetField("name"));
            Assert.AreEqual(3, document.GetFields("ParentTypes").Count());

        }

        [Test]
        public void Set_EntityTypeWithoutParents_StoresData()
        {
            var eb = new EntityTypeBridge();
            var document = new Document();
            var et = new TestEntityType { Code = "Test" };

            eb.Set("name", et, document, Field.Store.YES, Field.Index.TOKENIZED, 0);

            Assert.IsNotNull(document.GetField("name"));
            Assert.That(document.GetFields("ParentTypes"), Is.Empty);
        }

        private class TestEntityType : EntityTypeBase
        {
            public TestEntityType()
            {
                this.Children =  new List<EntityTypeBase>();
            }
        }
    }
}
