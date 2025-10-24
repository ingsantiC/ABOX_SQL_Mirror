namespace Adapting.Core.Tests.Integration
{
    using Adapting.Common.Util;
    using Common.NH;
    using Core.Membership;
    using FluentNHibernate.Cfg;
    using NHibernate.Burrow;
    using NUnit.Framework;

    [Category("NHibernate")]
    [TestFixture]
    public class MappingsFixture
    {
        [Test]
        public void BuildNHSession()
        {
            new BurrowFramework().InitWorkSpace();
            new BurrowFramework().CloseWorkSpace();
        }

        [Test]
        public void CreateOutputFileSchemaNetworkTest()
        {
            var config = new BurrowFramework().BurrowEnvironment.GetNHConfig("PersistenceUnit1");

            NHUtils.CreateOutputFileSchema(config, "SchemaNetworkTest");
        }

        [Test]
        public void SaveFluentMappings()
        {
            var config = new BurrowFramework().BurrowEnvironment.GetNHConfig("PersistenceUnit1");

            Fluently.Configure(config).Mappings(m => m.FluentMappings
                                                         .AddFromAssemblyOf<User>()
                                                         .Conventions.AddFromAssemblyOf<CustomManyToManyTableNameConvention>()
                                                         .ExportTo(".")).BuildConfiguration();
        }
    }
}