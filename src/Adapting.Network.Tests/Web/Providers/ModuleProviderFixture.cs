namespace Adapting.Network.Tests.Web.Providers
{
    using System.Collections.Generic;
    using System.Linq;
    using Adapting.Common.Interfaces;
    using Adapting.Core.Web.Providers;
    using Network.Providers;
    using Network.Services;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class ModuleProviderFixture
    {
        private IModuleProvider provider;

        [SetUp]
        public void Setup()
        {
            var mocks = new MockRepository();

            var applicationService = mocks.DynamicMock<IApplicationService>();

            SetupResult.For(applicationService.GetModules()).Return(new List<IModule>() { new NetworkModule() });

            applicationService.Replay();

            provider = new ModuleProvider(applicationService);
        }

        [Test]
        public void ControllersHaveActionsAndPermissionsTest()
        {
            Assert.That(provider.Controllers.Count, Is.GreaterThan(20));

            var controllersInfo = provider.FindControllersByEntityName("Metadata");

            foreach (var controllerInfo in controllersInfo)
            {                
                Assert.That(controllerInfo.Permissions.Count, Is.GreaterThan(0));
            }
        }

        [Test]
        public void UserControllerHasVisibleActionsTest()
        {
            Assert.That(provider.Controllers.Count, Is.GreaterThan(0));

            var isVisible = false;

            foreach (var info in provider.Controllers)
            {                
                if (info.EntityName == "User")
                {
                    foreach (var action in info.Actions)
                    {
                        if (action.IsVisible)
                        {
                            isVisible = true;
                            break;
                        }
                    }
                }
            }

            Assert.IsTrue(isVisible);
        }

        [Test]
        public void GetActionTest()
        {
            var info = provider.Controllers[0];
            
            Assert.That(info.GetAction(info.Actions[0].Name), Is.EqualTo(info.Actions[0]));
            Assert.That(info.GetAction(info.Actions[0].Name + "X"), Is.Null);
        }

        [Test]
        public void GetVisibleActionsTest()
        {
            var info = provider.Controllers[0];

            Assert.That(info.GetVisibleActions().Count(), Is.LessThanOrEqualTo(info.Actions.Count));

            foreach (var actionInfo in info.GetVisibleActions())
            {
                Assert.That(actionInfo.IsVisible);
                Assert.That(info.Actions.Contains(actionInfo));
            }
        }

        [Test]
        public void GetPermissionsTest()
        {
            var info = provider.Controllers[0];

            var permissions = info.GetPermissions();

            Assert.That(permissions.Count(), Is.GreaterThanOrEqualTo(1));            

            var found = false;
            foreach (var p in permissions)
            {
                if (p.Entity == "AccessLog" && p.Action == "View")
                {
                    found = true;
                    break;
                }
            }

            Assert.IsTrue(found);

            var permissions2 = info.GetPermissions();

            Assert.That(permissions2, Is.EqualTo(permissions));
        }

        [Test]
        public void CanGetControllerTest()
        {
            var info = provider.Controllers[0];

            Assert.That(provider.GetController(info.Name), Is.EqualTo(info));
        }
    }
}
