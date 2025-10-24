namespace Adapting.Core.Tests.Metadata
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.ComponentModel.Composition.Hosting;
    using Castle.MicroKernel.Registration;
    using Common.Interfaces;
    using Core.Contents;
    using Core.Metadata;
    using Core.TestHelpers;
    using Core.Web.Contents;
    using Core.Web.Metadata;
    using Core.Web.Models.Search;
    using NUnit.Framework;
    using Lucene.Net.Documents;
    using Field = Lucene.Net.Documents.Field;

    [TestFixture]
    public class MetadataBridgeTests : ComplexTestBase
    {
        private CompositionContainer container;
        private CompositionBatch batch;

        private FieldProvider provider;

        [ImportMany]
        public IEnumerable<Lazy<Field, IFieldImplMetadata>> Fields { get; set; }

        [SetUp]
        public void Setup()
        {
            var catalog = new AggregateCatalog(new AssemblyCatalog(typeof(StringCriteriaModel).Assembly));

            container = new CompositionContainer(catalog);

            batch = new CompositionBatch();

            provider = new FieldProvider();

            batch.AddPart(provider);

            batch.AddPart(container);

            container.Compose(batch);

            //provider.Fields = this.Fields as IEnumerable<Lazy<Core.Metadata.Field, IFieldImplMetadata>>;

            this.Container.Kernel.Register(Component.For<FieldProvider>().Instance(provider));
        }

        [Test]
        public void Set_WithMetadataCollection_SetsValues()
        {
            // Setup data
            var bridge = new MetadataBridge();
            var document = new Document();

            var schema = new Schema() {Code = "Schema"};

            var field1 = new StringField() {Schema = schema};
            var field2 = new MemoField() {Schema = schema};
            
            var values = new List<FieldValue>()
                             {
                                 new FieldValue() {Field = field1, Value = "value1"},
                                 new FieldValue() {Field = field2, Value = "value2"},
                             };

            // Exercise
            bridge.Set("name", values, document, Field.Store.YES, Field.Index.TOKENIZED, 0);
        }

        [Test]
        public void Set_WithPropertyDictionary_SetsValues()
        {
            // Setup data
            var bridge = new MetadataBridge();
            var document = new Document();

            var schema = new Schema() { Code = "Schema" };

            var field1 = new StringField() { Schema = schema };
            var field2 = new MemoField() { Schema = schema };

            var value1 = new FieldValue() {Field = field1, Value = "value1"};
            var value2 = new FieldValue() {Field = field2, Value = "value2"};

            var dict = new Dictionary<IProperty, IPropertyValue>()
                           {
                               {field1, value1},
                               {field2, value2}
                           };

            // Exercise
            bridge.Set("name", dict, document, Field.Store.YES, Field.Index.TOKENIZED, 0);
        }
    }
}
