namespace Adapting.Network.Tests.Web.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Adapting.Common.Interfaces;
    using Adapting.Core.Metadata;
    using Adapting.Core.TestHelpers.Web;
    using Common.Culture;
    using Network.Web.Helpers;
    using NUnit.Framework;
    using TestHelpers;

    [TestFixture]
    public class DropDownListExtensionsTests
    {

        [Test]
        public void TestEntityTypeTree()
        {
            var helper = WebTestHelpers.CreateHtmlHelper(new ViewDataDictionary());

            var entity1 = new EntityTypeTestClass(Guid.NewGuid(), new CultureString("es", "class1"));
            var entity2 = new EntityTypeTestClass(Guid.NewGuid(), new CultureString("es", "class1"));
            var entity3 = new EntityTypeTestClass(Guid.NewGuid(), new CultureString("es", "class1"));

            entity1.AddChildren(entity2);
            
            var list = new List<EntityTypeBase>(){entity1, entity3};

            var result = helper.TreeEntityTypeDropDownList(list, "name", entity3, string.Empty,new{Class="Inputx"});

            Assert.IsNotEmpty(result);
            Assert.IsTrue(result.ContainsTag("select"));
            Assert.IsTrue(result.ContainsTag("option", 4));
        }

        [Test]
        public void TestEmptyTree()
        {
            var helper = WebTestHelpers.CreateHtmlHelper(new ViewDataDictionary());

            var list = new List<TestClass>();

            var result = helper.TreeDropDownList(list, x => x.Id, x => x.Name, "name", string.Empty, string.Empty);

            Assert.IsEmpty(result);
        }

        [Test]
        public void TestSingleLevel()
        {
            var helper = WebTestHelpers.CreateHtmlHelper(new ViewDataDictionary());

            var list = new List<TestClass>
                           {
                               new TestClass(Guid.NewGuid(), "first"),
                               new TestClass(Guid.NewGuid(), "second")
                           };

            var result = helper.TreeDropDownList(list, x => x.Id, x => x.Name, "name", "1", "All");

            Assert.IsNotEmpty(result);
            Assert.IsTrue(result.ContainsTag("select"));
            Assert.IsTrue(result.ContainsTag("option", 3));
        }

        [Test]
        public void TestMultipleLevel()
        {
            var helper = WebTestHelpers.CreateHtmlHelper(new ViewDataDictionary());

            var sublist = new List<TestClass>
                              {
                                  new TestClass(Guid.NewGuid(), "third"),
                                  new TestClass(Guid.NewGuid(), "fourth")
                              };

            var list = new List<TestClass>
                           {
                               new TestClass(Guid.NewGuid(), "first", sublist),
                               new TestClass(Guid.NewGuid(), "second")
                           };

            var result = helper.TreeDropDownList(list, x => x.Id, x => x.Name, "name", "3", "All");

            Assert.IsNotEmpty(result);
            Assert.IsTrue(result.ContainsTag("select"));
            Assert.IsTrue(result.ContainsTag("option", 5));
        }

        private class EntityTypeTestClass :EntityTypeBase  
        {
            public EntityTypeTestClass(Guid id, CultureString name)
            {
                this.Id = id;
                this.Name = name;
                this.Children = new List<EntityTypeBase>();
            }
            
        }

        private class TestClass : IComposite<TestClass>, IEntity<Guid>
        {

            public Guid Id { get; set; }
            

            public string Name { get; set; }

            public TestClass(Guid id, string name)
            {
                this.Id = id;
                this.Name = name;
                this.Children = new List<TestClass>();
            }

            public TestClass(Guid id, string name, IList<TestClass> children)
            {
                this.Id = id;
                this.Name = name;
                this.Children = children;
            }

            public TestClass Parent { get; set; }

            //TestClass IComposite<TestClass>.Parent { get; set; }
            public IList<TestClass> Children { get; set; }
            
            public void AddChildren(TestClass item)
            {
                if (item != null)
                {
                    this.Children.Add(item);
                    item.Parent = this;
                }
            }

            public void RemoveChildren(TestClass item)
            {
                if (item != null)
                {
                    this.Children.Remove(item);
                    item.Parent = null;
                }
            }

            public DateTime DateCreated
            {
                get { throw new NotImplementedException(); }
                set { throw new NotImplementedException(); }
            }

            public DateTime DateModified
            {
                get { throw new NotImplementedException(); }
                set { throw new NotImplementedException(); }
            }
        }
    }
}
