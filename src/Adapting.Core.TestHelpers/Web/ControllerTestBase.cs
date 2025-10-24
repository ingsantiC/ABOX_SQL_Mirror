namespace Adapting.Core.TestHelpers.Web
{
    using System.Web;
    using System.Web.Mvc;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Application;
    using Common.Interfaces;
    using Contents;
    using Membership;
    using Core.Web.Settings;
    using MvcContrib.TestHelper;
    using NUnit.Framework;
    using Rhino.Mocks;

    public abstract class ControllerTestBase : ComplexTestBase
    {
        protected MockRepository Mocks { get; private set; }

        protected IAuthorizationService AuthorizationServiceMock { get; set; }

        protected IConfigurationService ConfigurationServiceMock { get; set; }

        protected IAuditService AuditService { get; set; }

        protected IGlobalSettings GlobalSettings { get; set; }

        protected IRepositoryService RepositoryService { get; set; }

        protected FormCollection Form { get; set; }

        protected TestControllerBuilder Builder { get; set; }

        protected HttpContextBase HttpContext { get; set; }

        protected HttpSessionStateBase Session { get; set; }

        protected IEntityValidator EntityValidator { get; set; }

        protected IDbSession DbSession;

        [SetUp]
        public virtual void Setup()
        {
            this.Mocks = new MockRepository();
            this.Builder = new TestControllerBuilder();

            // Fix para MVC2
            //var fileMock = Mocks.DynamicMock<HttpPostedFileBase>();

            //Builder.Files["TestFile.txt"] = fileMock;
            
            this.GlobalSettings = this.Mocks.DynamicMock<IGlobalSettings>();
            this.AuthorizationServiceMock = this.Mocks.DynamicMock<IAuthorizationService>();
            this.ConfigurationServiceMock = this.Mocks.DynamicMock<IConfigurationService>();
            this.AuditService = this.Mocks.DynamicMock<IAuditService>();
            this.EntityValidator = this.Mocks.DynamicMock<IEntityValidator>();

            this.Form = new FormCollection();

            SetupResult.For(this.GlobalSettings.AvailableCultures).Return("es-ES,en-GB".Split(','));
            SetupResult.For(this.GlobalSettings.PageSize).Return(25);

            SetupResult.For(this.AuthorizationServiceMock.CheckStaticAccess(null, null, null)).IgnoreArguments().Return(true);
            //this.AuthorizationServiceMock.Replay();

            Container.Kernel.Register(Component.For<IAuthorizationService>().Instance(this.AuthorizationServiceMock));
            Container.Kernel.Register(Component.For<IConfigurationService>().Instance(this.ConfigurationServiceMock));
            Container.Kernel.Register(Component.For<IAuditService>().Instance(this.AuditService));
            Container.Kernel.Register(Component.For<IGlobalSettings>().Instance(this.GlobalSettings));

            DbSession = Mocks.DynamicMock<IDbSession>();
            Container.Kernel.Register(Component.For<IDbSession>().Instance(this.DbSession));


            // Validator
            Container.Kernel.Register(Component.For<IEntityValidator>().Instance(this.EntityValidator));
            //var ve = new ValidatorEngine();
            //ve.Configure();

            //Container.Kernel.AddComponentInstance<ValidatorEngine>(ve);

            this.AddLocalServices(this.Container);
        }

        protected virtual void AddLocalServices(IWindsorContainer container)
        {
        }
    }
}