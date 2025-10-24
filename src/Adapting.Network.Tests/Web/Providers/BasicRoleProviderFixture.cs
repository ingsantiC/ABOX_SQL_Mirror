namespace Adapting.Network.Tests.Web.Providers
{
    using System.Collections.Generic;
    using System.Web.Security;
    using Adapting.Core.Membership;
    using Network.Providers;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class BasicRoleProviderFixture
    {
        MockRepository mocks;
        private IUserService userService;
        private IList<User> userList;
        private BasicRoleProvider provider;

        [SetUp]
        public void Setup()
        {
            mocks = new MockRepository();
            provider = new BasicRoleProvider();

            userService = mocks.DynamicMock<IUserService>();
            provider.UserService = userService; // Inyección manual de dependencias

            // Test Data

            userList = new List<User>();

            User user1 = new User { UserName = "user1", Password = "pass1" };

            user1.Roles.Add(new Role() { Name = "role1" });
            user1.Roles.Add(new Role() { Name = "role2" });

            userList.Add(user1);
        }

        [Test]
        public void TheProviderIsRegistered()
        {
            var regProvider = Roles.Provider;

            Assert.That(regProvider, Is.TypeOf(typeof(BasicRoleProvider)));
        }

        [Test]
        public void InitializationWorksWithoutData()
        {
            provider.Initialize("BasicProvider", null);
        }

        [Test]
        public void CanGetRolesForUser()
        {
            using (mocks.Record())
            {
                SetupResult.For(userService.GetUser("user1")).Return(userList[0]);
            }

            using (mocks.Playback())
            {
                Assert.That(provider.GetRolesForUser("user1").Length, Is.EqualTo(3));
                Assert.That(provider.GetRolesForUser("user1"), Has.Member(Role.All));
                Assert.That(provider.GetRolesForUser("user1"), Has.Member("role1") );
                Assert.That(provider.GetRolesForUser("user1"), Has.Member("role2"));
            }
        }

        [Test]
        public void CanCheckRolesForUser()
        {
            using (mocks.Record())
            {
                SetupResult.For(userService.GetUser("user1")).Return(userList[0]);
            }

            using (mocks.Playback())
            {
                Assert.That(provider.IsUserInRole("user1", "role1"), Is.True);
                Assert.That(provider.IsUserInRole("user1", "roleX"), Is.False);
            }
        }
    }
}
