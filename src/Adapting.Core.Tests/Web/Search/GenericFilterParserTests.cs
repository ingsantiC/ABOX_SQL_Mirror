namespace Adapting.Core.Tests.Web.Search
{
    using System.IO;
    using Core.Web.Search;
    using NUnit.Framework;

    [TestFixture]
    public class GenericFilterParserTests
    {
        [Test]
        public void ExtractText_WithSimpleDoc_ReturnsExpectedString()
        {
            var parser = new GenericFilterParser(@"TestPdfs\Simple.doc");

            var output = new MemoryStream();

            Assert.IsTrue(parser.ExtractText(output));

            output.Flush();
            output.Position = 0;

            var result = new StreamReader(output).ReadToEnd();

            Assert.That(result, Is.EqualTo("Prueba de documento Word 2003\r\n"));
        }

        [Test]
        [Ignore("Ignorado temporalmente. Consultar el 09/03/11 con Marc.Por algun motivo no detecta el filtro para este documento. Pendiente de arreglar para mi próximo commit ya que es por alguna configuración mia local (Carlos)")]
        public void ExtractText_WithSimpleDocx_ReturnsExpectedString()
        {
            var parser = new GenericFilterParser(@"TestPdfs\Simple.docx");

            var output = new MemoryStream();

            Assert.IsTrue(parser.ExtractText(output));

            output.Flush();
            output.Position = 0;

            var result = new StreamReader(output).ReadToEnd();

            Assert.That(result, Is.EqualTo("Prueba de documento Word 2007"));
        }
    }
}
