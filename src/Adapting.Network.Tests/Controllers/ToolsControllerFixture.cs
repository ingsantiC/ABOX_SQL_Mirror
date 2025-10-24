namespace Adapting.Network.Tests.Controllers
{
    using System;
    using System.Collections.Generic;
    using Common.Data;
    using Adapting.Core.Membership;
    using Castle.MicroKernel.Registration;
    using Network.Web.Controllers;
    using NUnit.Framework;
    using Rhino.Mocks;

    public class ToolsControllerFixture : NetworkBaseControllerFixture
    {
        private ToolsController controller;
        private IRepository<User> userRepository;
        private IRepository<Role> roleRepository;
        private IRepository<Organization> organizationRepository;
        private IRepository<UserGroup> userGroupRepository;

        [SetUp]
        public void SetupFixture()
        {
            // Repositories
            userRepository = Mocks.DynamicMock<IRepository<User>>();
            roleRepository = Mocks.DynamicMock<IRepository<Role>>();
            organizationRepository = Mocks.DynamicMock<IRepository<Organization>>();
            userGroupRepository = Mocks.DynamicMock<IRepository<UserGroup>>();

            Container.Kernel.Register(Component.For<IRepository<User>>().Instance(userRepository));
            Container.Kernel.Register(Component.For<IRepository<Role>>().Instance(roleRepository));
            Container.Kernel.Register(Component.For<IRepository<Organization>>().Instance(organizationRepository));
            Container.Kernel.Register(Component.For<IRepository<UserGroup>>().Instance(userGroupRepository));

            Container.Register(Component.For<ToolsController>());

            controller = Container.Resolve<ToolsController>();

            Builder.InitializeController(controller);
        }

        [Test]
        public void CanRebuildIndexes()
        {
            using (Mocks.Record())
            {
                SearchServiceMock.Expect(x => x.RebuildIndexes()).IgnoreArguments().Return(new Dictionary<Type, int>());
            }

            using (Mocks.Playback())
            {
                var result = controller.RebuildIndexes();

                Assert.IsNotNull(result);
            }
        }
    }
}

