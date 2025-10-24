namespace Adapting.AboxReport.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;
    using Core.Metadata;
    using Domain;

    public interface IAboxReportsService : IService
    {
        AboxReportType SaveOrUpdateAboxReportType(AboxReportType aboxReportType);
        AboxReportType GetAboxReportType(Guid id);
        AboxReportType GetAboxReportType(string code);
        AboxReportType FindAboxReportTypeByCode(string code);
        IQueryable<AboxReportType> FindAllAboxReportType();
        void DeleteAboxReportType(AboxReportType aboxReportType);
        
        AboxReportType GetAboxReportTypeByCodeExceptActual(string code, Guid id);

        AboxReport SaveOrUpdateAboxReport(AboxReport aboxReport);
        AboxReport GetAboxReport(Guid id);
        AboxReport GetAboxReport(string code);
        AboxReport FindAboxReportByCode(string code);
        IQueryable<AboxReport> FindAllAboxReport();
        void DeleteAboxReport(AboxReport aboxReport);
        
        AboxReport GetAboxReportByCodeExceptActual(string code, Guid id);

        void DuplicateReport(Guid id);
        void DuplicateReportType(Guid id);


        AboxReportTypeField SaveOrUpdateAboxReportTypeField(AboxReportTypeField aboxReportTypeField);
        IQueryable<AboxReportTypeField> FindAllAboxReportTypeFields();
        void DeleteAboxReportTypeFields(AboxReportType aboxReportType, Field field);

        RowOrder SaveOrUpdateRowOrder(RowOrder rowOrder);
        IQueryable<RowOrder> FindAllRowsOrder();
        void DeleteRowOrder(RowOrder rowOrder);

        AboxReportCategory SaveAboxReportCategory(AboxReportCategory aboxReportCategory);
        AboxReportCategory GetAboxReportCategory(Guid id);
        AboxReportCategory GetAboxReportCategory(string code);
        IQueryable<AboxReportCategory> FindAllAboxReportCategories();
        void DeleteAboxReportCategory(AboxReportCategory aboxReportCategory);

        Document.Domain.Document CreateDocumentForAutomatic(AboxReport aboxReport);
    }
}