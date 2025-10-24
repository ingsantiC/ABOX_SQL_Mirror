namespace Adapting.AboxReport.Models
{
    using Core.Web.Models;
    using Domain;

    public class AboxReportListViewModel : ListViewModel<AboxReport>
    {
        public string Format { get; set; }
    }
}