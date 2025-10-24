namespace Adapting.Common.Tests.Messaging
{
    using System.Collections.Generic;
    using System.IO;
    using Common.Messaging;
    using NUnit.Framework;

    [TestFixture]
    public class TemplateEngineTests
    {
        [Test]
        public void GeneratePdf()
        {
            var htmlPath = "TestItems\\testForm.html";
            var pdfPath = "TestItems\\testForm.pdf";

            var engine = TemplateEngineFactory.GetTemplateEngine("html", "pdf");

            engine.ApplyTemplate(htmlPath, pdfPath, new List<TemplateFieldValue>());

            Assert.That(File.Exists(pdfPath), Is.True);
            Assert.That(File.ReadAllBytes(pdfPath).Length, Is.GreaterThan(0));
        }

        [Test]
        public void GenerateDoc()
        {
            var docPath = "TestItems\\testForm.docx";
            var outputPath = "TestItems\\testForm2.docx";
            var fieldValues = new List<TemplateFieldValue>
                                  {
                                      new TemplateFieldValue("Text", "Cliente", "Jaime Sánchez"),
                                      new TemplateFieldValue("Text", "Dirección", "C/Colón nº21")
                                  };

            var engine = TemplateEngineFactory.GetTemplateEngine("docx");

            engine.ApplyTemplate(docPath, outputPath, fieldValues);

            Assert.That(File.Exists(outputPath), Is.True);
            Assert.That(File.ReadAllBytes(outputPath).Length, Is.GreaterThan(0));
        }

        [Test]
        public void GenerateXls()
        {
            var pathXlsx = "TestItems\\testForm.xlsx";
            var outputPath = "TestItems\\testForm2.xlsx";

            var fieldValues = new List<TemplateFieldValue>
                                  {
                                      new TemplateFieldValue(TemplateFieldType.Text, "Cliente", "Jaime Sánchez"),
                                      new TemplateFieldValue(TemplateFieldType.Text, "Dirección", "C/Colón nº21"),
                                      new TemplateFieldValue(TemplateFieldType.Decimal, "Precio", "25.56"),
                                      new TemplateFieldValue(TemplateFieldType.Int, "Cantidad", "3")
                                  };

            var engine = TemplateEngineFactory.GetTemplateEngine("xlsx");

            engine.ApplyTemplate(pathXlsx, outputPath, fieldValues);

            Assert.That(File.Exists(outputPath), Is.True);
            Assert.That(File.ReadAllBytes(outputPath).Length, Is.GreaterThan(0));
        }
    }
}
