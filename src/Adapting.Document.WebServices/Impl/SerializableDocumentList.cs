using System.Globalization;
using Adapting.Core.Serializers;

namespace Adapting.Document.WebServices.Impl
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using System.Linq;
    using Core.Contents;
    using Services;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Adapting.Document.Domain.Compress;

    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    [XmlRoot("dsDocument")]
    public class SerializableDocumentList
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlElement("Documents")]
        public List<SerializableDocument> Documents { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="documents"></param>
        /// <returns></returns>
        public static SerializableDocumentList BuildFromDocumentList(IEnumerable<Document> documents, string metadataCodes = "")
        {            
            var list = new SerializableDocumentList
            {
                Documents = new List<SerializableDocument>()
            };
            
            foreach (var document in documents)
            {
                if (document != null)
                {
                    list.Documents.Add(SerializableDocument.BuildFromDocument(document, metadataCodes));
                }
            }            

            return list.Documents.Count == 0 ? null : list;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="documents"></param>
        /// <returns></returns>
        public static SerializableDocumentList BuildFromDocumentList(IEnumerable<Document> activeDocuments, IQueryable<Domain.Compress.DocumentCompressed> inactiveDocuments, string metadataCodes = "")
        {
            var list = new SerializableDocumentList
            {
                Documents = new List<SerializableDocument>()
            };

            if (activeDocuments != null)
            {
                foreach (var document in activeDocuments)
                {
                    if (document != null)
                    {
                        list.Documents.Add(SerializableDocument.BuildFromDocument(document, metadataCodes));
                    }
                }
            }

            if (inactiveDocuments != null)
            {
                foreach (var document in inactiveDocuments)
                {
                    if (document != null)
                    {
                        list.Documents.Add(SerializableDocument.BuildFromDocument(document, metadataCodes));
                    }
                }
            }
            return list.Documents.Count == 0 ? null : list;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [Serializable]    
    public class SerializableDocument
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlElement("id")]
        public string Id { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("code")]
        public string Code { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("title")]
        public string Title { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("author")]
        public string Author { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("description")]
        public string Description { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("dateCreated")]
        public string DateCreated { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("dateModified")]
        public string DateModified { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("folderId")]
        public string FolderId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("folderCode")]
        public string FolderCode { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("folder")]
        public string Folder { get; set; }

        ///<summary>
        /// 
        /// </summary>
        [XmlElement("documentTypeId")]
        public string DocumentTypeId { get; set; }

        ///<summary>
        /// 
        /// </summary>
        [XmlElement("documentTypeCode")]
        public string DocumentTypeCode { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("documentType")]
        public string DocumentType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("workflowState")]
        public string WorkflowState { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("workflowStateDate")]
        public string WorkflowStateDate { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("versionSerieId")]
        public string VersionSerieId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("versionLabel")]
        public string VersionLabel { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("versionDetail")]
        public string VersionDetail { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("activeVersion")]
        public string ActiveVersion { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("hasRelations")]
        public string HasRelations { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("isArchived")]
        public string IsArchived { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("isDraft")]
        public string IsDraft { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("isRecord")]
        public string IsRecord { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("isLabeled")]
        public string IsLabeled { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("isLocked")]
        public string IsLocked { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("lockedBy")]
        public string LockedBy { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("language")]
        public string Language { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("active")]
        public string Active { get; set; }

        ///<summary>
        /// 
        /// </summary>
        [XmlElement("mainAnnex", IsNullable = true)]
        public SerializableDocumentMainAnnex MainAnnex { get; set; }
        
        ///<summary>
        /// 
        /// </summary>
        [XmlArray("annexes")]
        [XmlArrayItem("annex")]
        public List<SerializableDocumentAnnex> Annexes { get; set; }

        ///<summary>
        /// 
        /// </summary>
        [XmlArray("versions")]
        [XmlArrayItem("version")]
        public List<SerializableDocumentVersion> Versions { get; set; }

        ///<summary>
        /// 
        /// </summary>
        [XmlArray("relations")]
        [XmlArrayItem("documentId")]
        public List<Guid> Relations { get; set; }

        ///<summary>
        /// 
        /// </summary>
        [XmlArray("metadataValues")]
        [XmlArrayItem("metadataValue")]
        public List<MetadataValueSerializer> Metadata { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="document"></param>
        /// <returns></returns>
        public static SerializableDocument BuildFromDocument(Document document, string metadataCodes = "")
        {
            if (document == null)
            {
                return null;
            }

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            var versions = document.VersionSerieId != Guid.Empty ? documentService.GetVersionDocuments(document.VersionSerieId) : new List<Document>();
            

            return new SerializableDocument
                        {
                            Id = document.Id.ToString(),
                            Code = document.Code,
                            Title = document.Title.SingleString,
                            Author = document.Author,
                            Description = document.Description.SingleString,
                            DateCreated = document.DateCreated.ToLocalTime().ToString(CultureInfo.InvariantCulture),
                            DateModified = document.DateModified.ToLocalTime().ToString(CultureInfo.InvariantCulture),
                            FolderId = document.Parent == null ? string.Empty : document.Parent.Id.ToString(),
                            FolderCode = document.Parent == null ? string.Empty : document.Parent is Folder f ? f.Code : string.Empty,
                            Folder = document.Parent == null ? string.Empty : document.Parent.Name,
                            DocumentTypeId = document.EntityType.Id.ToString(),
                            DocumentTypeCode = document.EntityType.Code,
                            DocumentType = document.EntityType.Name.SingleString,
                            WorkflowState = document.WorkflowState,
                            WorkflowStateDate = document.WorkflowStateDate.ToLocalTime().ToString(),
                            VersionSerieId = document.VersionSerieId.ToString(),
                            VersionLabel = document.VersionLabel,
                            VersionDetail = document.VersionDetail,
                            ActiveVersion = document.IsActiveVersion ? "true" : "false",
                            HasRelations = document.HasRelations ? "true" : "false",
                            IsArchived = document.IsArchived ? "true" : "false",
                            IsDraft = document.IsDraft ? "true" : "false",
                            IsRecord = document.IsRecord ? "true" : "false",
                            IsLabeled = document.IsLabeled ? "true" : "false",
                            LockedBy = document.LockedBy,
                            Language = document.Language,
                            MainAnnex = SerializableDocumentMainAnnex.BuildFromDocument(document),
                            Annexes = document.Files.Select(SerializableDocumentAnnex.BuildFromAnnex).ToList(),
                            Versions = versions.Where( docVersion => docVersion.Id != document.Id).Select(SerializableDocumentVersion.BuildFromDocumentVersion).ToList(),
                            Relations = documentService.GetRelatedDocuments(document).Select( doc => doc.Id).ToList(),
                            Metadata = MetadataValueSerializer.BuildFromContent(document, metadataCodes),
                            Active = "true"
            };

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="document"></param>
        /// <returns></returns>
        public static SerializableDocument BuildFromDocument(DocumentCompressed document, string metadataCodes = "")
        {
            if (document == null)
            {
                return null;
            }

            List<MetadataValueSerializer> listMetadata = new List<MetadataValueSerializer>();
            var codes = metadataCodes.Split(',');

            foreach (var metadato in document.DocumentFieldValuesCompressed)
            {
                if (codes.Contains(metadato.FieldCompressed.Code))
                {
                    listMetadata.Add(new MetadataValueSerializer()
                    {
                        Code = metadato.FieldCompressed.Code,
                        Value = metadato.RawValue
                    });
                }
            }

            return new SerializableDocument
            {
                Id = document.Id.ToString(),
                Code = document.Code,
                Title = document.Name,
                Author = document.Author,
                Description = document.Description,
                DateCreated = document.DateCreated.ToLocalTime().ToString(),
                DateModified = document.DateModified.ToLocalTime().ToString(),
                FolderId = document.FolderCompressed == null ? string.Empty : document.FolderCompressed.Id.ToString(),
                FolderCode = document.FolderCompressed == null ? string.Empty : document.FolderCompressed.Code,
                Folder = document.FolderCompressed == null ? string.Empty : document.FolderCompressed.Name,
                DocumentTypeId = document.DocumentTypeCompressed == null ? string.Empty : document.DocumentTypeCompressed.Id.ToString(),
                DocumentTypeCode = document.DocumentTypeCompressed == null ? string.Empty : document.DocumentTypeCompressed.Code,
                DocumentType = document.DocumentTypeCompressed == null ? string.Empty : document.DocumentTypeCompressed.Name,
                WorkflowState = document.WorkflowState,
                WorkflowStateDate = document?.WorkflowStateDate.ToString(),
                VersionSerieId = null,
                VersionLabel = document.VersionLabel,
                VersionDetail = null,
                ActiveVersion = "true",
                HasRelations = null,
                IsArchived = null,
                IsDraft = null,
                IsRecord = null,
                LockedBy = null,
                Language = null,
                MainAnnex = null,
                Annexes = null,
                Versions = null,
                Relations = null,
                Metadata = listMetadata,
                Active = "false"
            };

        }
    }

    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class SerializableDocumentMainAnnex
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlElement("id")]
        public string Id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [XmlElement("name")]
        public string Name { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [XmlElement("author")]
        public string Author { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [XmlElement("mimeType")]
        public string MimeType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [XmlElement("dateCreated")]
        public string DateCreated { get; set; }
       
        /// <summary>
        /// 
        /// </summary>
        [XmlElement("size")]
        public string Size { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [XmlElement("description")]
        public string Description { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="document"></param>
        /// <returns></returns>
        public static SerializableDocumentMainAnnex BuildFromDocument(Document document)
        {
            if (document?.MainFile == null) return null;

            return new SerializableDocumentMainAnnex
            {
                Id = document.MainFile.Id.ToString(),
                Name = document.MainFile.Name,
                MimeType = document.MainFile.MimeType,
                DateCreated = document.MainFile.DateCreated.ToString(),
                Author = string.IsNullOrEmpty(document.MainFile.AuthorName) ? "" : document.MainFile.AuthorName,
                Size = document.MainFile.Size.ToString(),
                Description = string.IsNullOrEmpty(document.MainFile.Description) ? "" : document.MainFile.Description
            };
        }

    }

    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class SerializableDocumentAnnex
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlElement("id")]
        public string Id { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("name")]
        public string Name { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("mimeType")]
        public string MimeType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("dateCreated")]
        public string DateCreated { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("author")]
        public string Author { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("size")]
        public string Size { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("description")]
        public string Description { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static SerializableDocumentAnnex BuildFromAnnex(File item)
        {
            if (item == null) return null;

            return new SerializableDocumentAnnex
            {
                    Id = item.Id.ToString(),
                    Name = item.Name,
                    MimeType = item.MimeType, 
                    DateCreated = item.DateCreated.ToString(),
                    Author = string.IsNullOrEmpty(item.AuthorName) ? "" : item.AuthorName,
                    Size = item.Size.ToString(),
                    Description = string.IsNullOrEmpty(item.Description) ? "" : item.Description
            };

         
        }

    }

    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class SerializableDocumentVersion
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlElement("id")]
        public string Id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [XmlElement("title")]
        public string Title { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("author")]
        public string Author { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("dateCreated")]
        public string DateCreated { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [XmlElement("dateModified")]
        public string DateModified { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        [XmlElement("versionLabel")]
        public string VersionLabel { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [XmlElement("versionDetail")]
        public string VersionDetail { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [XmlElement("activeVersion")]
        public string ActiveVersion { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static SerializableDocumentVersion BuildFromDocumentVersion(Document item)
        {
            if (item == null)
            {
                return null;
            }

            return new SerializableDocumentVersion
            {
                Id = item.Id.ToString(),
                Title = item.Title.ToString(),
                DateCreated = item.DateCreated.ToString(),
                DateModified = item.DateModified.ToString(),
                Author = item.Author,
                VersionLabel = item.VersionLabel,
                VersionDetail = item.VersionDetail,
                ActiveVersion = item.IsActiveVersion ? "true" : "false"
            };
        }

    }
}
