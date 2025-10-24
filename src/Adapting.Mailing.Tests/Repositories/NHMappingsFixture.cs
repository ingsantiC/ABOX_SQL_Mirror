namespace Adapting.Mailing.Tests.Repositories
{
    using Common.Util;
    using NHibernate.Burrow;
    using NUnit.Framework;

    [TestFixture]
    [Category("NHibernate")]
    public class NHMappingsFixture
    {
        [Test]
        public void BuildSessions()
        {
            new BurrowFramework().InitWorkSpace();
            new BurrowFramework().CloseWorkSpace();
        }

        [Test]
        public void CreateOutPutFileSchemaCompetitioFixture()
        {
            var config = new BurrowFramework().BurrowEnvironment.GetNHConfig("PersistenceUnit1");
            NHUtils.CreateOutputFileSchema(config, "MailingSchema");
        }
    }
}
