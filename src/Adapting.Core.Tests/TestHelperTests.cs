namespace Adapting.Core.Tests
{
    using System;
    using Core.TestHelpers;
    using NUnit.Framework;

    [TestFixture]
    public class TestHelperTests
    {
        [Test]
        public void SetPrivateField_WithPrivateField_SetsValue()
        {
            var c = new TestClass();

            TestHelper.SetPrivateField(c, "property", "Value");

            Assert.That(c.Property, Is.EqualTo("Value"));
        }

        [Test]
        [ExpectedException(typeof(InvalidOperationException))]
        public void SetPrivateField_WithPublicField_DoesNothing()
        {
            var c = new TestClass();

            TestHelper.SetPrivateField(c, "PublicValue", "Value");
        }

        [Test]
        [ExpectedException(typeof(InvalidOperationException))]
        public void SetPrivateField_WithUnexistingField_DoesNothing()
        {
            var c = new TestClass();

            TestHelper.SetPrivateField(c, "X", "Value");
        }

        private class TestClass
        {
            private string property;
            public string PublicValue;

            public TestClass()
            {
                this.property = "Empty";
                this.PublicValue = "Empty";
            }

            public string Property
            {
                get { return this.property; }
            }
        }
    }
}
