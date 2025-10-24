namespace Adapting.AboxReport.Helpers
{
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using Core.Web.Models;

    public class CsvFileResult : ActionResult
    {
        public string Csv { get; set; }
        public string Name { get; set; }

        public CsvFileResult(string csv, string name)
        {
            Csv = csv;
            Name = name;
        }

        public override void ExecuteResult(ControllerContext context)
        {
            HttpResponseBase response = context.HttpContext.Response;
            response.ContentType = "text/csv";
            response.AppendHeader("Content-Disposition", "attachment; filename=" + "\"" + Name + "\"");
            response.ContentEncoding = Encoding.Unicode;
            response.Charset = Encoding.Unicode.WebName;

            response.Write(Csv);
        }
    }
}
