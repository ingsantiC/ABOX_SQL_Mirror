using Adapting.Core.Serializers;
using Adapting.Document.Services;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Document.WebServices.Impl
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Xml.Serialization;

    using Adapting.Document.Domain;

    /// <summary>
    /// Representa la serialización de las carpetas
    /// </summary>
    [Serializable]
    [XmlRoot("caseFolders")]
    public class SerializableCaseFolderList
    {
        [XmlElement("caseFolder")]
        public List<SerializableCaseFolder> CaseFolders { get; set; }

        /// <summary>
        /// Construye el listado a partir de un enumerable
        /// </summary>
        /// <param name="caseFolders"></param>
        /// <returns></returns>
        public static SerializableCaseFolderList BuildFromCaseFolderList(IEnumerable<CaseFolder> caseFolders, string metadataCodes = "")
        {
            var list = new SerializableCaseFolderList
            {
                CaseFolders = new List<SerializableCaseFolder>()
            };

            foreach (var caseFolder in caseFolders)
            {
                list.CaseFolders.Add(SerializableCaseFolder.BuildFromCaseFolder(caseFolder, metadataCodes));
            }

            return list;
        }       
    }


    [Serializable]
    public class SerializableCaseFolder
    {
        /// <summary>
        /// Identificador del expediente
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
        [XmlElement("caseFolderTypeId")]
        public string CaseFolderTypeId { get; set; }

        ///<summary>
        /// 
        /// </summary>
        [XmlElement("caseFolderTypeCode")]
        public string CaseFolderTypeCode { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("caseFolderType")]
        public string CaseFolderType { get; set; }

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
        [XmlElement("hasRelations")]
        public string HasRelations { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("isClosed")]
        public string IsClosed { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("isArchived")]
        public string IsArchived { get; set; }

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
        [XmlElement("isProtected")]
        public string IsProtected { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement("language")]
        public string Language { get; set; }

        [XmlArray("caseFolderElements")]
        [XmlArrayItem("caseFolderElement")]
        public List<SerializableCaseFolderElement> CaseFolderElements { get; set; }

        ///<summary>
        /// 
        /// </summary>
        [XmlArray("relations")]
        [XmlArrayItem("caseFolderId")]
        public List<Guid> Relations { get; set; }
        ///<summary>
        /// 
        /// </summary>
        [XmlArray("metadataValues")]
        [XmlArrayItem("metadataValue")]
        public List<MetadataValueSerializer> Metadata { get; set; }

        /// <summary>
        /// Construye una instancia de un expediente para ser serializada
        /// </summary>
        /// <param name="caseFolder"></param>
        /// <returns></returns>
        public static SerializableCaseFolder BuildFromCaseFolder(CaseFolder caseFolder, string metadataCodes = "")
        {
            if (caseFolder == null)
            {
                return null;
            }

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var caseFolderElements = new List<SerializableCaseFolderElement>();

            var caseFolderType = caseFolder.EntityType as CaseFolderType;

            if (caseFolderType != null)
            {
                caseFolderElements = (from caseFolderElement in caseFolderType.CaseFolderElements
                                      where caseFolderElement != null
                                      select SerializableCaseFolderElement.BuildFromSerializableCaseFolderElement(caseFolder, caseFolderElement)).ToList();
            }

            return new SerializableCaseFolder
            {
                Id = caseFolder.Id.ToString(),
                Code = caseFolder.Code,
                Title = caseFolder.Title.SingleString,
                Author = caseFolder.Author,
                Description = caseFolder.Description.SingleString,
                DateCreated = caseFolder.DateCreated.ToLocalTime().ToString(CultureInfo.InvariantCulture),
                DateModified = caseFolder.DateModified.ToLocalTime().ToString(CultureInfo.InvariantCulture),
                FolderId = caseFolder.Parent == null ? string.Empty : caseFolder.Parent.Id.ToString(),
                FolderCode = caseFolder.Parent == null ? string.Empty : caseFolder.Parent is Folder f ? f.Code : string.Empty,
                Folder = caseFolder.Parent == null ? string.Empty : caseFolder.Parent.Name,
                CaseFolderTypeId = caseFolder.EntityType.Id.ToString(),
                CaseFolderTypeCode = caseFolder.EntityType.Code,
                CaseFolderType = caseFolder.EntityType.Name.SingleString,
                WorkflowState = caseFolder.WorkflowState,
                WorkflowStateDate = caseFolder.WorkflowStateDate.ToLocalTime().ToString(),
                HasRelations = caseFolder.HasRelations ? "true" : "false",
                IsClosed = caseFolder.IsClosed ? "true" : "false",
                IsArchived = caseFolder.IsArchived ? "true" : "false",
                IsRecord = caseFolder.IsRecord ? "true" : "false",
                IsLabeled = caseFolder.IsLabeled ? "true" : "false",
                IsProtected = caseFolder.IsProtected ? "true" : "false",
                Language = caseFolder.Language,
                CaseFolderElements = caseFolderElements,
                Relations = documentService.GetRelatedCaseFolders(caseFolder).Select(doc => doc.Id).ToList(),
                Metadata = MetadataValueSerializer.BuildFromContent(caseFolder, metadataCodes)
            };
        }
    }

    [Serializable]
    public class SerializableCaseFolderElement
    {
        /// <summary>
        /// Código
        /// </summary>
        [XmlElement("code")]
        public string Code { get; set; }

        /// <summary>
        /// Nombre
        /// </summary>
        [XmlElement("name")]
        public string Name { get; set; }
        
        [XmlElement("description")]
        public string Description { get; set; }

        /// <summary>
        /// Indica si es obligatorio
        /// </summary>
        [XmlElement("isMandatory")]
        public bool IsMandatory { get; set; }

        [XmlElement("cardinality")]
        public int Cardinality { get; set; }

        [XmlElement("prerequisite")]
        public string Prerequisite { get; set; }

        [XmlElement("documentType")]
        public string DocumentType { get; set; }

        [XmlElement("isFilled")]
        public bool IsFilled { get; set; }

        [XmlElement("isReference")]
        public bool IsReference { get; set; }

        [XmlElement("documentCode")]
        public string DocumentCode { get; set; }

        public static SerializableCaseFolderElement BuildFromSerializableCaseFolderElement(CaseFolder caseFolder, CaseFolderElement caseFolderElement)
        {
            var caseFolderHolders = caseFolder.CaseFolderHolders.Where(x => x.CaseFolderElement == caseFolderElement);

            var allHoldersFilled = caseFolderElement.Cardinality > 0 && caseFolderHolders.Count(x => x.IsFilled) == caseFolderElement.Cardinality;

            var firstCaseFolderHolder = caseFolderHolders.FirstOrDefault();

            return new SerializableCaseFolderElement()
                {
                    Code = caseFolderElement.Code,
                    Name = caseFolderElement.Name,
                    Description = caseFolderElement.Description,
                    IsMandatory = caseFolderElement.Mandatory,
                    Cardinality = caseFolderElement.Cardinality,
                    Prerequisite = caseFolderElement.Prerequisite != null ? caseFolderElement.Prerequisite.Code : string.Empty,
                    DocumentType = caseFolderElement.DocumentType != null ? caseFolderElement.DocumentType.Code : string.Empty,
                    IsFilled = allHoldersFilled,
                    IsReference = firstCaseFolderHolder != null && firstCaseFolderHolder.IsReference,
                    DocumentCode = firstCaseFolderHolder != null && firstCaseFolderHolder.Document != null ? firstCaseFolderHolder.Document.Code : string.Empty
                };
        }
    }
}
