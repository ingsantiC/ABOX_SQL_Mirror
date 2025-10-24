namespace Adapting.Core.Tests.Metadata
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.ComponentModel.Composition.Hosting;
    using System.Linq;
    using Common.Interfaces;
    using Core.Metadata;
    using Core.Web.Metadata;
    using NUnit.Framework;

    [TestFixture]
    public class FieldProviderTests
    {
        [ImportMany]
        public IEnumerable<Lazy<Field, IFieldImplMetadata>> Fields { get; set; }

        [Test]
        public void Compose_ImportFields()
        {
            var catalog = new AggregateCatalog(
                new AssemblyCatalog(typeof(Field).Assembly), 
                new AssemblyCatalog(typeof(StringField).Assembly));

            var container = new CompositionContainer(catalog);

            var batch = new CompositionBatch();

            batch.AddPart(this);

            batch.AddPart(catalog);

            container.Compose(batch);

            Assert.That(this.Fields, Is.Not.Null);
            Assert.That(this.Fields.Count(), Is.GreaterThan(0));
        }
    }
}
