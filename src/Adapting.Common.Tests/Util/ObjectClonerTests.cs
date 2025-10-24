namespace Adapting.Common.Tests.Util
{
    using System;
    using Common.Util;
    using NUnit.Framework;

    [TestFixture]
    public class ObjectClonerTests
    {
        [Test]
        [ExpectedException(typeof(ArgumentException))]
        public void Clone_NonSerializableObject_ThrowsException()
        {
           ObjectCloner.Clone(new NonSerializable() {Name = "Test"});
        }

        [Test]
        public void Clone_Null_ReturnsNull()
        {
            Serializable copy = ObjectCloner.Clone<Serializable>(null);
            Assert.That(copy, Is.Null);
        }

        [Test]
        public void Clone_WithSerializable_CreatesCopy()
        {
            Serializable original = new Serializable() {Name = "Test", Code = "TestCode"};
            Serializable copy = ObjectCloner.Clone(original);
            Assert.That(copy.Name, Is.EqualTo(original.Name));
            Assert.That(copy.Code, Is.Null.Or.Empty);
        }

        private class NonSerializable
        {
            public string Name { get; set; }
        }

        [Serializable]
        private class Serializable
        {
            public string Name { get; set; }
            
            [NonSerialized]
            private string code;

            public string Code
            {
                get { return this.code; }
                set { this.code = value; }
            }
        }
    }
}
