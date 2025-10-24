namespace Adapting.Core.Tests.Application
{
    using System;
    using System.Collections.Generic;
    using Common.Interfaces;
    using Core.Application;
    using NUnit.Framework;

    [TestFixture]
    public class ModuleTests
    {
        private TestModule module;

        [SetUp]
        public void Init()
        {
            this.module = new TestModule();
        }

        [Test]
        public void GetName_ReturnsName()
        {
            Assert.That(module.Name, Is.EqualTo("Test"));
        }

        [Test]
        public void GetAssemblyName_ReturnsAssemblyName()
        {
            Assert.That(module.AssemblyName, Is.EqualTo("Adapting.Core.Tests"));
        }


        private class TestModule : Module
        {
            public override void Init()
            {
            }
        }
    }
}
