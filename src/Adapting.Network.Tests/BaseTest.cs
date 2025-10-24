namespace Adapting.Network.Tests
{
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.Portal;
    using Adapting.Core.TestHelpers.Services;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Logging;
    using Common.Windsor;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Rhino.Mocks;

    public abstract class BaseTest
    {
        private IServiceLocator locator;

        protected IWindsorContainer Container { get; private set; }

        [SetUp]
        public virtual void Init()
        {
            // Inicializa el servicio de logs
            LogService.Initialize(LogType.Log4Net);

            // Incializa el contenedor básico
            this.Container = new WindsorContainer();
            this.locator = new WindsorServiceLocator(this.Container);

            ServiceLocator.SetLocatorProvider(() => this.locator);

            Container.Register(Component.For<IUserService>().ImplementedBy<TestUserService>());

            Container.Kernel.Register(Component.For(typeof(IAuthorizationService)).Instance(MockRepository.GenerateStub<IAuthorizationService>()));
            
            Container.Kernel.Register(Component.For(typeof(ICustomFieldService)).Instance(MockRepository.GenerateStub<ICustomFieldService>()));
            
            Container.Kernel.Register(Component.For(typeof(ISiteService)).Instance(MockRepository.GenerateStub<ISiteService>()));
        }
    }
}
