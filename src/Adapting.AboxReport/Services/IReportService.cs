using Adapting.Core.Contents;

namespace Adapting.AboxReport.Services
{
    using Document.Domain;
    using System.Collections.Generic;
    using Common.Interfaces;
    using Domain;

    public interface IReportService : IService
    {
        List<ObjectWithProperties> GetDocumentsReport(AboxReport aboxReport, IEnumerable<Document> documents);
        List<ObjectWithProperties> GetCaseFoldersReport(AboxReport aboxReport, IEnumerable<CaseFolder> caseFolders);
        List<ObjectWithProperties> GetFoldersReport(AboxReport aboxReport, IEnumerable<Folder> folders);
        List<ObjectWithProperties> GetContentsReport(AboxReport aboxReport, IEnumerable<StaticContent> contents);

        List<ObjectWithProperties> GetDocumentGroups(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties, IEnumerable<Document> documents);
        List<ObjectWithProperties> GetCaseFolderGroups(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties, IEnumerable<CaseFolder> caseFolders);
        List<ObjectWithProperties> GetFolderGroups(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties, IEnumerable<Folder> folders);
        List<ObjectWithProperties> GetContentGroups(AboxReport aboxReport,List<ObjectWithProperties> objectWithProperties, IEnumerable<StaticContent> contents);

        List<ObjectWithProperties> GetDocumentGroupsAllExport(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties, IEnumerable<Document> documents);
        List<ObjectWithProperties> GetCaseFolderGroupsAllExport(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties, IEnumerable<CaseFolder> caseFolders);
        List<ObjectWithProperties> GetFolderGroupsAllExport(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties, IEnumerable<Folder> folders);
    }
}