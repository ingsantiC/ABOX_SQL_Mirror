namespace Adapting.Network.Tests.Web.Providers
{
    using System;
    using System.Web;
    using Adapting.Core.Web.Settings;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class CookieContainerFixture
    {
        private MockRepository mocks;
        private HttpRequestBase httpRequest;
        private HttpResponseBase httpResponse;

        [SetUp]
        public void Setup()
        {
            mocks = new MockRepository();
            httpResponse = mocks.DynamicMock<HttpResponseBase>();
            httpRequest = mocks.DynamicMock<HttpRequestBase>();
        }

        [Test]
        public void SetCookieFixture()
        {
            using (mocks.Record())
            {
                SetupResult.For(httpResponse.Cookies).Return(new HttpCookieCollection());
                SetupResult.For(httpRequest.Cookies).Return(new HttpCookieCollection());
            }

            using (mocks.Playback())
            {
                var cookieContainer = new CookieContainer(httpResponse, httpRequest);
                
                cookieContainer.SetValue("string", "Test", DateTime.Now.AddDays(1));
                cookieContainer.SetValue("intArray", new[] { 4, 6, 10, 5 }, DateTime.Now.AddDays(1));
                cookieContainer.SetValue("stringArray", new[] { "test1", "test2" }, DateTime.Now.AddDays(1));
                cookieContainer.SetValue("guidArray", new[] { Guid.Empty, Guid.Empty }, DateTime.Now.AddDays(1));

                Assert.AreEqual(httpResponse.Cookies["string"].Value, "Test");
                Assert.AreEqual(httpResponse.Cookies["stringArray"].Value, "test1/test2");
                Assert.AreEqual(httpResponse.Cookies["intArray"].Value, "4/6/10/5");
                Assert.AreEqual(httpResponse.Cookies["guidArray"].Value, Guid.Empty + "/" + Guid.Empty);
            }
        }

        [Test]
        public void GetCookieValueFixture()
        {
            using (mocks.Record())
            {
                var cookieCollection = new HttpCookieCollection();

                cookieCollection.Add(new HttpCookie("string", "Test"));
                cookieCollection.Add(new HttpCookie("stringArray", "test1/test2"));
                cookieCollection.Add(new HttpCookie("intArray", "5/8/16"));
                cookieCollection.Add(new HttpCookie("guidArray", Guid.Empty + "/" + Guid.Empty));

                SetupResult.For(httpRequest.Cookies).Return(cookieCollection);
                SetupResult.For(httpResponse.Cookies).Return(new HttpCookieCollection());
            }

            using (mocks.Playback())
            {
                var cookieContainer = new CookieContainer(httpResponse, httpRequest);
                
                Assert.That(cookieContainer.GetValue("string") == "Test", Is.True);
                Assert.AreEqual(cookieContainer.GetValue<string[]>("stringArray").Length, 2);
                Assert.AreEqual(cookieContainer.GetValue<string[]>("stringArray")[0], "test1");
                Assert.AreEqual(cookieContainer.GetValue<int[]>("intArray").Length, 3);
                Assert.AreEqual(cookieContainer.GetValue<int[]>("intArray")[1], 8);
                Assert.AreEqual(cookieContainer.GetValue<Guid[]>("guidArray").Length, 2);
                Assert.AreEqual(cookieContainer.GetValue<Guid[]>("guidArray")[0], Guid.Empty);
            }
        }
    }
}
