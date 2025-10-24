namespace Adapting.Network.Tests.TestHelpers
{
    using System.Collections.Generic;
    using Adapting.Core.Metadata;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Providers;
    using Adapting.Core.Web.Settings;
    using Castle.MicroKernel.Registration;
    using Common.Interfaces;
    using Network.Services;
    using NUnit.Framework;
    using Providers;
    using Rhino.Mocks;
    using TestServices;

    public abstract class NetworkControllerTestBase : BaseControllerFixture
    {
        protected ISearchService SearchServiceMock { get; set; }

        protected IApplicationService ApplicationServiceMock { get; set; }

        protected ICoreSettings CoreSettings { get; set; }

        [SetUp]
        public virtual void NetworkControllerFixtureSetup()
        {
            ApplicationServiceMock = Mocks.DynamicMock<IApplicationService>();
            CoreSettings = Mocks.DynamicMock<ICoreSettings>();
            SearchServiceMock = Mocks.DynamicMock<ISearchService>();

            CustomFieldService = new TestCustomFieldService();

            SetupResult.For(this.ApplicationServiceMock.GetModules()).Return(new List<IModule> { new NetworkModule() });
            ApplicationServiceMock.Replay();

            CustomFieldService = new TestCustomFieldService();
            this.Container.Kernel.Register(Component.For<ICustomFieldService>().Instance(this.CustomFieldService));

            ModuleProvider = new ModuleProvider(this.ApplicationServiceMock);
            this.Container.Kernel.Register(Component.For<IModuleProvider>().Instance(this.ModuleProvider));
            this.Container.Kernel.Register(Component.For<IApplicationService>().Instance(this.ApplicationServiceMock));
            this.Container.Kernel.Register(Component.For<ISearchService>().Instance(this.SearchServiceMock));
            this.Container.Kernel.Register(Component.For<ICoreSettings>().Instance(this.CoreSettings));
        }
    }
}
