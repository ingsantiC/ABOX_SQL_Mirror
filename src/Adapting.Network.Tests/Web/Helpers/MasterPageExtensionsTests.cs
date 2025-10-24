namespace Adapting.Network.Tests.Web.Helpers
{
    using System;
    using System.Text.RegularExpressions;
    using System.Web;
    using System.Web.Mvc;
    using Adapting.Core.TestHelpers.Web;
    using Network.Web.Helpers;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class MasterPageExtensionsTests
    {
        /// <summary>
        /// No se puede probar que coge la versión que toca sin replicar el código interno,
        /// así que por lo menos se comprueba que coge algo con sentido.
        /// </summary>
        [Test]
        public void GetSomeVersionAndDateTime()
        {
            var helper = WebTestHelpers.CreateHtmlHelper(new ViewDataDictionary());

            var mocks = new MockRepository();

            var applicationState = mocks.DynamicMock<HttpApplicationStateBase>();

            helper.ViewContext.HttpContext.BackToRecord();
            SetupResult.For(helper.ViewContext.HttpContext.Application).Return(applicationState);
            helper.ViewContext.HttpContext.Replay();

            using (mocks.Record())
            {
                applicationState.Expect(c => c["version"]).Return("0.0.0.0");
                applicationState.Expect(c => c["buildDate"]).Return(DateTime.Now);
            }

            mocks.ReplayAll();

            using (mocks.Playback())
            {
                var result = helper.ShowVersion();

                var versionMatcher = new Regex(@"\d+\.\d+\.\d+\.\d+");
                //var dateMatcher = new Regex(@"\(\d{2}/\d{2}/\d{4}\)");

                Assert.IsFalse(string.IsNullOrEmpty(result));
                Assert.IsTrue(versionMatcher.IsMatch(result), "Versión no encontrada.");
                //Assert.IsTrue(dateMatcher.IsMatch(result), "Fecha no encontrada.");

                //var matches = dateMatcher.Matches(result);

                //Assert.AreEqual(1, matches.Count);

                // Esto esta mal, la última versión no tiene porque ser la del año actual
                //Assert.AreEqual(DateTime.Now.Year + ")", matches[0].Value.Split('/')[2]);
            }
        }
    }
}
