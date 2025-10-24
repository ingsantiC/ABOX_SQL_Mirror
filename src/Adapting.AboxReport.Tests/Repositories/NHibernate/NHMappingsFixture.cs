namespace Adapting.AboxReport.Tests.Repositories.NHibernate
{
    using Common.Util;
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
        public void CreateOutputFileSchemaDocumentTest()
        {
            var config = new BurrowFramework().BurrowEnvironment.GetNHConfig("PersistenceUnit1");
            NHUtils.CreateOutputFileSchema(config, "AboxReportModuleTest");
        }
    }
}