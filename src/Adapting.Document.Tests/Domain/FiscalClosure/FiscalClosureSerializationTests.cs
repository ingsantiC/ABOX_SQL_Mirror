namespace Adapting.Document.Tests.Domain.FiscalClosure
{
    using System;
    using System.IO;
    using System.Text;
    using System.Xml;
    using System.Xml.Serialization;
    using NUnit.Framework;
    using Document.Domain.FiscalClosure;

    [TestFixture]
    public class FiscalClosureSerializationTests
    {
        private FiscalClosure closure;
        private FiscalData fiscalData1;
        private Invoice invoice1;

        [SetUp]
        public void Setup()
        {
            CreateTestData();
        }

        [Test]
        public void Serialize_WithEmptyStructure_CreatesDocument()
        {
            var result = SerializeToFile(closure, "closure_empty.xml");

            Assert.That(result, Is.Not.Empty);
        }

        [Test]
        public void Serialize_WithHeaderData_CreatesDocument()
        {
            closure.Info = new FiscalClosureInfo
                               {
                                   Certificate = "cert",
                                   ClosureDate = DateTime.Now,
                                   Folders = new[] {"Folder1", "Folder2"},
                                   PeriodStart = new DateTime(2010, 1, 1),
                                   PeriodEnd = new DateTime(2010, 3, 31)
                               };

            var result = SerializeToFile(closure, "closure_header.xml");

            Assert.That(result, Is.Not.Empty);
            Assert.That(result.Contains(string.Format("<certificado>{0}</certificado>", closure.Info.Certificate)));
            Assert.That(result.Contains(string.Format("<fechaCierre>{0}</fechaCierre>", XmlConvert.ToString(closure.Info.ClosureDate, XmlDateTimeSerializationMode.Local))));
            Assert.That(result.Contains("<carpetas>"));
            Assert.That(result.Contains(string.Format("<carpeta>{0}</carpeta>", closure.Info.Folders[0])));
            Assert.That(result.Contains(string.Format("<carpeta>{0}</carpeta>", closure.Info.Folders[1])));
            Assert.That(result.Contains(string.Format("<fechaInicio>{0}</fechaInicio>", closure.Info.PeriodStart.ToString("s"))));
            Assert.That(result.Contains(string.Format("<fechaFin>{0}</fechaFin>", closure.Info.PeriodEnd.ToString("s"))));
        }

        [Test]
        public void Serialize_WithInvoices_CreatesDocument()
        {
            var result = SerializeToFile(closure, "closure_invoice.xml");

            Assert.That(result, Is.Not.Empty);
            Assert.That(result.Contains("<facturas>"));
            Assert.That(result.Contains("<factura "));
            Assert.That(result.Contains(string.Format("titulo=\"{0}\"", closure.Invoices[0].Title)));
            // TODO :: Más tests para probar otras cosas
        }

        private static string SerializeToFile<T>(T target, string fileName)
        {
            var serializer = new XmlSerializer(typeof(T));

            var sb = new StringBuilder();
            var file = new FileStream(fileName, FileMode.Create);
            
            
            var writerToString = XmlWriter.Create(sb);
            var writerToFile = XmlWriter.Create(file, new XmlWriterSettings {Indent = true});

            serializer.Serialize(writerToString, target);
            serializer.Serialize(writerToFile, target);

            file.Close();

            return sb.ToString();
        }

        private void CreateTestData()
        {
            closure = new FiscalClosure();

            fiscalData1 = new FiscalData
            {
                CuotaTributaria = 36.40m,
                ExpeditionDate = new DateTime(2010, 1, 20),
                InvoiceNumber = "JSS003/043",
                IssueDate = new DateTime(2010, 1, 21),
                IssuerAddress = "C Charles Darwin, 20, 46980, Paterna, Valencia",
                IssuerId = "B12345678",
                IssuerName = "Adapting, S.L.",
                OperationDescription = "Servicios de alojamiento",
                ReceiverAddress = "C Rue del Percebe, 13, 08080",
                ReceiverId = "X12345678",
                ReceiverName = "Empresa Fantasma, S.L.",
                TaxBase = 40m,
                TipoImpositivo = "Iva16"
            };

            invoice1 = new Invoice
            {
                Code = "F00001",
                Description = "Factura de ventas",
                DocumentId = Guid.NewGuid().ToString(),
                FiscalData = fiscalData1,
                Hash = "b23233f233eee3222aa386492",
                Link = "http://ecm.adapting.net/Documents/View/JSS003%0D043",
                Title = "Factura de ventas 43"
            };

            closure.Invoices = new[] { invoice1 };
        }
    }
}
