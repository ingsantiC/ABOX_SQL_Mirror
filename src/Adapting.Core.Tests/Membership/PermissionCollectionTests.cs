namespace Adapting.Core.Tests.Membership
{
    using Core.Membership;
    using NUnit.Framework;

    [TestFixture]
    public class PermissionCollectionTests
    {
        [Test]
        public void Constructor_WithEmpty_IsEmpty()
        {
            var c = new PermissionCollection();

            Assert.That(c.Count, Is.EqualTo(0));
        }

        [Test]
        public void Constructor_WithList_HasList()
        {
            var c = new PermissionCollection("one,two,three,");

            Assert.That(c.Count, Is.EqualTo(3));
        }

        [Test]
        public void Constructor_WithOther_HasList()
        {
            var c = new PermissionCollection(new PermissionCollection("one,two,three"));

            Assert.That(c.Count, Is.EqualTo(3));
        }

        [Test]
        public void ToString_WithElements_SeparatesWithCommas()
        {
            var c = new PermissionCollection("one,two,three");

            Assert.That(c.ToString(), Is.EqualTo("one,two,three"));
        }

        [Test]
        public void ToString_WithEmpty_IsEmpty()
        {
            var c = new PermissionCollection();

            Assert.That(c.ToString(), Is.Empty);
        }
    }
}
