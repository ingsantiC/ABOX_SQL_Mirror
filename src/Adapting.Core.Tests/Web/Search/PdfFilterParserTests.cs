namespace Adapting.Core.Tests.Web.Search
{
    using System;
    using System.IO;
    using Core.Web.Search;
    using NUnit.Framework;

    [TestFixture]
    public class PdfFilterParserTests
    {
        [SetUp]
        public void Setup()
        {
            if (!Directory.Exists("TestPdfs"))
            {
                Directory.CreateDirectory("TestPdfs");
            }
        }

        [Test]
        public void ExtractText_WithEmptyPdf_ReturnsEmptyString()
        {
            var parser = new PdfFilterParser(@"TestPdfs\Empty.pdf");

            var output = new MemoryStream();

            Assert.IsTrue(parser.ExtractText(output));

            output.Flush();
            output.Position = 0;

            var result = new StreamReader(output).ReadToEnd();

            Assert.That(result, Is.EqualTo(string.Empty));
        }

        [Test]
        public void ExtractText_WithSimplePdf_ReturnsExpectedString()
        {
            var parser = new PdfFilterParser(@"TestPdfs\Simple.pdf");

            var output = new MemoryStream();

            Assert.IsTrue(parser.ExtractText(output));

            output.Flush();
            output.Position = 0;

            var result = new StreamReader(output).ReadToEnd();

            Assert.That(result, Is.EqualTo("Prueba de PDF simple "));
        }

        [Test]
        public void ExtractMetadats_WithSimplePdf_ReturnsExpected()
        {
            var parser = new PdfFilterParser(@"TestPdfs\Simple.pdf");

            Assert.That(parser.GetAuthor(), Is.EqualTo("Marc Climent"));
            //Assert.That(parser.GetCreationDate(), Is.EqualTo(new DateTime(2010, 01, 29, 12, 59, 13)));
            //Assert.That(parser.GetModificationDate(), Is.EqualTo(new DateTime(2010, 03, 24, 18, 09, 38)));
            Assert.That(parser.GetCreator(), Is.EqualTo("Microsoft® Office Word 2007"));
            Assert.That(parser.GetProducer(), Is.EqualTo("Microsoft® Office Word 2007"));
            Assert.That(parser.GetKeywords(), Is.EqualTo("prueba, pdf, abox"));
            Assert.That(parser.GetTitle(), Is.EqualTo("Titulo de prueba"));
            Assert.That(parser.GetSubject(), Is.EqualTo("Documento pdf"));
        }
    }
}
