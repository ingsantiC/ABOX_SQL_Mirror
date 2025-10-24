namespace Adapting.Document.Tests.Helpers
{
    using System.Web.Mvc;
    using Core.Contents;
    using Core.TestHelpers.Web;
    using Document.Services;
    using Document.Helpers;
    using Network.Helpers.Parsers;
    using NUnit.Framework;
    using TestServices;

    [TestFixture]
    public class SmartBrowserFixture
    {
        private IDocumentService documentService;
        private HtmlHelper helper;

        [SetUp]
        public void Setup()
        {
            this.documentService = new TestDocumentService();
            helper = WebTestHelpers.CreateHtmlHelper(new ViewDataDictionary());
        }


        [Test]
        [Ignore("No está registrado el FolderService. Mejorar.")]
        public void CreateBrowser()
        {
            // TODO :: Registrar folderService en un mock
            var expectString = string.Format("<ul class=\"menulist\" id=\"smartBrowser\"><li class=\"\"><a href=\"\">Finanzas</a><a href=\"#\" class=\"despliega\"></a><ul><li><b><a href=\"\">Contabilidad</a></b></li><li><a href=\"\">Empleados</a></li><li><a href=\"\">Administraci&#243;n</a></li></ul></li><li class=\"\"><a href=\"\">Contabilidad</a><a href=\"#\" class=\"despliega\"></a><ul><li><b><a href=\"\">Facturaci&#243;n</a></b></li></ul></li><li class=\"\"><a href=\"\">Facturaci&#243;n</a><a href=\"#\" class=\"despliega\"></a><ul><li><a href=\"\">A&#241;o 2008</a></li><li><b><a href=\"\">A&#241;o 2009</a></b></li></ul></li><li class=\"liactivo\"><a href=\"\">A&#241;o 2009</a><a href=\"#\" class=\"despliega\"></a><ul><li><a href=\"\">Primer semestre</a></li><li><a href=\"\">{0}</a></li></ul></li></ul>", new StringParser().Parse("Segundo semestre", 15));
            var folder = documentService.GetFolder("1.1.1.2");

            var result = helper.SmartBrowser("smartBrowser", (INode) folder, false,false);

            Assert.AreEqual(result.ToString(), expectString);
        }

    }
}
