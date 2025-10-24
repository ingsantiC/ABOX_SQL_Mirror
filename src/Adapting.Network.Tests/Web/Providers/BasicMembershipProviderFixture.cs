namespace Adapting.Network.Tests.Web.Providers
{
    using System.Collections.Generic;
    using Adapting.Common.Util;
    using Adapting.Core.Membership;
    using Adapting.Core.TestHelpers;
    using Network.Providers;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class BasicMembershipProviderFixture
    {
        private MockRepository mocks;
        private IUserService userService;

        [SetUp]
        public void Setup()
        {
            mocks = new MockRepository();

            userService = mocks.DynamicMock<IUserService>();
        }
 
        [Test]
        public void TheProviderIsRegistered()
        {
            var provider = System.Web.Security.Membership.Provider;

            Assert.That(provider, Is.InstanceOf(typeof(BasicMembershipProvider)));
        }

        [Test]
        public void InitializationWorksWithoutData()
        {
            var provider = new BasicMembershipProvider();

            provider.Initialize("BasicProvider", null);
        }

        [Test]
        public void CanValidateUser()
        {
            var provider = new BasicMembershipProvider();

            // Inyección manual del userService
            TestHelper.SetPrivateField(provider, "userService", userService);

            var salt = PasswordHelper.CreateSalt(8);

            var userList = new List<User>
                               {
                                   new User
                                       {
                                           UserName = "user1",
                                           Password = PasswordHelper.CreatePasswordHash("pass1", salt),
                                           Salt = salt
                                       }
                               };

            using (mocks.Record())
            {
                SetupResult.For(userService.GetUser("user1")).Return(userList[0]);

                SetupResult.For(userService.ValidateCredentials("user1", "pass1")).Return(true);
                SetupResult.For(userService.ValidateCredentials("user1", "pass2")).Return(false);
            }

            using (mocks.Playback())
            {
                Assert.That(provider.ValidateUser("user1", "pass1"), Is.True);
                Assert.That(provider.ValidateUser("user1", "pass2"), Is.False);
            }
        }
    }
}
