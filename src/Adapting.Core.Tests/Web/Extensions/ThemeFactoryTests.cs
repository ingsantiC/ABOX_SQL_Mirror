namespace Adapting.Core.Tests.Web.Extensions
{
    using System;
    using Core.Web.Extensions;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class ThemeFactoryTests
    {
        public void TestThemeImages()
        {
            var mocks = new MockRepository();

            var factory = new ThemeFactory("~/" + AppDomain.CurrentDomain.BaseDirectory.Replace("\\", "/"), AppDomain.CurrentDomain.BaseDirectory);


            factory.HttpContext = new MvcContrib.TestHelper.Fakes.FakeHttpContext("/Home/Index");

            var image = factory.Image("test.gif");

            Assert.That(image, Is.EqualTo("~/" + AppDomain.CurrentDomain.BaseDirectory.Replace("\\", "/") + "/Content/Images/test.gif"));
        }       
    }
}
