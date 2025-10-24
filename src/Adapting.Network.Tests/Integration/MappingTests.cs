namespace Adapting.Network.Tests.Integration
{
    using Common.Util;
    using global::NHibernate.Burrow;
    using NUnit.Framework;

    [Category("NHibernate")]
    [TestFixture]
    public class MappingTests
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
    }
}
