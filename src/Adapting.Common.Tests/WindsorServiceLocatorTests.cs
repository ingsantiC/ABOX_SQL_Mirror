namespace Adapting.Common.Tests
{
    using System.Linq;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Interfaces;
    using NUnit.Framework;
    using Windsor;

    [TestFixture]
    public class WindsorServiceLocatorTests
    {
        private IWindsorContainer container;
        private WindsorServiceLocator locator;

        [SetUp]
        public void Init()
        {
            this.container = new WindsorContainer();
            this.container.Register(Component.For<IModule>().ImplementedBy<TestModule>().Named("key"));

            this.locator = new WindsorServiceLocator(this.container);
        }

        [Test]
        public void CanReturnSingleInstanceByKey()
        {
            var instance = this.locator.GetInstance(typeof(IModule), "key");

            Assert.IsInstanceOf(typeof(IModule), instance);
        }

        [Test]
        public void CanReturnSingleInstance()
        {
            var instance = this.locator.GetInstance(typeof(IModule));

            Assert.IsInstanceOf(typeof(IModule), instance);
        }

        [Test]
        public void CanReturnAllInstances()
        {
            var list = this.locator.GetAllInstances(typeof(IModule));

            Assert.AreEqual(1, list.Count());
            Assert.IsInstanceOf(typeof(IModule), list.First());
        }

        [Test]
        public void GetContainerExtensionReturnsValue()
        {
            var localContainer = this.locator.GetContainer();

            Assert.IsNotNull(localContainer);
            Assert.AreSame(this.container, localContainer);
        }
    }
}