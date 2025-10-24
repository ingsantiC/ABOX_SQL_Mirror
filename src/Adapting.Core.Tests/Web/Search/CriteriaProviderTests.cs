namespace Adapting.Core.Tests.Web.Search
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.ComponentModel.Composition.Hosting;
    using System.Linq;
    using Common.Interfaces;
    using Core.Metadata;
    using Core.Web.Models;
    using Core.Web.Models.Search;
    using Core.Web.Search;
    using NUnit.Framework;

    [TestFixture]
    public class CriteriaProviderTests
    {
        private CompositionContainer container;
        private CompositionBatch batch;



        [ImportMany]
        public IEnumerable<Lazy<ICriteriaModel, ICriteriaModelMetadata>> Criterias { get; set; }

        [SetUp]
        public void Setup()
        {
            var catalog = new AggregateCatalog(new AssemblyCatalog(typeof(StringCriteriaModel).Assembly));

            container = new CompositionContainer(catalog);

            batch = new CompositionBatch();

            batch.AddPart(this);

            batch.AddPart(container);

        }

        [Test]
        public void Compose_ImportCriterias()
        {
            container.Compose(batch);

            Assert.That(this.Criterias, Is.Not.Null);
            Assert.That(this.Criterias.Count(), Is.GreaterThan(0));
        }

        [Test]
        public void GetCriteria_StringCriteria_ReturnsStringCriteriaModelType()
        {
            var provider = new CriteriaProvider();

            batch.AddPart(provider);

            container.Compose(batch);
    
            var result = provider.GetCriteria(typeof(string), "string");

            Assert.IsNotNull(result);
            Assert.That(result, Is.AssignableFrom(typeof(StringCriteriaModel)));

        }
    }
}
