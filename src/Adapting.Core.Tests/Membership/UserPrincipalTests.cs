namespace Adapting.Core.Tests.Membership
{
    using System;
    using System.Collections.Generic;
    using Core.Membership;
    using NUnit.Framework;

    [TestFixture]
    public class UserPrincipalTests
    {
        [Test]
        public void Constructor_WithUser_SetsIdentity()
        {
            var user = new User() {UserName = "test"};

            var principal = new UserPrincipal(user);

            Assert.That(principal.Identity.Name, Is.EqualTo(user.UserName));
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Constructor_WithNull_ThrowsException()
        {
            var principal = new UserPrincipal(null);
        }

        [Test]
        public void IsInRoles_WithUserAndRoles_IsTrue()
        {
            var user = new User() { UserName = "test", Roles = new List<Role>() { new Role() { Code = "role" } } };

            var principal = new UserPrincipal(user);

            Assert.That(principal.IsInRole("role"));
            Assert.That(!principal.IsInRole("role2"));
        }
    }
}
