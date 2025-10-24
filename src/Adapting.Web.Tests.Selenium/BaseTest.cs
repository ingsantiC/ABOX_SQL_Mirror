namespace Adapting.Selenium.Test
{
    using System.Text;
    using global::Selenium;
    using NUnit.Framework;

    [TestFixture]
    public abstract class BaseTest
    {
        protected const string BaseUrl = "http://localhost/ecm/";
        protected ISelenium Browser { get; private set; }
        protected StringBuilder Errors { get; private set; }

        [SetUp]
        public void Init()
        {
            this.Browser = new DefaultSelenium("localhost", 4444, "*firefox", BaseUrl);
            this.Browser.Start();
            this.Errors = new StringBuilder();
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                this.Browser.Stop();
            }
            catch
            {
                // No hace nada, no importa demasiado si falla
            }

            Assert.That(this.Errors.ToString(), Is.Empty);
        }

        //[Test]
        //public void InitApplication()
        //{
        //    this.Browser.Open("/Index");

        //    Assert.AreEqual("[Core, ] :: abox", this.Browser.GetTitle());
        //}

        public void LogOnAsAdministrator()
        {
            this.Browser.Open("/Home/Index");

            //HasServerErrorOcurred();

            this.Browser.Type("username", "super");
            this.Browser.Type("password", "super");
            this.Browser.Click("submit");

            this.Browser.WaitForPageToLoad("30000");
        }

        public void HasServerErrorOcurred()
        {
            if (this.Browser.GetTitle() == "Error en tiempo de ejecución")
            {
                this.Errors.AppendLine(this.Browser.GetText("//html/body/font"));
            }
        }

        public void ValidateLocation(string location)
        {
            Assert.AreEqual(this.Browser.GetText("//div[@id='Crastrodemigas']"),
                            location,
                            string.Format(
                                "No se encuentra en la ubicación deseada. La ubicación actual es {0} y la ubicación deseada es {1}.",
                                this.Browser.GetText("//div[@id='Crastrodemigas']"), location));

        }
    }
}
