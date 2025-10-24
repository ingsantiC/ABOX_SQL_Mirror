namespace Adapting.Network.Tests.Scripts
{
    using Adapting.Core.Application;
    using NUnit.Framework;

    [TestFixture]
    [Category("NHibernate")]
    public class ScriptsDBFixture
    {
        private DataService service;

        [SetUp]
        public void Init()
        {
            this.service = new DataService();
        }

        [Test]
        public void RunAllScripts()
        {
            service.RunScripts();
        }

        [Test]
        public void RestoreSchemaWithBasicData()
        {
            this.service.LoadBasicData();
        }
        
        [Test]
        public void RestoreSchemaWithExampleData()
        {
            this.service.LoadBasicData(true);
        }
    }
}
