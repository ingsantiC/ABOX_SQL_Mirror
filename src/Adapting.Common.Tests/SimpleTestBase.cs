namespace Adapting.Common.Tests
{
    using Castle.Windsor;
    using Common.Logging;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Windsor;

    public abstract class SimpleTestBase
    {
        private IServiceLocator locator;

        protected IWindsorContainer Container { get; private set; }

        [SetUp]
        public virtual void InitBase()
        {
            // Inicializa el servicio de logs
            LogService.Initialize(LogType.Log4Net);

            // Incializa el contenedor básico
            this.Container = new WindsorContainer();

            this.locator = new WindsorServiceLocator(this.Container);

            ServiceLocator.SetLocatorProvider(() => this.locator);
        }
    }
}