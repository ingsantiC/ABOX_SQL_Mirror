using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using System.Xml.Serialization;
using Adapting.Common.Data;
using Adapting.Core.Contents;
using Adapting.Core.Metadata;
using Adapting.Document.Domain.Compress;
using Adapting.Document.Serializers;
using Adapting.Document.Services.CodeGenerators.Context;
using Ionic.Zip;
using Microsoft.Practices.ServiceLocation;
using NHibernate.Linq;
using NHibernate.Util;
using Org.BouncyCastle.Asn1.Mozilla;

namespace Adapting.Document.Services
{
    using System;
    using System.IO;
    using Adapting.Common.Util;
    using Adapting.Core.Web.Settings;
    using System.Xml;
    using Domain;
    using Adapting.Common.XmlRpc;
    using NHibernate;
    using Adapting.Network.Serializers;
    using Adapting.Common.Serializers;

    public class CompressService : ICompressService
    {

        private IDocumentService _documentService;
        private IDocumentService DocumentService => _documentService ?? (_documentService = ServiceLocator.Current.GetInstance<IDocumentService>());
        private ITrdService _trdService;
        private ITrdService TrdService => _trdService ?? (_trdService = ServiceLocator.Current.GetInstance<ITrdService>());

        private ICustomFieldService _customFieldService;
        private ICustomFieldService CustomFieldService => _customFieldService ?? (_customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>());

        private IRepositoryService _repositoryService;
        private IRepositoryService RepositoryService => _repositoryService ?? (_repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>());

        private IRepository<DocumentCompressed> DocumentCompressedRepository { get; set; }

        private IRepository<DocumentTypeCompressed> DocumentTypeCompressedRepository { get; set; }

        private IRepository<FolderCompressed> FolderCompressedRepository { get; set; }

        private IRepository<DataSourceCompress> DataSourceCompressedRepository { get; set; }

        private IRepository<FolderTypeCompressed> FolderTypeCompressedRepository { get; set; }

        private IRepository<DocumentFieldCompressed> DocumentFieldCompressedRepository { get; set; }

        private IRepository<DocumentFieldValueCompressed> DocumentFieldValueCompressedRepository { get; set; }

        private IRepository<AnnexedCompressed> AnnexedCompressedRepository { get; set; }
        private IRepository<CompressedDocumentRelation> CompressedDocumentRelationRepository { get; set; }

        private IRepository<IndexesCompress> IndexesCompressRepository { get; set; }

        private IRepository<DocumentTypesFieldsCompressed> DocumentTypesFieldsCompressedRepository { get; set; }
        private IRepository<DocumentTrdFieldsCompressed> DocumentTrdFieldsCompressedRepository { get; set; }

        private IRepository<FolderTypesFieldsCompressed> FolderTypesFieldsCompressedRepository { get; set; }
        private IRepository<FolderTrdFieldsCompressed> FolderTrdFieldsCompressedRepository { get; set; }
        private IRepository<FolderFieldCompressed> FolderFieldCompressedRepository { get; set; }
        private IRepository<FolderFieldValueCompressed> FolderFieldValueCompressedRepository { get; set; }
        private IRepository<CompressedFolderRelation> CompressedFolderRelationRepository { get; set; }
        private IRepository<ContainerFolderCompressed> ContainerFolderCompressedRepository { get; set; }
        private IRepository<RiskLevelCheckCompressed> RiskLevelCheckCompressed { get; set; }
        private IRepository<Trd> TrdRepository { get; set; }


      
        public CompressService(IRepository<DocumentCompressed> documentCompressedRepository, IRepository<RiskLevelCheckCompressed> riskLevelCheck, IRepository<DocumentTypeCompressed> documentTypeCompressedRepository,
            IRepository<FolderCompressed> folderCompressedRepository, IRepository<DataSourceCompress> dataSourceCompressedRepository,
            IRepository<FolderTypeCompressed> folderTypeCompressedRepository, IRepository<DocumentFieldCompressed> documentFieldCompressedRepository,
            IRepository<DocumentFieldValueCompressed> documentFieldValueCompressedRepository, IRepository<IndexesCompress> indexesCompressRepository,
            IRepository<DocumentTypesFieldsCompressed> documentTypesFieldsCompressedRepository,
            IRepository<DocumentTrdFieldsCompressed> documentTrdFieldsCompressedRepository,
            IRepository<FolderTypesFieldsCompressed> folderTypesFieldsCompressedRepository,
            IRepository<FolderTrdFieldsCompressed> folderTrdFieldsCompressedRepository,
            IRepository<FolderFieldCompressed> folderFieldCompressedRepository,
            IRepository<FolderFieldValueCompressed> folderFieldValueCompressedRepository,
            IRepository<CompressedDocumentRelation> compressedDocumentRelationRepository,
            IRepository<AnnexedCompressed> annexedCompressedRepository,
            IRepository<CompressedFolderRelation> compressedFolderRelationRepository,
            IRepository<ContainerFolderCompressed> containerFolderCompressedRepository,
            IRepository<Trd> trdRepository)
        {
            RiskLevelCheckCompressed = riskLevelCheck;
            DocumentCompressedRepository = documentCompressedRepository;
            DocumentTypeCompressedRepository = documentTypeCompressedRepository;
            FolderCompressedRepository = folderCompressedRepository;
            DataSourceCompressedRepository = dataSourceCompressedRepository;
            FolderTypeCompressedRepository = folderTypeCompressedRepository;
            DocumentFieldCompressedRepository = documentFieldCompressedRepository;
            DocumentFieldValueCompressedRepository = documentFieldValueCompressedRepository;
            IndexesCompressRepository = indexesCompressRepository;
            DocumentTypesFieldsCompressedRepository = documentTypesFieldsCompressedRepository;
            DocumentTrdFieldsCompressedRepository = documentTrdFieldsCompressedRepository;
            FolderTypesFieldsCompressedRepository = folderTypesFieldsCompressedRepository;
            FolderTrdFieldsCompressedRepository = folderTrdFieldsCompressedRepository;
            FolderFieldCompressedRepository = folderFieldCompressedRepository;
            FolderFieldValueCompressedRepository = folderFieldValueCompressedRepository;
            AnnexedCompressedRepository = annexedCompressedRepository;
            CompressedDocumentRelationRepository = compressedDocumentRelationRepository;
            CompressedFolderRelationRepository = compressedFolderRelationRepository;
            ContainerFolderCompressedRepository = containerFolderCompressedRepository;
            TrdRepository = trdRepository;

        }


        public void Initialize()
        {
            throw new NotImplementedException();
        }

        public DocumentCompressed CompressDocument(Document document)
        {
            return CompressDocument(document, null);
        }
        public bool ExistsRiskLevelCheckCompressed(string type, string LevelRiskCode, string UserCode, Array roles, Array organizations)
        {
            bool find = false;
            if (string.IsNullOrEmpty(LevelRiskCode) || LevelRiskCode == "100")
            {
                return find;
            }
            var RisklevelCheckCompresseds = RiskLevelCheckCompressed.FindAll().Where(x => x.Type == type && x.LevelRiskCode.Contains(LevelRiskCode)).ToList();
            RiskLevelCheckCompressed RisklevelCheckCompressed = RisklevelCheckCompresseds.Where(x => !string.IsNullOrEmpty(x.UserCode) ? x.UserCode.Contains(UserCode) : false).FirstOrDefault();
            if (RisklevelCheckCompressed != null)
            {
                find = true;
            }
            if (roles == null && organizations == null)
            {
                return find;
            }
            if (!find)
            {
                for (int i = 0; i <= roles.Length - 1; i++)
                {
                    string code = roles.GetValue(i).GetType().GetProperty("Code").GetValue(roles.GetValue(i), null).ToString();
                    RisklevelCheckCompressed = RisklevelCheckCompresseds.Where(x => x.Role.Contains(code)).FirstOrDefault();
                    if (RisklevelCheckCompressed != null)
                    {
                        find = true;
                        break;
                    }
                }
            }
            if (!find)
            {
                for (int i = 0; i <= organizations.Length - 1; i++)
                {
                    var code = organizations.GetValue(i).GetType().GetProperty("Code").GetValue(organizations.GetValue(i), null).ToString();
                    RisklevelCheckCompressed = RisklevelCheckCompresseds.Where(x => x.Role.Contains(code)).FirstOrDefault();
                    if (RisklevelCheckCompressed != null)
                    {
                        find = true;
                        break;
                    }
                }
            }
            return find;
        }

        public DocumentCompressed CompressDocument(Document document, StringBuilder logBuilder)
        {
            DocumentCompressed documentCompressed = null;
            var error = false;

            try
            {
                HtmlHelper helper;
                try
                {
                    var controllerContext = new ControllerContext();
                    helper = GetNewHtmlHelper(controllerContext);
                }
                catch (Exception)
                {
                    helper = null;
                }

                AppendToLog(logBuilder, "Iniciando compresión del documento: " + document.Id);
                documentCompressed = GetDocumentCompressedByAboxId(document.Id);
                if (documentCompressed == null)
                {


                    AppendToLog(logBuilder, "Documento sin comprimir anteriormente: Creando nuevo documento comprimido...", true);
                    documentCompressed = new DocumentCompressed()
                    {
                        AboxId = document.Id,
                        Code = document.Code,
                        Name = document.Title.SingleString,
                        Author = document.Author,
                        Mode = document.Mode.ToString(),
                        DateCreated = document.DateCreated,
                        DateModified = document.DateModified,
                        DateCompressed = DateTime.Now.ToUniversalTime(),
                        OfficialDate = document.OfficialDate,
                        Description = document.Description.SingleString,
                        VersionLabel = document.VersionLabel,
                        WorkflowState = document.WorkflowState,
                        WorkflowStateDate = document.WorkflowStateDate,
                        RecordDateCreated = document.RecordDateCreated,
                        RecordLastDateVerified = document.RecordDateHashChecked,
                        DataSourceCompress = GetOrCreateDataSourceCompress("ABOX", "Abox ecm", "Compress Service", logBuilder),
                        DocumentTypeCompressed = GetOrCompressDocumentType(document.EntityType as DocumentType, logBuilder),
                        FolderCompressed = GetOrCompressFolder(document.Folder, logBuilder),
                        MimeType = document.MainFile?.MimeType,
                        FieldFormat = GetFormatDocument(document),
                        LevelRisk = document.RiskLevelInformation,
                        ModeClass = document.Class != null ? document.Class.Name : "",
                        IsRemove =false,
                        
                        

                    };

                    if (document.Folder is CaseFolder caseFolder)
                    {
                        var holder = DocumentService.GetCaseFolderHolderByDocumentAndCaseFolder(document, caseFolder);
                        if (holder != null && holder.CaseFolderElement != null)
                        {
                            AppendToLog(logBuilder, "Añadiendo información del holder...", true);
                            documentCompressed.HolderCode = holder.CaseFolderElement.Code;
                            documentCompressed.HolderName = holder.CaseFolderElement.Name;
                            AppendToLog(logBuilder, "Información del holder añadida.");
                        }
                    }

                    AppendToLog(logBuilder, "Guardando documento comprimido...", true);
                    documentCompressed = DocumentCompressedRepository.SaveOrUpdate(documentCompressed);
                    AppendToLog(logBuilder, "Documento comprimido creado: " + documentCompressed.Id);
                }

                AppendToLog(logBuilder, "Creando/Verificando ficheros...", true);
                CreateCompressInfoFiles(document, documentCompressed, logBuilder);

                AppendToLog(logBuilder, "Actualizando información de los metadatos...", true);
                // Fields
                if (documentCompressed.DocumentFieldValuesCompressed == null) documentCompressed.DocumentFieldValuesCompressed = new List<DocumentFieldValueCompressed>();


                foreach (var fieldValue in document.FieldValues)
                {
                    if (fieldValue.Field.Compressible)
                    {
                        CompressAndAddFieldValue(fieldValue, documentCompressed, logBuilder, document, helper);
                    }
                }


                var entityTypeRefService = ServiceLocator.Current.GetInstance<IEntityTypeRefService>();
                var entityTypeRef = entityTypeRefService.GetEntityTypeRef("documenttype");
                //apartado de Trd
                if (entityTypeRef != null && documentCompressed.Trd == null)
                {
                    Guid idEntityTypeRef = entityTypeRef.Id;
                    Trd trd = TrdRepository.FindAll().Where(x => x.EntityTypeRefId == idEntityTypeRef).FirstOrDefault();
                    if (trd != null)
                    {
                        documentCompressed.Trd = trd;
                        documentCompressed.TrdId = trd.Id;
                        documentCompressed.TrdVersionId = trd.TrdVersionId;
                    }
                }
                

                AppendToLog(logBuilder, "Actualizando documento comprimido...", true);
                documentCompressed = DocumentCompressedRepository.SaveOrUpdate(documentCompressed);
                AppendToLog(logBuilder, "Documento comprimido actualizado con exito (" + documentCompressed.Id + ").");
            }
            catch (Exception e)
            {
                if (logBuilder != null)
                {
                    AppendToLog(logBuilder, "Error: " + e.Message);
                    error = true;
                }
                else
                {
                    throw;
                }
            }


            if (logBuilder != null && logBuilder.Length > 0)
            {
                var logFolderPath = Path.Combine(GetRootPath(), GetRootCompressFolderPath(document)) + @"\Log";

                if (!Directory.Exists(GetRootPath())) {
                    Directory.CreateDirectory(GetRootPath());
                }

                if (!Directory.Exists(logFolderPath))
                {
                    Directory.CreateDirectory(logFolderPath);
                }

                logFolderPath += @"\";

                var dateLogFileName = DateTime.Now.ToString("yyyyMMdd_HHmm");
                var docCompressedId = documentCompressed != null ? documentCompressed.Id.ToString() : "Error";
                File.WriteAllText(Path.Combine(logFolderPath, @"Compress_" + dateLogFileName + "_" + docCompressedId + ".log"), logBuilder.ToString());
            }

            if (error)
            {
                throw new Exception(message: logBuilder.ToString());
            }

            return documentCompressed;
        }
        string GetFormatDocument(Document doc)
        {
            var paperFormat = doc.GetFieldValue("Sop.Defecto.P");
            var electronicFormat = doc.GetFieldValue("Sop.Defecto.El");
            var otherFormat = doc.GetFieldValue("Sop.Defecto.O");

            if (paperFormat != null && bool.TryParse(paperFormat.RawValue, out bool _p))
            {
                if (_p)
                {

                    return paperFormat.Value;
                }
            }

            if (electronicFormat != null && bool.TryParse(electronicFormat.RawValue, out bool _el))
            {
                if (_el)
                    return electronicFormat.Value;
            }

            if (otherFormat != null && bool.TryParse(otherFormat.RawValue, out bool _o))
            {
                if (_o)
                    return otherFormat.Value;
            }
            return "";

        }

        #region METHOD FOR SERVICE CREATECOMPRESSDOCUMENT
        public XmlRpcResult<string> CompressDocument(string code, string name, string author, string description, string dataSourceCompress,
            string creationDate, string documentTypeCode, string folderCode, byte[] fileBytearray, string fileName, string metadataValues)
        {
            var result = new XmlRpcResult<string>();
            result.errormsg = "";

            var xmlDocument = new XmlDocument();
            xmlDocument.XmlResolver = null;

            try
            {
                var gotDtAndCf = false;
                DocumentType documentType = null;
                Folder folder = null;
                // find documentCompressed
                if (string.IsNullOrWhiteSpace(code))
                {
                    gotDtAndCf = true;
                    documentType = DocumentService.GetDocumentType(documentTypeCode);
                    folder = DocumentService.GetFolder(folderCode);

                    if (documentType != null && folder != null)
                    {
                        code = DocumentService.GenerateDocumentCode(new DocumentCodeGenerationContext(documentType, folder, DocumentRegistryMode.Undefined, "hist"), true);
                        if (ExistDocumentCompressed(code)) { result.errormsg += "El codigo del documento ya existe.\n"; }
                    }
                    else
                    {
                        result.errormsg += "Para generar el código automaticamente, el tipo documental y la carpeta deben estar activas en Abox.\n";
                    }

                }
                else if (ExistDocumentCompressed(code))
                {
                    result.errormsg += "El codigo del documento ya existe.\n";
                }
                else
                {
                    //Para ningún caso.
                }

                // find dataSourceCompressed
                var dataSource = GetDataSourceCompress(dataSourceCompress);
                if (dataSource == null) { result.errormsg += "La codigo de la fuente de importacion no exite.\n"; }

                // find documentTypeCompressed
                var documentTypeCompressed = DocumentTypeCompressedRepository.FindAll().FirstOrDefault(x => x.Code == documentTypeCode);

                if (documentTypeCompressed == null)
                {
                    if (!gotDtAndCf) documentType = DocumentService.GetDocumentType(documentTypeCode);

                    if (documentType != null)
                    {
                        documentTypeCompressed = GetOrCompressDocumentType(documentType, null);
                    }
                    else
                    {
                        result.errormsg += "El codigo del tipo no exite.\n";
                    }
                }

                // find folderCompressed
                var folderCompressed = FolderCompressedRepository.FindAll().FirstOrDefault(x => x.Code == folderCode);

                if (folderCompressed == null)
                {
                    if (!gotDtAndCf) folder = DocumentService.GetFolder(folderCode);

                    if (folder != null)
                    {
                        folderCompressed = GetOrCompressFolder(folder, null);
                    }
                    else
                    {
                        result.errormsg += "El codigo del folder no exite.\n";
                    }
                }

                DateTime creationD;
                if (!string.IsNullOrEmpty(creationDate))
                {
                    if (!DateTime.TryParse(creationDate, out creationD))
                    {
                        result.errormsg += "La fecha de alta ingresada no se puede parsear.\n";
                    }

                    if (creationD > DateTime.Now)
                    {
                        result.errormsg += "La fecha de alta es mayor a la fecha actual.\n";
                    }
                }
                else
                {
                    creationD = DateTime.Now;
                }

                if (!string.IsNullOrEmpty(result.errormsg))
                {
                    return result;
                }

                var documentCompressed = new DocumentCompressed()
                {
                    Code = code,
                    Name = name,
                    Author = author,
                    DateCreated = creationD,
                    DateModified = DateTime.Now,
                    DateCompressed = DateTime.Now.ToUniversalTime(),
                    OfficialDate = DateTime.Now.ToUniversalTime(),
                    Description = description,
                    DataSourceCompress = dataSource,
                    DocumentTypeCompressed = documentTypeCompressed,
                    FolderCompressed = folderCompressed,
                    MimeType = "",
                    Mode = "normal",
                    IsRemove =false 
                };

                documentCompressed = DocumentCompressedRepository.SaveOrUpdate(documentCompressed);

                result.exitvalue = documentCompressed.Code;
                result.guidvalue = documentCompressed.Id;

                if (fileBytearray.Length > 0)
                {
                    CreateCompressInfoFiles(documentCompressed.Id.ToString(), documentCompressed.Code, documentCompressed.DateCreated, documentCompressed, fileBytearray, fileName);
                }

                // Fields
                if (documentCompressed.DocumentFieldValuesCompressed == null) documentCompressed.DocumentFieldValuesCompressed = new List<DocumentFieldValueCompressed>();

                if (!string.IsNullOrEmpty(metadataValues))
                {
                    xmlDocument.LoadXml(metadataValues);

                    if (xmlDocument["metadataValues"].HasChildNodes)
                    {
                        XmlNodeList xmlMetadataValues = xmlDocument["metadataValues"].ChildNodes;

                        foreach (XmlElement xmlMetadataValue in xmlMetadataValues)
                        {
                            var fieldCode = xmlMetadataValue.Attributes["code"].InnerText;

                            var statusField = CompressAndAddFieldValue(fieldCode, xmlMetadataValue.InnerText, documentCompressed);

                            if (statusField == null)
                            {
                                result.errormsg += "El field con codigo: " + fieldCode + " , no existe";
                            }
                        }

                    }
                }

                DocumentCompressedRepository.SaveOrUpdate(documentCompressed);
            }
            catch (Exception e)
            {
                var exc = new Exception("Error: " + e.Message);
                throw exc;
            }

            return result;
        }

        private DocumentFieldValueCompressed CompressAndAddFieldValue(string code, string value, DocumentCompressed documentCompressed)
        {

            var rawValue = "";

            rawValue = value;

            var stringValue = "";

            stringValue = value;

            DocumentFieldCompressed fieldCompressed = GetDocumentFieldComnpressed(code);
            if (fieldCompressed == null)
            {
                var fieldAbox = CustomFieldService.GetField(code);
                if (fieldAbox != null)
                {
                    fieldCompressed = GetOrCompressField(fieldAbox, null);
                }
            }

            if (fieldCompressed == null)
            {
                return null;
            }

            var documentFieldValueCompressed = DocumentFieldValueCompressedRepository.FindAllQueryOver().Where(x => x.FieldCompressed.Id == fieldCompressed.Id && x.DocumentCompressed.Id == documentCompressed.Id).SingleOrDefault();

            if (documentFieldValueCompressed == null)
            {
                documentFieldValueCompressed = new DocumentFieldValueCompressed()
                {
                    Value = stringValue,
                    RawValue = rawValue,
                    FieldCompressed = fieldCompressed,
                    DocumentCompressed = documentCompressed
                };

                documentCompressed.DocumentFieldValuesCompressed.Add(documentFieldValueCompressed);
            }
            else
            {
                documentFieldValueCompressed.Value = stringValue;
                documentFieldValueCompressed.RawValue = rawValue;
            }

            //Guardar metadato comprimido con tipo documental.
            var documentTypesFieldsCompressed = DocumentTypesFieldsCompressedRepository.FindAllQueryOver().Where(x => x.FieldCompressed.Id == fieldCompressed.Id && x.DocumentTypeCompressed == documentCompressed.DocumentTypeCompressed).SingleOrDefault();

            if (documentTypesFieldsCompressed == null)
            {
                documentTypesFieldsCompressed = new DocumentTypesFieldsCompressed()
                {
                    OrderToShow = 99,
                    FieldCompressed = fieldCompressed,
                    DocumentTypeCompressed = documentCompressed.DocumentTypeCompressed
                };
                DocumentTypesFieldsCompressedRepository.SaveOrUpdate(documentTypesFieldsCompressed);
            }

            var result = DocumentFieldValueCompressedRepository.SaveOrUpdate(documentFieldValueCompressed);

            return result;
        }

        private FolderFieldValueCompressed CompressAndAddFolderFieldValue(string code, string value, FolderCompressed folderCompressed)
        {
            var rawValue = "";

            rawValue = value;

            var stringValue = "";

            stringValue = value;

            FolderFieldCompressed fieldCompressed = GetFolderFieldComnpressed(code);
            if (fieldCompressed == null)
            {
                var fieldAbox = CustomFieldService.GetField(code);
                if (fieldAbox != null)
                {
                    fieldCompressed = GetOrCompressFolderField(fieldAbox, null);
                }
            }

            if (fieldCompressed == null)
            {
                return null;
            }

            var folderFieldValueCompressed = FolderFieldValueCompressedRepository.FindAllQueryOver().Where(x => x.FieldCompressed.Id == fieldCompressed.Id && x.FolderCompressed.Id == folderCompressed.Id).SingleOrDefault();

            if (folderFieldValueCompressed == null)
            {
                folderFieldValueCompressed = new FolderFieldValueCompressed()
                {
                    Value = stringValue,
                    RawValue = rawValue,
                    FieldCompressed = fieldCompressed,
                    FolderCompressed = folderCompressed
                };

                folderCompressed.FolderFieldValuesCompressed.Add(folderFieldValueCompressed);
            }
            else
            {
                folderFieldValueCompressed.Value = stringValue;
                folderFieldValueCompressed.RawValue = rawValue;
            }

            //Guardar metadato comprimido con tipo documental.
            var folderTypesFieldsCompressed = FolderTypesFieldsCompressedRepository.FindAllQueryOver().Where(x => x.FieldCompressed.Id == fieldCompressed.Id && x.FolderTypeCompressed == folderCompressed.FolderTypeCompressed).SingleOrDefault();

            if (folderTypesFieldsCompressed == null)
            {
                folderTypesFieldsCompressed = new FolderTypesFieldsCompressed()
                {
                    OrderToShow = 99,
                    FieldCompressed = fieldCompressed,
                    FolderTypeCompressed = folderCompressed.FolderTypeCompressed
                };
                FolderTypesFieldsCompressedRepository.SaveOrUpdate(folderTypesFieldsCompressed);
            }

            var result = FolderFieldValueCompressedRepository.SaveOrUpdate(folderFieldValueCompressed);

            return result;
        }

        private DocumentFieldCompressed GetDocumentFieldComnpressed(string code)
        {
            return DocumentFieldCompressedRepository.FindAll().FirstOrDefault(x => x.Code == code);
        }

        private FolderFieldCompressed GetFolderFieldComnpressed(string code)
        {
            return FolderFieldCompressedRepository.FindAll().FirstOrDefault(x => x.Code == code);
        }

        private void CreateCompressInfoFiles(string id, string code, DateTime dateCreated, DocumentCompressed documentCompressed,
            byte[] fileArray, string name)
        {
            // para la creacion del folder que contiene info del document
            var year = dateCreated.Year.ToString("0000");
            var month = dateCreated.Month.ToString("00");
            var day = dateCreated.Day.ToString("00");

            var folderPath = GetRootCompressFolderPath(id, code, year, month, day);

            if (!Directory.Exists(Path.Combine(GetRootPath(), folderPath)))
            {
                Directory.CreateDirectory(Path.Combine(GetRootPath(), folderPath));
            }

            if (string.IsNullOrWhiteSpace(documentCompressed.DocumentFilePath))
            {
                // DocumentMainFilePath
                documentCompressed.DocumentFilePath = MoveMainFile(fileArray, name, folderPath);
            }
        }

        private string GetRootCompressFolderPath(string id, string code, string year, string month, string day)
        {
            return string.Format("{0}\\{1}\\{2}\\{3}", year, month, day, ReplaceIllegalCharactersFileName(id + "_" + code));
        }
        private string MoveMainFile(byte[] fileArray, string name, string folderPath)
        {
            var resultPath = string.Empty;

            using (var stream = new MemoryStream())
            {
                resultPath = string.Format("{0}\\{1}_{2}", folderPath, "MainFile", name);

                var buffer = fileArray;

                stream.Read(buffer, 0, buffer.Length);

                var filePath = Path.Combine(GetRootPath(), resultPath);

                File.WriteAllBytes(filePath, buffer);
            }

            return resultPath;
        }
        #endregion

        private DataSourceCompress GetOrCreateDataSourceCompress(string code, string name, string description, StringBuilder logBuilder)
        {
            AppendToLog(logBuilder, "Obteniendo data source...", true);
            var dataSource = GetDataSourceCompress(code);
            if (dataSource != null)
            {
                AppendToLog(logBuilder, "Data source encontrado: " + dataSource.Name);
                return dataSource;
            }

            AppendToLog(logBuilder, "No encontrado. Creando data source...");
            dataSource = new DataSourceCompress()
            {
                Code = code,
                Name = name,
                Description = description
            };

            var result = DataSourceCompressedRepository.SaveOrUpdate(dataSource);
            AppendToLog(logBuilder, "Data source creado: " + result.Name);
            return result;
        }

        private DocumentTypeCompressed GetOrCompressDocumentType(DocumentType documentType, StringBuilder logBuilder)
        {
            AppendToLog(logBuilder, "Obteniendo tipo documental comprimido(" + documentType.Id + ")...", true);
            var documentTypeCompressed = DocumentTypeCompressedRepository.FindAll().FirstOrDefault(x => x.AboxId == documentType.Id);
            if (documentTypeCompressed != null)
            {
                AppendToLog(logBuilder, "Tipo documental comprimido encontrado: " + documentTypeCompressed.Id);
                return documentTypeCompressed;
            }

            AppendToLog(logBuilder, "No encontrado. Creando tipo documental comprimido(" + documentType.Id + ")...");
            documentTypeCompressed = new DocumentTypeCompressed()
            {
                AboxId = documentType.Id,
                Code = documentType.Code,
                Name = documentType.Name.SingleString,
                Description = documentType.Description
            };

            var result = DocumentTypeCompressedRepository.SaveOrUpdate(documentTypeCompressed);
            AppendToLog(logBuilder, "Tipo documental comprimido creado: " + result.Id);
            return result;
        }

        private FolderTypeCompressed GetOrCompressFolderType(CaseFolderType casefolderType, StringBuilder logBuilder)
        {
            AppendToLog(logBuilder, "Obteniendo serie documental comprimido(" + casefolderType.Id + ")...", true);
            var folderTypeCompressed = FolderTypeCompressedRepository.FindAll().FirstOrDefault(x => x.AboxId == casefolderType.Id);
            if (folderTypeCompressed != null)
            {
                AppendToLog(logBuilder, "Serie documental comprimido encontrado: " + folderTypeCompressed.Id);
                return folderTypeCompressed;
            }

            AppendToLog(logBuilder, "No encontrado. Creando serie documental comprimido(" + casefolderType.Id + ")...");
            folderTypeCompressed = new FolderTypeCompressed()
            {
                AboxId = casefolderType.Id,
                Code = casefolderType.Code,
                Name = casefolderType.Name.SingleString,
                Description = casefolderType.Description,
                Entity = casefolderType.Entity
            };

            var result = FolderTypeCompressedRepository.SaveOrUpdate(folderTypeCompressed);
            AppendToLog(logBuilder, "Serie documental comprimido creado: " + result.Id);
            return result;
        }

        private FolderCompressed GetOrCompressFolder(Folder folder, StringBuilder logBuilder)
        {
            AppendToLog(logBuilder, "Obteniendo carpeta comprimida(" + folder.Id + ")...", true);
            var folderCompressed = FolderCompressedRepository.FindAll().FirstOrDefault(x => x.AboxId == folder.Id);
            if (folderCompressed != null)
            {
                AppendToLog(logBuilder, "Carpeta comprimida encontrada: " + folderCompressed.Id);
                return folderCompressed;
            }

            AppendToLog(logBuilder, "No encontrada. Creando carpeta comprimida(" + folder.Id + ")...");
            folderCompressed = new FolderCompressed()
            {
                AboxId = folder.Id,
                Code = folder.Code,
                Name = folder.Name,
                Author = folder.Author,
                DateCreated = folder.DateCreated,
                DateModified = folder.DateModified,
                DateCompressed = DateTime.Now.ToUniversalTime(),
                Description = folder.Description.SingleString,
                FolderTypeCompressed = GetOrCompressFolderType(folder.EntityType, logBuilder),
                LevelRisk = folder.RiskLevelInformation
            };

            if (folder.Parent != null)
            {
                AppendToLog(logBuilder, "Creando carpeta padre...");
                folderCompressed.ParentCompressed = GetOrCompressFolder(folder.Parent, logBuilder);
            }

            var result = FolderCompressedRepository.SaveOrUpdate(folderCompressed);
            AppendToLog(logBuilder, "Carpeta comprimida creada: " + result.Id);
            return result;
        }

        private FolderTypeCompressed GetOrCompressFolderType(EntityTypeBase folderType, StringBuilder logBuilder)
        {
            AppendToLog(logBuilder, "Obteniendo tipo de carpeta comprimida(" + folderType.Id + ")...", true);
            var folderTypeCompressed = FolderTypeCompressedRepository.FindAll().FirstOrDefault(x => x.AboxId == folderType.Id);
            if (folderTypeCompressed != null)
            {
                AppendToLog(logBuilder, "Tipo de Carpeta comprimida encontrada: " + folderTypeCompressed.Id);
                return folderTypeCompressed;
            }

            AppendToLog(logBuilder, "No encontrada. Creando tipo de carpeta comprimida(" + folderType.Id + ")...");
            folderTypeCompressed = new FolderTypeCompressed()
            {
                AboxId = folderType.Id,
                Code = folderType.Code,
                Name = folderType.Name.SingleString,
                Entity = folderType.Entity,
                Description = folderType.Description
            };

            var result = FolderTypeCompressedRepository.SaveOrUpdate(folderTypeCompressed);
            AppendToLog(logBuilder, "Tipo de carpeta comprimida creada: " + result.Id);
            return result;
        }

        public AnnexedCompressed GetAnnexed(string code)
        {
            return AnnexedCompressedRepository.FindAll().FirstOrDefault(x => x.Code == code);
        }

        public IQueryable<AnnexedCompressed> GetAnnexedsByDocument(string code)
        {
            return AnnexedCompressedRepository.FindAll().Where(x => x.CodeDoc == code);
        }

        public IQueryOver<AnnexedCompressed, AnnexedCompressed> GetAnnexedsByDocumentQueryOver(string code)
        {
            return AnnexedCompressedRepository.FindAllQueryOver().Where(x => x.CodeDoc == code);
        }

        public IQueryable<CompressedDocumentRelation> GetDocumentRelations(DocumentCompressed document)
        {
            return CompressedDocumentRelationRepository.FindAll().Where(x => x.Source == document);
        }

        public IQueryOver<CompressedDocumentRelation, CompressedDocumentRelation> GetDocumentRelationsQueryOver(DocumentCompressed document)
        {
            return CompressedDocumentRelationRepository.FindAllQueryOver().Where(x => x.Source == document);
        }

        public IQueryable<CompressedFolderRelation> GetFolderRelations(FolderCompressed folder)
        {
           
            return CompressedFolderRelationRepository.FindAll().Where(x => x.Source == folder);
        }

        public IQueryOver<CompressedFolderRelation, CompressedFolderRelation> GetFolderRelationsQueryOver(FolderCompressed folder)
        {
            return CompressedFolderRelationRepository.FindAllQueryOver().Where(x => x.Source == folder);
        }

        private DocumentFieldValueCompressed CompressAndAddFieldValue(FieldValue fieldValue, DocumentCompressed documentCompressed, StringBuilder logBuilder, Document document = null, HtmlHelper helper = null)
        {
            if (fieldValue == null) return null;

            if (string.IsNullOrWhiteSpace(fieldValue.RawValue))
            {
                AppendToLog(logBuilder, "No se verifica indices ya que el valor del metadato '" + fieldValue.Field.Code + "' esta vacío.", true);
            }
            else
            {
                AppendToLog(logBuilder, "Verificando existencia de indice para el metadato: " + fieldValue.Field.Code, true);
                var metadataIndex = IndexesCompressRepository.FindAll().FirstOrDefault(x => x.MetadataCode == fieldValue.Field.Code);

                if (metadataIndex != null)
                {
                    AppendToLog(logBuilder, "Indice encontrado (" + metadataIndex.Id + "): Tabla=" + metadataIndex.TableName + ", Columna=" + metadataIndex.ColumnName);

                    PropertyInfo propertyInfo = documentCompressed.GetType().GetProperty(metadataIndex.ColumnName.Trim());
                    if (propertyInfo != null)
                    {
                        AppendToLog(logBuilder, "Atributo encontrado para indexar. Actualizando valor: " + fieldValue.RawValue);
                        try
                        {
                            object valuetyped = null;

                            //Obtener el tipo subyacente porque ChangeType no funciona con tipos Nulleables.
                            var type = Nullable.GetUnderlyingType(propertyInfo.PropertyType) ?? propertyInfo.PropertyType;

                            if (fieldValue.Field.Type == FieldType.Date)
                            {
                                DateTime dtResult;
                                if (DateTime.TryParseExact(fieldValue.RawValue, "G", CultureInfo.InvariantCulture,
                                    DateTimeStyles.None, out dtResult))
                                {
                                    valuetyped = dtResult;
                                }
                            }
                            else
                            {
                                try
                                {
                                    if (fieldValue.RawValue.Length > 255)
                                    {
                                        var subValue = fieldValue.RawValue.Substring(0, 255);
                                        valuetyped = Convert.ChangeType(subValue, type);
                                    }
                                    else
                                    {
                                        valuetyped = Convert.ChangeType(fieldValue.RawValue, type);
                                    }
                                }
                                catch (Exception)
                                {
                                    valuetyped = Convert.ChangeType(fieldValue.Value, type);
                                }
                            }

                            if (valuetyped != null)
                            {
                                propertyInfo.SetValue(documentCompressed, valuetyped, null);
                                AppendToLog(logBuilder, "Atributo indexado.");
                            }
                            else
                            {
                                AppendToLog(logBuilder, "Error guardando el indice, valor: " + fieldValue.RawValue + ", error: valor nulo.");
                            }
                        }
                        catch (Exception e)
                        {
                            AppendToLog(logBuilder, "Error guardando el indice, valor: " + fieldValue.RawValue + ", error: " + e.Message);
                        }
                    }
                    else
                    {
                        AppendToLog(logBuilder, "Atributo no encontrado.");
                    }
                }
                else
                {
                    AppendToLog(logBuilder, "Indice no parámetrizado para este metadato.");
                }
            }

            AppendToLog(logBuilder, "Obteniendo rawValue...");
            var rawValue = "";
            try
            {
                rawValue = fieldValue.RawValue;
                if (document != null)
                {
                    rawValue = fieldValue.Field.GetFieldRawValue(fieldValue.RawValue, document);
                }
            }
            catch (Exception e)
            {
                AppendToLog(logBuilder, "rawValue, excepción controlada: " + e.Message);
                rawValue = fieldValue.RawValue;
            }

            AppendToLog(logBuilder, "rawValue: " + rawValue + ". Obteniendo stringValue...");

            var stringValue = "";
            try
            {
                stringValue = fieldValue.Value;
                if (document != null && helper != null)
                {
                    stringValue = fieldValue.Field.StringValue(helper, string.IsNullOrEmpty(fieldValue.RawValue) ? string.Empty : fieldValue.RawValue, document);
                }

            }
            catch (Exception e)
            {
                AppendToLog(logBuilder, "stringValue, excepción controlada: " + e.Message);
                stringValue = fieldValue.Value;
            }

            AppendToLog(logBuilder, "stringValue: " + stringValue + ". Obteniendo valor de metadato comprimido(" + fieldValue.Field.Id + ")...");

            var fieldCompressed = GetOrCompressField(fieldValue.Field, logBuilder, document, fieldValue.RawValue);
            var documentFieldValueCompressed = DocumentFieldValueCompressedRepository.FindAllQueryOver().Where(x => x.FieldCompressed.Id == fieldCompressed.Id && x.DocumentCompressed.Id == documentCompressed.Id).SingleOrDefault();

            if (documentFieldValueCompressed == null)
            {
                AppendToLog(logBuilder, "Valor de metadato comprimido, no encontrado. Creando...");
                documentFieldValueCompressed = new DocumentFieldValueCompressed()
                {
                    Value = stringValue,
                    RawValue = rawValue,
                    FieldCompressed = fieldCompressed,
                    DocumentCompressed = documentCompressed
                };
                documentCompressed.DocumentFieldValuesCompressed.Add(documentFieldValueCompressed);
            }
            else
            {
                AppendToLog(logBuilder, "Valor de metadato comprimido, encontrado. Actualizando valores...");
                documentFieldValueCompressed.Value = stringValue;
                documentFieldValueCompressed.RawValue = rawValue;
            }

            //Guardar metadato comprimido con tipo documental.
            var documentTypesFieldsCompressed = DocumentTypesFieldsCompressedRepository.FindAllQueryOver().Where(x => x.FieldCompressed.Id == fieldCompressed.Id && x.DocumentTypeCompressed == documentCompressed.DocumentTypeCompressed).SingleOrDefault();

            if (documentTypesFieldsCompressed == null)
            {
                AppendToLog(logBuilder, "Guardando metadato comprimido con el tipo documental comprimido...");
                documentTypesFieldsCompressed = new DocumentTypesFieldsCompressed()
                {
                    OrderToShow = 99,
                    FieldCompressed = fieldCompressed,
                    DocumentTypeCompressed = documentCompressed.DocumentTypeCompressed
                };
                DocumentTypesFieldsCompressedRepository.SaveOrUpdate(documentTypesFieldsCompressed);
            }

            var result = DocumentFieldValueCompressedRepository.SaveOrUpdate(documentFieldValueCompressed);
            AppendToLog(logBuilder, "Valor de metadato comprimido, guardado con exito.");
            return result;
        }

        private FolderFieldValueCompressed CompressAndAddFolderFieldValue(FieldValue fieldValue, FolderCompressed folderCompressed, StringBuilder logBuilder, CaseFolder folder = null, HtmlHelper helper = null)
        {
            if (fieldValue == null) return null;

            if (string.IsNullOrWhiteSpace(fieldValue.RawValue))
            {
                AppendToLog(logBuilder, "No se verifica indices ya que el valor del metadato '" + fieldValue.Field.Code + "' esta vacío.", true);
            }
            else
            {
                AppendToLog(logBuilder, "Verificando existencia de indice para el metadato: " + fieldValue.Field.Code, true);
                var metadataIndex = IndexesCompressRepository.FindAll().FirstOrDefault(x => x.MetadataCode == fieldValue.Field.Code);

                if (metadataIndex != null)
                {
                    AppendToLog(logBuilder, "Indice encontrado (" + metadataIndex.Id + "): Tabla=" + metadataIndex.TableName + ", Columna=" + metadataIndex.ColumnName);

                    PropertyInfo propertyInfo = folderCompressed.GetType().GetProperty(metadataIndex.ColumnName.Trim());
                    if (propertyInfo != null)
                    {
                        AppendToLog(logBuilder, "Atributo encontrado para indexar. Actualizando valor: " + fieldValue.RawValue);
                        try
                        {
                            object valuetyped = null;

                            //Obtener el tipo subyacente porque ChangeType no funciona con tipos Nulleables.
                            var type = Nullable.GetUnderlyingType(propertyInfo.PropertyType) ?? propertyInfo.PropertyType;

                            if (fieldValue.Field.Type == FieldType.Date)
                            {
                                DateTime dtResult;
                                if (DateTime.TryParseExact(fieldValue.RawValue, "G", CultureInfo.InvariantCulture,
                                    DateTimeStyles.None, out dtResult))
                                {
                                    valuetyped = dtResult;
                                }
                            }
                            else
                            {
                                try
                                {
                                    if (fieldValue.RawValue.Length > 255)
                                    {
                                        var subValue = fieldValue.RawValue.Substring(0, 255);
                                        valuetyped = Convert.ChangeType(subValue, type);
                                    }
                                    else
                                    {
                                        valuetyped = Convert.ChangeType(fieldValue.RawValue, type);
                                    }
                                }
                                catch (Exception)
                                {
                                    valuetyped = Convert.ChangeType(fieldValue.Value, type);
                                }
                            }

                            if (valuetyped != null)
                            {
                                propertyInfo.SetValue(folderCompressed, valuetyped, null);
                                AppendToLog(logBuilder, "Atributo indexado.");
                            }
                            else
                            {
                                AppendToLog(logBuilder, "Error guardando el indice, valor: " + fieldValue.RawValue + ", error: valor nulo.");
                            }
                        }
                        catch (Exception e)
                        {
                            AppendToLog(logBuilder, "Error guardando el indice, valor: " + fieldValue.RawValue + ", error: " + e.Message);
                        }
                    }
                    else
                    {
                        AppendToLog(logBuilder, "Atributo no encontrado.");
                    }
                }
                else
                {
                    AppendToLog(logBuilder, "Indice no parámetrizado para este metadato.");
                }
            }

            AppendToLog(logBuilder, "Obteniendo rawValue...");
            var rawValue = "";
            try
            {
                rawValue = fieldValue.RawValue;
                if (folder != null)
                {
                    rawValue = fieldValue.Field.GetFieldRawValue(fieldValue.RawValue, folder);
                }
            }
            catch (Exception e)
            {
                AppendToLog(logBuilder, "rawValue, excepción controlada: " + e.Message);
                rawValue = fieldValue.RawValue;
            }

            AppendToLog(logBuilder, "rawValue: " + rawValue + ". Obteniendo stringValue...");

            var stringValue = "";
            try
            {
                stringValue = fieldValue.Value;
                if (folder != null && helper != null)
                {
                    stringValue = fieldValue.Field.StringValue(helper, string.IsNullOrEmpty(fieldValue.RawValue) ? string.Empty : fieldValue.RawValue, folder);
                }

            }
            catch (Exception e)
            {
                AppendToLog(logBuilder, "stringValue, excepción controlada: " + e.Message);
                stringValue = fieldValue.Value;
            }

            AppendToLog(logBuilder, "stringValue: " + stringValue + ". Obteniendo valor de metadato comprimido(" + fieldValue.Field.Id + ")...");

            var fieldCompressed = GetOrCompressFolderField(fieldValue.Field, logBuilder, folder, fieldValue.RawValue);
            var folderFieldValueCompressed = FolderFieldValueCompressedRepository.FindAllQueryOver().Where(x => x.FieldCompressed.Id == fieldCompressed.Id && x.FolderCompressed.Id == folderCompressed.Id).SingleOrDefault();

            if (folderFieldValueCompressed == null)
            {
                AppendToLog(logBuilder, "Valor de metadato comprimido, no encontrado. Creando...");
                folderFieldValueCompressed = new FolderFieldValueCompressed()
                {
                    Value = stringValue,
                    RawValue = rawValue,
                    FieldCompressed = fieldCompressed,
                    FolderCompressed = folderCompressed
                };

                if (folderCompressed.FolderFieldValuesCompressed == null)
                {
                    folderCompressed.FolderFieldValuesCompressed = new List<FolderFieldValueCompressed>();
                }

                folderCompressed.FolderFieldValuesCompressed.Add(folderFieldValueCompressed);
            }
            else
            {
                AppendToLog(logBuilder, "Valor de metadato comprimido, encontrado. Actualizando valores...");
                folderFieldValueCompressed.Value = stringValue;
                folderFieldValueCompressed.RawValue = rawValue;
            }

            //Guardar metadato comprimido con tipo documental.
            var folderTypesFieldsCompressed = FolderTypesFieldsCompressedRepository.FindAllQueryOver().Where(x => x.FieldCompressed.Id == fieldCompressed.Id && x.FolderTypeCompressed == folderCompressed.FolderTypeCompressed).SingleOrDefault();
            var folderTrdsFieldsCompressed = FolderTrdFieldsCompressedRepository.FindAllQueryOver().Where(x => x.FieldCompressed.Id == fieldCompressed.Id && x.Trd == folderCompressed.Trd).SingleOrDefault();

            if (folderTypesFieldsCompressed == null && folderTrdsFieldsCompressed == null)
            {
                AppendToLog(logBuilder, "Guardando metadato comprimido con el tipo documental comprimido...");
                if (folderCompressed.FolderTypeCompressed != null)
                {
                    folderTypesFieldsCompressed = new FolderTypesFieldsCompressed()
                    {
                        OrderToShow = 99,
                        FieldCompressed = fieldCompressed,
                        FolderTypeCompressed = folderCompressed.FolderTypeCompressed
                    };
                    FolderTypesFieldsCompressedRepository.SaveOrUpdate(folderTypesFieldsCompressed);
                }

                if (folderCompressed.TrdId != Guid.Empty)
                {
                    folderTrdsFieldsCompressed = new FolderTrdFieldsCompressed()
                    {
                        OrderToShow = 99,
                        FieldCompressed = fieldCompressed,
                        Trd = TrdService.GetTrd(folderCompressed.TrdId)
                    };
                    FolderTrdFieldsCompressedRepository.SaveOrUpdate(folderTrdsFieldsCompressed);
                }
            }

            var result = FolderFieldValueCompressedRepository.SaveOrUpdate(folderFieldValueCompressed);
            AppendToLog(logBuilder, "Valor de metadato comprimido, guardado con exito.");
            return result;
        }

        private DocumentFieldCompressed GetOrCompressField(Field field, StringBuilder logBuilder, Document document = null, string value = "")
        {
            AppendToLog(logBuilder, "Obteniendo metadato comprimido(" + field.Id + ")...");
            var documentFieldCompressed = DocumentFieldCompressedRepository.FindAll().FirstOrDefault(x => x.AboxId == field.Id);
            if (documentFieldCompressed != null)
            {
                AppendToLog(logBuilder, "Metadato comprimido encontrado: " + documentFieldCompressed.Id);
                return documentFieldCompressed;
            }

            AppendToLog(logBuilder, "No encontrado. Obteniendo información del tipo de metadato...");
            var type = "";
            try
            {
                type = field.Type;
                if (!string.IsNullOrEmpty(value) && document != null)
                {
                    var typeD = field.GetFieldType(value, document);
                    if (typeD != type)
                    {
                        type += "∟" + typeD;
                    }
                }
            }
            catch (Exception e)
            {
                AppendToLog(logBuilder, "type, excepción controlada: " + e.Message);
                type = field.Type;
            }

            AppendToLog(logBuilder, "type: " + type + ". Creando metadato comprimido (" + field.Id + ")...");

            documentFieldCompressed = new DocumentFieldCompressed()
            {
                AboxId = field.Id,
                Code = field.Code,
                Name = field.Name.SingleString,
                Type = type,
                Description = field.Description.SingleString,
                AboxSchemaId = field.Schema.Id,
                SchemaName = field.Schema.Name.SingleString
            };

            var result = DocumentFieldCompressedRepository.SaveOrUpdate(documentFieldCompressed);
            AppendToLog(logBuilder, "Metadato comprimido creado: " + result.Id);
            return result;
        }

        private FolderFieldCompressed GetOrCompressFolderField(Field field, StringBuilder logBuilder, CaseFolder folder = null, string value = "")
        {
            AppendToLog(logBuilder, "Obteniendo metadato comprimido(" + field.Id + ")...");
            var folderFieldCompressed = FolderFieldCompressedRepository.FindAll().FirstOrDefault(x => x.AboxId == field.Id);
            if (folderFieldCompressed != null)
            {
                AppendToLog(logBuilder, "Metadato comprimido encontrado: " + folderFieldCompressed.Id);
                return folderFieldCompressed;
            }

            AppendToLog(logBuilder, "No encontrado. Obteniendo información del tipo de metadato...");
            var type = "";
            try
            {
                type = field.Type;
                if (!string.IsNullOrEmpty(value) && folder != null)
                {
                    var typeD = field.GetFieldType(value, folder);
                    if (typeD != type)
                    {
                        type += "∟" + typeD;
                    }
                }
            }
            catch (Exception e)
            {
                AppendToLog(logBuilder, "type, excepción controlada: " + e.Message);
                type = field.Type;
            }

            AppendToLog(logBuilder, "type: " + type + ". Creando metadato comprimido (" + field.Id + ")...");

            folderFieldCompressed = new FolderFieldCompressed()
            {
                AboxId = field.Id,
                Code = field.Code,
                Name = field.Name.SingleString,
                Type = type,
                Description = field.Description.SingleString,
                AboxSchemaId = field.Schema.Id,
                SchemaName = field.Schema.Name.SingleString
            };

            var result = FolderFieldCompressedRepository.SaveOrUpdate(folderFieldCompressed);
            AppendToLog(logBuilder, "Metadato comprimido creado: " + result.Id);
            return result;
        }

        private void CreateCompressInfoFiles(Document document, DocumentCompressed documentCompressed, StringBuilder logBuilder)
        {
            var folderPath = GetRootCompressFolderPath(document);

            if (!Directory.Exists(Path.Combine(GetRootPath(), folderPath)))
            {
                AppendToLog(logBuilder, "Creando repositorio de archivos: " + Path.Combine(GetRootPath(), folderPath));
                Directory.CreateDirectory(Path.Combine(GetRootPath(), folderPath));
                AppendToLog(logBuilder, "Repositorio de archivos, creado.");
            }

            if (string.IsNullOrWhiteSpace(documentCompressed.DocumentFilePath))
            {
                // DocumentMainFilePath
                documentCompressed.DocumentFilePath = MoveMainFile(document, folderPath, logBuilder);
            }

            if (string.IsNullOrWhiteSpace(documentCompressed.MetadataFilePath))
            {
                // MetadataFilePath
                documentCompressed.MetadataFilePath = CreateMetadataFile(document, folderPath, logBuilder);
            }

            if (string.IsNullOrWhiteSpace(documentCompressed.AnnexesZipFilePath))
            {
                // AnnexesZipFilePath
                documentCompressed.AnnexesZipFilePath = CreateAnnexesZipFile(document, folderPath, logBuilder);
            }

            if (string.IsNullOrWhiteSpace(documentCompressed.VersionsZipFilePath))
            {
                // VersionsZipFilePath
                documentCompressed.VersionsZipFilePath = CreateVersionsZipFile(document, folderPath, logBuilder);
            }
        }

        private string MoveMainFile(Document document, string folderPath, StringBuilder logBuilder)
        {
            AppendToLog(logBuilder, "Moviendo archivo principal...", true);

            var resultPath = string.Empty;
            if (document.MainFile != null)
            {
                using (var stream = GetBytesFromFileContent(document.MainFile))
                {
                    if (stream == null)
                    {
                        AppendToLog(logBuilder, "Anexo principal no encontrado en abox: " + document.MainFile.RepositoryName + " - " + document.MainFile.Name + " (" + document.MainFile.Path + ").");
                    }
                    else
                    {
                        resultPath = string.Format("{0}\\{1}_{2}", folderPath, "MainFile", GetFileName(document.MainFile.Name, document.MainFile.Path));

                        var buffer = new byte[stream.Length];

                        stream.Read(buffer, 0, buffer.Length);
                        var name = Path.GetFileName(resultPath);
                        if(name.Length > 100)
                        {
                            var n = name.Length - 100;
                            string nombreCortado = name.Substring(n);
                            resultPath = resultPath.Replace(name, nombreCortado);
                        }
                        var filePath = Path.Combine(GetRootPath(), resultPath);

                        File.WriteAllBytes(filePath, buffer);
                    }
                }

                AppendToLog(logBuilder, "Anexo principal movido con exito: " + resultPath);
            }
            else
            {
                AppendToLog(logBuilder, "Documento sin anexo principal.");
            }

            return resultPath;
        }

        private string CreateMetadataFile(Document document, string folderPath, StringBuilder logBuilder)
        {
            AppendToLog(logBuilder, "Creando fichero xml con metadatos...", true);

            var resultPath = string.Format("{0}\\{1}_{2}.xml", folderPath, "Metadata", GetFileName(document.Title.SingleString));
            var filePath = Path.Combine(GetRootPath(), resultPath);

            var documentSerializer = XmlCompressDocumentSerializer.SerializableDocument.BuildFromDocument(document);

            using (var stream = File.Open(filePath, FileMode.Create))
            {
                var serializer = new XmlSerializer(typeof(XmlCompressDocumentSerializer.SerializableDocument));
                serializer.Serialize(stream, documentSerializer);
            }

            AppendToLog(logBuilder, "Fichero xml con metadatos, creado: " + resultPath);

            return resultPath;
        }

        private string CreateAnnexesZipFile(Document document, string folderPath, StringBuilder logBuilder)
        {
            AppendToLog(logBuilder, "Creando fichero zip con anexos secundarios...", true);

            var resultPath = "";
            if (document.Files != null && EnumerableExtensions.Any(document.Files))
            {
                resultPath = $"{folderPath}\\Annexes_{GetFileName(document.Title.SingleString)}.zip";

                using (var zip = new ZipFile())
                {
                    foreach (var file in document.Files)
                    {
                        var fileNameZip = GetFileName(file.Name, file.Path);
                        var stream = GetBytesFromFileContent(file);
                        if (stream != null) zip.AddEntry(fileNameZip, stream);
                        else AppendToLog(logBuilder, "Anexo secundario no encontrado en abox: " + file.RepositoryName + " - " + file.Name + " (" + file.Path + ").");
                    }

                    zip.Save(Path.Combine(GetRootPath(), resultPath));
                }

                AppendToLog(logBuilder, "Fichero zip con anexos secundarios, creado: " + resultPath);
            }
            else
            {
                AppendToLog(logBuilder, "Documento sin anexos secundarios.");
            }

            return resultPath;
        }

        private string CreateVersionsZipFile(Document document, string folderPath, StringBuilder logBuilder)
        {
            AppendToLog(logBuilder, "Creando fichero zip con versiones...", true);
            var resultPath = "";
            if (document.VersionSerieId != Guid.Empty)
            {
                var documentVersions = DocumentService.GetVersionDocuments(document.VersionSerieId);

                if (documentVersions != null)
                {
                    documentVersions = documentVersions.Where(x => x.Id != document.Id);

                    if (documentVersions.Any())
                    {
                        resultPath = string.Format("{0}\\{1}_{2}.zip", folderPath, "Versions", GetFileName(document.Title.SingleString));

                        using (var zip = new ZipFile())
                        {
                            foreach (var version in documentVersions)
                            {
                                AppendToLog(logBuilder, "Creando versión '" + version.VersionLabel + "'(" + version.Id + ")...");
                                var fileVersionName = string.Format("{0}_{1}.zip", version.VersionLabel, GetFileName(version.Title.SingleString));

                                using (var zipVersion = new ZipFile())
                                {
                                    if (version.MainFile != null)
                                    {
                                        AppendToLog(logBuilder, "Creando anexo principal de versión '" + version.VersionLabel + "'...");
                                        var mainFileName = GetFileName(version.MainFile.Name, version.MainFile.Path);
                                        var stream = GetBytesFromFileContent(version.MainFile);
                                        if (stream != null)
                                        {
                                            zipVersion.AddEntry(mainFileName, stream);
                                            AppendToLog(logBuilder, "Anexo principal de versión '" + version.VersionLabel + "' añadido al zip resultante.");
                                        }
                                        else AppendToLog(logBuilder, "Anexo principal de versión no encontrado en abox: " + version.MainFile.RepositoryName + " - " + version.MainFile.Name + " (" + version.MainFile.Path + ").");
                                    }
                                    else
                                    {
                                        AppendToLog(logBuilder, "Versión '" + version.VersionLabel + "' sin anexo principal.");
                                    }

                                    if (version.Files.Any())
                                    {
                                        AppendToLog(logBuilder, "Creando anexos secundarios de versión '" + version.VersionLabel + "'...");
                                        using (var zipAnnexes = new ZipFile())
                                        {
                                            foreach (var fileAnnex in version.Files)
                                            {
                                                var fileNameZipAnnexes = GetFileName(fileAnnex.Name, fileAnnex.Path);
                                                var stream = GetBytesFromFileContent(fileAnnex);
                                                if (stream != null) zipAnnexes.AddEntry(fileNameZipAnnexes, stream);
                                                else AppendToLog(logBuilder, "Anexo secundario no encontrado en abox: " + fileAnnex.RepositoryName + " - " + fileAnnex.Name + " (" + fileAnnex.Path + ").");
                                            }

                                            AppendToLog(logBuilder, "Añadiendo zip de anexos secundarios de versión '" + version.VersionLabel + "' al zip resultante...");
                                            using (var stream = new MemoryStream())
                                            {
                                                zipAnnexes.Save(stream);
                                                zipVersion.AddEntry("Annexes.zip", stream.ToArray());
                                            }
                                            AppendToLog(logBuilder, "Zip de anexos secundarios de versión '" + version.VersionLabel + "', añadido al zip resultante.");
                                        }
                                    }
                                    else
                                    {
                                        AppendToLog(logBuilder, "Versión '" + version.VersionLabel + "' sin anexos secundarios.");
                                    }

                                    AppendToLog(logBuilder, "Añadiendo zip de versión '" + version.VersionLabel + "' al zip resultante...");
                                    using (var stream = new MemoryStream())
                                    {
                                        zipVersion.Save(stream);
                                        zip.AddEntry(fileVersionName, stream.ToArray());
                                    }
                                    AppendToLog(logBuilder, "Zip de versión '" + version.VersionLabel + "'. creado.");
                                }
                            }

                            AppendToLog(logBuilder, "Creando zip de versiones...");
                            zip.Save(Path.Combine(GetRootPath(), resultPath));
                            AppendToLog(logBuilder, "Zip de versiones creado: " + resultPath);
                        }
                    }
                    else
                    {
                        AppendToLog(logBuilder, "Documento sin versiones.");
                    }
                }
                else
                {
                    AppendToLog(logBuilder, "Documento sin versiones.");
                }
            }
            else
            {
                AppendToLog(logBuilder, "Documento sin versiones.");
            }
            return resultPath;
        }

        public string GetRootPath()
        {

            var dataPath = ConfigurationManager.AppSettings["compressDataPath"];
            var uncPath = ConfigurationManager.AppSettings["UNCCompressDataPath"];
            if (!string.IsNullOrEmpty(dataPath))
            {
                dataPath = dataPath.TrimStart('~').Replace('/', '\\');
                return dataPath;
            }
            if (!string.IsNullOrEmpty(uncPath))
            {
                if (!uncPath.EndsWith("\\"))
                {
                    uncPath += "\\";
                }
                return uncPath;
            }

            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dataPath.TrimStart('\\'));
        }

        public string GetAnnexesRootPath()
        {
            var annexesDataPath = ConfigurationManager.AppSettings["compressAnnexesPath"];
            var annexesUncPath = ConfigurationManager.AppSettings["UNCCompressAnnexesPath"];
            if (!string.IsNullOrEmpty(annexesDataPath))
            {
                annexesDataPath = annexesDataPath.TrimStart('~').Replace('/', '\\');
                return annexesDataPath;
            }
            if (!string.IsNullOrEmpty(annexesUncPath))
            {
                if (!annexesUncPath.EndsWith("\\"))
                {
                    annexesUncPath += "\\";
                }
                return annexesUncPath;
            }
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, annexesDataPath.TrimStart('\\'));
        }

        private Stream GetBytesFromFileContent(Core.Contents.File file)
        {
            if (file == null) return null;

            var repName = file.RepositoryName;
            var rep = RepositoryService.GetRepository(repName);
            var a = rep.GetContent(file.Path);
            return a;
        }

        private string GetFileName(string name, string path = "")
        {
            var result = Encoding.ASCII.GetString(Encoding.Convert(Encoding.UTF8, Encoding.ASCII,
                Encoding.UTF8.GetBytes(name)));

            if (!string.IsNullOrEmpty(path) && !result.Contains(Path.GetExtension(path)))
            {
                result = string.Format("{0}{1}", result, Path.GetExtension(path));
            }

            return ReplaceIllegalCharactersFileName(result);
        }

        private static HtmlHelper GetNewHtmlHelper(ControllerContext controllerContext)
        {
            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                        new WebFormView(controllerContext, "View"),
                        new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            return helper;
        }

        private void AppendToLog(StringBuilder logBuilder, string message, bool appendLineBefore = false)
        {
            if (logBuilder != null)
            {
                if (appendLineBefore) logBuilder.AppendLine();
                logBuilder.AppendLine($"{DateTime.Now.ToString("yyyyMMdd_HHmmss")} - {message}");
            }
        }

        private string GetRootCompressFolderPath(Document document)
        {
            var year = document.DateCreated.Year.ToString("0000");
            var month = document.DateCreated.Month.ToString("00");
            var day = document.DateCreated.Day.ToString("00");
            return string.Format("{0}\\{1}\\{2}\\{3}", year, month, day, ReplaceIllegalCharactersFileName(document.Id + "_" + document.Code));
        }

        private string ReplaceIllegalCharactersFileName(string fileName)
        {
            string regexSearch = new string(Path.GetInvalidFileNameChars()) + new string(Path.GetInvalidPathChars());
            Regex r = new Regex(string.Format("[{0}]", Regex.Escape(regexSearch)));
            return r.Replace(fileName, "");
        }

        public IList<DocumentCompressed> GetDocumentsCompressedByCasefolderCode(string caseFolderCode)
        {
            return DocumentCompressedRepository.FindAll().Where(x => x.FolderCompressed.Code == caseFolderCode && x.IsRemove == false).ToList();
        }

        public DocumentCompressed GetDocumentCompressed(string code)
        {
            int rows = DocumentCompressedRepository.FindAllQueryOver().Where(x => x.Code == code && x.IsRemove == false).TotalCount ();
            if (rows >= 2)
                return DocumentCompressedRepository.FindAllQueryOver().Where(x => x.Code == code && x.IsRemove == false).Take(1).SingleOrDefault();

            return DocumentCompressedRepository.FindAllQueryOver().Where(x => x.Code == code && x.IsRemove == false).SingleOrDefault ();
        }

        public DocumentCompressed GetDocumentCompressed(Guid id)
        {
            return DocumentCompressedRepository.FindAll().FirstOrDefault(x => x.Id == id && x.IsRemove==false  );
        }

        public DocumentCompressed GetDocumentCompressedByAboxId(Guid aboxId)
        {
            return DocumentCompressedRepository.FindAllQueryOver().Where(x => x.AboxId == aboxId && x.IsRemove == false).SingleOrDefault();
        }

        public bool ExistDocumentCompressed(string code)
        {
            return DocumentCompressedRepository.FindAllQueryOver().Where(x => x.Code == code && x.IsRemove == false).RowCount() > 0;
        }

        public bool ExistFolderCompressed(string code)
        {
            return FolderCompressedRepository.FindAllQueryOver().Where(x => x.Code == code).RowCount() > 0;
        }

        public DataSourceCompress GetDataSourceCompress(string code)
        {
            return DataSourceCompressedRepository.FindAllQueryOver().Where(x => x.Code == code).SingleOrDefault();
        }

        public DocumentFieldCompressed GetDocumentFieldCompressed(string code)
        {
            return DocumentFieldCompressedRepository.FindAll().FirstOrDefault(x => string.Equals(x.Code, code));
        }

        public FolderFieldCompressed GetFolderFieldCompressed(string code)
        {
            return FolderFieldCompressedRepository.FindAll().FirstOrDefault(x => string.Equals(x.Code, code));
        }

        public DocumentTypeCompressed GetDocumentTypeCompressed(string code)
        {
            return DocumentTypeCompressedRepository.FindAll().FirstOrDefault(x => x.Code == code);
        }

        public DocumentTypeCompressed GetDocumentTypeCompressed(Guid id)
        {
            return DocumentTypeCompressedRepository.FindAll().FirstOrDefault(x => x.Id == id);
        }

        public FolderTypeCompressed GetFolderTypeCompressed(string code)
        {
            return FolderTypeCompressedRepository.FindAll().FirstOrDefault(x => x.Code == code);
        }

        public FolderTypeCompressed GetFolderTypeCompressed(Guid id)
        {
            return FolderTypeCompressedRepository.FindAll().FirstOrDefault(x => x.Id == id);
        }

        public FolderCompressed GetFolderCompressed(string code)
        {
            return FolderCompressedRepository.FindAll().FirstOrDefault(x => x.Code.ToLower() == code.ToLower());
        }
        public FolderCompressed GetFolderCompressed(Guid id)
        {
            return FolderCompressedRepository.FindAll().FirstOrDefault(x => x.Id == id);
        }

        public FolderCompressed GetFolderCompressedByAboxId(Guid id)
        {
            return FolderCompressedRepository.FindAll().FirstOrDefault(x => x.AboxId == id);
        }

        public DataSourceCompress GetDataSourceCompress()
        {
            return GetOrCreateDataSourceCompress("DbMigrador", "Db Historico", "Software MigradorDbHistorico", null);
        }

        public DocumentMainFileType GetMainFileTypeCompressed(string filePath, string rootPath)
        {

            var newFileName = Path.ChangeExtension(filePath, ".pdf");

            var newPath = Path.Combine(rootPath, newFileName);

            if (System.IO.File.Exists(newPath))
            {
                return DocumentMainFileType.Pdf;
            }

            newFileName = Path.ChangeExtension(filePath, ".pdf.swf");

            newPath = Path.Combine(rootPath, newFileName);

            if (System.IO.File.Exists(newPath))
            {
                return DocumentMainFileType.Swf;
            }

            var fileExtension = Path.GetExtension(filePath);

            if (fileExtension != null)
            {
                var baseExtension = fileExtension.Substring(1, fileExtension.Length - 1);

                if (baseExtension.ToLower().Equals("mht") || baseExtension.ToLower().Equals("mhtml"))
                {
                    return DocumentMainFileType.Mht;
                }

                if (baseExtension.ToLower().Equals("eml") || baseExtension.ToLower().Equals("msg"))
                {
                    return DocumentMainFileType.Mail;
                }

                if (baseExtension.ToLower().Equals("tiff") || baseExtension.ToLower().Equals("tif"))
                {
                    return DocumentMainFileType.Tif;
                }

                if (GlobalSettings.Current.SupportedImageExtensions.Contains(baseExtension.ToLower()))
                {
                    return DocumentMainFileType.Image;
                }

                if (GlobalSettings.Current.SupportedMediaExtensions.Contains(baseExtension.ToLower()))
                {
                    return DocumentMainFileType.Multimedia;
                }
                if (baseExtension.ToLower().Equals("html"))
                {
                    return DocumentMainFileType.Web;
                }

                if (new[] { "docx", "doc", "docm", "dotm", "dotx", "xlsx", "xlsb", "xls", "xlsm", "pptx", "ppsx", "ppt", "pps", "pptm", "potm", "ppam", "potx", "ppsm", "csv" }.Contains(baseExtension.ToLower()))
                {
                    return DocumentMainFileType.Document;
                }

                var mimeType = MimeHelper.MimeType(filePath);
                if ((mimeType != null && mimeType.ToLower() == MimeHelper.PlainTextMimeType) || baseExtension.ToLower() == "xml")
                {
                    return DocumentMainFileType.PlainText;
                }
            }

            return DocumentMainFileType.None;
        }
        public string LoadPlainTextData(string src)
        {
            var plainTextData = "";
            var file = GetFileStream(src, "");
            if (file != null)
            {
                var reader = new StreamReader(file);
                plainTextData = reader.ReadToEnd();
            }

            return plainTextData;
        }

        public Stream GetFileStream(string src, string rootPath = "")
        {
            if (src.StartsWith("\\")) src = src.Remove(0, 1);
            var path = Path.Combine(rootPath, src);
            if (!System.IO.File.Exists(path))
            {
                return null;
            }
            try
            {
                var rep = new FileRepository("", GetRootPath());
                return rep.GetContent(path);
            }
            catch (IOException)
            {
                return null;
            }
        }
        public IQueryable<DocumentCompressed> FindAllDocumentsCompressed()
        {
            return DocumentCompressedRepository.FindAll().Where (x=>x.IsRemove ==false );
        }


        public bool DeleDocumentCommpress(DocumentCompressed doc)
        {
            DocumentCompressedRepository.Delete(doc);
            return true;
        }
        public IQueryable<FolderCompressed> FindAllFoldersCompressed()
        {
            return FolderCompressedRepository.FindAll();
        }

        public  IQueryOver<DocumentCompressed, DocumentCompressed> FindAllDocumentsCompressedQueryOver()
        {
           
            return DocumentCompressedRepository.FindAllQueryOver().Where(X=>X.IsRemove ==false );
        }

        public IQueryOver<DocumentCompressed, DocumentCompressed> FindAllDocumentsCompressedOver()
        {

            return DocumentCompressedRepository.FindAllQueryOver();
        }

        public IQueryOver<FolderCompressed, FolderCompressed> FindAllFoldersCompressedQueryOver()
        {
            return FolderCompressedRepository.FindAllQueryOver();
        }

        public DocumentTypeCompressed GetOrCompressDocumentType(DocumentType documentType)
        {
            return GetOrCompressDocumentType(documentType, null);
        }

        public FolderTypeCompressed GetOrCompressFolderType(CaseFolderType casefolderType)
        {
            return GetOrCompressFolderType(casefolderType, null);
        }

        public void SaveOrUpdateDocumentCompressed(DocumentCompressed document)
        {
            DocumentCompressedRepository.SaveOrUpdate(document);
        }

        public void SaveOrUpdateFolderCompressed(FolderCompressed folder)
        {
            FolderCompressedRepository.SaveOrUpdate(folder);
        }

        public FolderCompressed GetOrCompressFolder(Folder folder)
        {
            return GetOrCompressFolder(folder, null);
        }

        public DocumentFieldCompressed GetOrCompressField(Field field)
        {
            return GetOrCompressField(field, null);
        }

        public FolderFieldCompressed GetOrCompressFolderField(Field field)
        {
            return GetOrCompressFolderField(field, null);
        }

        public DocumentFieldValueCompressed CompressAndAddFieldValue(FieldValue fieldValue, DocumentCompressed documentCompressed)
        {
            return CompressAndAddFieldValue(fieldValue, documentCompressed, null);
        }

        public FolderFieldValueCompressed CompressAndAddFolderFieldValue(FieldValue fieldValue, FolderCompressed folderCompressed)
        {
            return CompressAndAddFolderFieldValue(fieldValue, folderCompressed, null);
        }

        public DocumentFieldValueCompressed CompressAndAddFieldValue(string code, string value, DocumentCompressed documentCompressed, FieldValue fieldValue = null)
        {
            return CompressAndAddFieldValue(code, value, documentCompressed);
        }

        public DocumentFieldValueCompressed GetDocumentFieldValueCompressed(string fieldCode, string documentCode)
        {
            if (!string.IsNullOrEmpty(fieldCode) && !string.IsNullOrEmpty(documentCode))
            {
                return DocumentFieldValueCompressedRepository.FindAll().FirstOrDefault(x => fieldCode == x.FieldCompressed.Code && documentCode == x.DocumentCompressed.Code);
            }

            return null;
        }

        public FolderFieldValueCompressed GetFolderFieldValueCompressed(string fieldCode, string folderCode)
        {
            if (!string.IsNullOrEmpty(fieldCode) && !string.IsNullOrEmpty(folderCode))
            {
                return FolderFieldValueCompressedRepository.FindAll().FirstOrDefault(x => fieldCode == x.FieldCompressed.Code && folderCode == x.FolderCompressed.Code);
            }

            return null;
        }

        public bool AssignCaseFolderToContainer(Guid containerId, Guid folderId)
        {
            if (containerId != Guid.Empty && folderId != Guid.Empty)
            {
                var container = new ContainerFolderCompressed()
                {
                    ContainerId = containerId,
                    FolderCompressedId = folderId
                };

                ContainerFolderCompressedRepository.SaveOrUpdate(container);

                return true;
            }

            return false;
        }

        public bool RemoveCaseFolderToContainer(Guid folderId)
        {
            var container = GetContainerByFolder(folderId);
            if (container != null)
            {
                ContainerFolderCompressedRepository.Delete(container);

                return true;
            }

            return false;
        }

        public ContainerFolderCompressed GetContainerByFolder(Guid folderId)
        {
            return ContainerFolderCompressedRepository.FindAll().FirstOrDefault(x => x.FolderCompressedId == folderId);
        }

        public SetMetadataSerializerResult SetSerializedMetadata(XmlMetadataSerializer metadata, string code, Guid idContent, EntityTypeBase entityType, bool isTest, bool isDocument)
        {
            var result = new SetMetadataSerializerResult() { IsValid = true };

            if (metadata != null)
            {
                foreach (var m in metadata)
                {
                    var currentMetadata = m;

                    var field = CustomFieldService.GetField(currentMetadata.Key);

                    var metadataValue = m.Value;

                    var validationMessage = string.Empty;

                    if (field != null)
                    {
                        if (entityType != null && !string.IsNullOrEmpty(entityType.Entity))
                        {
                            if (entityType.Entity.ToLower().Equals("document") ||
                                entityType.Entity.ToLower().Equals("casefolder") ||
                                entityType.Entity.ToLower().Equals("container"))
                            {
                                validationMessage = field.ValidateValue(metadataValue, null);
                            }
                        }

                        if (string.IsNullOrEmpty(validationMessage))
                        {
                            if (field.Type == FieldType.MasterList)
                            {
                                // Caso especial para listas maestras, trabajamos con id en lugar de code, pues sino hay problemas con los popups
                                var masterListElement = CustomFieldService.FindAllMasterListElements().FirstOrDefault(x => x.Code == m.Value);

                                if (masterListElement != null)
                                {
                                    metadataValue = masterListElement.Id.ToString(CultureInfo.InvariantCulture);
                                }
                            }

                            if (field.Type.Equals("Folder") ||
                                field.Type.Equals("Organization") ||
                                field.Type.Equals("User") ||
                                field.Type.Equals("RoleLink"))
                            {
                                metadataValue = field.FormatValue(null, metadataValue);
                            }
                        }
                    }
                    else
                    {
                        validationMessage = "El campo no existe en abox";
                    }


                    if (!string.IsNullOrEmpty(validationMessage))
                    {
                        result.IsValid = false;
                        result.WarningMessages.Add(string.Format("Error de validación para el campo {0} de la entidad {1}: {2}", currentMetadata.Key, code, validationMessage));
                    }
                    else
                    {
                        if (!isTest)
                        {
                            bool existFieldInSchemas = true;
                            if (entityType != null)
                            {
                                // Validamos que el campo pertenezca al tipo del contenido
                                var schemas = CustomFieldService.FindAllSchemas(entityType);
                                existFieldInSchemas = schemas.Any(x => x.Fields.Contains(field));
                            }

                            if (existFieldInSchemas)
                            {
                                var fieldValue = new FieldValue();
                                fieldValue.Field = field;
                                fieldValue.Value = metadataValue;
                                fieldValue.RawValue = metadataValue;

                                if (isDocument)
                                {
                                    this.CompressAndAddFieldValue(fieldValue, this.GetDocumentCompressed(idContent));
                                }
                                else
                                {

                                    this.CompressAndAddFolderFieldValue(fieldValue, this.GetFolderCompressed(idContent));
                                }
                            }
                        }
                    }
                }
            }

            return result;
        }
    }
}
