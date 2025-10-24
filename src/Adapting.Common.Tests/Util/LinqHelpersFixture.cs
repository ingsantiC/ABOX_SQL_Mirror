namespace Adapting.Common.Tests.Util
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Util;
    using NUnit.Framework;

    [TestFixture]
    public class LinqHelpersFixture
    {
        private IEnumerable<TestClass> collection;

        [SetUp]
        public void Init()
        {
            var list = new List<TestClass>
                           {
                               new TestClass
                                   {
                                       IntValue = 1,
                                       StringValue = "A",
                                       DateValue = DateTime.Now,
                                       InnerClass = new TestClass() {IntValue = 1, StringValue = "A"}
                                   },
                               new TestClass
                                   {
                                       IntValue = 3,
                                       StringValue = "C",
                                       DateValue = DateTime.Now.AddDays(2),
                                       InnerClass = new TestClass() {IntValue = 3, StringValue = "C"}
                                   },
                               new TestClass
                                   {
                                       IntValue = 2,
                                       StringValue = "B",
                                       DateValue = DateTime.Now.AddDays(1),
                                       InnerClass = new TestClass() {IntValue = 2, StringValue = "B"}
                                   }
                           };

            this.collection = list.AsEnumerable();
        }

        [Test]
        public void OrderBy_DefaultSorting_IsAscending()
        {
            var ordered = this.collection.OrderBy("StringValue").ToList();

            Assert.AreEqual(ordered[0].StringValue, "A");
            Assert.AreEqual(ordered[2].StringValue, "C");
        }

        [Test]
        public void SortByIntColumn()
        {
            var ordered = this.collection.OrderBy("IntValue", true).ToList();

            Assert.AreEqual(ordered[0].IntValue, 3);
            Assert.AreEqual(ordered[2].IntValue, 1);
        }

        [Test]
        public void SortByStringColumn()
        {
            var ordered = this.collection.OrderBy("StringValue", true).ToList();

            Assert.AreEqual(ordered[0].StringValue, "C");
            Assert.AreEqual(ordered[2].StringValue, "A");
        }

        [Test]
        public void SortByDateColumn()
        {
            var ordered = this.collection.OrderBy("DateValue", true).ToList();

            Assert.AreEqual(ordered[0].StringValue, "C");
            Assert.AreEqual(ordered[2].StringValue, "A");
        }

        [Test]
        public void SortByInnerClassColumnWithDotFails()
        {
            IList<TestClass> ordered = null;

            Assert.Throws<NotImplementedException>(() => ordered = this.collection.OrderBy("InnerClass.IntValue", true).ToList());
        }

        [Test]
        public void SortByInnerClassColumn()
        {
            var ordered = this.collection.OrderBy("InnerClass", true).ToList();

            Assert.AreEqual(ordered[0].StringValue, "C");
            Assert.AreEqual(ordered[2].StringValue, "A");
        }

        private class TestClass : IComparable<TestClass>, IComparable
        {
            public int IntValue { get; set; }
            public string StringValue { get; set; }
            public DateTime DateValue { get; set; }
            public TestClass InnerClass { get; set; }

            public int CompareTo(TestClass other)
            {
                if (other == null)
                {
                    return 1;
                }

                return this.StringValue.CompareTo(other.StringValue);
            }

            public int CompareTo(object obj)
            {
                return obj == null ? 1 : this.CompareTo(obj as TestClass);
            }
        }
    }
}