namespace Adapting.Network.Tests.Core
{
    using Adapting.Network.Core.Application;
    using Adapting.Network.Core.Application.Modules;
    using global::System.Collections.Generic;
    using NUnit.Framework;

    [TestFixture]
    public class ApplicationServiceTests : BaseTest
    {
        private ApplicationService applicationService;

        [SetUp]
        public override void Init()
        {
            base.Init();

            applicationService = IoC.Resolve<ApplicationService>();
        }

        [Test]
        public void CanListModules()
        {
            IList<Module> modules = applicationService.GetModules();

            Assert.Greater(modules.Count, 0);
        }
    }
}
