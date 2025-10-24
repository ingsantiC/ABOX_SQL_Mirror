namespace Adapting.Document.Models
{
    using System;
    using System.Web.Mvc;
    using Core.Application;    
    using Core.Web.Models;

    public class DocumentStatsListViewModel : ListViewModel<StaticContentLog>
    {
        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string Entity { get; set; }

        public SelectList Entities { get; set; }
    }
}
