namespace Adapting.Core.TestHelpers.Web
{
    using System.Reflection;
    using System.Web.Mvc;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Interfaces;
    using Common.NH;
    using Common.Windsor;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Rhino.Mocks;

    public abstract class ViewModelBinderFixtureBase<TViewModelBinder>
    {
        protected IFilteredModelBinder binder;
        protected Controller controller;
        protected ModelBindingContext context;
        protected TestValueProvider valueProvider;

        private IGlobalSettings GlobalSettings { get; set; }
        protected MockRepository Mocks { get; private set; }

        protected IServiceLocator Locator { get; set; }
        protected IWindsorContainer Container { get; private set; }

        protected IDbSession DbSession;

        [SetUp]
        public void Setup()
        {
            this.controller = new MvcContrib.TestHelper.TestControllerBuilder().CreateController<TestController>();
            this.controller.GetType().GetProperty("Form", BindingFlags.Instance | BindingFlags.Public).SetValue(this.controller, new FormCollection(), null);
            this.valueProvider = new TestValueProvider();

            this.context = new ModelBindingContext
                               {
                                   ModelState = this.controller.ModelState,
                                   ModelMetadata = ModelMetadataProviders.Current.GetMetadataForType(null, typeof(TViewModelBinder)),
                                   ValueProvider = valueProvider
                               };

            this.Mocks = new MockRepository();

            this.Container = new WindsorContainer();

            this.GlobalSettings = this.Mocks.DynamicMock<IGlobalSettings>();

            Container.Kernel.Register(Component.For<IGlobalSettings>().Instance(GlobalSettings));
            Container.Kernel.Register(Component.For(typeof(IDbSession)).ImplementedBy(typeof(BurrowDbSession)).Named("burrow"));

            SetupResult.For(this.GlobalSettings.AvailableCultures).Return("es-ES,en-GB".Split(','));

            this.Locator = new WindsorServiceLocator(this.Container);

            ServiceLocator.SetLocatorProvider(() => this.Locator);

            this.Init();

        }

        /// <summary>
        /// Inicializa los componentes especificos para hacer el test del binder.
        /// </summary>
        public abstract void Init();
        [Test]
        public void CorrectAssignation()
        {
            Assert.IsTrue(this.binder.IsMatch(typeof(TViewModelBinder)));
        }
    }
}