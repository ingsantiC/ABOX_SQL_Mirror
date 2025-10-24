namespace Adapting.Document.Tests.Services
{
    using System;
    using Castle.MicroKernel.Registration;
    using Core.Application;
    using Core.TestHelpers;
    using Document.Domain;
    using Document.Services;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class RegistryServiceFixture : ComplexTestBase
    {
        public IConfigurationService ConfigurationService { get; set; }
        
        public IRegistryService RegistryService { get; set; }

        private MockRepository Mock;

        [SetUp]
        public void Setup()
        {
            ConfigurationService = Mock.DynamicMock<IConfigurationService>();

            Container.Register(Component.For<IConfigurationService>().Instance(ConfigurationService));            
        }
       
        public void GetRegistryCode_InputDocumentCode_ValidCode()
        {
            string code;

            var keyword = string.Format("LastSequentialCodeFor{0}", DocumentRegistryMode.In);

            var configurationEntry = new ConfigurationEntry { Value = "IN.2011.00025" };
            

            using (Mock.Record())
            {
                Expect.Call(ConfigurationService.GetConfigurationEntry("Document", keyword)).Return(configurationEntry);
            }
            using (Mock.Playback())
            {
                code = RegistryService.GetRegistryCode(DocumentRegistryMode.In, false);
            }

            Assert.IsNotNullOrEmpty(code);

            Assert.AreEqual(string.Format("IN.{0}.00026", DateTime.Now.Year), code);
        }
    }
}
