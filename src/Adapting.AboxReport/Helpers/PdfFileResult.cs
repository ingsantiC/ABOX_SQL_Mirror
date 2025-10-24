namespace Adapting.AboxReport.Helpers
{
    using System.Web;
    using System.Web.Mvc;
    using Core.Web.Models;

    public class PdfFileResult : ActionResult
    {
        public byte[] Pdf { get; set; }

        public PdfFileResult(byte[] pdf)
        {
            Pdf = pdf;
        }

        public override void ExecuteResult(ControllerContext context)
        {
            HttpResponseBase response = context.HttpContext.Response;
            response.ContentType = "application/pdf";
            response.BinaryWrite(Pdf);
        }
    }
}