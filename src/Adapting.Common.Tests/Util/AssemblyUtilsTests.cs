namespace Adapting.Common.Tests.Util
{
    using System;
    using Common.Util;
    using NUnit.Framework;

    [TestFixture]
    public class AssemblyUtilsTests
    {
        [Test]
        public void GetAssemblyVersion_WithAssembly_GetsVersion()
        {
            var version = AssemblyUtils.GetAssemblyVersion(this.GetType().Assembly);

            Assert.That(version, Is.Not.Empty);
        }

        [Test]
        public void GetBuildDate_WithAssembly_GetsDate()
        {
            var date = AssemblyUtils.GetBuildDate(this.GetType().Assembly);

            Assert.That(date, Is.GreaterThan(new DateTime(2010, 1, 1)));
        }
    }
}
