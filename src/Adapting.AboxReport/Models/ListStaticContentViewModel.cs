namespace Adapting.AboxReport.Models
{
    using Core.Web.Models;
    using Domain;

    public class ListStaticContentViewModel : ListViewModel<ObjectWithProperties>
    {
        public string ControllerName { get; set; }
        public string ReportCode { get; set; }
        public string Author { get; set; }
    }
}