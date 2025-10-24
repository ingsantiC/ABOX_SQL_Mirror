namespace Adapting.Core.Tests.Integration
{
    using Castle.MicroKernel.Registration;
    using Core.Membership;
    using Core.TestHelpers;
    using Core.TestHelpers.Services;
    using NUnit.Framework;

    public abstract class CoreRepositoryFixtureBase : RepositoryFixtureBase
    {
        [TestFixtureSetUp]
        public void GlobalCoreRepositoryFixtureSetup()
        {
            this.Container.Register(Component.For<IUserService>().ImplementedBy<TestUserService>());
        }
    }
}
