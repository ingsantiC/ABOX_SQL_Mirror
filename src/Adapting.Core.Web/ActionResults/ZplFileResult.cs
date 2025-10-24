using System.Text;
using System.Web;
using System.Web.Mvc;

namespace Adapting.Core.Web.ActionResults
{
    public class ZplFileResult : ActionResult
    {
        public string Zpl { get; set; }
        public string Name { get; set; }

        public ZplFileResult(string zpl, string name)
        {
            Zpl = zpl;
            Name = name;
        }

        public override void ExecuteResult(ControllerContext context)
        {
            HttpResponseBase response = context.HttpContext.Response;
            response.ContentType = "text/zebra";
            response.AppendHeader("Content-Disposition", "attachment; filename=" + "\"" + Name + "\"");
            response.ContentEncoding = Encoding.Unicode;
            response.Charset = Encoding.Unicode.WebName;

            response.Write(Zpl);
        }
    }
}
