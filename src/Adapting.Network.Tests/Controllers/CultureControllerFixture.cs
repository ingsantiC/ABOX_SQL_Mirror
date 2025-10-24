namespace Adapting.Network.Tests.Controllers
{
    using System.Globalization;
    using System.Threading;
    using Adapting.Network.Web.Controllers;
    using NUnit.Framework;

    [TestFixture]
    public class CultureControllerFixture : NetworkBaseControllerFixture
    {
        [SetUp]
        public void SetupFixture()
        {
            Thread.CurrentThread.CurrentUICulture=new CultureInfo("es-ES");
        }

        [Test]
        public void SwitchCultureTest()
        {
            this.Form["CultureDropDown"] = "en-US";
            var selectedCulture = new CultureInfo("en-US");

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var controller = new CultureController();
                Builder.InitializeController(controller);

                controller.SwitchCulture(this.Form);
                Assert.AreEqual(Thread.CurrentThread.CurrentUICulture, selectedCulture, "No se ha cambiado la cultura");
            }
        }

        [Test]
        public void SwitchCultureWithoutparameter()
        {
            var previousCulture = Thread.CurrentThread.CurrentUICulture;

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var controller = new CultureController();
                Builder.InitializeController(controller);

                controller.SwitchCulture(this.Form);
                Assert.AreEqual(Thread.CurrentThread.CurrentUICulture, previousCulture);
            }
        }

        [Test]
        public void SwitchCultureWithIncorrectParameter()
        {
            var previousCulture = Thread.CurrentThread.CurrentUICulture;

            this.Form["CultureDropDown"] = "rh";

            using (Mocks.Record())
            {
            }

            using (Mocks.Playback())
            {
                var controller = new CultureController();
                Builder.InitializeController(controller);

                controller.SwitchCulture(this.Form);
                Assert.AreEqual(Thread.CurrentThread.CurrentUICulture, previousCulture);
            }
        }
    }
}
