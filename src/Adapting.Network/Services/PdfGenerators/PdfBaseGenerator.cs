namespace Adapting.Network.Services.PdfGenerators
{
    using System.IO;
    using System.Web;
    using System.Web.Mvc;
    using Core.Web.ActionResults;
    using Core.Web.Models;
    using iTextSharp.text;
    using iTextSharp.text.pdf;

    public class PdfBaseGenerator : BaseResult
    {
        public Controller Controller { get; private set; }

        public byte[] PdfByteArray { get; set; }

        public PdfBaseGenerator(Controller controller)
        {
            Controller = controller;
        }

        public override void ExecuteResult(ControllerContext context)
        {
            HttpResponseBase response = context.HttpContext.Response;

            response.ContentType = ListFormat.Pdf;

            response.BinaryWrite(PdfByteArray);
        }

        public byte[] BuildPdf()
        {
            var A4 = new Rectangle(595, 842);

            var document = new Document(A4, 36, 36, 36, 36);

            var memoryStream = new MemoryStream();

            var writer = PdfWriter.GetInstance(document, memoryStream);

            document.Open();

            DrawHeader(document,writer);

            // añadimos el contenido
            DrawPdf(document);

            document.Close();

            return memoryStream.ToArray();
        }

        public virtual void DrawPdf(Document document) { }
        //ajuste por libreria nueva
        public virtual void DrawHeader(Document document, PdfWriter writer) { }
    }
}
