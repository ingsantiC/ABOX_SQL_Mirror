namespace Adapting.AboxReport.Services
{
    using System.Collections.Generic;
    using Common.Interfaces;
    using Domain;
    using Document.Domain;


    public interface IReportGenerator : IService
    {
        byte[] GeneratePdfReport(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties, bool withEvents);
        string GenerateCsvReport(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties, bool withEvents);
        string GenerateXmlReport(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties);
        byte[] GeneratePdfReport(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties, bool withEvents, Document document);
    }
}
