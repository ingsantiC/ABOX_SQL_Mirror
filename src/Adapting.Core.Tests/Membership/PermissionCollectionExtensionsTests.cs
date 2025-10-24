namespace Adapting.Core.Tests.Membership
{
    using Core.Membership;
    using NUnit.Framework;

    [TestFixture]
    public class PermissionCollectionExtensionsTests
    {
        private PermissionCollection pc1;
        private PermissionCollection pc2;

        [SetUp]
        public void Init()
        {
            pc1 = new PermissionCollection("one,two,three");
            pc2 = new PermissionCollection("two,three,four");

            pc2["three"] = new PermissionInfo(false);
        }

        [Test]
        public void IntersectWith_TwoCollections_CreatesNew()
        {
            var pc = pc1.IntersectWith(pc2);

            Assert.That(pc["three"].Allow, Is.True);
            Assert.That(pc.ToString(), Is.EqualTo("one,two,three,four"));
        }

        [Test]
        public void IntersectWith_TwoCollectionsWithLowerLevel_CreatesNew()
        {
            foreach (var p in pc1)
            {
                p.Value.Level += 1;
            }

            var pc = pc1.IntersectWith(pc2);

            Assert.That(pc["three"].Allow, Is.False);
            Assert.That(pc.ToString(), Is.EqualTo("one,two,three,four"));
        }

        [Test]
        public void RemoveNegative_WhenAreNegative_RemovesElements()
        {
            var pc = pc2.RemoveNegative();

            Assert.That(pc.Count, Is.EqualTo(2));
        }

        [Test]
        public void AddPermissions_TwoPermisssions_Adds()
        {
            var pc =
                pc2.AddPermissions(new[]
                                       {
                                           new Permission() {Action = "edit", Entity = "five", Allow = true},
                                           new Permission() {Action = "edit", Entity = "six", Allow = true}
                                       });

            Assert.That(pc.Count, Is.EqualTo(5));
            Assert.That(pc["five_edit"].Allow, Is.True);
        }
    }
}
