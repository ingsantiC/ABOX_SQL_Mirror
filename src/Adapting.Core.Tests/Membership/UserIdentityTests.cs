namespace Adapting.Core.Tests.Membership
{
    using System;
    using Core.Membership;
    using NUnit.Framework;

    [TestFixture]
    public class UserIdentityTests
    {
        [Test]
        public void Constructor_WithUser_SetsProperties()
        {
            var user = new User() {UserName = "user"};

            var identity = new UserIdentity(user);

            Assert.That(identity.Name, Is.EqualTo(user.UserName));
            Assert.That(identity.AuthenticationType, Is.EqualTo("Forms"));
            Assert.That(identity.IsAuthenticated, Is.True);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Constructor_WithNull_ThrowsException()
        {
            var identity = new UserIdentity(null);
        }
    }
}
