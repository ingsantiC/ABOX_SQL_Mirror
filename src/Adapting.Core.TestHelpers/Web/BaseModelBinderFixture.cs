namespace Adapting.Core.TestHelpers.Web
{
    using System.Web.Mvc;
    using Common.Interfaces;
    using Common.NH;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Castle.MicroKernel.Registration;
    using NUnit.Framework;
    using Rhino.Mocks;

    public class BaseModelBinderFixture : ComplexTestBase
    {
        public ISessionContainer SessionContainer { get; set; }

        protected IFilteredModelBinder Binder { get; set; }

        protected ModelBindingContext Context { get; set; }

        protected MockRepository Mocks { get; set; }

        protected Controller Controller { get; set; }

        protected TestValueProvider ValueProvider { get; set; }

        protected IDbSession DbSession;

        [SetUp]
        public void Setup()
        {
            Mocks = new MockRepository();

            Controller = new MvcContrib.TestHelper.TestControllerBuilder().CreateController<TestController>();

            this.ValueProvider = new TestValueProvider();

            SessionContainer = Mocks.DynamicMock<ISessionContainer>();

            Container.Kernel.Register(Component.For<ISessionContainer>().Instance(this.SessionContainer));

            this.Container.Register(Component.For(typeof(IDbSession)).ImplementedBy(typeof(BurrowDbSession)).Named("burrow"));

            Init();
        }

        public virtual void Init(){}
    }
}
