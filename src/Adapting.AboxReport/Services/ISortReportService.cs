namespace Adapting.AboxReport.Services
{
    using System.Collections.Generic;
    using Common.Interfaces;
    using Domain;

    public interface ISortReportService : IService
    {
        List<ObjectWithProperties> SortReport(AboxReport aboxReport, IEnumerable<ObjectWithProperties> objs);
    }
}
