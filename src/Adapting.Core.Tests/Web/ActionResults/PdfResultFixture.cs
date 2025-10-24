namespace Adapting.Core.Tests.Web.ActionResults
{
    using System.Collections.Generic;
    using System.IO;
    using Core.Web.ActionResults;
    using iTextSharp.text.pdf;
    using NUnit.Framework;

    [TestFixture]
    public class PdfResultFixture : BaseResultFixture
    {
        private Dictionary<string, string> properties;

        private Dictionary<string, string> metadataProperties;

        [Test]
        public void CanInitializePdfResutlObject()
        {
            this.properties = new Dictionary<string, string>() {{"Email", "Email"}, {"Password", "Password"}};

            var pdf = new PdfResult(users, "Title", this.properties);

            Assert.IsNotNull(pdf);
        }

        [Test]
        public void CanExecuteResultWithAControllerContext()
        {
            this.properties = new Dictionary<string, string>() { { "Email", "Email" }, { "Password", "Password" } };

            var xmlObject = new PdfResult(users, "Title", this.properties);

            xmlObject.ExecuteResult(controller.ControllerContext);
        }

        [Test]
        public void CanExportUserListToPdf()
        {
            this.properties = new Dictionary<string, string>() { { "Email", "Email" }, { "Password", "Password" }, {"UserName", "Nombre"}, {"DateCreated", "Fecha alta"}, {"Roles", "Roles"} };

            this.metadataProperties = new Dictionary<string, string>() { {"añoNacimiento", "Año nacimiento"}, {"profesión", "Profesión"}, {"hobbies", "Hobbies"} };

            var pdfObject = new PdfResult(users, "Users list", this.properties, this.metadataProperties);

            var pdfStream = pdfObject.BuildPdf();

            Assert.IsNotNull(pdfStream);

            var reader = new PdfReader(pdfStream);

            Assert.AreEqual(1, reader.NumberOfPages);       

            var fileStream = new FileStream("pdfTest.pdf", FileMode.Create);
            fileStream.Write(pdfStream, 0, pdfStream.Length);
            fileStream.Flush();
            fileStream.Close();    
        }   
    }
}