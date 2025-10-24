namespace Adapting.Selenium.Test
{
    using global::Selenium;

    public class SeleniumHelper
    {
        public static ISelenium StartSelenium(string browser, string url)
        {
            ISelenium selenium = new DefaultSelenium("localhost", 4444, browser, url);
            selenium.Start();
            return selenium;
        }
    }
}
