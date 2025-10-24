namespace Adapting.Web.Tests
{
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using System.Web.Routing;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Data;
    using Common.Interfaces;
    using Common.Logging;
    using Common.Messaging;
    using Common.Providers;
    using Common.Windsor;
    using Core.Portal;
    using Core.TestHelpers.Web;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class BootStrapperFixture
    {
        private IServiceLocator locator;
        private BootStrapper bootStrapper;
        private MockRepository mocks;

        [SetUp]
        public void Setup()
        {
            mocks = new MockRepository();

            var siteViewRepository = mocks.DynamicMock<IRepository<SiteView>>();

            var siteView = new SiteView {Name = "test", Domain = "domain"};

            using (mocks.Record())
            {
                SetupResult.For(siteViewRepository.FindAll()).Return(new List<SiteView>{ siteView }.AsQueryable());                    
            }

            bootStrapper = new BootStrapper(LogService.GetLogger(this.GetType()));

            var container = new WindsorContainer();

            container.Kernel.Register(Component.For<IRepository<SiteView>>().Instance(siteViewRepository));

            locator = new WindsorServiceLocator(container);

            ServiceLocator.SetLocatorProvider(() => locator);
        }

        [Test]
        public void CanRegisterRoutes()
        {
            var routes = new RouteCollection();

            bootStrapper.RegisterRoutes(routes);

            var context = mocks.FakeHttpContext("~/Home/Index");

            var routeData = routes.GetRouteData(context);
            Assert.That(routeData.Values["controller"], Is.EqualTo("Home"));
            Assert.That(routeData.Values["action"], Is.EqualTo("Index"));
        }

        [Test]
        public void ComposeApplication_ResolverDependencies()
        {
            Debug.WriteLine("Loading modules...");

            var container = bootStrapper.ComposeApplication(new WindsorContainer(), "Adapting.*.dll");

            Assert.That(container.GetExports<IMessagingService>().Count(), Is.GreaterThan(0));
            Assert.That(container.GetExports<IModule>().Count(), Is.GreaterThan(0));

            foreach (var module in container.GetExports<IModule, IModuleMetadata>())
            {
                Debug.WriteLine("Module " + module.Metadata.Name + " v" + module.Value.GetType().Assembly.GetName().Version + " loaded.");
            }

            foreach (var g in container.GetExports<ICodeGenerator, ICodeGeneratorMetadata>())
            {
                Debug.WriteLine("Generator " + g.Metadata.Name + " v" + g.Value.GetType().Assembly.GetName().Version + " loaded.");
            }

            var providers = container.GetExports<IProvider>();

            var provider =
                (from p in providers
                 where p.Value.GetType() == typeof (CodeGenerationProvider)
                 select p.Value).
                    First() as CodeGenerationProvider;

            Assert.That(provider.Generators.Count(), Is.GreaterThan(0));
            Assert.That(provider.GetGenerator(typeof(Document.Domain.Document)), Is.Not.Null);
        }
    }
}
