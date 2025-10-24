namespace Adapting.Core.Tests.Membership
{
    using Core.Membership;
    using NUnit.Framework;

    [TestFixture]
    public class PermissionValueTests
    {
        [Test]
        public void Equals_WithSameActionAndEntity_IsTrue()
        {
            var pv1 = new PermissionValue("Entity", "Action");
            var pv2 = new PermissionValue("Entity", "Action");

            Assert.That(pv1.Equals(pv2));
        }

        [Test]
        public void Equals_WithSNull_IsFalse()
        {
            var pv1 = new PermissionValue("Entity", "Action");

            Assert.That(pv1.Equals(null), Is.False);
        }

        [Test]
        public void HashCode_WithSameActionAndEntity_IsSame()
        {
            var pv1 = new PermissionValue("Entity", "Action");
            var pv2 = new PermissionValue("Entity", "Action");

            Assert.That(pv1.GetHashCode(), Is.EqualTo(pv2.GetHashCode()));
        }
    }
}
