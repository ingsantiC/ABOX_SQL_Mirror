using System;
using System.Text;

namespace Adapting.Document.Services
{
    using Adapting.Common.Serializers;
    using Adapting.Common.XmlRpc;
    using Adapting.Core.Metadata;
    using Adapting.Network.Serializers;
    using Common.Interfaces;
    using Domain;
    using Domain.Compress;
    using NHibernate;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    public interface ICompressService : IService
    {
        bool ExistsRiskLevelCheckCompressed(string type, string LevelRiskCode, string UserCode, Array roles, Array organizations);
        DocumentCompressed CompressDocument(Document document);
        DocumentCompressed CompressDocument(Document document, StringBuilder logBuilder);
        XmlRpcResult<string> CompressDocument(string code, string name, string author, string description, string dataSourceCompress,
            string creationDate,string documentTypeCode, string folderCode, byte[] fileBytearray, string fileName, string metadataValues);
        IList<DocumentCompressed> GetDocumentsCompressedByCasefolderCode(string caseFolderCode);
        DocumentCompressed GetDocumentCompressed(string code);
        DocumentCompressed GetDocumentCompressed(Guid id);
        DocumentCompressed GetDocumentCompressedByAboxId(Guid aboxId);
        bool ExistDocumentCompressed(string code);
        bool ExistFolderCompressed(string code);
        DataSourceCompress GetDataSourceCompress(string code);
        DocumentMainFileType GetMainFileTypeCompressed(string filePath, string rootPath);
        string GetRootPath();
        string LoadPlainTextData(string src);
        Stream GetFileStream(string path, string rootPath);
        string GetAnnexesRootPath();
        IQueryable<DocumentCompressed> FindAllDocumentsCompressed();
        IQueryOver<DocumentCompressed, DocumentCompressed> FindAllDocumentsCompressedQueryOver();
        IQueryOver<DocumentCompressed, DocumentCompressed> FindAllDocumentsCompressedOver();
        IQueryable<FolderCompressed> FindAllFoldersCompressed();
        IQueryOver<FolderCompressed, FolderCompressed> FindAllFoldersCompressedQueryOver();
        DocumentTypeCompressed GetOrCompressDocumentType(DocumentType documentType);
        FolderTypeCompressed GetOrCompressFolderType(CaseFolderType casefolderType);
        void SaveOrUpdateDocumentCompressed(DocumentCompressed document);
        void SaveOrUpdateFolderCompressed(FolderCompressed folder);
        FolderCompressed GetOrCompressFolder(Folder folder);
        DocumentFieldCompressed GetDocumentFieldCompressed(string code);
        FolderFieldCompressed GetFolderFieldCompressed(string code);
        DocumentFieldCompressed GetOrCompressField(Field field);
        FolderFieldCompressed GetOrCompressFolderField(Field field);
        DocumentFieldValueCompressed CompressAndAddFieldValue(FieldValue fieldValue, DocumentCompressed documentCompressed);
        FolderFieldValueCompressed CompressAndAddFolderFieldValue(FieldValue fieldValue, FolderCompressed folderCompressed);
        DocumentFieldValueCompressed CompressAndAddFieldValue(string code, string value, DocumentCompressed documentCompressed, FieldValue fieldValue = null);
        DataSourceCompress GetDataSourceCompress();
        DocumentFieldValueCompressed GetDocumentFieldValueCompressed(string fieldCode, string documentCode);
        FolderFieldValueCompressed GetFolderFieldValueCompressed(string fieldCode, string folderCode);
        FolderCompressed GetFolderCompressed(string code);
        FolderCompressed GetFolderCompressed(Guid id);
        DocumentTypeCompressed GetDocumentTypeCompressed(string code);
        DocumentTypeCompressed GetDocumentTypeCompressed(Guid id);
        FolderTypeCompressed GetFolderTypeCompressed(string code);
        FolderTypeCompressed GetFolderTypeCompressed(Guid id);
        FolderCompressed GetFolderCompressedByAboxId(Guid id);

        AnnexedCompressed GetAnnexed(string code);
        IQueryable<AnnexedCompressed> GetAnnexedsByDocument(string code);
        IQueryOver<AnnexedCompressed, AnnexedCompressed> GetAnnexedsByDocumentQueryOver(string code);
        IQueryable<CompressedDocumentRelation> GetDocumentRelations(DocumentCompressed document);
        IQueryable<CompressedFolderRelation> GetFolderRelations(FolderCompressed folder);
        IQueryOver<CompressedDocumentRelation, CompressedDocumentRelation> GetDocumentRelationsQueryOver(DocumentCompressed document);
        IQueryOver<CompressedFolderRelation, CompressedFolderRelation> GetFolderRelationsQueryOver(FolderCompressed folder);

        bool AssignCaseFolderToContainer(Guid containerId, Guid folderId);
        bool RemoveCaseFolderToContainer(Guid folderId);
        bool DeleDocumentCommpress(DocumentCompressed doc);


        ContainerFolderCompressed GetContainerByFolder(Guid folderId);

        SetMetadataSerializerResult SetSerializedMetadata(XmlMetadataSerializer metadata, string code, Guid idContent, EntityTypeBase entityType, bool isTest, bool isDocument);
    }
}
