namespace Adapting.News.Tests.Repositories.NHibernate
{
    using Common.NH;
    using Common.Util;
    using Core.Contents;
    using Domain;
    using FluentNHibernate.Cfg;
    using global::NHibernate.Burrow;
    using NUnit.Framework;

    [Category("NHibernate")]
    [TestFixture]
    public class NHMappingsFixture
    {
        [Test]
        public void BuildNHSession()
        {
            new BurrowFramework().InitWorkSpace();
            new BurrowFramework().CloseWorkSpace();
        }

        [Test]
        public void CreateOutputFileSchemaCmsTest()
        {
            var config = new BurrowFramework().BurrowEnvironment.GetNHConfig("PersistenceUnit1");

            NHUtils.CreateOutputFileSchema(config, "SchemaCMSTest");
        }

        [Test]
        public void SaveFluentMappings()
        {
            var config = new BurrowFramework().BurrowEnvironment.GetNHConfig("PersistenceUnit1");

            Fluently.Configure(config).Mappings(m => m.FluentMappings
                                                         .AddFromAssemblyOf<StaticContent>()
                                                         .AddFromAssemblyOf<Article>()
                                                         .Conventions.AddFromAssemblyOf<CustomManyToManyTableNameConvention>()
                                                         .ExportTo(".")).BuildConfiguration();
        }
    }
}
