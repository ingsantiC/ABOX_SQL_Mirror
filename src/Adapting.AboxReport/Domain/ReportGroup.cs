namespace Adapting.AboxReport.Domain
{
    using System;
    using System.Collections.Generic;

    public class ReportGroup : IReportCommon
    {
        public string GroupName { get; set; }
        public List<ObjectWithProperties> Elements { get; set; }

        public ReportGroup()
        {
            Elements = new List<ObjectWithProperties>();
        }

        public virtual int ContentAmount { get; set; }
        public virtual DateTime MinDate { get; set; }
        public virtual DateTime MaxDate { get; set; }
    }
}
