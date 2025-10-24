namespace Adapting.Network.Tests.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.ComponentModel.Composition.Hosting;
    using System.Linq;
    using Adapting.Core.Membership;
    using Common.Interfaces;
    using Common.Providers;
    using NUnit.Framework;
    using Network.Serializers;

    public class OrganizationsSerializerFixture
    {
        private CompositionContainer container;
        private CompositionBatch batch;
        private SerializerProvider exportProvider;

        [ImportMany]
        public IEnumerable<Lazy<IExportSerializer, ISerializerMetadata>> Serializers { get; set; }

        [SetUp]
        public void Setup()
        {
            var catalog = new AggregateCatalog(new AssemblyCatalog(typeof(OrganizationsExportSerializer).Assembly));

            container = new CompositionContainer(catalog);

            batch = new CompositionBatch();

            batch.AddPart(this);

            batch.AddPart(container);

            exportProvider = new SerializerProvider();
        }

        [Test]
        public void Compose_ExportSerializers()
        {
            container.Compose(batch);

            Assert.That(this.Serializers, Is.Not.Null);
            Assert.That(this.Serializers.Count(), Is.GreaterThan(0));
        }

        [Test]
        public void GetExportSerializer_TypeofOrganization_ReturnsOrganizationSerializer()
        {
            container.Compose(batch);

            exportProvider.Serializers = this.Serializers;

            var serializer = this.exportProvider.GetSerializer<Organization>();

            Assert.IsAssignableFrom(typeof(OrganizationsExportSerializer), serializer);
        } 
    }
}
