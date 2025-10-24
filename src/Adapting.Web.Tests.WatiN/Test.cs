namespace Adapting.Web.Tests.WatiN
{
    using System;
    using System.Linq;
    using global::WatiN.Core;
    using global::WatiN.Core.Exceptions;
    using Helpers;
    using NUnit.Framework;

    [TestFixture]
    public class Test
    {
        private const string BaseUrl = "http://jupiter/ecm";

        [Test]
        public void Login_WithAdmin_LogsIn()
        {
            using (var d = new WatinDriver(new IE(), BaseUrl))
            {
                d.ScreenCaptureOnFailure(
                    () =>
                        {
                            d.Navigate("/Login");

                            d.SetValue("UserName", "admin");
                            d.SetValue("password", "admin");

                            d.ClickButton("submit");
                        }
                    );

                Assert.That(d.Url, Is.EqualTo("/Home/Index"));
            }
        }

        [Test]
        public void CoreMenu_AllLinks_Work()
        {
            var b = new IE(BaseUrl);

            using (var d = new WatinDriver(b, BaseUrl))
            {
                //d.ScreenCaptureOnFailure(
                //    () =>
                //        {
                            d.Navigate("/Login");

                            d.SetValue("UserName", "admin");
                            d.SetValue("password", "admin");

                            d.ClickButton("submit");
                        //});

                            d.Navigate("/Core?menuCode=Core");

                //d.ScreenCaptureOnFailure(
                //    () =>
                //        {
                            var urls = (from u in b.Div("Cmenu").Links select u.Url).ToList();

                            foreach (var url in urls)
                            {
                                if (!url.Contains("Logout") && !url.StartsWith("javascript") && !url.StartsWith("#"))
                                {
                                    b.GoTo(url);

                                    Assert.That(!b.Html.Contains("Server Error"));
                                }
                            }
                        //});
            }
        }

        [Test]
        public void DocumentMenu_AllLinks_Work()
        {
            var b = new IE(BaseUrl);

            using (var d = new WatinDriver(b, BaseUrl))
            {
                //d.ScreenCaptureOnFailure(
                //    () =>
                //        {
                d.Navigate("/Login");

                d.SetValue("UserName", "admin");
                d.SetValue("password", "admin");

                d.ClickButton("submit");
                //});

                d.Navigate("/Document?menuCode=Document");

                d.ScreenCaptureOnFailure(
                    () =>
                        {
                            var urls = (from u in b.Div("Cmenu").Links select u.Url).ToList();

                            foreach (var url in urls)
                            {
                                if (!url.Contains("Logout") && !url.StartsWith("javascript") && !url.StartsWith("#"))
                                {
                                    b.GoTo(url);

                                    if (b.ContainsText("Server Error") || b.ContainsText("Error de servidor"))
                                    {
                                        throw new System.Web.HttpException(500, "Error en el servidor");
                                    }
                                }
                            }
                        });
            }
        }
    }
}
