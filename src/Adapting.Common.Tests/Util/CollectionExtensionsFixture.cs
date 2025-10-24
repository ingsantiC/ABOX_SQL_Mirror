namespace Adapting.Common.Tests.Util
{
    using System.Collections.Generic;
    using Common.Util;
    using NUnit.Framework;

    [TestFixture]
    public class CollectionExtensionsFixture
    {
        [Test]
        public void ToString_WithComma_GetString()
        {
            var list = new List<string>() { "first", "second" };

            Assert.AreEqual("first,second", list.ToString(","));
        }

        [Test]
        public void ToStringList_WithList_GetsList()
        {
            var list = new List<TestClass>() {new TestClass("T1"), new TestClass("T2")};

            Assert.That(list.ToStringList(x => x.Name), Is.EqualTo("T1,T2"));
        }

        [Test]
        public void ToStringList_WithListAndCustomSeparatos_GetsList()
        {
            var list = new List<TestClass>() { new TestClass("T1"), new TestClass("T2") };

            Assert.That(list.ToStringList(x => x.Name, "||"), Is.EqualTo("T1||T2"));
        }

        private class TestClass
        {
            public TestClass(string name)
            {
                this.Name = name;
            }

            public string Name { get; set; }
        }
    }
}