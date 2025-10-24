namespace Adapting.Network.Tests.Controllers
{
    using System.Web.Mvc;
    using Adapting.Core.Application;
    using Adapting.Core.TestHelpers.Services;
    using Common.Windsor;
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Adapting.Core.Portal;
    using Adapting.Core.Tasks;
    using Adapting.Core.Web.Binding;
    using Network.Services;
    using TestHelpers;
    using TestServices;
    using Network.Web.Binders;
    using Castle.MicroKernel.Registration;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Rhino.Mocks;
    using Adapting.Core.Web.Settings;

    public abstract class NetworkBaseControllerFixture : NetworkControllerTestBase
    {
        protected IContentService ContentServiceMock { get; set; }

        protected IUserService UserService { get; set; }

        protected ISiteService SiteService { get; set; }

        protected ITaskService TaskService { get; set; }

        protected IAuthenticationService AuthenticationService { get; set; }       

        protected ICookieContainer CookieContainer { get; set; }

        protected OrganizationGroup organizationGroup;

        [SetUp]
        public void BaseNetworkControllerFixtureSetup()
        {
            this.ContentServiceMock = this.Mocks.DynamicMock<IContentService>();
            this.CookieContainer = this.Mocks.DynamicMock<ICookieContainer>();
            this.UserService = new TestUserService();
            this.SiteService = new TestSiteService();
            this.TaskService = this.Mocks.StrictMock<ITaskService>();
            this.AuthenticationService = this.Mocks.DynamicMock<IAuthenticationService>();

            SetupResult.For(this.GlobalSettings.HasUserTypes).Return(true);
            SetupResult.For(this.GlobalSettings.HasUserGroups).Return(true);
            SetupResult.For(this.GlobalSettings.HasOrganizations).Return(true);
            SetupResult.For(this.GlobalSettings.PasswordMinLength).Return(5);
            SetupResult.For(this.GlobalSettings.PasswordMaxLength).Return(20);

            this.GlobalSettings.Replay();

            this.RepositoryService = new TestRepositoryService();

            Container.Register(Component.For<IRepositoryService>().Instance(this.RepositoryService));

            Container.Kernel.Register(Component.For<IContentService>().Instance(this.ContentServiceMock));
            Container.Kernel.Register(Component.For<IUserService>().Instance(this.UserService));
            Container.Kernel.Register(Component.For<ISiteService>().Instance(this.SiteService));
            Container.Kernel.Register(Component.For<ITaskService>().Instance(this.TaskService));
            Container.Kernel.Register(Component.For<ICookieContainer>().Instance(this.CookieContainer));
            Container.Register(Component.For<IAuthenticationService>().Instance(AuthenticationService));            

            AddLocalServices(Container);

            // Model binders
            Container.Register(Component.For<IFilteredModelBinder>().ImplementedBy<UserFormViewModelBinder>());
            Container.Register(Component.For<IFilteredModelBinder>().ImplementedBy<OrganizationViewModelBinder>());

            RegisterLocalBinders();
            
            var smartModelBinder = new SmartModelBinder(Container.ResolveAll<IFilteredModelBinder>());

            ModelBinders.Binders.DefaultBinder = smartModelBinder;

            // Register ServiceLocator
            Locator = new WindsorServiceLocator(Container);

            ServiceLocator.SetLocatorProvider(() => Locator);

            CreateTestData();
        }

        public virtual void RegisterLocalBinders() { }

        [TearDown]
        public void TearDown()
        {
            this.Mocks.VerifyAll();
        }

        private void CreateTestData()
        {
            organizationGroup=new OrganizationGroup
                                  {
                                      Code="cod-1",
                                      Name="Grupo 1",
                                  };
        }
    }
}
