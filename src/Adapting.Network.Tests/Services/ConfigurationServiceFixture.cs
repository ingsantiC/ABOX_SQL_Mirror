namespace Adapting.Network.Tests.Services
{
    using System.Collections.Generic;
    using Common.Data;
    using Adapting.Core.Application;
    using Network.Services;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class ConfigurationServiceFixture
    {
        private MockRepository mocks;

        private IRepository<ConfigurationEntry> configurationRepository;

        private ConfigurationService configurationService;

        [SetUp]
        public void Init()
        {
            mocks = new MockRepository();

            configurationRepository = mocks.StrictMock<IRepository<ConfigurationEntry>>();

            configurationService = new ConfigurationService(configurationRepository);
        }

        [TearDown]
        public void End()
        {
            mocks.VerifyAll();
        }

        [Test]
        public void CanSaveAndGetConfigurationEntries()
        {
            var configurationEntry = new ConfigurationEntry { Section = "Core", Keyword = "pageNumber" };

            using (mocks.Record())
            {
                //Expect.Call(configurationRepository.FindOne(x => x.Keyword == "pageNumber")).IgnoreArguments().Return(configurationEntry);                
                Expect.Call(configurationRepository.FindBySpec(null)).IgnoreArguments().Return(new List<ConfigurationEntry> { configurationEntry }).Repeat.Twice();
                Expect.Call(configurationRepository.SaveOrUpdate(configurationEntry)).Return(configurationEntry);                
            }

            using (mocks.Playback())
            {
                var conf1 = configurationService.SaveConfigurationEntry(configurationEntry);
                var conf2 = configurationService.GetConfigurationEntry(configurationEntry.Section, configurationEntry.Keyword);
                
                Assert.AreEqual(conf1, conf2);
            }
        }
    }
}
