namespace Adapting.Network.Tests.Web.Binders
{
    using Adapting.Core.TestHelpers;
    using Adapting.Core.Web.Settings;
    using Castle.MicroKernel.Registration;
    using Network.Services;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class SearchFormViewModelBinderFixture : ComplexTestBase
    {
        private MockRepository mocks;
        public IApplicationService ApplicationService { get; set; }
        public ICoreSettings CoreSettings { get; set; }

        [SetUp]
        public void Init()
        {
            this.mocks = new MockRepository();
            this.ApplicationService=mocks.DynamicMock<IApplicationService>();
            this.CoreSettings = mocks.DynamicMock<ICoreSettings>();
            SetupResult.For(this.CoreSettings.Culture).Return("es-Es");
            
            Container.Register(Component.For<ICoreSettings>().Instance(this.CoreSettings));
        }
    }
}
