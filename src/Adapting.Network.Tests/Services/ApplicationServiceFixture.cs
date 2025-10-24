namespace Adapting.Network.Tests.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Configuration;
    using Common.Interfaces;
    using Adapting.Core.Application;
    using Common.Attributes;
    using Network.Services;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class ApplicationServiceFixture : BaseTest
    {
        private IApplicationService applicationService;
        private MockRepository mocks;
        private IConfigurator configurator;
        private IDataService dataService;

        private IEnumerable<Lazy<IModule, IModuleMetadata>> moduleList;

        
        [SetUp]
        public override void Init()
        {
            base.Init();

            this.moduleList = new List<Lazy<IModule, IModuleMetadata>>
                                  {
                                      new Lazy<IModule, IModuleMetadata>(() => new TestModule("Test"),
                                                                         new ModuleAttribute("Test")),
                                      new Lazy<IModule, IModuleMetadata>(() => new TestModule("Network"),
                                                                         new ModuleAttribute("Network"))
                                  };

            this.mocks = new MockRepository();

            var moduleRepository = new ModuleRepository(new CompositionConfigurator()) {MefModules = this.moduleList};


            this.configurator = this.mocks.DynamicMock<IConfigurator>();
            this.dataService = this.mocks.DynamicMock<IDataService>();

            this.applicationService = new ApplicationService(configurator, moduleRepository, dataService);
        }

        [TearDown]
        public void Dispose()
        {
            mocks.VerifyAll();
        }

        [Test]
        public void Initialization()
        {
            using (mocks.Record())
            {
                Expect.Call(configurator.Initialize);
                Expect.Call(configurator.RegisterModules()).Return((from m in this.moduleList select m.Value).ToList());
                Expect.Call(() => dataService.LoadBasicData(true)).IgnoreArguments();
            }

            using (mocks.Playback())
            {
                this.applicationService.Initialize();    
            }
        }

        [Test]
        public void CanGetSingleModule()
        {
            using (mocks.Record())
            {
            }

            using (mocks.Playback())
            {
                var module = this.applicationService.GetModule("Test");

                Assert.That(module, Is.Not.Null);
                Assert.That(module.Name, Is.EqualTo("Test"));
            }
        }
    }
}
