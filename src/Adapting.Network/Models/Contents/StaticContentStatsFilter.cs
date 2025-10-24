namespace Adapting.Network.Models.Contents
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;
    using Core.Application;

    public class StaticContentStatsFilter : IViewFilter<StaticContentLog>
    {
        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string Entity { get; set; }

        public void Validate()
        {
            
        }

        public IEnumerable<StaticContentLog> Apply(IEnumerable<StaticContentLog> collection)
        {
            if (StartDate != null)
            {
                collection = collection.Where(x => x.Date >= StartDate);
            }

            if (EndDate != null)
            {
                collection = collection.Where(x => x.Date <= EndDate);
            }

            return collection;
        }

        public bool IsActive
        {
            get { return !(StartDate == null && EndDate == null); }
        }

        public int PageSize { get; set; }        
    }
}
