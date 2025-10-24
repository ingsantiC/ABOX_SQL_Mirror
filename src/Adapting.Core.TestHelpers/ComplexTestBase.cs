namespace Adapting.Core.TestHelpers
{
    using Castle.MicroKernel.Registration;
    using Common.Data;
    using Common.Data.NH;
    using Common.Windsor;
    using Castle.Windsor;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;

    public abstract class ComplexTestBase
    {
        protected IServiceLocator Locator { get; set; }

        protected IWindsorContainer Container { get; private set; }

        [SetUp]
        public virtual void SetupBase()
        {
            this.Container = new WindsorContainer();
            
            this.Container.Register(
                Component.For(typeof (IRepository<>)).ImplementedBy(typeof (NHibernateBaseRepository<>)).Named(
                    "repository"));

            this.Locator = new WindsorServiceLocator(this.Container);

            ServiceLocator.SetLocatorProvider(() => this.Locator);
        }
    }
}