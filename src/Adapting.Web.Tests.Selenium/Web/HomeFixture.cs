using NUnit.Framework;
namespace Adapting.Selenium.Test.Web
{
    [TestFixture]
    public class HomeFixture : BaseTest
    {
        [Test]
        public void Login()
        {
            Browser.Open("");

            Browser.Click("submit");
            Browser.WaitForPageToLoad("30000");

            Browser.Type("UserName", "super");
            Browser.Type("password", "super");
            Browser.Click("submit");

            Browser.WaitForPageToLoad("30000");
            Assert.AreEqual(BaseUrl + "Home/Index", Browser.GetLocation());
        }

        [Test]
        public void ChangeSiteViewFixture()
        {
            LogOnAsAdministrator();

            Browser.Click("link=Cambiar sitio web");
            Browser.WaitForPageToLoad("30000");

            Browser.Select("siteView", "Administración");
            Browser.WaitForPageToLoad("3000");

            Assert.AreEqual("Administración", Browser.GetSelectedValue("siteView"));
        }
    }
}
