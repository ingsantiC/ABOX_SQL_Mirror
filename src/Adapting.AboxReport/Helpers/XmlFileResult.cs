namespace Adapting.AboxReport.Helpers
{
    using System.Web;
    using System.Web.Mvc;
    using Core.Web.Models;
    
    public class XmlFileResult : ActionResult
    {
        public string Xml { get; set; }

        public XmlFileResult(string xml)
        {
            Xml = xml;
        }

        public override void ExecuteResult(ControllerContext context)
        {
            HttpResponseBase response = context.HttpContext.Response;
            response.ContentType = ListFormat.Xml;
            response.Write(Xml);
        }
    }
}
