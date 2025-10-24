namespace Adapting.AboxReport.Domain
{
    using System;

    public interface IReportCommon
    {
        int ContentAmount { get; set; }
        DateTime MinDate { get; set; }
        DateTime MaxDate { get; set; }
    }
}