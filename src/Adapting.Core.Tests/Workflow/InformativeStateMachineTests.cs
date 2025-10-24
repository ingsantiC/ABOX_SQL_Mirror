namespace Adapting.Core.Tests.Workflow
{
    using System.Security.Principal;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Common.Windsor;
    using Core.Membership;    
    using Core.Workflow;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class InformativeStateMachineTests 
    {
        protected IServiceLocator Locator { get; set; }

        protected IWindsorContainer Container { get; private set; }

        protected MockRepository Mocks { get; private set; }

        public IUserService UserService { get; set; }

        [SetUp]
        public void Init()
        {
            this.Container = new WindsorContainer();
          
            this.Locator = new WindsorServiceLocator(this.Container);

            ServiceLocator.SetLocatorProvider(() => this.Locator);

            this.Mocks = new MockRepository();

            this.UserService = Mocks.DynamicMock<IUserService>();
            
            Container.Kernel.Register(Component.For<IUserService>().Instance(this.UserService));
        }

        [Test]
        public void CheckExecutePermission_WithPrincipalAndTransition_IsTrue()
        {
            var principal = new GenericPrincipal(new GenericIdentity("user"), new[] {"admin", "user"});

            var transition = new TransitionInfo();

            transition.EntityRoles.Add(new EntityRole(){Code = "admin", Entity = "role"});
            
            using (Mocks.Record())
            {
                //Expect.Call(UserService.GetRoleEntity(null, null, false)).IgnoreArguments().Return(null);
            }
            using (Mocks.Playback())
            {
                Assert.That(InformativeStateMachine.CheckExecutePermission(principal, transition), Is.True);
            }
        }

        [Test]
        public void CheckExecutePermission_WithPrincipalAndTransitionWithRoleOrganization_IsTrue()
        {
            var principal = new GenericPrincipal(new GenericIdentity("user"), new[] { "admin", "oOrg1" });

            var transition = new TransitionInfo();

            transition.EntityRoles.Add(new EntityRole() { Code = "org1", Entity = "organization" });

            var organizationHiddenRole = new Role() { Code = "oOrg1" };

            using (Mocks.Record())
            {
                Expect.Call(UserService.GetRoleEntity(null, null, false)).IgnoreArguments().Return(organizationHiddenRole);
            }
            using (Mocks.Playback())
            {
                Assert.IsTrue(InformativeStateMachine.CheckExecutePermission(principal, transition));
            }
        }

        [Test]
        public void CheckExecutePermission_WithoutPermission_IsFalse()
        {
            var principal = new GenericPrincipal(new GenericIdentity("user"), new[] { "user" });
            var transition = new TransitionInfo();

            transition.EntityRoles.Add(new EntityRole() { Code = "admin", Entity = "role" });

            using (Mocks.Record())
            {
                //Expect.Call(UserService.GetRoleEntity(null, null, false)).IgnoreArguments().Return(null);
            }
            using (Mocks.Playback())
            {
                Assert.That(InformativeStateMachine.CheckExecutePermission(principal, transition), Is.False);
            }
        }

        
    }
}
