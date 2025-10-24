namespace Adapting.Common.Tests.Util
{
    using NUnit.Framework;
    using Common.Util;

    /// <summary>
    /// Esto lo he copiado del proyecto FluentNHibernate (ReflectionHelperTests.cs)
    /// </summary>
    [TestFixture]
    public class ReflectionHelperTests
    {
        [Test]
        public void CanGetProperty()
        {
            var property = ReflectionHelper.GetProperty<TestClass>(x => x.Name);

            Assert.That(property, Is.EqualTo(typeof(TestClass).GetProperty("Name")));
        }

        [Test]
        public void CanGetPropertyWithType()
        {
            var property = ReflectionHelper.GetProperty<TestClass, string>(x => x.Name);

            Assert.That(property, Is.EqualTo(typeof(TestClass).GetProperty("Name")));
        }

        [Test]
        public void CanGetPropertyWithConvert()
        {
            var property = ReflectionHelper.GetProperty<TestClass>(x => (object)x.Name);

            Assert.That(property, Is.EqualTo(typeof(TestClass).GetProperty("Name")));
        }

        [Test]
        public void CanGetPropertyWithTypeAndConvert()
        {
            var property = ReflectionHelper.GetProperty<TestClass, object>(x => (object)x.Name);

            Assert.That(property, Is.EqualTo(typeof(TestClass).GetProperty("Name")));
        }

        private class TestClass
        {
            public string Name { get { return "TestClass"; } }
        }
    }
}
