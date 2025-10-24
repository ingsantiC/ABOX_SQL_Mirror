namespace Adapting.AboxReport.Models
{
    using Core.Web.Models;
    using Domain;

    public class AboxReportTypeListViewModel : ListViewModel<AboxReportType>
    {
        public string Format { get; set; }
    }
}