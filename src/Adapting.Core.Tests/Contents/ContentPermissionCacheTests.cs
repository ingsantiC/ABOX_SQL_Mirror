namespace Adapting.Core.Tests.Contents
{
    using System.Collections.Generic;
    using Core.Contents;
    using Core.Membership;
    using NUnit.Framework;

    [TestFixture]
    public class ContentPermissionCacheTests
    {
        [Test]
        public void New_WithString_Deserializes()
        {
            var serialized = "Role1>+View;+Edit#Role2>+View";

            var cache = new ContentPermissionCache(serialized);

            Assert.That(cache.Count == 2);
        }

        [Test]
        public void New_WithPermissionList_Converts()
        {
            var list = new List<ContentPermission>();

            list.Add(new ContentPermission {ViewPermission= true, EditPermission = true, DeletePermission = false, Role = new Role {Code = "Role1"}});


            list.Add(new ContentPermission { ViewPermission = true, EditPermission = false, DeletePermission = false, Role = new Role { Code = "Role2" } });

            var cache = new ContentPermissionCache(list);

            Assert.That(cache.Count == 2);
        }

        [Test]
        public void SerializeToString_WithPermissions_Serializes()
        {
            var cache = new ContentPermissionCache(string.Empty);

            cache.Add("Role1", new StaticPermissionInfo {View =true, Edit= true, Delete = false});
            cache.Add("Role2", new StaticPermissionInfo { View = true, Edit = false, Delete = false });
            
            var serialized = cache.SerializeToString();

            Assert.That(serialized, Is.EqualTo("Role1>+View;+Edit;-Delete#Role2>+View;-Edit;-Delete"));
        }

        [Test]
        public void SerializeToString_WithoutPermissions_SerializesEmpty()
        {
            var cache = new ContentPermissionCache(string.Empty);

            var serialized = cache.SerializeToString();

            Assert.That(serialized == string.Empty);
        }

        [Test]
        public void SerializeToString_WithNull_SerializesEmpty()
        {
            var cache = new ContentPermissionCache((IEnumerable<ContentPermission>) null);

            var serialized = cache.SerializeToString();

            Assert.That(serialized == string.Empty);
        }
    }
}
