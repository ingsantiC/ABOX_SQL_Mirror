using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Remoting.Messaging;
using Adapting.Core.Template;
using Org.BouncyCastle.Asn1.X509;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.security;
using JetBrains.Annotations;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Newtonsoft.Json;
using NHibernate.Util;
using Org.BouncyCastle.Ocsp;
using Org.BouncyCastle.Tsp;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Store;
using System.Globalization;



namespace Adapting.Document.Services
{
    using System.Text.RegularExpressions;
    using Core.Web.Helpers;
    using Utils;
    using Network;
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Security.Principal;
    using System.Text;
    using System.Threading;
    using System.Web;
    using System.Web.Mvc;
    using Core.Web.Models;
    using Common.Messaging;
    using Common.NH;
    using Common.Util;
    using Core.Application;
    using CodeGenerators.Context;
    using Common.Culture;
    using Common.Data;
    using Common.Events;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Providers;
    using Core.Contents;
    using Core.Data;
    using Core.Events;
    using Core.Membership;
    using Core.Metadata;
    using Core.Tasks;
    using Core.Web.Extensions;
    using Core.Web.Providers;
    using Core.Web.Settings;
    using Domain;
    using Domain.Compress;
    using Microsoft.Practices.ServiceLocation;
    using Core.Workflow;
    using NHibernate;
    using NHibernate.Transform;
    using File = Core.Contents.File;
    using Adapting.Document.Data;
    using Exceptions;
    using Core.Interfaces;
    using FluentNHibernate.Utils;
    using Network.Services;
    using System.Reflection;
    using Syncfusion.Pdf.Barcode;
    using Adapting.Document.Serializers;
    using OfficeOpenXml.Drawing;
    using System.Configuration;
    using Adapting.Document.Helpers;
    using Syncfusion.XlsIO;
    using Syncfusion.OfficeChartToImageConverter;
    using Syncfusion.Presentation;
    using Syncfusion.Pdf;
    using NHibernate.Burrow;

    public class DocumentService : IDocumentService
    {

        private IUserService _userService;
        private IUserService UserService { get { return this._userService ?? (this._userService = ServiceLocator.Current.GetInstance<IUserService>()); } }
        private IContentRepository<Document> DocumentRepository { get; set; }

        private IContentRepository<Folder> FolderRepository { get; set; }

        private IRepository<DocumentType> DocumentTypeRepository { get; set; }

        private IContentRepository<CaseFolder> CaseFolderRepository { get; set; }

        public IContentRepository<StaticContent> StaticContentRepository { get; set; }

        private IRepository<CaseFolderType> CaseFolderTypeRepository { get; set; }

        private IRepository<FolderType> FolderTypeRepository { get; set; }

        private IRepository<CaseFolderElement> CaseFolderElementRepository { get; set; }

        private IRepository<CaseFolderHolder> CaseFolderHolderRepository { get; set; }

        private IRepository<StaticContentLog> StaticContentLogRepository { get; set; }

        public IRepository<ContentRelation> ContentRelationRepository { get; set; }

        private IRepository<IModule> ModuleRepository { get; set; }

        private IRepository<Field> FieldRepository { get; set; }

        private IRepository<FieldValue> FieldValueRepository { get; set; }

        public IRepositoryService RepositoryService { get; set; }

        public IWorkflowService WorkflowService { get; set; }

        public IRepository<WorkflowLog> WorkflowLogRepository { get; set; }

        public IRepository<Keyword> KeywordRepository { get; set; }

        public IRepository<File> FileRepository { get; set; }

        public CodeGenerationProvider CodeGenerationProvider { get; set; }

        public StaticContentCodeGenerator ContentCodeGenerator { get; set; }

        public IRepository<Role> RoleRepository { get; set; }

        public IRepository<User> UserRepository { get; set; }

        public IRepository<ContentPermission> ContentPermissionRepository { get; set; }

        public IRepository<EventLog> EventLogRepository { get; set; }

        public IRepository<Task> TaskRepository { get; set; }

        public IRepository<ConfigurationEntry> ConfigurationEntryRepository { get; set; }

        public IRepository<ServiceCasefolderState> ServiceContainerStateRepository { get; set; }
        public IRepository<ContainerCaseFolder> ContainerCaseFolderRepository { get; set; }

        public IAuthorizationService AuthorizationService { get; set; }

        public IContentService ContentService { get; set; }

        public IAuditService AuditService { get; set; }

        public ITaskService TaskService { get; set; }

        public ContentPresentationProvider PresentationProvider { get; set; }

        public ICustomFieldService CustomFieldService { get; set; }
        public IRepository<Class> ClassRepository { get; set; }

        public IFileService FileService { get; set; }

        private ITrdVersionService _trdVersionService;

        private ITrdVersionService TrdVersionService
        {
            get
            {
                return _trdVersionService ??
                    (_trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>());
            }
        }

        public void Initialize()
        {
            // TODO :: Completar la inicialización si es necesaria
        }

        public DocumentService(IContentRepository<Document> documentRepository, IContentRepository<Folder> folderRepository, IRepository<DocumentType> documentTypeRepository, IContentRepository<CaseFolder> caseFolderRepository, IRepository<CaseFolderType> caseFolderTypeRepository, IRepository<CaseFolderElement> caseFolderElementRepository, IRepository<CaseFolderHolder> caseFolderHolderRepository, IRepository<StaticContentLog> staticContentLogRepository, IRepository<ContentRelation> contentRelationRepository, IRepository<IModule> moduleRepository, IRepository<Field> fieldRepository, IRepository<FieldValue> fieldValueRepository, IRepository<WorkflowLog> workflowLogRepository, IRepositoryService repositoryService, IRepository<Keyword> keywordRepository, IRepository<File> fileRepository, IRepository<Role> roleRepository, IRepository<User> userRepository, IRepository<ContentPermission> contentPermissionRepository, IRepository<Task> taskRepository, IRepository<EventLog> eventLogRepository, IRepository<ConfigurationEntry> configurationEntryRepository, IRepository<FolderType> folderTypeRepository, IRepository<Class> classRepository, IRepository<ServiceCasefolderState> serviceContainerStateRepository, IRepository<ContainerCaseFolder> containerCaseFolderRepository)
        {
            DocumentRepository = documentRepository;
            FolderRepository = folderRepository;
            DocumentTypeRepository = documentTypeRepository;
            CaseFolderRepository = caseFolderRepository;
            CaseFolderElementRepository = caseFolderElementRepository;
            CaseFolderTypeRepository = caseFolderTypeRepository;
            CaseFolderHolderRepository = caseFolderHolderRepository;
            ContentRelationRepository = contentRelationRepository;
            StaticContentLogRepository = staticContentLogRepository;
            ModuleRepository = moduleRepository;
            FieldRepository = fieldRepository;
            FieldValueRepository = fieldValueRepository;
            WorkflowLogRepository = workflowLogRepository;
            RepositoryService = repositoryService;
            KeywordRepository = keywordRepository;
            FileRepository = fileRepository;
            RoleRepository = roleRepository;
            UserRepository = userRepository;
            ContentPermissionRepository = contentPermissionRepository;
            EventLogRepository = eventLogRepository;
            TaskRepository = taskRepository;
            ConfigurationEntryRepository = configurationEntryRepository;
            FolderTypeRepository = folderTypeRepository;
            ClassRepository = classRepository;

            ContainerCaseFolderRepository = containerCaseFolderRepository;
            ServiceContainerStateRepository = serviceContainerStateRepository;
        }
        public Document ConvertToActiveCcompressDocument(DocumentCompressed documentCompressed, string InactiveFileRootPath, string AnnexesRootPath,
                                string ActiveFileRootPath, IList<DocumentFieldValueCompressed> fieldValueCompresseds, IList<AnnexedCompressed> annexeds,
                                List<CompressedDocumentRelation> documentRelations, Controller controller, ref string message)
        {
            string path = documentCompressed.DocumentFilePath;
            string FullInactivePath = "";

            if (!string.IsNullOrEmpty(path))
            {
                FullInactivePath = Path.Combine(InactiveFileRootPath, path);
            }
            if (!System.IO.File.Exists(FullInactivePath))
            {
                message=" El anexo principal del documento con codigo " + documentCompressed.Code + " no se encuentra en el repossitorio orfeo;";
                return null;
            }

            //Validacion del tamaño del archivo

            int sizeConfig = GlobalSettings.Current.MaxFileSize;
            FileInfo streamMainFile = new FileInfo(FullInactivePath);
            if (streamMainFile.Length > sizeConfig)
            {
                message = $"El anexo principal del documento con codigo {documentCompressed.Code} supera el limite de peso para archivos de la instalacion";
                return null;
            }


            File file = null;
            System.IO.FileInfo info = null;
            var activepath = DateTime.Now.Year + "\\" + DateTime.Now.Month + "\\" + DateTime.Now.Day;
            var fileName = Path.GetFileName(FullInactivePath);
            string FullActivePath = Path.Combine(ActiveFileRootPath, activepath);
            var dir = FullActivePath;
            if (!System.IO.Directory.Exists(dir))
            {
                System.IO.Directory.CreateDirectory(dir);
            }
            activepath = activepath + "\\" + fileName;
            FullActivePath = FullActivePath + "\\" + fileName;
            System.IO.File.Copy(FullInactivePath, FullActivePath, true);
            info = new System.IO.FileInfo(FullActivePath);
            file = new File
            {
                MimeType = MimeHelper.MimeType(FullActivePath),
                Name = info.Name,
                Size = info.Length,
                Code = info.Name,
                RepositoryName = DocumentModule.DocumentRepository,
                AuthorName = documentCompressed.Author,
                Path = activepath ,
                DateCreated = DateTime.Now
            };
            file = ContentService.SaveFile(file);            
            FolderCompressed folderCompressed = documentCompressed.FolderCompressed;
            CaseFolder folder = folderCompressed != null ? GetCaseFolder(folderCompressed.Code) : null;
            if (folder == null)
            {
                throw new Exception(controller.Resource("Core, CaseFoldersNoFoundInActive"));
            }
            EntityTypeBase type = GetDocumentType(documentCompressed, folder);
            if (type == null)
            {
                throw new Exception(controller.Resource("Document,DocumentTypeNotFound"));
            }
         
            Document document = new Document
            {
                Title = new CultureString("es-ES", documentCompressed.Name),
                Description = new CultureString("es-ES", "Documento reactivado"),
                EntityType = type,
                Parent = folder,
                MainFile = file,
                DateModified = documentCompressed.DateModified.ToLocalTime(),
                RiskLevelInformation = documentCompressed.LevelRisk,
                Author = documentCompressed.Author,
                Code = documentCompressed.Code,
                IsActiveVersion = true,
                Mode = DocumentRegistryMode.Normal,
                VersionSerieId = Guid.NewGuid(),
                OfficialDate = documentCompressed.OfficialDate,
                VersionLabel = "1.0",
                WorkflowStateDate = DateTime.Now.ToUniversalTime(),
                WorkflowState = "WorkDone",
                VersionDetail = "Orignal document",
            };

            foreach (var anexCompress in annexeds)
            {
                FullInactivePath = Path.Combine(AnnexesRootPath, anexCompress.Path);
                if (System.IO.File.Exists(FullInactivePath))
                {
                    FileInfo streamAnnex = new FileInfo(FullInactivePath);
                    if (streamAnnex.Length > sizeConfig)
                    {
                        message = $"El anexo secundario con codigo {anexCompress.Code} supera el limite de peso para archivos de la instalacion";
                        return null;
                    }

                    info = null;
                    activepath = DateTime.Now.Year + "\\" + DateTime.Now.Month + "\\" + DateTime.Now.Day;
                    fileName = Path.GetFileName(FullInactivePath);
                    activepath = activepath + "\\" + fileName;
                    FullActivePath = Path.Combine(ActiveFileRootPath, activepath);
                    System.IO.File.Copy(FullInactivePath, FullActivePath, true);
                    info = new System.IO.FileInfo(FullActivePath);
                    file = new Annex
                    {
                        Parent = document,
                        MimeType = MimeHelper.MimeType(FullActivePath),
                        Name = info.Name,
                        Size = info.Length,
                        Code = info.Name,
                        AuthorName = documentCompressed.Author,
                        Path = activepath,
                        RepositoryName = DocumentModule.DocumentRepository,
                        DateCreated = DateTime.Now
                    };
                    document.AddChildren(file);
                    //file = ContentService.SaveFile(file);
                }
                else
                {
                    message = message + "El anexo secundario " + anexCompress.Code + " no existe en el repositorio orfeo;";
                }
            }

            //Asignar datos de captura
            SetCaptureValues(document, "FundInactive", "Documento reactivado");
            SetRegistryCaptureValues(document, "FundInactive", document.Code);

            document = this.SaveDocument(document, true);
            HomologateFieldValueCompressInFieldValue(document, fieldValueCompresseds);

           
            foreach (CompressedDocumentRelation relation in documentRelations)
            {
                var source = this.GetDocument(relation.Source.Code);
                var target = relation.Target.IsRemove ? GetDocument(relation.Target.Code) : null;
                RelationType relationType = null;
                var code = !relation.Target.IsRemove ? relation.Code : "";
                if (target != null)
                {
                    relationType = ContentService.GetRelationType(source, target);
                }
                ContentRelation contentRelation = new ContentRelation { Relationinactive = true, Source = source, Target = target, RelationType = relationType, Code = code };
                ContentService.SaveContentRelation(contentRelation);
            }
            return document;
        }
        private void HomologateFieldValueCompressInFieldValue(Document doc, IList<DocumentFieldValueCompressed> fieldValueCompresseds)
        {
            List<FieldValue> FieldValues = new List<FieldValue>();
            string valueremitente = "";
            string valuemigration = "";
            foreach (var fieldValueCompress in fieldValueCompresseds)
            {
                DocumentFieldCompressed fieldcompress = fieldValueCompress.FieldCompressed;
                string code = fieldcompress.Code;
                switch (code)
                {
                    case "fun":
                        {
                            valueremitente = valueremitente + fieldcompress.Name + ";" + fieldValueCompress.Value.Replace("\r", "") + "#";
                            break;
                        }
                    case "esp":
                        {
                            valueremitente = valueremitente + fieldcompress.Name + ";" + fieldValueCompress.Value.Replace("\r", "") + "#";
                            break;
                        }
                    case "remitente":
                        {
                            valueremitente = valueremitente + fieldcompress.Name + ";" + fieldValueCompress.Value.Replace("\r", "") + "#";
                            break;
                        }
                    case "predio":
                        {
                            valueremitente = valueremitente + fieldcompress.Name + ";" + fieldValueCompress.Value.Replace("\r", "") + "#";
                            break;
                        }
                    case "captureData.InfoMigracion":
                        {
                            var values = fieldValueCompress.Value.Replace("\r", "").Split('#');
                            for (var i = 0; i <= values.Length - 2; i++)
                            {

                                valuemigration = valuemigration + values[i] + "#";

                            }
                            break;
                        }
                    default:
                        {
                            valuemigration = valuemigration + fieldcompress.Name + ";" + fieldcompress.Code + ";" + fieldValueCompress.Value + "#";
                            break;
                        }
                }
            }

            if (!string.IsNullOrEmpty(valueremitente)) doc.SetFieldValue(CustomFieldService.GetField("Doc.Remitente.Consol"), valueremitente);

            if (!string.IsNullOrEmpty(valuemigration)) doc.SetFieldValue(CustomFieldService.GetField("captureData.InfoMigracion"), valuemigration);

        }
        DocumentType GetDocumentType(DocumentCompressed documentCompressed, CaseFolder folder)
        {
            var arr = documentCompressed.Code.ToArray();
            string DocumentCode = arr.GetValue(arr.Length - 1).ToString();
            FolderCompressed folderCompressed = documentCompressed.FolderCompressed;
            DocumentType type = this.FindAllDocumentTypes().Where(x => x.Code == (documentCompressed.DocumentTypeCompressed != null ? documentCompressed.DocumentTypeCompressed.Code : documentCompressed.Trd != null ?
                                documentCompressed.Trd.Code : string.Empty)).FirstOrDefault();
            if (type == null)
            {
                string ParentEntityCode = folder.EntityType.Code;
                switch (DocumentCode)
                {
                    case "1":
                        {
                            ParentEntityCode = ParentEntityCode + ".G" + DocumentCode + ".S";
                            break;
                        }
                    case "2":
                        {
                            ParentEntityCode = ParentEntityCode + ".G" + DocumentCode + ".E";
                            break;
                        }
                    case "3":
                    case "4":
                    case "5":
                    case "6":
                    case "8":
                        {
                            ParentEntityCode = ParentEntityCode + ".G" + DocumentCode + ".I";
                            break;
                        }


                }
                type = this.FindAllDocumentTypes().Where(x => x.Code == ParentEntityCode).FirstOrDefault();
            }
            return type;

        }

        public DocumentType GetDocumentType(Guid id)
        {
            return DocumentTypeRepository.Get(id);
        }

        public DocumentType GetDocumentType(string code)
        {
            var docsType = DocumentTypeRepository.FindAll().Where(x => x.Code == code).ToList();

            if (!docsType.Any())
                return null; 

            if (docsType.Count == 1)
                return docsType.First(); 

            var trdVersionActive = TrdVersionService.TrdVersions.FirstOrDefault(x => x.IsActive);

            if (trdVersionActive != null)
            {
                var filtered = docsType.Where(x => x.TrdVersionId == trdVersionActive.Id)
                                   .ToList();

                if (filtered.Count == 1)
                    return filtered.First();

                if (filtered.Count > 1)
                {
                    return filtered.OrderByDescending(x => x.DateCreated).FirstOrDefault();
                }
            }

            return docsType.FirstOrDefault();
        }

        public DocumentType SaveDocumentType(DocumentType documentType)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingDocumentType(documentType, e);

            if (!e.Cancel)
            {
                if (documentType.VersionId == Guid.Empty)
                {
                    documentType.VersionId = ToolsTrdVersion.GetActiveVersionId();
                }

                //Añadimos TrdVersionId
                var trdVersionActive = TrdVersionService.TrdVersions.Where(x => x.IsActive).FirstOrDefault();
                if (trdVersionActive != null && documentType.TrdVersionId == Guid.Empty)
                {
                    documentType.TrdVersionId = trdVersionActive.Id;
                }

                var savedDocumentType = DocumentTypeRepository.SaveOrUpdate(documentType);

                OnAfterSavingDocumentType(documentType, e);

                return savedDocumentType;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public DocumentType UpdateDocumentType(DocumentType documentType)
        {
            return DocumentTypeRepository.SaveOrUpdate(documentType);
        }
        public ChangeEntityTypeResult ChangeDocumentType(Document document, DocumentType documentType, bool generateChangeDocumentTypeLog = true)
        {
            var result = new ChangeEntityTypeResult { IsSuccess = true };

            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }

            var isParentClosed = (document.Folder != null && document.Folder.IsClosed);

            if (isParentClosed)
            {
                result.IsSuccess = false;
                //Este mensaje esta en ("Document, ClosedFolder") pero actualmente no se puede acceder a los recursos desde la capa de servicio
                result.Message = "Disculpe, no se pueden crear o editar contenidos en un expediente/carpeta cerrada";

                return result;
            }

            var allDocumentVersions = GetAllDocumentVersions(document.Code);

            foreach (var doc in allDocumentVersions)
            {
                var oldDocumentTypeName = doc.EntityType.Name;

                if (documentType == null)
                {
                    throw new ArgumentNullException(nameof(documentType));
                }

                if (doc.EntityType.Code == documentType.Code)
                {
                    result.IsSuccess = false;
                    result.Message = "El tipo documental es el mismo";

                    return result;
                }

                var isAnotherWorkflow = documentType.AssociatedWorkflowId != doc.WorkflowId;
                doc.EntityType = documentType;

                // Defecto #5314
                //if (DocumentSettings.Current.HasRecords) 
                //{
                //    // Marcamos un documento como record si el tipo acepta records y el documento tiene anexo
                //    //if (DocumentSettings.Current.HasRecords && documentType.Record && doc.MainFile != null)
                //    //{
                //    //    doc.IsRecord = true;
                //    //    doc.RecordDateCreated = DateTime.Now.ToUniversalTime();
                //    //    doc.RecordAuthor = doc.Author;
                //    //    doc.RecordDateHashChecked = DateTime.Now.ToUniversalTime();
                //    //}
                //}

                var existState =
                    WorkflowService.GetAllStates(documentType.AssociatedWorkflow).Any(
                        x => x.StateName == doc.WorkflowState);

                // Si el workflow del nuevo tipo es diferente, ejecutamos acciones
                if (isAnotherWorkflow && !existState/*&& !document.IsDraft*/)
                {
                    var initialState = WorkflowService.GetAllPossibleInitialStates(doc).FirstOrDefault();

                    if (initialState != null)
                    {
                        doc.WorkflowState = initialState.StateName;
                    }

                    var context = new WorkflowContextBase(doc.WorkflowState, string.Empty, HttpContext.Current.User)
                    {
                        Comments = new CultureString("es-ES", "Nuevo workflow"),
                        Content = doc
                    };

                    var contextResult = WorkflowService.OnCreateItemWithWorkflow(doc, context);

                    if (contextResult.IsExceptionThrown)
                    {
                        result.IsSuccess = false;
                        result.Message = "Ha habido un error al ejecutar alguna acción o guarda del worklfow: " +
                                            contextResult.Exception;

                        return result;
                    }

                    if (contextResult.IsSuccess && !string.IsNullOrEmpty(contextResult.Message))
                    {
                        result.IsSuccess = true;
                        result.Message = contextResult.Message;
                    }
                }

                doc.DateModified = DateTime.Now.ToUniversalTime();
                SaveDocument(doc, false);

                //if (result.IsSuccess && generateChangeDocumentTypeLog)
                //{
                //    var userName = HttpContext.Current != null ? HttpContext.Current.User.Identity.Name : string.Empty;

                //    var docTitle = doc.ToString();
                //    if (docTitle.Length > 255)
                //    {
                //        docTitle = docTitle.Substring(0, 255);
                //    }

                //    // Guardamos manualmente el log de auditoría
                //    var eventLog = new EventLog
                //    {
                //        Action = EventAction.Update,
                //        Date = DateTime.Now.ToUniversalTime(),
                //        Ip = System.Web.Hosting.HostingEnvironment.IsHosted && HttpContext.Current != null ? HttpContext.Current.Request.UserHostAddress : "127.0.0.1",
                //        Target = doc.GetType().FullName,
                //        TargetName = docTitle,
                //        TargetId = doc.Id,
                //        Module = "document",
                //        UserName = userName,
                //        Description = string.Empty,
                //        Parameters = new XmlData(string.Format("<data><item><name>DocumentType</name><type>Adapting.Document.Domain.DocumentType</type><value>{0}</value><oldValue>{1}</oldValue></item></data>", doc.EntityType.Name.SingleString, oldDocumentTypeName.SingleString))
                //    };

                //    EventLogRepository.SaveOrUpdate(eventLog);
                //}
            }

            return result;
        }

        public bool DeleteDocumentType(DocumentType documentType)
        {
            var e = new DeleteEventArgs();

            OnDeletingDocumentTypeValidation(documentType, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingDocumentType(documentType, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            // Le asignamos como padre de los hijos del elemento a borrar al padre de este
            if (documentType.Children.Count > 0)
            {
                foreach (var type in documentType.Children)
                {
                    documentType.Parent.AddChildren(type);
                }
                this.DocumentTypeRepository.Update(documentType.Parent as DocumentType);
            }

            DocumentTypeRepository.Delete(documentType);

            return true;
        }

        public bool DeleteDocumentType(Guid id)
        {
            return this.DeleteDocumentType(DocumentTypeRepository.Get(id));
        }

        public IQueryable<DocumentType> FindAllDocumentTypes()
        {
            return DocumentTypeRepository.FindAll().Where(x => !x.Inactive);
        }

        public IQueryable<DocumentType> FindAllDocumentTypesWithInactive()
        {
            return DocumentTypeRepository.FindAll();
        }

        public IQueryable<DocumentType> FindAllDocumentTypesWithImage(Guid imageGuid)
        {
            return DocumentTypeRepository.Where(x => x.Image == imageGuid);
        }

        public string FindAllDocumentTypesInCasefolderFormatted(CaseFolder caseFolder)
        {
            var documentsTypes = DocumentRepository.FindAll().Where(x => x.Parent.Id.Equals(caseFolder.Id)).Select(x => x.EntityType.Code).Distinct();
            var codes = "";
            var linea = "";
            foreach (var documentsType in documentsTypes)
            {
                linea += documentsType + ",";
                codes += documentsType + ",";

                //Se van construyendo líneas de mínimo 40 carácteres y luego se hace el salto de linea
                if (linea.Length >= 40)
                {
                    codes += "</br>";
                    linea = "";
                }
            }

            //Quitar la última coma y/o salto de línea
            if (codes.EndsWith(",</br>")) codes = codes.Substring(0, codes.Length - 6);
            if (codes.EndsWith(",")) codes = codes.Substring(0, codes.Length - 1);

            return codes;
        }

        public IEnumerable<DocumentType> FindAllDocumentTypesFiltered(string substring, string regularExpression)
        {
            substring = substring.ToLower();
            var doctypes = DocumentTypeRepository.Where(x => (x.Code.ToLower().Contains(substring) || x.Name.SingleString.ToLower().Contains(substring)) && !x.IsLocked).ToList();
            if (!string.IsNullOrEmpty(regularExpression))
            {
                var expReg = new Regex(@"^" + regularExpression + "$");
                return doctypes.Where(x => expReg.IsMatch(x.Code));
            }
            return doctypes;
        }

        public IEnumerable<DocumentType> FindAllDocumentTypesFiltered(DocumentType documentTypeParent, string substring, bool includeChildren, string regularExpression)
        {
            var list = new List<DocumentType>();
            var reg = new Regex("[^a-zA-Z0-9 ]");

            string docTypeParentCodeNorm = documentTypeParent.Code.ToLower().Normalize(NormalizationForm.FormD);
            string docTypeParentCodeSinAcen = reg.Replace(docTypeParentCodeNorm, "");

            string docTypeParentNameNorm = documentTypeParent.Name.SingleString.ToLower().Normalize(NormalizationForm.FormD);
            string docTypeParentNameSinAcen = reg.Replace(docTypeParentNameNorm, "");

            if ((docTypeParentCodeSinAcen.Contains(substring) ||
                 docTypeParentNameSinAcen.Contains(substring)) && !documentTypeParent.IsLocked)
            {
                if (!string.IsNullOrEmpty(regularExpression) && !documentTypeParent.Children.Any())
                {
                    var expReg = new Regex(@"^" + regularExpression + "$");
                    if (expReg.IsMatch(documentTypeParent.Code))
                    {
                        list.Add(documentTypeParent);
                    }
                }
                else
                {
                    list.Add(documentTypeParent);
                }
            }

            if (includeChildren)
            {
                foreach (var child in documentTypeParent.Children)
                {
                    list.AddRange(FindAllDocumentTypesFiltered(child as DocumentType, substring, true, regularExpression));
                }
            }
            return list;
        }

        /// <summary>
        /// Obtiene todos los tipos documentales usando QueryOver
        /// </summary>
        /// <returns></returns>
        public IQueryOver<DocumentType, DocumentType> FindAllQueryDocumentTypes()
        {
            return this.DocumentTypeRepository.FindAllQueryOver().Where(x => !x.Inactive);
        }

        /// <summary>
        /// Obtiene todos los tipos documentales usando QueryOver
        /// </summary>
        /// <returns></returns>
        public IQueryOver<DocumentType, DocumentType> FindAllQueryDocumentTypesWithInactive()
        {
            return this.DocumentTypeRepository.FindAllQueryOver();
        }

        public IList<DocumentType> FindAllRootDocumentTypes()
        {
            return (from type in DocumentTypeRepository.FindAll()
                    where type.Parent == null
                    select type).ToList();
        }

        /// <summary>
        /// Obtiene todos los tipos documentales que no son descendientes del tipo pasado como parámetro
        /// </summary>
        /// <param name="documentType"></param>
        /// <returns></returns>
        public IList<DocumentType> FindPossibleParentDocumentTypes(DocumentType documentType)
        {
            var documentTypes = DocumentTypeRepository.FindAll().OrderBy(c => c.Name).ToList();

            documentTypes.Remove(documentType);

            var documentTypesToRemove = new List<DocumentType>();
            foreach (var d in documentTypes)
            {
                var pointer = d;
                if (pointer != null)
                {
                    while (pointer.Parent != documentType && pointer.Parent != null)
                    {
                        pointer = pointer.Parent as DocumentType;
                    }

                    if (pointer.Parent != null)
                    {
                        documentTypesToRemove.Add(d);
                    }
                }
            }

            foreach (var f in documentTypesToRemove)
            {
                documentTypes.Remove(f);
            }

            return documentTypes;
        }

        public IList<DocumentType> FindDocumentTypesByCodeExceptActual(string code, Guid id)
        {
            return DocumentTypeRepository.FindAll().Where(x => x.Code == code && x.Id != id).ToList();
        }

        public IList<DocumentType> FindAllDocumentTypeByParent(DocumentType parentDocumentType)
        {
            return DocumentTypeRepository.Where(x => x.Parent == parentDocumentType && !x.Inactive).ToList();
        }

        public IList<DocumentType> FindAllDocumentTypeWithInactiveByParent(DocumentType parentDocumentType)
        {
            return DocumentTypeRepository.Where(x => x.Parent == parentDocumentType).ToList();
        }

        public IEnumerable<DocumentType> FindAllDocumentTypeByParentAndCode(DocumentType parentDocumentType, string regularExpression)
        {
            var expReg = new Regex(@"^" + regularExpression + "$");
            var typesByParent = DocumentTypeRepository.Where(x => x.Parent == parentDocumentType).ToList();
            return typesByParent.Where(x => x.Children.Any() || expReg.IsMatch(x.Code));
        }

        public IList<DocumentType> CalculateAllParentsDocumentsTypes(DocumentType documentType)
        {
            var list = new List<DocumentType>();

            if (documentType.Parent != null)
            {
                list.Add(documentType.Parent as DocumentType);
                list.AddRange(CalculateAllParentsDocumentsTypes(documentType.Parent as DocumentType));
            }

            return list;
        }

        public IList<DocumentType> GetAllLockedDocumentTypes()
        {
            return DocumentTypeRepository.FindAll().Where(x => x.IsLocked).ToList();
        }

        public Document GetDocument(Guid id)
        {
            return DocumentRepository.Get(id);
        }

        public Document GetDocument(string code)
        {
            return (from doc in DocumentRepository.FindAll()
                    where doc.Code == code && doc.IsActiveVersion
                    select doc).FirstOrDefault();
        }

        public Document GetDocument(string code, string versionLabel)
        {
            return (from doc in DocumentRepository.FindAll()
                    where doc.Code == code && doc.VersionLabel == versionLabel
                    select doc).FirstOrDefault();
        }

        [Obsolete("Usar SaveDocument(Document document, bool rebuildHierachie, bool withEvents)")]
        public Document SaveDocument(Document document)
        {
            return SaveDocument(document, false, true);
        }

        public Document SaveDocument(Document document, bool rebuildHierachie)
        {
            return SaveDocument(document, rebuildHierachie, true);
        }

        public Document SaveDocument(Document document, bool rebuildHierachie, bool withEvents, bool changeDateModified = true)
        {
            // Se revisa si el documento tiene un fieldValue para cada uno de los metadatos
            CheckMetadataFieldFromDocumentType(document);

            // Si no se ha indicado carpeta, establecemos la de por defecto del tipo, y en su defecto Inbox
            document.Folder = SetFolderToDocument(document);

            //metoco que cuenta las paginas del fichero y las agrega a un metadato
            CountPagesAnnexe(document);

            var e = new SaveEventArgs();

            if (withEvents)
            {
                OnBeforeSavingDocument(document, e);
            }

            //Crear y mover a subcarpeta, si el tipo tiene activo el automatismo. 
            if (document.Folder.EntityType.Entity.ToLower() == "folder")
            {
                var folderType = GetFolderType(document.Folder.EntityType.Id);

                if (folderType != null && folderType.FolderAutomatismDocuments)
                {
                    var newFolder = CreateAutomaticSubFolder(document, document.Folder);
                    if (newFolder != null)
                    {
                        if (newFolder.EntityType.Entity.ToLower() == "casefolder")
                        {
                            if (!MoveDocumentToFreeHolder((CaseFolder)newFolder, document))
                            {
                                //Mover el documento al expediente, sino hay holder libre
                                newFolder.AddChildren(document);
                            }
                        }
                        else
                        {
                            newFolder.AddChildren(document);
                        }
                    }
                }
            }

            if (!e.Cancel)
            {
                var savedDocument = SaveDocumentRepository(document, rebuildHierachie, changeDateModified);

                if (withEvents)
                {
                    OnAfterSavingDocument(document, e);
                }
                return savedDocument;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        //Este metodo esta repetido en un helper llamado CustomFieldExtensions, se deberia dejar solo uno
        private static void CheckMetadataFieldFromDocumentType(StaticContent scontent)
        {
            if (scontent is ITypedNode)
            {
                var entityType = ((ITypedNode)scontent).EntityType;
                var schemas = GetAllSchemasType(entityType);

                foreach (var schema in schemas)
                {
                    foreach (var field in schema.Fields)
                    {
                        if (!scontent.FieldValues.Any(x => x.Field.Code == field.Code))
                        {
                            scontent.FieldValues.Add(new FieldValue
                            {
                                Field = field,
                                Value = field.DefaultValue
                            });
                        }
                    }
                }
            }
        }

        private static IEnumerable<Schema> GetAllSchemasType(EntityTypeBase type)
        {
            var schemaList = new List<Schema>();

            if (type != null)
            {
                var propInfo = type.GetType().GetProperty("Parent");

                if (propInfo != null)
                {
                    var parent = propInfo.GetValue(type, null);
                    if (parent != null)
                    {
                        schemaList.AddRange(GetAllSchemasType((EntityTypeBase)parent));
                    }
                }

                schemaList.AddRange(type.Schemas);
            }

            return schemaList;
        }

        private Document SaveDocumentRepository(Document document, bool hasParentChange)
        {
            return SaveDocumentRepository(document, hasParentChange, true);
        }

        private Document SaveDocumentRepository(Document document, bool hasParentChange, bool changeDateModified = true)
        {
            if (changeDateModified)
                document.DateModified = DateTime.Now.ToUniversalTime();
            if (document.Description == null)
            {
                document.Description = new CultureString(CultureInfo.CurrentUICulture.Name, string.Empty);
            }
            if (document.Class != null && document.Class.Id != Guid.Empty)
            {
                switch (document.Class.Mode.ToLower())
                {
                    case "normal":
                        document.Mode = DocumentRegistryMode.Normal;
                        break;
                    case "in":
                        document.Mode = DocumentRegistryMode.In;
                        break;
                    case "out":
                        document.Mode = DocumentRegistryMode.Out;
                        break;
                    default:
                        document.Mode = DocumentRegistryMode.Normal;
                        break;
                }
            }
            else if (document.EntityType.Class != null && document.EntityType.Class.Id != Guid.Empty)
            {
                document.Class = document.EntityType.Class;
                switch (document.EntityType.Class.Mode.ToLower())
                {
                    case "normal":
                        document.Mode = DocumentRegistryMode.Normal;
                        break;
                    case "in":
                        document.Mode = DocumentRegistryMode.In;
                        break;
                    case "out":
                        document.Mode = DocumentRegistryMode.Out;
                        break;
                    default:
                        document.Mode = DocumentRegistryMode.Normal;
                        break;
                }
            }

            if (document.Id == Guid.Empty && !ValidateMetadataCapture(document))
            {
                throw new Exception("No se puede guardar debido a que los metadatos de captura se encuentran vacios");
            }

            var savedDocument = DocumentRepository.SaveOrUpdateContent(document, hasParentChange);

            if (hasParentChange)
            {
                //Modificamos la fecha de modificación del padre del documento.
                var parent = savedDocument.Parent;
                parent.DateModified = DateTime.Now;
                var folderToSave = parent as Folder;
                if (folderToSave != null)
                {
                    FolderRepository.SaveOrUpdate(folderToSave);
                }
            }

            if (!document.NotRecalculatePermission)
            {
                if (!AuthorizationService.FindAllContentPermissions(savedDocument).Any())
                {
                    AuthorizationService.DeletePermissionCache(savedDocument);
                    AuthorizationService.RebuildHierarchie(savedDocument);
                    AuthorizationService.RebuildPermissionCache(savedDocument);
                    //AuthorizationService.DuplicateContentPermissions(savedDocument.Parent as StaticContent, savedDocument);
                }
            }
           

            return savedDocument;

        }

        public Boolean ValidateMetadataCapture(Document document)
        {
            if(string.IsNullOrEmpty(document.Code) || document.Code.Contains("_Pending")) return true;
            // Código del dispositivo
            var deviceCodeFieldValue = document.FieldValues.FirstOrDefault(x => x.Field.Code == DocumentCaptureMetadata.DeviceCode);
            if (deviceCodeFieldValue == null)
            {
                return false;
            }
            else
            {
                if (string.IsNullOrEmpty(deviceCodeFieldValue.Value)) return false;      
            }

            // Nombre del dispositivo
            var deviceNameFieldValue = document.FieldValues.FirstOrDefault(x => x.Field.Code == DocumentCaptureMetadata.DeviceName);
            if (deviceNameFieldValue == null)
            {
                return false;
            }
            else
            {
                if (string.IsNullOrEmpty(deviceNameFieldValue.Value)) return false;

            }

            var deviceVersionFieldValue = document.FieldValues.FirstOrDefault(x => x.Field.Code == DocumentCaptureMetadata.DeviceVersion);
            if (deviceVersionFieldValue == null)
            {
                return false;
            }
            else
            {
                if (string.IsNullOrEmpty(deviceVersionFieldValue.Value)) return false;
            }

            // Fecha de captura
            var captureDateFieldValue = document.FieldValues.FirstOrDefault(x => x.Field.Code == DocumentCaptureMetadata.CaptureDate);
            if (captureDateFieldValue == null)
            {
                return false;
            }
            else
            {
                if (string.IsNullOrEmpty(captureDateFieldValue.Value)) return false;
            }

   
            // Obtenemos el generador de códigos de configuración
            var codeGeneratorValue = document.FieldValues.FirstOrDefault(x => x.Field.Code == DocumentCaptureMetadata.CodeGenerator);
            if (codeGeneratorValue == null)
            {
                return false;
            }
            else
            {
                if (string.IsNullOrEmpty(codeGeneratorValue.Value)) return false;
            }


            return true;
        }

        public Document SaveAboxStep1Document(Document document, bool rebuildHierachie)
        {
            // Si no se ha indicado carpeta, establecemos la de por defecto del tipo, y en su defecto Inbox

            Document savedDoc = null;

            document.Folder = SetFolderToDocument(document);

            var e = new SaveEventArgs();

            OnBeforeSavingDocument(document, e);

            //Crear y mover a subcarpeta, si el tipo tiene activo el automatismo. 
            if (document.Folder.EntityType.Entity.ToLower() == "folder")
            {
                var folderType = GetFolderType(document.Folder.EntityType.Id);

                if (folderType != null && folderType.FolderAutomatismDocuments)
                {
                    var newFolder = CreateAutomaticSubFolder(document, document.Folder);
                    if (newFolder != null)
                    {
                        if (newFolder.EntityType.Entity.ToLower() == "casefolder")
                        {
                            if (!MoveDocumentToFreeHolder((CaseFolder)newFolder, document))
                            {
                                //Mover el documento al expediente, sino hay holder libre
                                newFolder.AddChildren(document);
                            }
                        }
                        else
                        {
                            newFolder.AddChildren(document);
                        }
                    }
                }
            }

            if (!e.Cancel)
            {
                savedDoc = SaveDocumentRepository(document, rebuildHierachie);
            }
            else
            {
                throw new OperationNotPossibleException(e.Message);
            }

            var allDocumentVersions = GetAllDocumentVersions(savedDoc.Code);

            foreach (var doc in allDocumentVersions.Where(x => x.VersionLabel != savedDoc.VersionLabel))
            {
                doc.Folder = SetFolderToDocument(document);

                var even = new SaveEventArgs();

                OnBeforeSavingDocument(doc, even);

                if (!even.Cancel)
                {
                    SaveDocumentRepository(doc, rebuildHierachie);
                }
                else
                {
                    throw new OperationNotPossibleException(even.Message);
                }
            }

            return null;
        }

        public Document SaveAboxStep2Document(Document document)
        {
            // Se revisa si el documento tiene un fieldValue para cada uno de los metadatos
            CheckMetadataFieldFromDocumentType(document);

            // Si no se ha indicado carpeta, establecemos la de por defecto del tipo, y en su defecto Inbox
            document.Folder = SetFolderToDocument(document);

            var e = new SaveEventArgs();

            var savedDocument = SaveDocumentRepository(document, false, false);

            OnAfterSavingDocument(document, e);

            if (!e.Cancel)
            {
                return savedDocument;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        private Folder SetFolderToDocument(Document document)
        {
            if (document.Folder == null)
            {
                if (document.EntityType != null && ((DocumentType)document.EntityType).DefaultFolder != null)
                {
                    return ((DocumentType)document.EntityType).DefaultFolder;
                }

                var folder = this.FolderRepository.FirstOrDefault(x => x.Code == Folder.InboxCode);

                return folder;
            }

            return document.Folder;
        }

        [Obsolete("Usar SaveDocument porque hace lo mismo exactamente.")]
        public Document UpdateDocument(Document document)
        {
            return SaveDocument(document, false);
        }

        public IEnumerable<Document> GetAllDocumentVersions(string code)
        {
            return (from doc in DocumentRepository.FindAll()
                    where doc.Code == code
                    select doc);
        }

        public Folder GetFolderDefaultToPopupFolder(Guid id)
        {
            var folder = GetFolder(id);

            var defaultFolder = GetDefaultFolderFromFolder(folder);
            if (defaultFolder != null) return defaultFolder;

            if (folder.Parent != null)
                return folder.Parent;

            return null;
        }

        public Folder GetDefaultFolderFromFolder(Folder folder)
        {
            if (folder == null) return null;
            var field = folder.FieldValues.FirstOrDefault(x => x.Field.Code == Folder.MetadataCodeToDefaultFolderPopupSelected);
            if (field != null)
            {
                var result = new Guid();
                if (Guid.TryParse(field.Value, out result))
                {
                    return GetFolder(result);
                }
            }
            return null;
        }

        private bool PdfIsPasswordProtected(string pdfPath)
        {
            try
            {
                PdfReader pdfReader = new PdfReader(pdfPath);
                pdfReader.Close();
                return false;
            }
            catch (iTextSharp.text.exceptions.BadPasswordException)
            {
                return true;
            }
            catch (iTextSharp.text.exceptions.InvalidPdfException)
            {
                return true;
            }
            catch (iTextSharp.text.exceptions.InvalidImageException)
            {
                return true;
            }
            catch (iTextSharp.text.exceptions.IllegalPdfSyntaxException)
            {
                return true;
            }
        }

        public void CountPagesAnnexe(Document doc)
        {
            if (doc != null && doc.MainFile != null)
            {
                var configurationService = ServiceLocator.Current.GetInstance<IConfigurationService>();
                var metadataConfig = configurationService.GetConfigurationEntry("Document", "MetadataForCountPage");
                var path = Path.Combine(RepositoryService.GetRepository(doc.MainFile.RepositoryName).RootPath, doc.MainFile.Path);
                var NumberPage = 0;
                var IsField = false;
                Field field = (metadataConfig != null && !string.IsNullOrEmpty(metadataConfig.Value)) ? CustomFieldService.GetField(metadataConfig.Value) : null;
                IsField = field != null;
                if (/*metadataConfig != null && !string.IsNullOrEmpty(metadataConfig.Value) &&*/ System.IO.File.Exists(path))
                {
                    switch (doc.MainFile.MimeType)
                    {
                        case "application/pdf":
                            if (!PdfIsPasswordProtected(path))
                            {
                                var pdfReader = new PdfReader(path);
                                //doc.SetFieldValue(field, pdfReader.NumberOfPages.ToString());
                                //doc.MainFile.NumberOfPages = pdfReader.NumberOfPages;
                                NumberPage = pdfReader.NumberOfPages;
                                pdfReader.Close();
                            }
                            break;
                        case "application/vnd.openxmlformats-officedocument.wordprocessingml.document":
                            try
                            {
                                var word = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Open(path, false);
                                //doc.SetFieldValue(field, word.ExtendedFilePropertiesPart.Properties.Pages.InnerText);
                                NumberPage = int.Parse(word.ExtendedFilePropertiesPart.Properties.Pages.InnerText);
                                word.Close();
                            }
                            catch (Exception)
                            {
                                Syncfusion.Pdf.PdfDocument docxWord = new Syncfusion.Pdf.PdfDocument(Syncfusion.Pdf.PdfConformanceLevel.Pdf_A1B);
                                
                                Stream readFileDocx = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                                Syncfusion.DocIO.DLS.WordDocument wordDocx = new Syncfusion.DocIO.DLS.WordDocument(readFileDocx);
                                Syncfusion.DocToPDFConverter.DocToPDFConverter converter = new Syncfusion.DocToPDFConverter.DocToPDFConverter();
                                //Convert word document into PDF document
                                docxWord = converter.ConvertToPDF(wordDocx);
                                NumberPage = docxWord.Pages.Count;
                                docxWord.Close();
                            }
                           
                            break;
                        case "image/tiff":
                            Image Tiff = Image.FromFile(path);
                            //doc.SetFieldValue(field, Tiff.GetFrameCount(FrameDimension.Page).ToString());
                            NumberPage = Tiff.GetFrameCount(FrameDimension.Page);
                            Tiff.Dispose();
                            break;
                        case "application/octet-stream":

                            break;
                        case "application/vnd.openxmlformats-officedocument.presentationml.presentation":
                            try
                            {
                                var ppt = DocumentFormat.OpenXml.Packaging.PresentationDocument.Open(path, false);
                                var count = ppt.ExtendedFilePropertiesPart.Properties.Slides.InnerText;
                                //doc.SetFieldValue(field, count);
                                NumberPage = int.Parse(count);
                                ppt.Close();
                            }
                            catch (Exception)
                            {
                                IPresentation presentation = Presentation.Open(path);
                                presentation.ChartToImageConverter = new ChartToImageConverter();
                                PdfDocument PDFdocument = new PdfDocument(PdfConformanceLevel.Pdf_A1B);
                                PDFdocument = Syncfusion.PresentationToPdfConverter.PresentationToPdfConverter.Convert(presentation);
                                NumberPage = PDFdocument.Pages.Count;
                                PDFdocument.Close();
                            }
                           
                            break;
                        default:
                            //doc.SetFieldValue(field, "1");
                            NumberPage = 1;
                            break;
                    }

                }
                if (IsField)
                {
                    doc.SetFieldValue(field, NumberPage.ToString());
                }
                doc.MainFile.NumberOfPages = NumberPage;
            }
        }

       

        public int GetNumPagesToFile(string path, string mimeType)
        {
            var result = 1;
            switch (mimeType)
            {
                case "application/pdf":
                    var pdfReader = new PdfReader(path);
                    result = pdfReader.NumberOfPages;
                    pdfReader.Close();
                    break;
                case "application/vnd.openxmlformats-officedocument.wordprocessingml.document":
                    try
                    {
                        var word = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Open(path, false);
                        int.TryParse(word.ExtendedFilePropertiesPart.Properties.Pages.InnerText, out result);
                        word.Close();
                    }
                    catch (Exception)
                    {

                        Syncfusion.Pdf.PdfDocument docxWord = new Syncfusion.Pdf.PdfDocument(Syncfusion.Pdf.PdfConformanceLevel.Pdf_A1B);

                        Stream readFileDocx = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                        Syncfusion.DocIO.DLS.WordDocument wordDocx = new Syncfusion.DocIO.DLS.WordDocument(readFileDocx);
                        Syncfusion.DocToPDFConverter.DocToPDFConverter converter = new Syncfusion.DocToPDFConverter.DocToPDFConverter();
                        //Convert word document into PDF document
                        docxWord = converter.ConvertToPDF(wordDocx);
                        result = docxWord.Pages.Count;
                        docxWord.Close();
                    }
                  
                    break;
                case "image/tiff":
                    Image tiff = Image.FromFile(path);
                    result = tiff.GetFrameCount(FrameDimension.Page);
                    tiff.Dispose();
                    break;
                case "application/vnd.openxmlformats-officedocument.presentationml.presentation":
                    try
                    {
                        var ppt = DocumentFormat.OpenXml.Packaging.PresentationDocument.Open(path, false);
                        int.TryParse(ppt.ExtendedFilePropertiesPart.Properties.Slides.InnerText, out result);
                        ppt.Close();
                    }
                    catch (Exception)
                    {
                        IPresentation presentation = Presentation.Open(path);
                        presentation.ChartToImageConverter = new ChartToImageConverter();
                        PdfDocument PDFdocument = new PdfDocument(PdfConformanceLevel.Pdf_A1B);
                        PDFdocument = Syncfusion.PresentationToPdfConverter.PresentationToPdfConverter.Convert(presentation);
                        result = PDFdocument.Pages.Count;
                        PDFdocument.Close();
                    }
                 
                    break;
                default:
                    result = 1;
                    break;
            }

            return result;
        }

        public void CountPagesAnnexesSecondary(Document doc, File file, bool sum)
        {
            if (doc != null && file != null)
            {
                var configurationService = ServiceLocator.Current.GetInstance<IConfigurationService>();
                var metadataConfig = configurationService.GetConfigurationEntry("Document", "MetadataForCountPageAnnexSecondary");
                var path = Path.Combine(RepositoryService.GetRepository(file.RepositoryName).RootPath, file.Path);

                if (metadataConfig != null && !string.IsNullOrEmpty(metadataConfig.Value) && System.IO.File.Exists(path))
                {
                    Field field = CustomFieldService.GetField(metadataConfig.Value);
                    if (field != null)
                    {
                        var docfield = doc.GetFieldValue(metadataConfig.Value);
                        if (docfield != null)
                        {

                            switch (file.MimeType)
                            {
                                case "application/pdf":
                                    if (!PdfIsPasswordProtected(path))
                                    {
                                        var pdfReader = new PdfReader(path);
                                        SetAccumulatorOrSubstractionValue(doc, field, pdfReader.NumberOfPages, sum);
                                        pdfReader.Close();
                                    }
                                    break;
                                case "application/vnd.openxmlformats-officedocument.wordprocessingml.document":
                                    int countWord;
                                    try
                                    {
                                        var word = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Open(path, false);
                                       
                                        int.TryParse(word.ExtendedFilePropertiesPart.Properties.Pages.InnerText,
                                            out countWord);
                                        SetAccumulatorOrSubstractionValue(doc, field, countWord, sum);
                                        word.Close();
                                    }
                                    catch (Exception)
                                    {
                                        Syncfusion.Pdf.PdfDocument docxWord = new Syncfusion.Pdf.PdfDocument(Syncfusion.Pdf.PdfConformanceLevel.Pdf_A1B);

                                        Stream readFileDocx = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                                        Syncfusion.DocIO.DLS.WordDocument wordDocx = new Syncfusion.DocIO.DLS.WordDocument(readFileDocx);
                                        Syncfusion.DocToPDFConverter.DocToPDFConverter converter = new Syncfusion.DocToPDFConverter.DocToPDFConverter();
                                        //Convert word document into PDF document
                                        docxWord = converter.ConvertToPDF(wordDocx);
                                        countWord = docxWord.Pages.Count;
                                        SetAccumulatorOrSubstractionValue(doc, field, countWord, sum);
                                        docxWord.Close();
                                    }
                                   
                                    break;
                                case "image/tiff":
                                    Image Tiff = Image.FromFile(path);
                                    SetAccumulatorOrSubstractionValue(doc, field, Tiff.GetFrameCount(FrameDimension.Page), sum);
                                    Tiff.Dispose();
                                    break;
                                case "application/vnd.openxmlformats-officedocument.presentationml.presentation":

                                    int countPpt;
                                    try
                                    {
                                        var ppt = DocumentFormat.OpenXml.Packaging.PresentationDocument.Open(path, false);
                                 
                                        int.TryParse(ppt.ExtendedFilePropertiesPart.Properties.Slides.InnerText,
                                            out countPpt);
                                        SetAccumulatorOrSubstractionValue(doc, field, countPpt, sum);
                                        ppt.Close();
                                    }
                                    catch (Exception)
                                    {

                                        IPresentation presentation = Presentation.Open(path);
                                        presentation.ChartToImageConverter = new ChartToImageConverter();
                                        PdfDocument PDFdocument = new PdfDocument(PdfConformanceLevel.Pdf_A1B);
                                        PDFdocument = Syncfusion.PresentationToPdfConverter.PresentationToPdfConverter.Convert(presentation);
                                        countPpt = PDFdocument.Pages.Count;
                                        SetAccumulatorOrSubstractionValue(doc, field, countPpt, sum);
                                        PDFdocument.Close();
                                    }
                                    break;
                                default:
                                    SetAccumulatorOrSubstractionValue(doc, field, 1, sum);
                                    break;
                            }

                        }
                    }
                }
            }
        }
        //get the number of pages of the annex
        public int GetNumberOfPagesOfAnnex(File file)
        {
            int result = 1;
            try
            {
                if (file != null)
                {
                    var path = Path.Combine(RepositoryService.GetRepository(file.RepositoryName).RootPath, file.Path);

                    switch (file.MimeType)
                    {
                        case "application/pdf":
                            if (!PdfIsPasswordProtected(path))
                            {
                                var pdfReader = new PdfReader(path);
                                result = pdfReader.NumberOfPages;
                                pdfReader.Close();
                            }
                            break;
                        case "application/vnd.openxmlformats-officedocument.wordprocessingml.document":
                            try
                            {
                                var word = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Open(path, false);
                                int countWord;
                                int.TryParse(word.ExtendedFilePropertiesPart.Properties.Pages.InnerText,
                                    out countWord);
                                result = countWord;
                                word.Close();
                            }
                            catch (Exception)
                            {
                                Syncfusion.Pdf.PdfDocument docxWord = new Syncfusion.Pdf.PdfDocument(Syncfusion.Pdf.PdfConformanceLevel.Pdf_A1B);

                                Stream readFileDocx = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                                Syncfusion.DocIO.DLS.WordDocument wordDocx = new Syncfusion.DocIO.DLS.WordDocument(readFileDocx);
                                Syncfusion.DocToPDFConverter.DocToPDFConverter converter = new Syncfusion.DocToPDFConverter.DocToPDFConverter();
                                //Convert word document into PDF document
                                docxWord = converter.ConvertToPDF(wordDocx);
                                result = docxWord.Pages.Count;
                                docxWord.Close();
                            }
                            
                            break;
                        case "image/tiff":
                            Image Tiff = Image.FromFile(path);
                            result = Tiff.GetFrameCount(FrameDimension.Page);
                            Tiff.Dispose();
                            break;
                        case "application/vnd.openxmlformats-officedocument.presentationml.presentation":
                            int countPpt;
                            try
                            {
                                var ppt = DocumentFormat.OpenXml.Packaging.PresentationDocument.Open(path, false);
                                
                                int.TryParse(ppt.ExtendedFilePropertiesPart.Properties.Slides.InnerText,
                                    out countPpt);
                                result = countPpt;
                                ppt.Close();
                            }
                            catch (Exception)
                            {
                                IPresentation presentation = Presentation.Open(path);
                                presentation.ChartToImageConverter = new ChartToImageConverter();
                                PdfDocument PDFdocument = new PdfDocument(PdfConformanceLevel.Pdf_A1B);
                                PDFdocument = Syncfusion.PresentationToPdfConverter.PresentationToPdfConverter.Convert(presentation);
                                countPpt = PDFdocument.Pages.Count;
                                PDFdocument.Close();
                            }
                            break;
                        default:
                            result = 1;
                            break;
                    }
                }
            }
            catch (Exception)
            {
                result = 1;
            }

            return result;
        }

        public void SetAccumulatorOrSubstractionValue(Document doc, [CanBeNull] Field field, int count, bool sum)
        {
            if (field == null)
            {
                var configurationService = ServiceLocator.Current.GetInstance<IConfigurationService>();
                var metadataConfig =
                    configurationService.GetConfigurationEntry("Document", "MetadataForCountPageAnnexSecondary");
                if (metadataConfig != null && !string.IsNullOrEmpty(metadataConfig.Value))
                {
                    Field f = CustomFieldService.GetField(metadataConfig.Value);
                    if (f != null)
                    {
                        var docfield = doc.GetFieldValue(metadataConfig.Value);
                        if (docfield != null)
                        {
                            field = f;
                        }
                    }
                }
            }

            if (field != null)
            {
                var value = doc.GetFieldValue(field.Code).Value;
                value = string.IsNullOrEmpty(value) ? "0" : value;
                int valueInt;
                if (int.TryParse(value, out valueInt))
                {
                    if (sum)
                    {
                        doc.SetFieldValue(field, (count + valueInt).ToString());
                    }
                    else
                    {
                        if (doc.FileAnnexes.Any())
                        {
                            if ((valueInt - count) > 0)
                            {
                                doc.SetFieldValue(field, (valueInt - count).ToString());
                            }
                            else
                            {
                                doc.SetFieldValue(field, "0");
                            }
                        }
                        else
                        {
                            doc.SetFieldValue(field, "0");
                        }

                    }

                }

            }
        }

        [Obsolete("El workflow se obtiene a partir la propiedad entityTye: document.EntityType.AssociatedWorklfow")]
        public Workflow GetDocumentWorkflow(Document document, out string workflowName)
        {
            workflowName = "El documento no tiene ningún workflow asociado.";
            var documentSettings = ServiceLocator.Current.GetInstance<IDocumentSettings>();
            var documentWorkflow = new Workflow();

            if (documentSettings.HasDocumentWorkflow)
            {
                // Comprobamos que el documento actual tiene algún workflow asociado
                var workflow = WorkflowService.LoadWorkflow(document);

                if (workflow != null)
                {
                    // obtenemos nombre del workflow
                    var typeWithWorkflow = document.EntityType;

                    if (typeWithWorkflow != null)
                    {
                        while (typeWithWorkflow.Workflow == null && typeWithWorkflow.Parent != null)
                        {
                            typeWithWorkflow = typeWithWorkflow.Parent;
                        }

                        documentWorkflow = typeWithWorkflow.Workflow;

                        workflowName = typeWithWorkflow.Workflow == null
                                           ? workflowName
                                           : typeWithWorkflow.Workflow.Name.SingleString;
                    }
                }
            }

            return documentWorkflow;
        }

        public DocumentMainFileType ShowViewAndEditButton(Document document)
        {
            if (!document.IsDraft)
            {
                return ShowViewAndEditButton(document.MainFile);
            }
            return DocumentMainFileType.None;
        }

        public DocumentMainFileType ShowViewAndEditButton(File file)
        {
            var repository = RepositoryService.GetRepository(file.RepositoryName).RootPath;

            var newFileName = Path.ChangeExtension(file.Path, ".pdf");

            var newPath = Path.Combine(repository, newFileName);

            if (System.IO.File.Exists(newPath))
            {
                return DocumentMainFileType.Pdf;
            }

            newFileName = Path.ChangeExtension(file.Path, ".pdf.swf");

            newPath = Path.Combine(repository, newFileName);

            if (System.IO.File.Exists(newPath))
            {
                return DocumentMainFileType.Swf;
            }

            var fileExtension = Path.GetExtension(file.Path);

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

                if (baseExtension.ToLower().Contains("html"))
                {
                    return DocumentMainFileType.Web;
                }

                if (GlobalSettings.Current.SupportedMediaExtensions.Contains(baseExtension.ToLower()))
                {
                    return DocumentMainFileType.Multimedia;
                }

                if (new[] { "docx", "doc", "docm", "dotm", "dotx", "xlsx", "xlsb", "xls", "xlsm", "pptx", "ppsx", "ppt", "pps", "pptm", "potm", "ppam", "potx", "ppsm", "csv" }.Contains(baseExtension.ToLower()))
                {
                    return DocumentMainFileType.Document;
                }

                var mimeType = MimeHelper.MimeType(file.Path);
                if ((mimeType != null && mimeType.ToLower() == MimeHelper.PlainTextMimeType) || baseExtension.ToLower() == "xml")
                {
                    return DocumentMainFileType.PlainText;
                }
            }

            return DocumentMainFileType.None;
        }

        public ErrorResult DeleteDocument(Guid id)
        {
            var doc = DocumentRepository.Get(id);

            var errorResult = new ErrorResult { IsSuccess = true, Message = "DeleteOk" };

            // 1. Si es referenciado no elimina
            var caseFolderHolders = FindAllCaseFolderHolderByDocument(doc).Where(x => x.IsReference);

            if (caseFolderHolders.Any())
            {
                errorResult.IsSuccess = false;
                errorResult.Message = "DeleteBlockedByReferences";
                return errorResult;
            }

            DeleteDocument(doc);

            return errorResult;
        }

        public ErrorResult DeleteDocument(Document document)
        {
            var errorResult = new ErrorResult { IsSuccess = true, Message = "DeleteOk" };

            // 1. Si es referenciado no elimina
            var caseFolderHolders = FindAllCaseFolderHolderByDocument(document).Where(x => x.IsReference);

            if (caseFolderHolders.Any())
            {
                errorResult.IsSuccess = false;
                errorResult.Message = "DeleteBlockedByReferences";
                return errorResult;
            }

            DeleteDocument(document, HttpContext.Current.User);

            return errorResult;
        }
        #region Ocultar holder para que el job elimine en la noche

        public ErrorResult DeleteDocumentReference(Document document, CaseFolder currentCaseFolder)
        {
            var errorResult = new ErrorResult { IsSuccess = true, Message = "DeleteOk" };

            // 1. Si es referencia, limpia la referencia
            if (currentCaseFolder != null)
            {
                var listHolder =
                    currentCaseFolder.CaseFolderHolders.Where(x => x.Document != null && x.Document.Id == document.Id).ToList();

                var holder = listHolder.Count() > 1 ? listHolder.FirstOrDefault(x => x.IsReference) : listHolder.FirstOrDefault();

                if (holder != null)
                {
                    if (holder.IsReference)
                    {
                        // Quitar la referencia del expediente
                        if (!currentCaseFolder.IsClosed)
                        {
                            currentCaseFolder.CaseFolderHolders.Remove(holder);
                            holder.IsRemove = true;
                            holder.IsReference = false;
                            SaveCaseFolder(currentCaseFolder);

                        
                            //Modificamos la fecha de modificación de la carpeta que contiene al documento
                            var docParent = holder.CaseFolder;
                            docParent.DateModified = DateTime.Now;
                            FolderRepository.SaveOrUpdate(docParent);

                            //Registrar en la auditoría del documento el borrado de la referencia
                            AuditService.RegisterEntityAction(EventAction.Reference, HttpContext.Current.User, document, document.Id, string.Format("Se eliminó la referencia en el expediente: {0} [{1}] - Documento esperado: {2} [{3}]", docParent.Name, docParent.Code, holder.CaseFolderElement.Name, holder.CaseFolderElement.Code));

                            return new ErrorResult { IsSuccess = true, Message = "DeleteOk" };
                        }

                        errorResult.IsSuccess = false;
                        errorResult.Message =
                            string.Format("No se puede borrar la referencia porque el expediente se encuentra cerrado {0}", currentCaseFolder.Code);

                        return errorResult;
                    }
                }
            }

            errorResult.IsSuccess = false;
            errorResult.Message =
              string.Format(
                  "NotDeleteDocumentsReference");

            return errorResult;
        }

        #endregion

        public ErrorResult DeleteDocument(Document document, CaseFolder currentCaseFolder)
        {
            var errorResult = new ErrorResult { IsSuccess = true, Message = "DeleteOk" };

            // 1. Si es referencia, limpia la referencia
            if (currentCaseFolder != null)
            {
                var listHolder =
                    currentCaseFolder.CaseFolderHolders.Where(x => x.Document != null && x.Document.Id == document.Id).ToList();

                var holder = listHolder.Count() > 1 ? listHolder.FirstOrDefault(x => x.IsReference) : listHolder.FirstOrDefault();

                //var holder = GetCaseFolderHolderByDocumentAndCaseFolder(document, currentCaseFolder);

                if (holder != null)
                {
                    if (holder.IsReference)
                    {
                        // Quitar la referencia del expediente
                        if (!currentCaseFolder.IsClosed)
                        {
                            currentCaseFolder.CaseFolderHolders.Remove(holder);
                            SaveCaseFolder(currentCaseFolder);
                            CaseFolderHolderRepository.Delete(holder);

                            //Modificamos la fecha de modificación de la carpeta que contiene al documento
                            var docParent = holder.CaseFolder;
                            docParent.DateModified = DateTime.Now;
                            FolderRepository.SaveOrUpdate(docParent);

                            //Registrar en la auditoría del documento el borrado de la referencia
                            AuditService.RegisterEntityAction(EventAction.Reference, HttpContext.Current.User, document, document.Id, string.Format("Se eliminó la referencia en el expediente: {0} [{1}] - Documento esperado: {2} [{3}]", docParent.Name, docParent.Code, holder.CaseFolderElement.Name, holder.CaseFolderElement.Code));

                            return new ErrorResult { IsSuccess = true, Message = "DeleteOk" };
                        }

                        errorResult.IsSuccess = false;
                        errorResult.Message =
                            string.Format(
                                "No se puede borrar el documento {0} porque esta referenciado en el expediente cerrado {1}",
                                document.Code, currentCaseFolder.Code);

                        return errorResult;
                    }
                }
            }

            // 2. Si es referenciado no elimina
            var caseFolderHolders = FindAllCaseFolderHolderByDocument(document).Where(x => x.IsReference);

            if (caseFolderHolders.Any())
            {
                errorResult.IsSuccess = false;
                errorResult.Message = "DeleteBlockedByReferences";
                return errorResult;
            }

            DeleteDocument(document, HttpContext.Current.User);

            return errorResult;
        }

        public void DeleteDocument(Document document, IPrincipal user)
        {
            var e = new DeleteEventArgs
            {
                User = user
            };

            var parent = document.Parent;

            OnDeletingDocumentValidation(document, e);

            if (e.Cancel)
            {
                if (e.MessageType != null)
                    throw new OperationNotPossibleException(e.Message, e.MessageType);

                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingDocument(document, e);

            if (e.Cancel)
            {
                if (e.MessageType != null)
                    throw new OperationNotPossibleException(e.Message, e.MessageType);
                throw new OperationNotPossibleException(e.Message);
            }

            var versionSerieId = document.VersionSerieId;
            var isActiveVersion = document.IsActiveVersion;

            //// Si era la versión activa, comprobamos si existe una versión anterior para activarla
            //if (isActiveVersion)
            //{
            //    var latestDocumentVersion = GetLatestDocumentVersion(versionSerieId);

            //    if (latestDocumentVersion != null)
            //    {
            //        ActivateVersion(latestDocumentVersion);
            //    }
            //}

            // Borramos los PermissionCache
            AuthorizationService.DeletePermissionCacheInBD(document);

            // Borramos el documento
            DocumentRepository.Delete(document);

            //Modificamos la fecha de modificación de la carpeta que contiene al documento
            parent.DateModified = DateTime.Now;
            FolderRepository.SaveOrUpdate(parent as Folder);

            
        }

        public IQueryable<Document> FindAllDocuments()
        {
            return DocumentRepository.FindAll();
        }

        public IQueryOver<Document, Document> FindAllDocumentsQueryOver()
        {
            return DocumentRepository.FindAllQueryOver();
        }

        public IList<Document> GetRelatedDocuments(Document document)
        {
            // FIXME :: Solución IDEAL que no funciona con NHLinq
            //var relations = from r in ContentRelationRepository.FindAll()
            //                where r.Source == document
            //                select r.Target as Document;

            //return relations.ToList();

            var relations = from r in ContentRelationRepository.FindAll()
                            where r.Source == document && !r.Target.IsRemoved
                            select r;

            return Enumerable.OfType<Document>(relations.Select(relation => relation.Target)).ToList();
        }

        public IQueryOver<ContentRelation, ContentRelation> GetRelationsQueryOver(StaticContent content)
        {
            return ContentRelationRepository.FindAllQueryOver().Where(r => r.Source == content && r.Target != null);
        }

        public IQueryable<Document> FindAllAllowedDocumentsQueryable(IPrincipal user, string permission)
        {
            var documents = this.DocumentRepository.FindAllFilteredQueryable(user, permission);

            return documents;
        }

        public IQueryOver<Document, Document> FindAllAllowedDocuments(IPrincipal user, string permission)
        {
            var documents = this.DocumentRepository.FindAllFiltered(user, permission);

            return documents;
        }

        /// <summary>
        /// Obtiene todos los documentos para los que el usuario tiene permiso <paramref name="permission"/> y que se encuentra dentro de
        /// los Guids definidos por el parametro <paramref name="guids"/>
        /// </summary>
        /// <param name="user">Usuario al cual validar permiso</param>
        /// <param name="permission">Permiso a validar</param>
        /// <param name="guids">Listado de guids a filtrar dentro del resutado, en el caso que sea nula o vacia
        /// se retorna todos los documentos permitidos</param>
        /// <returns>
        /// listado filtrado de documentos
        /// </returns>
        public IQueryOver<Document, Document> FindAllAllowedDocuments(IPrincipal user, string permission, IEnumerable<Guid> guids)
        {
            var results = this.FindAllAllowedDocuments(user, permission);

            if (guids != null && guids.Count() > 0 && results != null)
            {
                results = results.AndRestrictionOn(x => x.Id).IsIn(guids.ToArray());
            }
            return results;
        }

        public IQueryOver<Document, Document> FindAllowedDocuments(Guid[] ids, IPrincipal user, string permission)
        {
            var documents = this.DocumentRepository.FindAllFiltered(user, permission).AndRestrictionOn(x => x.Id).IsIn(ids);

            return documents;
        }

        public IQueryOver<Document, Document> FindAllDocumentsByFieldAndValue(Field field, string value)
        {
            return this.DocumentRepository.FindByFieldValue(field, value);
        }

        public IQueryOver<CaseFolder, CaseFolder> FindAllCaseFoldersByFieldAndValue(Field field, string value)
        {
            return this.CaseFolderRepository.FindByFieldValue(field, value);
        }
        public IQueryOver<Document, Document> OrderDocumentsBy(IQueryOver<Document, Document> c, string column, bool @descending)
        {
            return this.DocumentRepository.OrderQueryBy(c, column, descending);

        }

        public IQueryOver<CaseFolder, CaseFolder> OrderCaseFoldersBy(IQueryOver<CaseFolder, CaseFolder> c, string column, bool @descending)
        {
            return this.CaseFolderRepository.OrderQueryBy(c, column, descending);

        }

        public bool IsCaseFolderCodeEditable()
        {
            var generator = this.CodeGenerationProvider.GetGenerator(typeof(CaseFolder), DocumentSettings.Current.CaseFoldersCodeGenerator);

            if (generator != null)
            {
                return generator.IsEditable();
            }

            return false;
        }

        public void LabelCaseFolder(CaseFolder caseFolder)
        {
            var e = new SaveEventArgs();

            OnBeforeLabelCaseFolder(caseFolder, e);

            // Marcamos expediente como etiquetado
            caseFolder.IsLabeled = true;
            caseFolder.LabeledDate = DateTime.Now;

            SaveCaseFolderRepository(caseFolder, false);

            OnAfterLabelCaseFolder(caseFolder, e);
        }

        public void UndoLabelCaseFolder(CaseFolder caseFolder)
        {
            var e = new SaveEventArgs();

            OnBeforeUndoLabelCaseFolder(caseFolder, e);

            // Marcamos expediente como etiquetado
            caseFolder.IsLabeled = false;
            caseFolder.LabeledDate = null;

            SaveCaseFolderRepository(caseFolder, false);

            OnAfterUndoLabelCaseFolder(caseFolder, e);
        }

        public IList<CaseFolder> GetRelatedCaseFolders(CaseFolder caseFolder)
        {
            var relations = from r in ContentRelationRepository.FindAll()
                            where r.Source == caseFolder && !r.Target.IsRemoved
                            select r;

            return Enumerable.OfType<CaseFolder>(relations.Select(relation => relation.Target)).ToList();
        }

        /// <summary>
        /// Determina si el id de un contenido representa un expediente
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool IsCaseFolder(Guid id)
        {
            return this.CaseFolderRepository.FindAll().Where(x => x.Id == id).Any();

        }

        public void DuplicateAnnexes(Document source, Document target)
        {
            var repository = RepositoryService.GetRepository(DocumentModule.DocumentRepository);

            foreach (var annex in source.Files)
            {
                if (annex == null) continue;

                var clonedAnnex = annex.Clone() as File;

                if (clonedAnnex != null)
                {
                    var stream = repository.GetContent(clonedAnnex.Path);

                    if (stream != null)
                    {
                        clonedAnnex.Path = target.Id + "_" + clonedAnnex.Name;
                        clonedAnnex.Code = target.Code + "_" + DateTime.Now.Ticks;

                        if (clonedAnnex.Code.Length > 60)
                        {
                            clonedAnnex.Code = clonedAnnex.Code.Shorten(60).Sanitize();
                        }

                        repository.SaveContent(stream, clonedAnnex);

                        target.AddChildren(clonedAnnex);

                        FileRepository.SaveOrUpdate(clonedAnnex);
                    }
                }
            }
        }

        public MvcHtmlString RenderDocument(Document document, string baseUrl, Controller controller)
        {
            return RenderDocument(document, baseUrl, controller, null);
        }

        public MvcHtmlString RenderDocument(Document document, string baseUrl, Controller controller, IPrincipal user)
        {
            var sb = new StringBuilder();

            var contentPresentation = this.PresentationProvider.GetContentPresentation(document);

            if (contentPresentation != null)
            {
                var template = document.EntityType.AssociatedTemplate;
                if (user == null)
                {
                    sb.Append(contentPresentation.GetPresentation(controller, document, baseUrl, template));
                }
                else
                {
                    sb.Append(contentPresentation.GetPresentation(controller, document, baseUrl, template, user));
                }

            }

            return new MvcHtmlString(HttpUtility.HtmlDecode(sb.ToString()));
        }

        public MvcHtmlString RenderListDocument(RenderListViewModel<Document> model, Controller controller)
        {
            var sb = new StringBuilder();

            var contentPresentation = this.PresentationProvider.GetContentPresentation(new Document());

            if (contentPresentation != null)
            {
                sb.Append(
                    contentPresentation.GetListPresentation(controller, model).ToString());
            }

            return new MvcHtmlString(HttpUtility.HtmlDecode(sb.ToString()));
        }


        public Folder GetFolder(Guid id)
        {
            return FolderRepository.Get(id);
        }

        public Folder GetFolder(string code)
        {

            var folders = FolderRepository.FindAll().Where(x => x.Code == code).ToList();

            if (!folders.Any())
                return null;

            if (folders.Count == 1)
                return folders.First();

            var trdVersionActive = TrdVersionService.TrdVersions.FirstOrDefault(x => x.IsActive);

            if (trdVersionActive != null)
            {
                var filtered = folders.Where(x => x.TrdVersionId == trdVersionActive.Id).ToList();

                if (filtered.Count == 1)
                    return filtered.First();

                if (filtered.Count > 1)
                {
                    return filtered.OrderByDescending(x => x.DateCreated).FirstOrDefault();
                }
            }

            return folders.FirstOrDefault();
        }

        public Folder SaveFolder(Folder c)
        {
            return SaveFolder(c, false);
        }

        public Folder SaveFolder(Folder c, bool rebuildHierachie)
        {
            // Se revisa si la carpeta tiene un fieldValue para cada uno de los metadatos
            CheckMetadataFieldFromDocumentType(c);

            var e = new SaveEventArgs();

            OnBeforeSavingFolder(c, e);

            //Crear y mover a subcarpeta, si el tipo tiene activo el automatismo. 
            if (c.Parent != null && c.Parent.EntityType.Entity.ToLower() == "folder" && c.EntityType.Entity.ToLower() == "casefolder")
            {
                var folderType = GetFolderType(c.Parent.EntityType.Id);
                if (folderType != null && folderType.FolderAutomatismCasefolders)
                {
                    var newFolder = CreateAutomaticSubFolder(c, c.Parent);
                    if (newFolder != null)
                    {
                        newFolder.AddChildren(c);
                        c.Parent = newFolder;
                    }
                }
            }

            if (!e.Cancel)
            {
                var savedFolder = SaveFolderRepository(c, rebuildHierachie);

                OnAfterSavingFolder(c, e);

                return savedFolder;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public Folder SaveFolder(Folder c, bool rebuildHierachie, bool withEvents)
        {
            var e = new SaveEventArgs();

            if (withEvents)
            {
                OnBeforeSavingFolder(c, e);
            }

            if (!e.Cancel)
            {
                var savedFolder = SaveFolderRepository(c, rebuildHierachie);

                if (withEvents)
                {
                    OnAfterSavingFolder(c, e);
                }

                return savedFolder;
            }

            throw new OperationNotPossibleException(e.Message);
        }


        public TempDataDictionary MoveDocumentToFolderWithTranstions(Folder folder, IEnumerable<Document> documents, string moved, string codeTransition, IPrincipal user)
        {
            var e = new SaveEventArgs();
            var result = new TempDataDictionary();

            OnBeforeMovingDocumentToFolder(folder, e);

            if (!e.Cancel)
            {
                result = MoveDocumentActionsWithTransition(documents, folder, moved, codeTransition, user);

                //Ya se reconstruye la cache del documento que se mueve, que es más eficiente, por eso ponemos false
                SaveFolderRepository(folder, false);

                OnAfterMovingDocumentToFolder(folder, e);

            }

            return result;
        }

        public Folder MoveDocumentToFolder(Folder folder, IEnumerable<Document> documents, string moved)
        {
            var e = new SaveEventArgs();

            OnBeforeMovingDocumentToFolder(folder, e);

            if (!e.Cancel)
            {
                MoveDocumentActions(documents, folder, moved);

                //Ya se reconstruye la cache del documento que se mueve, que es más eficiente, por eso ponemos false
                var savedFolder = SaveFolderRepository(folder, false);

                OnAfterMovingDocumentToFolder(folder, e);

                return savedFolder;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public Folder MoveFolderToFolder(Folder folder)
        {
            var e = new SaveEventArgs();

            OnBeforeMovingFolderToFolder(folder, e);

            if (!e.Cancel)
            {
                var savedFolder = SaveFolderRepository(folder, false);

                OnAfterMovingFolderToFolder(folder, e);

                return savedFolder;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        private Folder SaveFolderRepository(Folder folder, bool rebuildHierachie)
        {
            var folderService = ServiceLocator.Current.GetInstance<IFolderService>();

            if (folder != null && folder.Description == null)
            {
                folder.Description = new CultureString(CultureInfo.CurrentUICulture.Name, string.Empty);
            }

            //verificamos que el folder ya exista, es decir que lo que
            //se intenta es actualizarlo
            if (folder != null && folder.Id != Guid.Empty)
            {
                var isChildFolder = folderService.IsChildFolder(folder, folder.Parent);
                if (isChildFolder)
                {
                    throw new OperationNotPossibleException("Destination folder is the same or child", MessageType.Error, FolderExceptionTypes.InvalidDestinationFolder.ToString());
                }
            }

            var savedFolder = FolderRepository.SaveOrUpdateContent(folder, rebuildHierachie);

            if (savedFolder.Parent != null)
            {
                //Modificamos la fecha de modificación del padre del documento.
                var parent = savedFolder.Parent;
                parent.DateModified = DateTime.Now;
                FolderRepository.SaveOrUpdate(parent as Folder);
            }

            return savedFolder;
        }

        [Obsolete("Usar SaveFolder porque hace lo mismo exactamente.")]
        public Folder UpdateFolder(Folder c)
        {
            return FolderRepository.Save(c);
        }

        public void DeleteFolder(Folder folder)
        {
            var e = new DeleteEventArgs();

            OnDeletingFolderValidation(folder, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message, e.MessageType);
            }

            OnBeforeDeletingFolder(folder, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message, e.MessageType);
            }

            // Borramos los PermissionCache
            AuthorizationService.DeletePermissionCacheInBD(folder);

            // Borramos la carpeta
            FolderRepository.Delete(folder);
        }

        public void DeleteFolder(Guid id)
        {
            DeleteFolder(FolderRepository.Get(id));
        }

        public IQueryable<Folder> FindAllFolders()
        {
            return FolderRepository.FindAll();
        }

        public IQueryOver<Folder, Folder> FindAllFoldersQO()
        {
            return FolderRepository.FindAllQueryOver();
        }

        public IQueryable<Folder> FindAllRootFolders()
        {
            return (from c in FolderRepository.FindAll()
                    where c.Parent == null
                    select c).OrderBy(c => c.Name);
        }

        /// <summary>
        /// Obtiene todas las carpetas que no son descendientes de la carpeta pasada como parámetro
        /// </summary>
        /// <param name="folder">Carpeta a comprobar</param>
        /// <returns></returns>
        [Obsolete("No usar esta función, es muy lenta y no funciona del todo bien.")]
        public IList<Folder> FindPossibleParentFolders(Folder folder)
        {
            var folders = FolderRepository.FindAll().OrderBy(c => c.Code).ToList();

            folders.Remove(folder);

            var foldersToRemove = new List<Folder>();
            foreach (var f in folders)
            {
                var pointer = f;
                while (pointer.Parent != folder && pointer.Parent != null)
                {
                    pointer = pointer.Parent;
                }

                if (pointer.Parent != null)
                {
                    foldersToRemove.Add(f);
                }
            }

            foreach (var f in foldersToRemove)
            {
                folders.Remove(f);
            }

            return folders;
        }

        public IList<Folder> FindAllClosedFolders()
        {
            return FolderRepository.FindAll().Where(x => x.IsClosed).ToList();
        }

        public string GenerateFolderCode()
        {
            return GenerateFolderCode(null);
        }

        public CaseFolder GetCaseFolder(Guid id)
        {
            return CaseFolderRepository.Get(id);
        }

        public CaseFolder GetCaseFolder(string code)
        {
            return CaseFolderRepository.FindOne(x => x.Code == code);
        }

        public CaseFolder SaveCaseFolder(CaseFolder caseFolder)
        {
            return SaveCaseFolder(caseFolder, false);
        }

        public CaseFolder SaveCaseFolder(CaseFolder caseFolder, bool rebuildHierachie)
        {
            // Se revisa si el expediente tiene un fieldValue para cada uno de los metadatos
            CheckMetadataFieldFromDocumentType(caseFolder);

            var e = new SaveEventArgs();

            OnBeforeSavingCaseFolder(caseFolder, e);

            //Crear y mover a subcarpeta, si el tipo tiene activo el automatismo. 
            if (caseFolder.Folder.EntityType.Entity.ToLower() == "folder")
            {
                var folderType = GetFolderType(caseFolder.Folder.EntityType.Id);

                if (folderType != null && folderType.FolderAutomatismCasefolders)
                {
                    var newFolder = CreateAutomaticSubFolder(caseFolder, caseFolder.Folder);
                    if (newFolder != null)
                    {
                        //Nueva validacion que no permite actualizar al mismo padre la entidad #25957
                        if (caseFolder.Code != newFolder.Code)
                        {
                            newFolder.AddChildren(caseFolder);
                            caseFolder.Parent = newFolder;
                        }

                    }
                }
            }

            if (!e.Cancel)
            {
                var savedCaseFolder = SaveCaseFolderRepository(caseFolder, rebuildHierachie);

                OnAfterSavingCaseFolder(caseFolder, e);

                return savedCaseFolder;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        private void MoveDocumentActions(IEnumerable<Document> documents, Folder destinationFolder, string moved, bool freeDocuments = false)
        {
            var e = new SaveEventArgs();
            foreach (var document in documents)
            {
                if (document == null) continue;
                MoveDocument(document, destinationFolder, moved);
                if (DocumentSettings.Current.RecalculatePermissionsMultipleMoveTo && !freeDocuments && !document.NotRecalculatePermission) OnAfterMovingDocumentToCaseFolder(document, e);
            }
        }

        private void MoveDocument(Document document, Folder destinationFolder, string moved)
        {
            //#4623
            //bool changeName = ContentService.GetChildren(destinationFolder, document.GetType()).Cast<Document>().Any(x => x != null && !x.Code.Equals(document.Code) && x.Title.SingleString.Equals(document.Title.SingleString));

            var allDocumentVersions = GetAllDocumentVersions(document.Code).ToList();
            if (!allDocumentVersions.Any())
            {
                allDocumentVersions.Add(document);
            }

            foreach (var doc in allDocumentVersions)
            {
                var sourceFolderName = doc.Parent.Name;
                var holderName = "";
                var holderCode = "";

                if (document.Parent is CaseFolder)
                {
                    var caseFolderHolder = GetCaseFolderHolderByDocumentAndCaseFolder(doc, doc.Parent as CaseFolder);
                    if (caseFolderHolder != null)
                    {
                        holderName = caseFolderHolder.CaseFolderElement.Name;
                        holderCode = caseFolderHolder.CaseFolderElement.Code;

                        caseFolderHolder.CaseFolder.CaseFolderHolders.Remove(caseFolderHolder);
                        SaveCaseFolder(caseFolderHolder.CaseFolder);
                        CaseFolderHolderRepository.Delete(caseFolderHolder);
                    }
                }

                try
                {
                    ((StaticContent)doc.Parent).RemoveChildren(doc);
                }
                catch (Exception)
                {
                }

                destinationFolder.AddChildren(doc);



                if (doc.NotRecalculatePermission)
                {
                    SaveDocument(doc, false);
                }
                else
                {
                    if (DocumentSettings.Current.RecalculatePermissionsMultipleMoveTo && !doc.NotRecalculatePermission)
                    {
                        SaveDocument(doc, false);
                    }
                    else
                    {
                        if (!doc.NotRecalculatePermission)
                        {
                            SaveDocument(doc, true);
                        }

                    }
                }
                
              

                if (!holderCode.IsNullOrEmpty())
                {
                    //Registro el movimiento en auditoría
                    AuditService.RegisterEntityAction(EventAction.Move, HttpContext.Current.User, doc, doc.Id, string.Format("Movido de {0} (Documento esperado: {2} [{3}]) a {1}", sourceFolderName, destinationFolder.Name, holderName, holderCode));
                }
                else
                {
                    //Registro el movimiento en auditoría
                    AuditService.RegisterEntityAction(EventAction.Move, HttpContext.Current.User, doc, doc.Id, string.Format("Movido de {0} a {1}", sourceFolderName, destinationFolder.Name));
                }
            }

        }

        public Folder CreateAutomaticSubFolder(StaticContent content, Folder destinationFolder)
        {

            //formato de la estructura de carpetas ("AAAA-MM","AAAA-MM-1-NIVEL"....)
            const string FieldCode = "subFolderCreationType";
            //prefijo del nombre de la sub carpeta/exp.
            const string CreationPrefix = "subFolderCreationPrefix";
            const string Year = "aaaa";
            const string Month = "aaaa-mm";
            const string Month1Level = "aaaa-mm-1-nivel";
            const string Day2Level = "aaaa-dd";
            const string Day = "aaaa-mm-dd";

            Document documentToMove = null;
            CaseFolder casefolderToMove = null;

            if (content is Document)
            {
                documentToMove = (Document)content;
            }
            else
            {
                if (content is CaseFolder)
                {
                    casefolderToMove = (CaseFolder)content;
                }
                else
                {
                    return destinationFolder;
                }
            }

            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            var folderService = ServiceLocator.Current.GetInstance<IFolderService>();
            User user = null;
            var defaultLanguage = "";

            IPrincipal userPrincipal = null;

            if (HttpContext.Current != null)
            {
                userPrincipal = HttpContext.Current.User;
            }

            if (userPrincipal == null || string.IsNullOrEmpty(userPrincipal.Identity.Name))
            {
                if (documentToMove != null)
                {
                    user = userService.GetUser(documentToMove.Author);
                }
                else
                {
                    user = userService.GetUser(casefolderToMove.Author);
                }

            }
            else
            {
                user = userService.GetUser(userPrincipal.Identity.Name);
            }

            defaultLanguage = user.DefaultLanguage;

            var fieldValue = destinationFolder.GetFieldValue(FieldCode);
            var fvCreationPrefix = destinationFolder.GetFieldValue(CreationPrefix);

            if (fieldValue != null && !string.IsNullOrEmpty(fieldValue.Value))
            {
                var format = GetType(fieldValue);
                //crear expediente
                if (GetChildType(destinationFolder).ToLower() == "expedientes")
                {
                    switch (format.ToLower())
                    {
                        case Day2Level:
                            var yearParent = GetParentFolderForMonthCaseFolder(destinationFolder, content, user, defaultLanguage);
                            //codigo y nombre separado por ,
                            var codeAndNameCf = GetNewCodeAndName(format, yearParent.Code);
                            var yearParentCasefolders = folderService.FindChildCaseFolders(yearParent).Where(x => IsCaseFolder(x.Id));
                            var subCaseFolderDay2 = GetCaseFolder(codeAndNameCf.Split(',').First()) ?? (CaseFolder)yearParentCasefolders.FirstOrDefault(x => x.Title.SingleString.Contains(codeAndNameCf.Split(',').Last()));

                            //crear carpeta y mover documento
                            if (subCaseFolderDay2 == null)
                            {
                                CaseFolder newCaseFolder;
                                if (fvCreationPrefix != null && !string.IsNullOrEmpty(fvCreationPrefix.Value))
                                {
                                    newCaseFolder = CreateCaseFolder(codeAndNameCf.Split(',').First(), fvCreationPrefix.Value + codeAndNameCf.Split(',').Last(), yearParent as Folder, destinationFolder, content, user, defaultLanguage);
                                }
                                else
                                {
                                    yearParent = GetParentFolderForMonthCaseFolder(destinationFolder, content, user, defaultLanguage);
                                    newCaseFolder = CreateCaseFolder(codeAndNameCf.Split(',').First(), codeAndNameCf.Split(',').Last(), yearParent as Folder, destinationFolder, content, user, defaultLanguage);
                                }

                                return newCaseFolder;
                            }
                            else
                            {
                                return subCaseFolderDay2;
                            }

                        case Month1Level:
                            //codigo y nombre separado por ,
                            var codeAndNameCasefolder = GetNewCodeAndName(format, destinationFolder.Code);
                            var folderCasefoldersMonth1Level = folderService.FindChildCaseFolders(destinationFolder).Where(x => IsCaseFolder(x.Id));
                            var casefolder = GetCaseFolder(codeAndNameCasefolder.Split(',').First()) ?? (CaseFolder)folderCasefoldersMonth1Level.FirstOrDefault(x => x.Title.SingleString.Contains(codeAndNameCasefolder.Split(',').Last()));
                            if (casefolder == null)
                            {
                                CaseFolder newCaseFolder;
                                if (fvCreationPrefix != null && !string.IsNullOrEmpty(fvCreationPrefix.Value))
                                {
                                    newCaseFolder = CreateCaseFolder(codeAndNameCasefolder.Split(',').First(), fvCreationPrefix.Value + codeAndNameCasefolder.Split(',').Last(), destinationFolder, destinationFolder, content, user, defaultLanguage);
                                }
                                else
                                {
                                    newCaseFolder = CreateCaseFolder(codeAndNameCasefolder.Split(',').First(), codeAndNameCasefolder.Split(',').Last(), destinationFolder, destinationFolder, content, user, defaultLanguage);
                                }

                                return newCaseFolder;
                            }
                            else
                            {
                                return casefolder;
                            }

                        case Year:
                            //codigo y nombre separado por ,
                            var codeAndNameCaseFolderYear = GetNewCodeAndName(format, destinationFolder.Code);
                            var folderCasefoldersYear = folderService.FindChildCaseFolders(destinationFolder).Where(x => IsCaseFolder(x.Id));
                            var caseFolderYear = GetCaseFolder(codeAndNameCaseFolderYear.Split(',').First()) ?? (CaseFolder)folderCasefoldersYear.FirstOrDefault(x => x.Title.SingleString.Contains(codeAndNameCaseFolderYear.Split(',').Last()));
                            //crear expediente y mover documento
                            if (caseFolderYear == null)
                            {
                                CaseFolder newCaseFolder;
                                if (fvCreationPrefix != null && !string.IsNullOrEmpty(fvCreationPrefix.Value))
                                {
                                    newCaseFolder = CreateCaseFolder(codeAndNameCaseFolderYear.Split(',').First(), fvCreationPrefix.Value + codeAndNameCaseFolderYear.Split(',').Last(), destinationFolder, destinationFolder, content, user, defaultLanguage);
                                }
                                else
                                {
                                    newCaseFolder = CreateCaseFolder(codeAndNameCaseFolderYear.Split(',').First(), codeAndNameCaseFolderYear.Split(',').Last(), destinationFolder, destinationFolder, content, user, defaultLanguage);
                                }

                                return newCaseFolder;
                            }
                            else
                            {
                                return caseFolderYear;
                            }

                        case Month:

                            var cFYearParent = GetParentFolderForMonthCaseFolder(destinationFolder, content, user, defaultLanguage);
                            //codigo y nombre separado por ,
                            var codeAndNameCaseFolder = GetNewCodeAndName(format, cFYearParent.Code);
                            var cFYearParentCasefolders = folderService.FindChildCaseFolders(cFYearParent).Where(x => IsCaseFolder(x.Id));
                            var subCaseFolder = GetCaseFolder(codeAndNameCaseFolder.Split(',').First()) ?? (CaseFolder)cFYearParentCasefolders.FirstOrDefault(x => x.Title.SingleString.Contains(codeAndNameCaseFolder.Split(',').Last()));
                            //crear carpeta y mover documento
                            if (subCaseFolder == null)
                            {
                                CaseFolder newCaseFolder;
                                if (fvCreationPrefix != null && !string.IsNullOrEmpty(fvCreationPrefix.Value))
                                {
                                    newCaseFolder = CreateCaseFolder(codeAndNameCaseFolder.Split(',').First(), fvCreationPrefix.Value + codeAndNameCaseFolder.Split(',').Last(), cFYearParent, destinationFolder, content, user, defaultLanguage);
                                }
                                else
                                {
                                    newCaseFolder = CreateCaseFolder(codeAndNameCaseFolder.Split(',').First(), codeAndNameCaseFolder.Split(',').Last(), cFYearParent, destinationFolder, content, user, defaultLanguage);
                                }

                                return newCaseFolder;
                            }
                            else
                            {
                                return subCaseFolder;
                            }

                        case Day:
                            //crear el expediente de año
                            var caseFolderMonthToDay = GetParentForDayCaseFolder(GetParentForMonthCaseFolder(destinationFolder, content, user, defaultLanguage), destinationFolder, content, user, defaultLanguage);
                            var codeAndNameFolderDay = GetNewCodeAndName(format, caseFolderMonthToDay.Code);
                            var caseFolderMonthToDayCaseFolders = folderService.FindChildCaseFolders(caseFolderMonthToDay).Where(x => IsCaseFolder(x.Id));
                            var subCasefolderday = GetCaseFolder(codeAndNameFolderDay.Split(',').First()) ?? (CaseFolder)caseFolderMonthToDayCaseFolders.FirstOrDefault(x => x.Title.SingleString.Contains(codeAndNameFolderDay.Split(',').Last()));
                            //crear carpeta y mover documento
                            if (subCasefolderday == null)
                            {
                                CaseFolder newCaseFolder;
                                if (fvCreationPrefix != null && !string.IsNullOrEmpty(fvCreationPrefix.Value))
                                {
                                    newCaseFolder = CreateCaseFolder(codeAndNameFolderDay.Split(',').First(), fvCreationPrefix.Value + codeAndNameFolderDay.Split(',').Last(), caseFolderMonthToDay, destinationFolder, content, user, defaultLanguage);
                                }
                                else
                                {
                                    newCaseFolder = CreateCaseFolder(codeAndNameFolderDay.Split(',').First(), codeAndNameFolderDay.Split(',').Last(), caseFolderMonthToDay, destinationFolder, content, user, defaultLanguage);
                                }

                                return newCaseFolder;
                            }
                            else
                            {
                                return subCasefolderday;
                            }
                    }

                }
                //crear carpetas
                else
                {
                    switch (format.ToLower())
                    {
                        case Day2Level:

                            //se debe verificar la carpeta año, si no existe crearla y luego pasar al proseso de la carpeta dia
                            var folderYearDay2 = GetParentForMonthFolder(destinationFolder, content, user, defaultLanguage);
                            //codigo y nombre separado por ,
                            var codeAndNameFolder3Day2 = GetNewCodeAndName(format, folderYearDay2.Code);
                            var subfolder3Day2 = GetFolder(codeAndNameFolder3Day2.Split(',').First());
                            //crear carpeta y mover documento
                            if (subfolder3Day2 == null)
                            {
                                Folder newFolder;
                                if (fvCreationPrefix != null && !string.IsNullOrEmpty(fvCreationPrefix.Value))
                                {
                                    newFolder = CreateFolder(codeAndNameFolder3Day2.Split(',').First(), fvCreationPrefix.Value + codeAndNameFolder3Day2.Split(',').Last(), folderYearDay2, destinationFolder, content, user, defaultLanguage);
                                }
                                else
                                {
                                    newFolder = CreateFolder(codeAndNameFolder3Day2.Split(',').First(), codeAndNameFolder3Day2.Split(',').Last(), folderYearDay2, destinationFolder, content, user, defaultLanguage);
                                }
                                CopyMetadata(destinationFolder, newFolder);

                                return newFolder;
                            }
                            //mover el documento
                            else
                            {
                                return subfolder3Day2;
                            }

                        case Month1Level:
                            //codigo y nombre separado por ,
                            var codeAndNameFolder = GetNewCodeAndName(format, destinationFolder.Code);
                            var subfolder = GetFolder(codeAndNameFolder.Split(',').First());
                            //crear carpeta y mover documento
                            if (subfolder == null)
                            {
                                Folder newFolder;
                                if (fvCreationPrefix != null && !string.IsNullOrEmpty(fvCreationPrefix.Value))
                                {
                                    newFolder = CreateFolder(codeAndNameFolder.Split(',').First(), fvCreationPrefix.Value + codeAndNameFolder.Split(',').Last(), destinationFolder, destinationFolder, content, user, defaultLanguage);
                                }
                                else
                                {
                                    newFolder = CreateFolder(codeAndNameFolder.Split(',').First(), codeAndNameFolder.Split(',').Last(), destinationFolder, destinationFolder, content, user, defaultLanguage);
                                }
                                CopyMetadata(destinationFolder, newFolder);

                                return newFolder;
                            }
                            //mover el documento
                            else
                            {
                                return subfolder;
                            }

                        case Year:
                            //codigo y nombre separado por ,
                            var codeAndNameFolderYear = GetNewCodeAndName(format, destinationFolder.Code);
                            var subfolderYear = GetFolder(codeAndNameFolderYear.Split(',').First());
                            //crear carpeta y mover documento
                            if (subfolderYear == null)
                            {
                                Folder newFolder;
                                if (fvCreationPrefix != null && !string.IsNullOrEmpty(fvCreationPrefix.Value))
                                {
                                    newFolder = CreateFolder(codeAndNameFolderYear.Split(',').First(), fvCreationPrefix.Value + codeAndNameFolderYear.Split(',').Last(), destinationFolder, destinationFolder, content, user, defaultLanguage);
                                }
                                else
                                {
                                    newFolder = CreateFolder(codeAndNameFolderYear.Split(',').First(), codeAndNameFolderYear.Split(',').Last(), destinationFolder, destinationFolder, content, user, defaultLanguage);
                                }
                                CopyMetadata(destinationFolder, newFolder);

                                return newFolder;
                            }
                            //mover el documento
                            else
                            {
                                return subfolderYear;
                            }

                        case Month:
                            //se debe verificar la carpeta año, si no existe crearla y luego pasar al proseso de la carpeta mes
                            var folderYear = GetParentForMonthFolder(destinationFolder, content, user, defaultLanguage);
                            //codigo y nombre separado por ,
                            var codeAndNameFolder3 = GetNewCodeAndName(format, folderYear.Code);
                            var subfolder3 = GetFolder(codeAndNameFolder3.Split(',').First());
                            //crear carpeta y mover documento
                            if (subfolder3 == null)
                            {
                                Folder newFolder;
                                if (fvCreationPrefix != null && !string.IsNullOrEmpty(fvCreationPrefix.Value))
                                {
                                    newFolder = CreateFolder(codeAndNameFolder3.Split(',').First(), fvCreationPrefix.Value + codeAndNameFolder3.Split(',').Last(), folderYear, destinationFolder, content, user, defaultLanguage);
                                }
                                else
                                {
                                    newFolder = CreateFolder(codeAndNameFolder3.Split(',').First(), codeAndNameFolder3.Split(',').Last(), folderYear, destinationFolder, content, user, defaultLanguage);
                                }
                                CopyMetadata(destinationFolder, newFolder);

                                return newFolder;
                            }
                            //mover el documento
                            else
                            {
                                return subfolder3;
                            }

                        case Day:
                            //crear la carpeta de año
                            var folderMonthToDay = GetParentForDayFolder(GetParentForMonthFolder(destinationFolder, content, user, defaultLanguage), destinationFolder, content, user, defaultLanguage);

                            var codeAndNameFolderDay = GetNewCodeAndName(format, folderMonthToDay.Code);
                            var subfolderday = GetFolder(codeAndNameFolderDay.Split(',').First());
                            //crear carpeta y mover documento
                            if (subfolderday == null)
                            {
                                Folder newFolder;
                                if (fvCreationPrefix != null && !string.IsNullOrEmpty(fvCreationPrefix.Value))
                                {
                                    newFolder = CreateFolder(codeAndNameFolderDay.Split(',').First(), fvCreationPrefix.Value + codeAndNameFolderDay.Split(',').Last(), folderMonthToDay, destinationFolder, content, user, defaultLanguage);
                                }
                                else
                                {
                                    newFolder = CreateFolder(codeAndNameFolderDay.Split(',').First(), codeAndNameFolderDay.Split(',').Last(), folderMonthToDay, destinationFolder, content, user, defaultLanguage);
                                }
                                CopyMetadata(destinationFolder, newFolder);

                                return newFolder;
                            }
                            //mover el documento
                            else
                            {
                                return subfolderday;
                            }
                    }
                }
            }

            return destinationFolder;
        }

        private CaseFolder SaveCaseFolderWithoutAutomaticSubFolder(CaseFolder caseFolder, bool rebuildHierachie)
        {
            // Se revisa si el expediente tiene un fieldValue para cada uno de los metadatos
            CheckMetadataFieldFromDocumentType(caseFolder);

            var e = new SaveEventArgs();

            OnBeforeSavingCaseFolder(caseFolder, e);

            if (!e.Cancel)
            {
                var savedCaseFolder = SaveCaseFolderRepository(caseFolder, rebuildHierachie);

                OnAfterSavingCaseFolder(caseFolder, e);

                return savedCaseFolder;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        private Document SaveDocumentWithoutAutomaticSubFolder(Document document, bool rebuildHierachie, bool withEvents, bool changeDateModified = true)
        {
            // Se revisa si el documento tiene un fieldValue para cada uno de los metadatos
            CheckMetadataFieldFromDocumentType(document);


            // Si no se ha indicado carpeta, establecemos la de por defecto del tipo, y en su defecto Inbox
            document.Folder = SetFolderToDocument(document);

            //metoco que cuenta las paginas del fichero y las agrega a un metadato
            CountPagesAnnexe(document);

            var e = new SaveEventArgs();

            if (withEvents)
            {
                OnBeforeSavingDocument(document, e);
            }

            if (!e.Cancel)
            {
                var savedDocument = SaveDocumentRepository(document, rebuildHierachie, changeDateModified);

                if (withEvents)
                {
                    OnAfterSavingDocument(document, e);
                }
                return savedDocument;
            }

            throw new OperationNotPossibleException(e.Message);
        }


        /// <summary>
        /// Mover documento a un holder del mismo tipo documental y con cardinalidad libre
        /// </summary>
        /// <returns> True/False </returns>
        private bool MoveDocumentToFreeHolder(CaseFolder caseFolderDestination, Document document)
        {
            var cft = GetCaseFolderType(caseFolderDestination.EntityType.Code);
            var cfElements = cft.CaseFolderElements;
            bool movedToHolder = false;
            foreach (var cfElement in cfElements)
            {
                if (cfElement.DocumentType.Code == document.EntityType.Code)
                {
                    IEnumerable<CaseFolderHolder> holdersElement = null;
                    int holdersCount = 0;
                    if (caseFolderDestination.CaseFolderHolders != null)
                    {
                        holdersElement =
                            caseFolderDestination.CaseFolderHolders.Where(x =>
                                x.CaseFolderElement == cfElement);
                        holdersCount = holdersElement.Count();
                    }
                    if (cfElement.Cardinality > holdersCount || cfElement.Cardinality == 0)
                    {
                        if (document.Id == Guid.Empty)
                        {
                            movedToHolder = CreateHolderFromNewDoc(caseFolderDestination, document, cfElement);
                        }
                        else
                        {
                            try
                            {
                                AssignDocumentToHolderAutomaticStructure(caseFolderDestination, document, cfElement.Code, false);
                                movedToHolder = true;
                            }
                            catch (Exception)
                            {
                                movedToHolder = false;
                                //TODO Retornar el mensaje;
                                //e.Message();
                            }
                        }
                        break;
                    }
                }
            }

            return movedToHolder;
        }

        private CaseFolder AssignDocumentToHolderAutomaticStructure(CaseFolder caseFolder, Document document, string holderCode, bool overwrite)
        {
            if (caseFolder == null) throw new ArgumentNullException("El parámetro caseFolder no puede ser nulo");
            if (document == null) throw new ArgumentNullException("El parámetro document no puede ser nulo");
            if (string.IsNullOrEmpty(holderCode)) throw new ArgumentNullException("El parámetro holderCode no puede ser nulo o vácio");

            var cft = caseFolder.EntityType as CaseFolderType;
            if (cft == null) throw new ArgumentNullException("Error en el tipo del expediente");

            var cfe = GetCaseFolderElement(holderCode);
            if (cfe == null) throw new ArgumentNullException("El parámetro holderCode no corresponde a un holder válido");
            if (cfe.CaseFolderType.Id != cft.Id) throw new ArgumentNullException("El parámetro holderCode no corresponde a un holder válido para este expediente");

            var activeVersion = GetActiveVersion(document.VersionSerieId);
            var isduplicated = false;
            if (caseFolder.CaseFolderHolders != null)
            {
                var cfh = caseFolder.CaseFolderHolders.Where(x => x.CaseFolderElement.Code == holderCode);
                var cfhDuplicated = cfh.FirstOrDefault(x => x.Document != null && x.Document.VersionSerieId == activeVersion.VersionSerieId);
                if (cfhDuplicated != null)
                {
                    isduplicated = true;
                    cfhDuplicated.Document = activeVersion;
                    cfhDuplicated.IsReference = false;

                }
                else if (cfe.Cardinality > 0 && cfe.Cardinality == cfh.Count())
                {
                    if (!overwrite)
                    {
                        throw new ArgumentNullException("No se realizó la operación, porque ya se completó la cardinalidad de este hueco");
                    }
                    else
                    {
                        //Se debe eliminar el holder que tenga el documento más antiguo para darle espacio al nuevo
                        var cfhOld = cfh.OrderBy(x => x.Document.DateCreated).FirstOrDefault();
                        caseFolder.CaseFolderHolders.Remove(cfhOld);
                        SaveCaseFolderWithoutAutomaticSubFolder(caseFolder, false);
                        CaseFolderHolderRepository.Delete(cfhOld);
                    }
                }
                else
                {
                    //
                }
            }

            if (!isduplicated)
            {
                // Eliminamos su hueco si es que se encuentra en uno
                var cs = document.Parent as CaseFolder;
                if (cs != null)
                {
                    var holders = FindAllCaseFoldeHolders().Where(x => x.Document != null && x.Document.Id == activeVersion.Id && !x.IsReference);

                    if (holders.Any())
                    {
                        cs.CaseFolderHolders.Remove(holders.FirstOrDefault());
                        SaveCaseFolderWithoutAutomaticSubFolder(cs, false);
                        CaseFolderHolderRepository.Delete(holders.FirstOrDefault());
                    }
                }

                activeVersion.Parent = caseFolder;

                var holder = new CaseFolderHolder
                {
                    CaseFolder = caseFolder,
                    CaseFolderElement = cfe,
                    Document = activeVersion,
                    IsLabeled = false,
                    IsReference = false
                };

                // Inicializmos los holders
                if (caseFolder.CaseFolderHolders == null)
                    caseFolder.CaseFolderHolders = new List<CaseFolderHolder>();

                // Guardamos el holder
                caseFolder.CaseFolderHolders.Add(holder);
            }
            else
            {
                activeVersion.Parent = caseFolder;
            }

            //Cambiamos la fecha de modificación del expediente
            var parent = caseFolder;
            parent.DateModified = DateTime.Now;
            FolderRepository.SaveOrUpdate(parent);

            // Borramos cache de permisos
            AuthorizationService.DeletePermissionCache(activeVersion);

            // Guardamos el expediente actual
            var savedCaseFolder = SaveCaseFolderWithoutAutomaticSubFolder(caseFolder, false);

            //Volvemos a calcular la jerarquía
            AuthorizationService.RebuildHierarchie(activeVersion);

            //Volvemos a calcular la cache de permisos del documento movido
            AuthorizationService.RebuildPermissionCache(activeVersion);

            var allDocumentVersions = GetAllDocumentVersions(document.Code);
            var notActiveVersions = allDocumentVersions.Where(x => !x.IsActiveVersion);

            foreach (var doc in notActiveVersions)
            {
                doc.Parent = caseFolder;
                SaveDocumentWithoutAutomaticSubFolder(doc, true, false);
            }

            return savedCaseFolder;
        }
        private bool CreateHolderFromNewDoc(CaseFolder caseFolder, Document document, CaseFolderElement cfe)
        {

            if (caseFolder == null) return false;//throw new ArgumentNullException("El parámetro caseFolder no puede ser nulo");
            if (document == null) return false; //throw new ArgumentNullException("El parámetro document no puede ser nulo");
            if (cfe == null) return false;// throw new ArgumentNullException("El parámetro holderCode no corresponde a un holder válido");

            var cft = caseFolder.EntityType as CaseFolderType;
            if (cft == null) return false; //throw new ArgumentNullException("Error en el tipo del expediente");

            if (cfe.CaseFolderType.Id != cft.Id) return false; //throw new ArgumentNullException("El parámetro holderCode no corresponde a un holder válido para este expediente");

            document.Parent = caseFolder;

            var holder = new CaseFolderHolder
            {
                CaseFolder = caseFolder,
                CaseFolderElement = cfe,
                Document = document,
                IsLabeled = false,
                IsReference = false
            };

            // Inicializmos los holders
            if (caseFolder.CaseFolderHolders == null)
                caseFolder.CaseFolderHolders = new List<CaseFolderHolder>();

            // Guardamos el holder
            caseFolder.CaseFolderHolders.Add(holder);

            //Cambiamos la fecha de modificación del expediente
            var parent = holder.CaseFolder;
            parent.DateModified = DateTime.Now;
            var savedFolder = SaveFolder(parent, false, false);

            // Guardamos el expediente actual
            //var savedCaseFolder = DocService.SaveCaseFolder(caseFolder, false);
            return savedFolder != null;
        }

        /// <summary>
        /// buscar o crear carpeta padre para formato dia de carpeta
        /// </summary>
        /// <returns>Folder padre de la carpeta dia</returns>
        private Folder GetParentForDayFolder(Folder parent, Folder destinationFolder, StaticContent content, User user, string defaultLanguage)
        {
            //codigo que deberia tener el padre de la carpeta Dia
            const string Month = "aaaa-mm";
            var codeAndNameFolder = GetNewCodeAndName(Month, parent.Code);
            var parentDay = GetFolder(codeAndNameFolder.Split(',').First());
            if (parentDay != null)
            {
                return parentDay;
            }
            else
            {
                var newFolder = CreateFolder(codeAndNameFolder.Split(',').First(), codeAndNameFolder.Split(',').Last(), parent, destinationFolder, content, user, defaultLanguage);
                CopyMetadata(destinationFolder, newFolder);
                return newFolder;
            }
        }

        /// <summary>
        /// buscar o crear carpeta padre para formato dia de expediente
        /// </summary>
        /// <returns>CaseFolder padre del expediente dia</returns>
        private CaseFolder GetParentForDayCaseFolder(CaseFolder parent, Folder destinationFolder, StaticContent content, User user, string defaultLanguage)
        {
            //codigo que deberia tener el padre de la carpeta Dia
            const string Month = "aaaa-mm";
            var folderService = ServiceLocator.Current.GetInstance<IFolderService>();
            var codeAndNameCaseFolder = GetNewCodeAndName(Month, parent.Code);
            var parentDayCasefolders = folderService.FindChildCaseFolders(parent).Where(x => IsCaseFolder(x.Id));
            var parentDay = GetCaseFolder(codeAndNameCaseFolder.Split(',').First()) ?? (CaseFolder)parentDayCasefolders.FirstOrDefault(x => x.Title.SingleString.Contains(codeAndNameCaseFolder.Split(',').Last()));
            if (parentDay != null)
            {
                return parentDay;
            }
            else
            {
                var newFolder = CreateCaseFolder(codeAndNameCaseFolder.Split(',').First(), codeAndNameCaseFolder.Split(',').Last(), parent, destinationFolder, content, user, defaultLanguage);
                return newFolder;
            }
        }

        /// <summary>
        /// buscar o crear carpeta padre para formato mes de carpeta
        /// </summary>
        /// <returns>Folder padre de la carpeta mes</returns>
        private Folder GetParentForMonthFolder(Folder destinationFolder, StaticContent content, User user, string defaultLanguage)
        {
            //codigo que deberia tener el padre de la carpeta mes
            const string Year = "aaaa";
            var codeAndNameFolder = GetNewCodeAndName(Year, destinationFolder.Code);
            var parentMont = GetFolder(codeAndNameFolder.Split(',').First());
            if (parentMont != null)
            {
                return parentMont;
            }
            else
            {
                var newFolder = CreateFolder(codeAndNameFolder.Split(',').First(), codeAndNameFolder.Split(',').Last(), destinationFolder, destinationFolder, content, user, defaultLanguage);
                CopyMetadata(destinationFolder, newFolder);
                return newFolder;
            }
        }

        /// <summary>
        /// buscar o crear expediente padre para formato mes de expediente
        /// </summary>
        /// <returns>Expediente padre del Expediente del mes</returns>
        private CaseFolder GetParentForMonthCaseFolder(Folder destinationFolder, StaticContent content, User user, string defaultLanguage)
        {
            //codigo que deberia tener el padre de la carpeta mes
            const string Year = "aaaa";
            var codeAndNameCaseFolder = GetNewCodeAndName(Year, destinationFolder.Code);
            var folderService = ServiceLocator.Current.GetInstance<IFolderService>();
            var folderCasefoldersYear = folderService.FindChildCaseFolders(destinationFolder).Where(x => IsCaseFolder(x.Id));
            var parentMont = GetCaseFolder(codeAndNameCaseFolder.Split(',').First()) ?? (CaseFolder)folderCasefoldersYear.FirstOrDefault(x => x.Title.SingleString.Contains(codeAndNameCaseFolder.Split(',').Last()));
            if (parentMont != null)
            {
                return parentMont;
            }
            else
            {
                var newCaseFolder = CreateCaseFolder(codeAndNameCaseFolder.Split(',').First(), codeAndNameCaseFolder.Split(',').Last(), destinationFolder, destinationFolder, content, user, defaultLanguage);
                return newCaseFolder;
            }
        }

        /// <summary>
        /// buscar o crear  carpeta padre para formato mes de expediente
        /// </summary>
        /// <returns>Carpeta padre del Expediente del mes</returns>
        private Folder GetParentFolderForMonthCaseFolder(Folder destinationFolder, StaticContent content, User user, string defaultLanguage)
        {
            //codigo que deberia tener el padre de la carpeta mes
            const string Year = "aaaa";
            var codeAndNameFolder = GetNewCodeAndName(Year, destinationFolder.Code);
            var parentMont = GetFolder(codeAndNameFolder.Split(',').First());
            if (parentMont != null)
            {
                return parentMont;
            }
            else
            {
                //Crear nueva carpeta padre para el expediente con tipo RootFolder
                var idTypeRootFolder = new Guid("07459f23-4f75-46a5-a1c4-640c6f3ca0f1");
                EntityTypeBase entityTypeBase = GetFolderType(idTypeRootFolder);
                if (entityTypeBase == null)
                {
                    entityTypeBase = GetFolderType("RootFolderType");
                }

                Folder newFolder;
                if (content is Document)
                {
                    newFolder = new Folder
                    {
                        Code = codeAndNameFolder.Split(',').First(),
                        Name = codeAndNameFolder.Split(',').Last(),
                        Title = new CultureString(defaultLanguage, codeAndNameFolder.Split(',').Last()),
                        Author = user.UserName,
                        EntityType = entityTypeBase,
                        NoInheritPermissions = false,
                        Description = new CultureString(defaultLanguage, string.Format("Documento: {0}, fecha de modificacion: {1}", ((Document)content).Code, ((Document)content).DateModified)),
                        Parent = destinationFolder
                    };
                }
                else
                {
                    newFolder = new Folder
                    {
                        Code = codeAndNameFolder.Split(',').First(),
                        Name = codeAndNameFolder.Split(',').Last(),
                        Title = new CultureString(defaultLanguage, codeAndNameFolder.Split(',').Last()),
                        Author = user.UserName,
                        EntityType = entityTypeBase,
                        NoInheritPermissions = false,
                        Description = new CultureString(defaultLanguage, string.Format("Documento: {0}, fecha de modificacion: {1}", ((CaseFolder)content).Code, ((CaseFolder)content).DateModified)),
                        Parent = destinationFolder
                    };
                }

                SaveFolder(newFolder, true);
                CopyMetadata(destinationFolder, newFolder);
                return newFolder;
            }
        }


        /// <summary>
        /// creacion del Folder
        /// </summary>
        /// <param name="Code">codigo</param>
        /// <param name="Name">nombre</param>
        /// <param name="parent">padre del folder</param>
        /// <returns></returns>
        private Folder CreateFolder(string Code, string Name, Folder parent, Folder destinationFolder, StaticContent content, User user, string defaultLanguage)
        {
            Folder folder;
            if (content is Document)
            {
                folder = new Folder
                {
                    Code = Code,
                    Name = Name,
                    Title = new CultureString(defaultLanguage, Name),
                    Author = user.UserName,
                    EntityType = GetEntityTypeFolder(destinationFolder),
                    NoInheritPermissions = false,
                    Description = new CultureString(defaultLanguage, string.Format("Documento: {0}, fecha de modificacion: {1}", ((Document)content).Code, ((Document)content).DateModified)),
                    Parent = parent
                };
            }
            else
            {
                folder = new Folder
                {
                    Code = Code,
                    Name = Name,
                    Title = new CultureString(defaultLanguage, Name),
                    Author = user.UserName,
                    EntityType = GetEntityTypeFolder(destinationFolder),
                    NoInheritPermissions = false,
                    Description = new CultureString(defaultLanguage, string.Format("Documento: {0}, fecha de modificacion: {1}", ((CaseFolder)content).Code, ((CaseFolder)content).DateModified)),
                    Parent = parent
                };
            }

            SaveFolder(folder, true);
            return folder;
        }

        /// <summary>
        /// creacion del CaseFolder
        /// </summary>
        /// <param name="Code">codigo</param>
        /// <param name="Name">nombre</param>
        /// <param name="parent">padre del Casefolder</param>
        /// <returns></returns>
        private CaseFolder CreateCaseFolder(string Code, string Name, Folder parent, Folder destinationFolder, StaticContent content, User user, string defaultLanguage)
        {

            CaseFolder caseFolder = new CaseFolder();
            caseFolder.Name = Name;
            caseFolder.Title = new CultureString(defaultLanguage, Name);
            caseFolder.Author = "super";
            caseFolder.EntityType = GetEntityTypeCaseFolder(destinationFolder);
            caseFolder.Code = GenerateCaseFolderCode(caseFolder.EntityType, parent, true, false);
            caseFolder.NoInheritPermissions = false;
            if (content is Document)
            {
                caseFolder.Description = new CultureString(defaultLanguage, string.Format("Documento: {0}, fecha de modificacion: {1}", ((Document)content).Code, ((Document)content).DateModified));
            }
            else
            {
                caseFolder.Description = new CultureString(defaultLanguage, string.Format("Documento: {0}, fecha de modificacion: {1}", ((CaseFolder)content).Code, ((CaseFolder)content).DateModified));
            }
            caseFolder.Language = defaultLanguage;
            caseFolder.Parent = parent;

            try
            {
                if (caseFolder.EntityType != null && caseFolder.EntityType.AssociatedWorkflow != null)
                {
                    if (user != null)
                    {
                        var workflowStates = WorkflowService.GetAllPossibleInitialStates(caseFolder);

                        if (workflowStates != null && workflowStates.Count > 0)
                        {
                            caseFolder.WorkflowState = workflowStates[0].StateName;
                        }

                        caseFolder.WorkflowStateDate = DateTime.Now.ToUniversalTime();

                        var context = new WorkflowContextBase
                        {

                            Content = caseFolder,
                            User = new UserPrincipal(user),
                            Comments = new CultureString(defaultLanguage, "Nuevo expediente desde webservice")
                        };

                        WorkflowService.OnCreateItemWithWorkflow(caseFolder, context);
                    }
                }

            }
            catch (Exception) { }
            finally
            {
                caseFolder.WorkflowStateDate = DateTime.Now.ToUniversalTime();
            }

            SaveCaseFolderWithoutAutomaticSubFolder(caseFolder, true);

            return caseFolder;
        }

        /// <summary>
        /// Buscar EntityType para nuevo folder
        /// </summary>
        /// <returns>tipo parametrizado en metadato de codigo "subFolderCreationEntityType", si no encuentra devuelve el tipo del padre del documento</returns>
        private EntityTypeBase GetEntityTypeFolder(Folder destinationFolder)
        {
            const string EntityTypeCode = "subFolderCreationEntityType";
            FieldValue entityTypeFieldValue = destinationFolder.GetFieldValue(EntityTypeCode);

            if (entityTypeFieldValue != null)
            {
                if (!string.IsNullOrEmpty(entityTypeFieldValue.Value))
                {
                    EntityTypeBase entityTypeBase = GetFolderType(entityTypeFieldValue.Value);

                    if (entityTypeBase != null)
                    {
                        return entityTypeBase;
                    }
                }
            }
            return destinationFolder.EntityType;
        }


        /// <summary>
        /// Buscar EntityType para nuevo CaseFolderfolder
        /// </summary>
        /// <returns>tipo parametrizado en metadato de codigo "subFolderCreationEntityType", si no encuentra devuelve el tipo de expediente raiz</returns>
        private EntityTypeBase GetEntityTypeCaseFolder(Folder destinationFolder)
        {
            const string EntityTypeCode = "subFolderCreationEntityType";
            EntityTypeBase entityTypeFieldValue = null;

            if (destinationFolder.FieldValues != null)
            {
                entityTypeFieldValue = GetCaseFolderType(destinationFolder.GetFieldValue(EntityTypeCode).Value);
            }
            return entityTypeFieldValue ?? FindAllCaseFolderTypes().FirstOrDefault(x => x.Parent == null);
        }

        /// <summary>
        /// codigo y nombre segun el formato solicitado
        /// </summary>
        /// <param name="Format">formato del codigo para el folder</param>
        /// <returns>string que contiene codigo y nombre de la nueva entidad segun formato solicitado, separado por ","</returns>
        private string GetNewCodeAndName(string Format, string codeParent)
        {
            const string Year = "aaaa";
            const string Month = "aaaa-mm";
            const string Month1Level = "aaaa-mm-1-nivel";
            const string Day2Level = "aaaa-dd";
            const string Day = "aaaa-mm-dd";

            switch (Format.ToLower())
            {
                case Day2Level:
                    return string.Format("{0}.{1},{2}", codeParent, DateTime.Now.Month.ToString("d2") + DateTime.Now.Day.ToString("d2"), DateTime.Today.Year.ToString() + '-' + DateTime.Now.Month.ToString("d2") + '-' + DateTime.Now.Day.ToString("d2"));

                case Month1Level:
                    return string.Format("{0}.{1}.{2}", codeParent, DateTime.Today.Year, DateTime.Today.Month.ToString("d2")) + "," + string.Format("{0}-{1}", DateTime.Today.Year, DateTime.Today.Month.ToString("d2"));

                case Year:
                    return string.Format("{0}.{1},{1}", codeParent, DateTime.Today.Year);

                case Month:
                    return string.Format("{0}.{1},{2}", codeParent, DateTime.Now.Month.ToString("d2"), DateTime.Today.Year.ToString() + '-' + DateTime.Now.Month.ToString("d2"));

                case Day:
                    return string.Format("{0}.{1},{1}", codeParent, DateTime.Now.Day);

            }
            return "";
        }

        /// <summary>
        /// tipo de entidad a crear Folder/CaseFolder
        /// </summary>
        /// <returns></returns>
        private string GetChildType(Folder destinationFolder)
        {
            const string ChildType = "subFolderCreationChildType";
            string childType = "folder";
            FieldValue childTypeValue = destinationFolder.GetFieldValue(ChildType);

            if (childTypeValue != null && !string.IsNullOrEmpty(childTypeValue.Value))
            {
                IList<ListElement> listElements = childTypeValue.Field.ListElements;

                foreach (var listElement in listElements)
                {
                    if (listElement.Id.ToString() == childTypeValue.Value)
                    {
                        childType = listElement.Value.SingleString;
                    }
                }
            }

            return childType;
        }

        /// <summary>
        /// valor del metadato tipo lista
        /// </summary>
        /// <param name="fieldValue"></param>
        /// <returns>devuelve el formato de la estructura de carpetas AAAA, AAAA-MM....</returns>
        private static string GetType(FieldValue fieldValue)
        {
            IList<ListElement> listElements = fieldValue.Field.ListElements;

            string type = string.Empty;

            foreach (var listElement in listElements)
            {
                if (listElement.Id.ToString() == fieldValue.Value)
                {
                    type = listElement.Value.SingleString;
                }
            }

            return type;
        }

        /// <summary>
        /// copiar metadatos del padre al hijo
        /// </summary>
        /// <param name="parentFolder">carpeta padre "la automatica"</param>
        /// <param name="childFolder">carpeta creada</param>
        private static void CopyMetadata(Folder parentFolder, Folder childFolder)
        {
            if (parentFolder == null || childFolder == null) return;

            if (parentFolder.EntityType != childFolder.EntityType) return;

            IEnumerable<FieldValue> parentFieldValues = parentFolder.FieldValues.Where(x => x.Field.Schema.Code.ToLower() != "autodata");

            foreach (var parentFieldValue in parentFieldValues)
            {
                childFolder.SetFieldValue(parentFieldValue.Field, parentFieldValue.Value);
            }
        }

        public TransitionInfo GetNextTransitionInCode(Folder caseFolder, string[] transitionsInCode)
        {
            //Variable para anotar el resultado de la transición
            TransitionInfo transitionToExecute = null;

            //Se obtienen las transiciones posibles del expediente
            var transitions = WorkflowService.GetWorkflowTransitions(HttpContext.Current.User, (IWorkflableContent)caseFolder, null);

            if (transitions != null)
            {
                //De las transiciones que tiene el expediente, se escogen las que el código esté dentro de los enviados y se selecciona la primera cuya guarda lo permita
                var transitionsForward = transitions.Where(x => x.TransitionName.In(transitionsInCode)).ToList();
                if (transitionsForward.Any())
                {
                    var trans = transitionsForward.Where(x => !x.GuardFails);
                    transitionToExecute = trans.Any() ? trans.First() : null;

                    //Si no hay ninguna cuya guarda no falle, entonces se selecciona el mensaje de error de la primera de ellas, además
                    //Aquéllos que no pasen la guarda tampoco podrán ser movidos a la carpeta destino
                    if (transitionToExecute == null)
                    {
                        transitionToExecute = new TransitionInfo
                        {
                            GuardFails = true,
                            GuardFailMessage = caseFolder.Code + " - " + transitionsForward.First().GuardFailMessage.Replace("<br/><br/>", " ") + "</br>"
                        };
                    }
                }
            }
            return transitionToExecute;
        }

        private TempDataDictionary MoveDocumentActionsWithTransition(IEnumerable<Document> documents, Folder destinationFolder, string moved, string codeTransition, IPrincipal user)
        {
            var guardsResultMessages = "";
            var transitionsFailsMessages = "";
            var successResults = 0;
            var numfailedGuardsResults = 0;
            var numfailedTransitionsResults = 0;
            var withOutTransitions = 0;

            var transitionsInCode = codeTransition.Split(',');
            var result = new TempDataDictionary();
            foreach (var document in documents)
            {
                if (document == null) continue;

                //Variable para anotar el resultado de la transición
                var workflowResult = new WorkflowResult(false, "");
                TransitionInfo transitionToExecute = null;

                //Se obtienen las transiciones posibles del documento
                var transitions = WorkflowService.GetWorkflowTransitions(user, (IWorkflableContent)document, null);

                if (transitions != null)
                {
                    //De las transiciones que tiene el documento, se escogen las que el código esté dentro de los enviados y se selecciona la primera cuya guarda lo permita
                    var transitionsForward = transitions.Where(x => x.TransitionName.In(transitionsInCode)).ToList();
                    if (transitionsForward.Any())
                    {
                        var trans = transitionsForward.Where(x => !x.GuardFails);
                        transitionToExecute = trans.Any() ? trans.First() : null;

                        //Si no hay ninguna cuya guarda no falle, entonces se selecciona el mensaje de error de la primera de ellas, además
                        //Aquéllos que no pasen la guarda tampoco podrán ser movidos a la carpeta destino
                        if (transitionToExecute == null)
                        {
                            workflowResult.Message = document.Code + " - " + transitionsForward.First().GuardFailMessage.Replace("<br/><br/>", " ") + "</br>";
                        }
                        else
                        {
                            //Se ejecuta la transición
                            var context = new WorkflowContextBase(transitionToExecute.InitialStateName, transitionToExecute.FinalStateName, transitionToExecute.TransitionName, user)
                            {
                                Comments = new CultureString("es-ES", "Estado actualizado por movimiento de carpeta.")
                            };

                            var resultExecuteWorkflow = WorkflowService.ExecuteWorkflow((IWorkflableContent)document, context);
                            if (!resultExecuteWorkflow.IsSuccess)
                            {
                                workflowResult.Message = document.Code + " - " + resultExecuteWorkflow.Message.Replace("<br/><br/>", " ") + "</br>";
                            }
                            workflowResult.IsSuccess = true;

                            //Se hace el movimiento normal si el padre sigue siendo diferente al destino.
                            if (!document.Parent.Equals(destinationFolder))
                            {
                                MoveDocument(document, destinationFolder, moved);
                            }

                        }
                    }
                }

                if (!workflowResult.IsSuccess)
                {
                    if (string.IsNullOrEmpty(workflowResult.Message))
                        withOutTransitions++;
                    else
                    {
                        numfailedGuardsResults++;
                        guardsResultMessages += workflowResult.Message;
                    }
                }
                else
                {
                    successResults++;
                    if (!string.IsNullOrEmpty(workflowResult.Message))
                    {
                        transitionsFailsMessages += document.Code + " - " + workflowResult.Message.Replace("<br/><br/>", " ") + "</br>";
                        numfailedTransitionsResults++;
                    }
                }
            }
            var messageType = (withOutTransitions > 0 || numfailedGuardsResults > 0 || numfailedTransitionsResults > 0) ?
                               MessageType.Warning : MessageType.Success;
            result[messageType] =
                string.Format(
                    "* Se han ejecutado correctamente {0} transiciones sobre {1} documentos. </br>" +
                    "* Documentos sin transiciones de código {2}: {3} </br>" +
                    "* Guardas fallidas ({4}): </br> {5} " +
                    "* Transiciones ejecutadas con errores ({6}): </br> {7}",
                    successResults, documents.Count(), codeTransition, withOutTransitions,
                    numfailedGuardsResults, guardsResultMessages, numfailedTransitionsResults, transitionsFailsMessages);

            return result;
        }

        public CaseFolder MoveDocumentToCaseFolderLight(CaseFolder caseFolder, IEnumerable<Document> documents)
        {
            foreach (var document in documents)
            {
                if (document == null || document.Parent == caseFolder) continue;

                var allDocumentVersions = GetAllDocumentVersions(document.Code).ToList();
                if (!allDocumentVersions.Any())
                {
                    allDocumentVersions.Add(document);
                }

                foreach (var doc in allDocumentVersions)
                {
                    var sourceFolderName = doc.Parent.Name;

                    if (document.Parent is CaseFolder)
                    {
                        var caseFolderHolder = GetCaseFolderHolderByDocumentAndCaseFolder(doc, doc.Parent as CaseFolder);
                        if (caseFolderHolder != null)
                        {
                            caseFolderHolder.CaseFolder.CaseFolderHolders.Remove(caseFolderHolder);
                            SaveCaseFolder(caseFolderHolder.CaseFolder);
                            CaseFolderHolderRepository.Delete(caseFolderHolder);
                        }
                    }

                    doc.Parent = caseFolder;
                    SaveDocument(doc, true, false);

                    // Registro el movimiento en auditoría
                    AuditService.RegisterEntityAction(EventAction.Move, HttpContext.Current.User, doc, doc.Id, string.Format("Movido de {0} a {1}", sourceFolderName, caseFolder.Name));
                }
            }

            return caseFolder;
        }

        public CaseFolder MoveDocumentToCaseFolder(CaseFolder caseFolder, IEnumerable<Document> documents, string moved)
        {
            var e = new SaveEventArgs();

            OnBeforeMovingDocumentToCaseFolder(caseFolder, e);

            if (!e.Cancel)
            {
                MoveDocumentActions(documents, caseFolder, moved);

                var savedCaseFolder = SaveCaseFolderRepository(caseFolder, false);

              
               // OnAfterMovingDocumentToCaseFolder(caseFolder, e);

                return savedCaseFolder;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public CaseFolder MoveFolderToCaseFolder(CaseFolder caseFolder)
        {
            var e = new SaveEventArgs();

            OnBeforeMovingFolderToCaseFolder(caseFolder, e);

            if (!e.Cancel)
            {
                var savedCaseFolder = SaveCaseFolderRepository(caseFolder, false);

                OnAfterMovingFolderToCaseFolder(caseFolder, e);

                return savedCaseFolder;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public void MoveToCaseFolderHolder(Document document, CaseFolderHolder holder, StaticContent currentFolder, bool isreference)
        {

            var sourceFolderName = document.Parent.Name;
            var holderName = holder.CaseFolderElement.Name;
            var holderCode = holder.CaseFolderElement.Code;
            var sourceHolderName = "";
            var sourceHolderCode = "";


            if (document.Parent is CaseFolder)
            {
                var caseFolderHolder = GetCaseFolderHolderByDocumentAndCaseFolder(document, document.Parent as CaseFolder);
                if (caseFolderHolder != null)
                {
                    sourceHolderName = caseFolderHolder.CaseFolderElement.Name;
                    sourceHolderCode = caseFolderHolder.CaseFolderElement.Code;
                }
            }

            Document activeVersion = GetActiveVersion(document.VersionSerieId);

            // Eliminamos el documento del hueco original
            var originalCaseFolder = activeVersion.Parent as CaseFolder;
            if (originalCaseFolder != null)
            {
                var originalHolder = originalCaseFolder.CaseFolderHolders.FirstOrDefault(x => x.Document == activeVersion && !x.IsReference);

                if (originalHolder != null)
                {
                    originalCaseFolder.CaseFolderHolders.Remove(originalHolder);
                    SaveCaseFolder(originalCaseFolder);
                    CaseFolderHolderRepository.Delete(originalHolder);
                }
            }

            // Referenciamos el documento al nuevo hueco
            holder.Document = activeVersion;
            holder.IsReference = isreference;
            SaveCaseFolderHolder(holder);

            if (document.Parent is CaseFolder && document.Parent == currentFolder)
            {
                // Agregamos el holder al expediente
                var casefolder = document.Parent as CaseFolder;
                casefolder.CaseFolderHolders.Add(holder);
            }

            //Cambiamos la fecha de modificación del expediente
            var parent = holder.CaseFolder;
            parent.DateModified = DateTime.Now;
            FolderRepository.SaveOrUpdate(parent);

            try
            {
                if (!isreference)
                {

                    // Añadimos el documento al expediente
                    ((StaticContent)activeVersion.Parent).RemoveChildren(activeVersion);
                    currentFolder.AddChildren(activeVersion);

                    // Borramos cache de permisos
                    AuthorizationService.DeletePermissionCache(activeVersion);

                    // Guardamos el expediente actual
                    SaveCaseFolder((CaseFolder)currentFolder, false);

                    //Volvemos a calcular la jerarquía
                    AuthorizationService.RebuildHierarchie(activeVersion);

                    //Volvemos a calcular la cache de permisos del documento movido

                    if (activeVersion is Document)
                        AuthorizationService.RebuildPermissionCacheOnlyContent(activeVersion);
                    else
                        AuthorizationService.RebuildPermissionCache(activeVersion);

                }

                var allDocumentVersions = GetAllDocumentVersions(document.Code);
                var notActiveVersions = allDocumentVersions.Where(x => !x.IsActiveVersion);

                foreach (var doc in notActiveVersions)
                {
                    doc.Parent = holder.CaseFolder;
                    SaveDocument(doc, !isreference);
                }

                //Registro el movimiento en auditoría
                if (sourceHolderCode.IsNullOrEmpty())
                {
                    AuditService.RegisterEntityAction(EventAction.Move, System.Web.HttpContext.Current.User, document, document.Id, string.Format("Movido de {0} a {1}  (Documento esperado: {2} [{3}])", sourceFolderName, currentFolder.Name, holderName, holderCode));
                }
                else
                {
                    AuditService.RegisterEntityAction(EventAction.Move, System.Web.HttpContext.Current.User, document, document.Id, string.Format("Movido de {0} (Documento esperado: {4} [{5}]) a {1}  (Documento esperado: {2} [{3}])", sourceFolderName, currentFolder.Name, holderName, holderCode, sourceHolderName, sourceHolderCode));
                }
            }
            catch (Exception exmove)
            {
                AuditService.RegisterEntityAction(EventAction.Move, System.Web.HttpContext.Current.User, document, document.Id, string.Format("Ha ocurrido un error " + exmove));
            }

        }

        private CaseFolder SaveCaseFolderRepository(CaseFolder caseFolder, bool rebuildHierachie)
        {
            var folderService = ServiceLocator.Current.GetInstance<IFolderService>();

            //verificamos que el folder ya exista, es decir que lo que
            //se intenta es actualizarlo
            if (caseFolder != null && caseFolder.Id != Guid.Empty)
            {
                var isChildFolder = folderService.IsChildFolder(caseFolder, caseFolder.Folder);
                if (isChildFolder)
                {
                    throw new OperationNotPossibleException("Destination folder is the same or child", MessageType.Error, FolderExceptionTypes.InvalidDestinationFolder.ToString());
                }
            }

            var savedCaseFolder = CaseFolderRepository.SaveOrUpdateContent(caseFolder, rebuildHierachie);

            if (savedCaseFolder.Parent != null)
            {
                //Modificamos la fecha de modificación del padre del documento.
                var parent = savedCaseFolder.Parent;
                parent.DateModified = DateTime.Now;
                FolderRepository.SaveOrUpdate(parent as Folder);
            }

            return savedCaseFolder;
        }

        public CaseFolder UpdateCaseFolder(CaseFolder c)
        {
            return CaseFolderRepository.SaveOrUpdate(c);
        }

        public void DeleteCaseFolder(CaseFolder caseFolder)
        {
            var e = new DeleteEventArgs();

            OnDeletingCaseFolderValidation(caseFolder, e);

            if (e.Cancel)
            {
                if (e.MessageType != null)
                    throw new OperationNotPossibleException(e.Message, e.MessageType);

                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingCaseFolder(caseFolder, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message, e.MessageType);
            }

            // Borramos los PermissionCache
            AuthorizationService.DeletePermissionCacheInBD(caseFolder);
            CaseFolderRepository.Delete(caseFolder);
        }


        public void DeleteCaseFolder(Guid id)
        {
            DeleteCaseFolder(CaseFolderRepository.Get(id));
        }

        public IQueryable<CaseFolder> FindAllCaseFolders()
        {
            return CaseFolderRepository.FindAll();
        }

        public IQueryOver<CaseFolder, CaseFolder> FindAllCaseFoldersQueryOver()
        {
            return CaseFolderRepository.FindAllQueryOver();
        }

        public IQueryOver<CaseFolder, CaseFolder> FindAllAllowedCaseFolders(IPrincipal user, string permission)
        {
            return this.CaseFolderRepository.FindAllFiltered(user, permission);
        }

        public IQueryOver<CaseFolder, CaseFolder> FindAllAllowedCaseFolders(IPrincipal principal, string permission, IEnumerable<Guid> guids)
        {
            var result = this.FindAllAllowedCaseFolders(principal, "View");

            if (guids != null && guids.Count() > 0 && result != null)
            {
                result = result.AndRestrictionOn(x => x.Id).IsIn(guids.ToArray());
            }

            return result;
        }

        public IQueryable<CaseFolder> FindAllAllowedCaseFoldersQueryable(IPrincipal user, string permission)
        {
            var casefolders = this.CaseFolderRepository.FindAllFilteredQueryable(user, permission);

            return casefolders;
        }

        public IList<CaseFolderType> FindAllRootCaseFolderTypes()
        {
            return (from type in CaseFolderTypeRepository.FindAll()
                    where type.Parent == null
                    select type).ToList();
        }

        public string GenerateCaseFolderCode(EntityTypeBase type, Folder folder)
        {
            return GenerateCaseFolderCode(type, folder, false);

        }

        public string GenerateCaseFolderCode(EntityTypeBase type, Folder folder, bool commit)
        {
            return GenerateCaseFolderCode(type, folder, commit, true);
        }

        public string GenerateCaseFolderCode(EntityTypeBase type, Folder folder, bool commit, bool withProtection)
        {
            string initialCode = type.Code;
            bool updateEntity = false;
            if (type.TrdVersionId != Guid.Empty)
            {
                TrdVersion trd = TrdVersionService.GetTrdVersion(type.TrdVersionId);
                if (trd != null && !trd.IsActive)
                {
                    string versionLabel = $"{trd.VersionLabel}.";
                    type.Code = type.Code.Replace(versionLabel, string.Empty);
                    updateEntity = true;
                }
            }

            var context = new CaseFolderCodeGenerationContext(type as CaseFolderType, folder);

            string code = this.ContentCodeGenerator.Generate(typeof(CaseFolder), DocumentSettings.Current.CaseFoldersCodeGenerator, context, commit, withProtection);

            if (updateEntity)
            {
                type.Code = initialCode;
            }

            return code;
        }

        public string GenerateCaseFolderCode(CaseFolderCodeGenerationContext context, Folder folder, bool commit)
        {
            return this.ContentCodeGenerator.Generate(typeof(CaseFolder), DocumentSettings.Current.CaseFoldersCodeGenerator, context, commit);
        }

        public string GenerateCaseFolderCode(CaseFolderCodeGenerationContext context, Folder folder, bool commit, bool withProtection)
        {
            return this.ContentCodeGenerator.Generate(typeof(CaseFolder), DocumentSettings.Current.CaseFoldersCodeGenerator, context, commit, withProtection);
        }

        public string GenerateCaseFolderTypeCode(EntityTypeBase parentEntityType)
        {
            var code = string.Empty;

            var generator = this.CodeGenerationProvider.GetGenerator(typeof(CaseFolderType));
            var context = new CaseFolderTypeCodeGenerationContext(parentEntityType as CaseFolderType);

            if (generator != null)
            {
                code = generator.Generate(context);
            }

            return code;
        }

        public CaseFolder CreateAndSaveCaseFolderCopy(CaseFolder original, Folder folderParent, IPrincipal user)
        {
            return CreateAndSaveCaseFolderCopy(original, folderParent, string.Empty, user);
        }

        public CaseFolder CreateAndSaveCaseFolderCopy(CaseFolder original, Folder folderParent, string action, IPrincipal user)
        {
            var e = new SaveEventArgs();

            OnBeforeCopingCaseFolder(original, e);

            var caseFolderCopy = ((CaseFolder)original.Clone());
            caseFolderCopy.CaseFolderHolders = new List<CaseFolderHolder>();

            caseFolderCopy.Code = GenerateCaseFolderCode(caseFolderCopy.EntityType, folderParent, true);

            caseFolderCopy.DateCreated = DateTime.Now;
            caseFolderCopy.DateModified = DateTime.Now;
            caseFolderCopy.Author = user.Identity.Name;

            if (original.Parent == folderParent || folderParent.GetContents<CaseFolder>().Any(x => x != null && x.Code != caseFolderCopy.Code && x.Name == caseFolderCopy.Name))
            {
                RenameFolder(caseFolderCopy, folderParent, action);
            }

            folderParent.AddChildren(caseFolderCopy);

            // Duplicamos campos variables
            foreach (var fieldValue in original.FieldValues)
            {
                var newFieldValue = (FieldValue)fieldValue.Clone();

                FieldValueRepository.SaveOrUpdate(newFieldValue);

                caseFolderCopy.FieldValues.Add(newFieldValue);
            }

            SaveCaseFolderRepository(caseFolderCopy, false);

            // Almacenamos las correspondencias de los ids de las series de versiones
            // para al duplicar los documentos que no pertenezcan a huecos saber que serieId asignarle
            var versionSeriesIds = new Dictionary<Guid, Guid>();

            // Duplicamos también los huecos y documentos
            foreach (var holder in original.CaseFolderHolders)
            {
                var copyCaseFolderHolder = holder.Clone() as CaseFolderHolder;

                if (copyCaseFolderHolder == null) break;

                copyCaseFolderHolder.CaseFolder = caseFolderCopy;

                SaveCaseFolderHolder(copyCaseFolderHolder);
                caseFolderCopy.CaseFolderHolders.Add(copyCaseFolderHolder);

                if (holder.Document != null)
                {
                    var newVersionSerieId = Guid.NewGuid();

                    versionSeriesIds.Add(holder.Document.VersionSerieId, newVersionSerieId);

                    var documentCopy = CreateAndSaveDocumentCopy(holder.Document, caseFolderCopy, user, newVersionSerieId);
                    copyCaseFolderHolder.Document = documentCopy;
                }
            }

            // Duplicamos las palabras clave
            if (original.Keywords != null)
            {
                if (caseFolderCopy.Keywords == null)
                {
                    caseFolderCopy.Keywords = new List<Keyword>();
                }

                foreach (var keyword in original.Keywords)
                {
                    caseFolderCopy.Keywords.Add(keyword);
                }
            }

            SaveCaseFolderRepository(caseFolderCopy, false);

            // Duplicamos documentos que no estan en los huecos
            foreach (var doc in original.Documents)
            {
                if (original.CaseFolderHolders.All(holder => holder.Document != doc))
                {
                    if (versionSeriesIds.ContainsKey(doc.VersionSerieId))
                    {
                        CreateAndSaveDocumentCopy(doc, caseFolderCopy, user, versionSeriesIds[doc.VersionSerieId]);
                    }
                    else
                    {
                        CreateAndSaveDocumentCopy(doc, caseFolderCopy, user);
                    }
                }
            }

            // Duplicamos también las carpetas hijas
            foreach (var folder in original.Children.OrderBy(x => x.Code))
            {
                if (folder is CaseFolder)
                {
                    CreateAndSaveCaseFolderCopy(folder as CaseFolder, caseFolderCopy, user);

                }
                else
                {
                    if (folder != null)
                    {
                        CreateAndSaveFolderCopy(folder, caseFolderCopy, user);
                    }
                }
            }

            // Duplicamos los permisos
            AuthorizationService.DuplicateContentPermissions(original, caseFolderCopy);

            //Reconstruimos la cache

            AuthorizationService.DeleteHierarchie(caseFolderCopy, false);
            AuthorizationService.RebuildHierarchie(caseFolderCopy);
            AuthorizationService.RebuildPermissionCache(caseFolderCopy);

            OnAfterCopingCaseFolder(original, e);

            return caseFolderCopy;
        }

        //public IList<FormEntry> FindAllFormEntriesByForm(Form form)
        //{
        //    return FormEntryRepository.FindAll().Where(x => x.Form == form).ToList();
        //}

        public Keyword GetKeyword(Guid id)
        {
            return KeywordRepository.Get(id);
        }

        public Keyword GetKeyword(string code)
        {
            return KeywordRepository.FindOne(x => x.Code == code);
        }

        public Keyword SaveKeyword(Keyword keyword)
        {
            return KeywordRepository.SaveOrUpdate(keyword);
        }

        public Keyword UpdateKeyword(Keyword keyword)
        {
            return KeywordRepository.SaveOrUpdate(keyword);
        }

        public bool DeleteKeyword(Keyword keyword)
        {
            var e = new DeleteEventArgs();

            OnDeletingKeywordValidation(keyword, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingKeyword(keyword, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            KeywordRepository.Delete(keyword);
            return true;
        }

        public bool DeleteKeyword(Guid id)
        {
            return this.DeleteKeyword(KeywordRepository.Get(id));
        }

        public IList<Keyword> FindAllKeywords()
        {
            return KeywordRepository.FindAll().ToList();
        }

        public IQueryable<Keyword> FindAllKeywordsQueryable()
        {
            return KeywordRepository.FindAll();
        }

        public CaseFolderType GetCaseFolderType(Guid id)
        {
            return CaseFolderTypeRepository.Get(id);
        }

        public CaseFolderType GetCaseFolderType(string code)
        {
            var cfTypes = CaseFolderTypeRepository.FindAll()
                                         .Where(x => x.Code == code)
                                         .ToList();

            if (!cfTypes.Any())
                return null;

            if (cfTypes.Count == 1)
                return cfTypes.First();

            var trdVersionActive = TrdVersionService.TrdVersions.FirstOrDefault(x => x.IsActive);

            if (trdVersionActive != null)
            {
                var filtered = cfTypes.Where(x => x.TrdVersionId == trdVersionActive.Id).ToList();

                if (filtered.Count == 1)
                    return filtered.First();

                if (filtered.Count > 1)
                    return filtered.OrderByDescending(x => x.DateCreated).FirstOrDefault();
            }

            return cfTypes.FirstOrDefault();
        }

        public CaseFolderType SaveCaseFolderType(CaseFolderType caseFolderType)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingCaseFolderType(caseFolderType, e);

            if (!e.Cancel)
            {
                if (caseFolderType.VersionId == Guid.Empty)
                {
                    caseFolderType.VersionId = ToolsTrdVersion.GetActiveVersionId();
                }

                //Añadimos TrdVersionId
                var trdVersionActive = TrdVersionService.TrdVersions.Where(x => x.IsActive).FirstOrDefault();
                if (trdVersionActive != null && caseFolderType.TrdVersionId == Guid.Empty)
                {
                    caseFolderType.TrdVersionId = trdVersionActive.Id;
                }


                var savedCaseFolderType = CaseFolderTypeRepository.SaveOrUpdate(caseFolderType);

                OnAfterSavingCaseFolderType(caseFolderType, e);

                return savedCaseFolderType;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public CaseFolderType UpdateCaseFolderType(CaseFolderType c)
        {
            return CaseFolderTypeRepository.SaveOrUpdate(c);
        }

        public void DeleteCaseFolderType(CaseFolderType c)
        {
            var e = new DeleteEventArgs();

            OnDeletingCaseFolderTypeValidation(c, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingCaseFolderType(c, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            // Le asignamos como padre de los hijos del elemento a borrar al padre de este
            if (c.Children.Count > 0)
            {
                foreach (var type in c.Children)
                {
                    c.Parent.AddChildren(type);
                }

                var parentType = c.Parent;

                if ((parentType as CaseFolderType) == null)
                {
                    parentType = GetCaseFolderType(c.Parent.Id);
                }

                CaseFolderTypeRepository.Update(parentType as CaseFolderType);
            }

            CaseFolderTypeRepository.Delete(c);
        }

        public void DeleteCaseFolderType(Guid id)
        {
            CaseFolderTypeRepository.Delete(CaseFolderTypeRepository.Get(id));
        }

        public IQueryable<CaseFolderType> FindAllCaseFolderTypes()
        {
            return CaseFolderTypeRepository.FindAll().Where(x => !x.Inactive);
        }

        public IQueryable<CaseFolderType> FindAllCaseFolderTypesWithInactive()
        {
            return CaseFolderTypeRepository.FindAll();
        }

        public IList<CaseFolderType> FindCaseFolderTypesByCode(string code)
        {
            return CaseFolderTypeRepository.FindAll().Where(x => x.Code == code).ToList();
        }

        public IList<CaseFolderType> FindCaseFolderByCodeExceptActual(string code, Guid id)
        {
            return CaseFolderTypeRepository.FindAll().Where(x => x.Code == code && x.Id != id).ToList();
        }

        public ChangeEntityTypeResult ChangeCaseFolderType(CaseFolder casefolder, CaseFolderType caseFolderType, Controller controller)
        {
            var result = new ChangeEntityTypeResult { IsSuccess = true };

            if (casefolder == null)
            {
                throw new ArgumentNullException(nameof(casefolder));
            }

            var isParentClosed = (casefolder.Folder != null && casefolder.Folder.IsClosed);

            if (isParentClosed)
            {
                result.IsSuccess = false;
                //Este mensaje esta en ("Document, ClosedFolder") pero actualmente no se puede acceder a los recursos desde la capa de servicio
                result.Message = "Disculpe, no se pueden crear o editar contenidos en un expediente/carpeta cerrada";

                return result;
            }

            var oldCaseFolderTypeName = casefolder.EntityType.Name;

            if (caseFolderType == null)
            {
                throw new ArgumentNullException(nameof(caseFolderType));
            }

            if (casefolder.EntityType.Code == caseFolderType.Code)
            {
                result.IsSuccess = false;
                result.Message = controller.Resource("Document, SameCaseFolderType");

                return result;
            }

            var dateTime = DateTime.Now;

            casefolder.Metadata.Clear();

            /*if (caseFolderType.IsEqualsOrIsChildType(casefolder.EntityType))
            {*/
            var isAnotherWorkflow = caseFolderType.AssociatedWorkflowId != casefolder.WorkflowId;

            casefolder.EntityType = caseFolderType;

            // Si el workflow del nuevo tipo es diferente, ejecutamos acciones
            if (isAnotherWorkflow)
            {
                var initialState = WorkflowService.GetAllPossibleInitialStates(casefolder).FirstOrDefault();
                if (initialState != null)
                {
                    casefolder.WorkflowState = initialState.StateName;
                }

                var context = new WorkflowContextBase()
                {
                    User = HttpContext.Current.User,
                    InitialState = casefolder.WorkflowState,
                    Content = casefolder,
                    Comments = new CultureString(CultureInfo.CurrentUICulture.Name, "Inicio del workflow")
                };

                var contextResult = WorkflowService.OnCreateItemWithWorkflow(casefolder, context);

                if (contextResult.IsExceptionThrown)
                {
                    result.IsSuccess = false;
                    result.Message = "Ha habido un error al ejecutar alguna acción o guarda del worklfow: " +
                                     contextResult.Exception;

                    return result;
                }

                if (contextResult.IsSuccess && !string.IsNullOrEmpty(contextResult.Message))
                {
                    result.IsSuccess = true;
                    result.Message = contextResult.Message;
                }
            }



            // Actualizar holders, pasándo los documentos a los huecos que correspondan a sus tipos y si no hay espacio se sacan de los huecos

            var documentsInHolders = casefolder.CaseFolderHolders.Select(x => x.Document).ToList();
            foreach (var document in documentsInHolders)
            {
                var possibleHolders = !caseFolderType.RecalculeTrd ? caseFolderType.CaseFolderElements.Where(x => x.DocumentType.Equals(document.EntityType)) : Enumerable.Empty<CaseFolderElement>();
                var removed = false;
                CaseFolderHolder holderWithCappacity = null;
                foreach (var possibleHolder in possibleHolders)
                {
                    var holderInCasefolder = casefolder.CaseFolderHolders.Where(x => x.CaseFolderElement == possibleHolder);
                    if (!holderInCasefolder.Any())
                    {
                        AssignDocumentToHolder(casefolder, document, possibleHolder.Code, false);
                        removed = true;
                        break;
                    }
                    else
                    {
                        if (holderWithCappacity == null && (possibleHolder.Cardinality > holderInCasefolder.Count() || possibleHolder.Cardinality == 0))
                        {
                            holderWithCappacity = holderInCasefolder.First();
                        }
                    }
                }
                if (!removed)
                {
                    if (holderWithCappacity != null)
                    {
                        AssignDocumentToHolder(casefolder, document, holderWithCappacity.CaseFolderElement.Code, false);
                    }
                    else
                    {
                        var casefolderHolder = casefolder.CaseFolderHolders.First(x => x.Document.Equals(document));
                        casefolder.CaseFolderHolders.Remove(casefolderHolder);
                        if (!caseFolderType.RecalculeTrd)
                               SaveCaseFolder(casefolder);
                        CaseFolderHolderRepository.Delete(casefolderHolder);
                    }
                }

            }

            if (caseFolderType.RecalculeTrd)
                SaveCaseFolder(casefolder);

            casefolder.DateModified = DateTime.Now.ToUniversalTime();

            CaseFolderRepository.SaveOrUpdate(casefolder);
            /*}*/

            if (result.IsSuccess)
            {
                // borramos logs del workflow
                foreach (var log in WorkflowLogRepository.FindAll().Where(x => x.TargetId == casefolder.Id))
                {
                    WorkflowLogRepository.Delete(log);
                }

                var userName = HttpContext.Current != null ? HttpContext.Current.User.Identity.Name : string.Empty;

                // archivamos tareas
                foreach (var task in TaskRepository.FindAll().Where(x => x.SourceId == casefolder.Id))
                {
                    if (task.DateCreated.ToLocalTime() < dateTime)
                    {
                        task.UserArchive = userName;
                        task.IsArchived = true;
                        task.ArchivedTime = DateTime.Now;

                        TaskRepository.Update(task);
                    }
                }

                //// Guardamos manualmente el log de auditoría
                //var eventLog = new EventLog
                //{
                //    Action = EventAction.Update,
                //    Date = DateTime.Now.ToUniversalTime(),
                //    Ip = System.Web.Hosting.HostingEnvironment.IsHosted && HttpContext.Current != null ? HttpContext.Current.Request.UserHostAddress : "127.0.0.1",
                //    Target = casefolder.GetType().FullName,
                //    TargetName = casefolder.ToString(),
                //    TargetId = casefolder.Id,
                //    Module = "document",
                //    UserName = userName,
                //    Description = string.Empty,
                //    Parameters = new XmlData(string.Format("<data><item><name>DocumentType</name><type>Adapting.Document.Domain.DocumentType</type><value>{0}</value><oldValue>{1}</oldValue></item></data>", casefolder.EntityType.Name.SingleString, oldCaseFolderTypeName.SingleString))
                //};

                //EventLogRepository.SaveOrUpdate(eventLog);
            }

            return result;
        }

        public ChangeEntityTypeResult ChangeFolderType(Folder folder, FolderType folderType, Controller controller)
        {
            var result = new ChangeEntityTypeResult { IsSuccess = true };

            if (folder == null)
            {
                throw new ArgumentNullException(nameof(folder));
            }

            var oldFolderTypeName = folder.EntityType.Name;

            if (folderType == null)
            {
                throw new ArgumentNullException(nameof(folderType));
            }

            if (folder.EntityType.Code == folderType.Code)
            {
                result.IsSuccess = false;
                result.Message = controller.Resource("Document, SameFolderType");

                return result;
            }

            folder.Metadata.Clear();

            folder.EntityType = folderType;

            folder.DateModified = DateTime.Now.ToUniversalTime();

            if (!folderType.RecalculeTrd)
            {
                if (folder.FieldValues != null)
                {
                    var fieldValues = folder.FieldValues;
                    foreach (var fieldValue in fieldValues)
                    {
                        FieldValueRepository.Delete(fieldValue);
                    }
                    folder.FieldValues.Clear();
                }
            }
           
            FolderRepository.SaveOrUpdate(folder);

            //if (result.IsSuccess)
            //{
            //    // Guardamos manualmente el log de auditoría
            //    var eventLog = new EventLog
            //    {
            //        Action = EventAction.Update,
            //        Date = DateTime.Now.ToUniversalTime(),
            //        Ip = System.Web.Hosting.HostingEnvironment.IsHosted && HttpContext.Current != null ? HttpContext.Current.Request.UserHostAddress : "127.0.0.1",
            //        Target = folder.GetType().FullName,
            //        TargetName = folder.ToString(),
            //        TargetId = folder.Id,
            //        Module = "document",
            //        UserName = HttpContext.Current != null ? HttpContext.Current.User.Identity.Name : string.Empty,
            //        Description = string.Empty,
            //        Parameters = new XmlData(string.Format("<data><item><name>FolderType</name><type>Adapting.Document.Domain.FolderType</type><value>{0}</value><oldValue>{1}</oldValue></item></data>", folder.EntityType.Name.SingleString, oldFolderTypeName.SingleString))
            //    };

            //    EventLogRepository.SaveOrUpdate(eventLog);
            //}

            return result;
        }

        public IList<CaseFolderType> CalculateAllParentsCaseFolderTypes(CaseFolderType caseFolderType)
        {
            var list = new List<CaseFolderType>();

            if (caseFolderType.Parent != null)
            {
                list.Add(caseFolderType.Parent as CaseFolderType);
                list.AddRange(CalculateAllParentsCaseFolderTypes(caseFolderType.Parent as CaseFolderType));
            }

            return list;
        }

        public IList<CaseFolderType> GetAllLockedCaseFolderTypes()
        {
            return CaseFolderTypeRepository.FindAll().Where(x => x.IsLocked).ToList();
        }

        public IList<CaseFolderType> FindAllCaseFolderTypeByParent(CaseFolderType parentcaseFolderType)
        {
            return CaseFolderTypeRepository.FindAll().Where(x => x.Parent == parentcaseFolderType && !x.Inactive).ToList();
        }

        public IList<CaseFolderType> FindAllCaseFolderTypeWithInactiveByParent(CaseFolderType parentcaseFolderType)
        {
            return CaseFolderTypeRepository.FindAll().Where(x => x.Parent == parentcaseFolderType).ToList();
        }

        public FolderType GetFolderType(Guid id)
        {
            return FolderTypeRepository.Get(id);
        }

        public FolderType GetFolderType(string code)
        {
            return FolderTypeRepository.FindOne(x => x.Code == code);
        }

        public FolderType SaveFolderType(FolderType folderType)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingFolderType(folderType, e);

            if (!e.Cancel)
            {
                var savedFolderType = FolderTypeRepository.SaveOrUpdate(folderType);

                OnAfterSavingFolderType(folderType, e);

                return savedFolderType;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public FolderType UpdateFolderType(FolderType c)
        {
            return FolderTypeRepository.SaveOrUpdate(c);
        }

        public void DeleteFolderType(FolderType c)
        {
            var e = new DeleteEventArgs();

            OnDeletingFolderTypeValidation(c, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingFolderType(c, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            FolderTypeRepository.Delete(c);
        }

        public void DeleteFolderType(Guid id)
        {
            var folderType = FolderTypeRepository.Get(id);

            if (folderType != null)
            {
                DeleteFolderType(folderType);
            }
        }

        public IQueryable<FolderType> FindAllFolderTypes()
        {
            return FolderTypeRepository.FindAll();
        }

        public IList<FolderType> FindFolderTypesByCode(string code)
        {
            return FolderTypeRepository.FindAll().Where(x => x.Code == code).ToList();
        }

        public IList<FolderType> FindFolderTypeByCodeExceptActual(string code, Guid id)
        {
            return FolderTypeRepository.FindAll().Where(x => x.Code == code && x.Id != id).ToList();
        }

        public string GenerateFolderTypeCode(EntityTypeBase parentEntityType)
        {
            var code = string.Empty;

            var generator = this.CodeGenerationProvider.GetGenerator(typeof(FolderType));
            var context = new FolderTypeCodeGenerationContext(parentEntityType as FolderType);

            if (generator != null)
            {
                code = generator.Generate(context);
            }

            return code;
        }

        public CaseFolderElement GetCaseFolderElement(int id)
        {
            return CaseFolderElementRepository.Get(id);
        }

        public CaseFolderElement GetCaseFolderElement(string code)
        {
            var cfElements = CaseFolderElementRepository.FindAll().Where(x => x.Code == code).ToList();

            if (!cfElements.Any())
                return null;

            if (cfElements.Count == 1)
                return cfElements.First();

            var trdVersionActive = TrdVersionService.TrdVersions.FirstOrDefault(x => x.IsActive);

            if (trdVersionActive != null)
            {
                var filtered = cfElements.Where(x => x.CaseFolderType.TrdVersionId == trdVersionActive.Id)
                                       .ToList();

                if (filtered.Count == 1)
                    return filtered.First();

                if (filtered.Count > 1)
                {
                    return filtered.FirstOrDefault();
                }
            }

            return cfElements.FirstOrDefault();
        }

        public CaseFolderElement GetPreviusCaseFolderElement(CaseFolderElement element)
        {
            return
                CaseFolderElementRepository.FindOne(
                    x => x.CaseFolderType == element.CaseFolderType && x.Position == element.Position - 1);
        }

        public CaseFolderElement GetNextCaseFolderElement(CaseFolderElement element)
        {
            return
                CaseFolderElementRepository.FindOne(
                    x => x.CaseFolderType == element.CaseFolderType && x.Position == element.Position + 1);
        }

        public CaseFolderElement GetFirstCaseFolderElement(CaseFolderType caseFolderType)
        {
            return CaseFolderElementRepository.FindAll()
                .Where(x => x.CaseFolderType == caseFolderType)
                .OrderBy(x => x.Position)
                .FirstOrDefault();
        }

        public CaseFolderElement GetLastCaseFolderElement(CaseFolderType caseFolderType)
        {
            return
                CaseFolderElementRepository.FindAll()
                    .Where(x => x.CaseFolderType == caseFolderType)
                    .OrderByDescending(x => x.Position)
                    .FirstOrDefault();
        }

        public CaseFolderElement SaveCaseFolderElement(CaseFolderElement c)
        {
            return CaseFolderElementRepository.SaveOrUpdate(c);
        }

        public CaseFolderElement UpdateCaseFolderElement(CaseFolderElement c)
        {
            return CaseFolderElementRepository.SaveOrUpdate(c);
        }

        public void DeleteCaseFolderElement(CaseFolderElement c)
        {
            OnDeleteCaseFolderElement(c);

            DeleteCaseFolderElementRestrictions(c);

            CaseFolderElementRepository.Delete(c);
        }

        private void DeleteCaseFolderElementRestrictions(CaseFolderElement element)
        {
            foreach (var caseFolderElement in CaseFolderElementRepository.FindAll().Where(x => x.Prerequisite == element))
            {
                caseFolderElement.Prerequisite = null;
                CaseFolderElementRepository.SaveOrUpdate(caseFolderElement);
            }

            foreach (var holder in CaseFolderHolderRepository.FindAll())
            {
                if (holder.CaseFolderElement == element)
                {
                    CaseFolderHolderRepository.Delete(holder);
                }
            }
        }

        public void DeleteCaseFolderElement(int id)
        {
            var caseFolderElement = CaseFolderElementRepository.Get(id);

            DeleteCaseFolderElement(caseFolderElement);
        }

        private void OnDeleteCaseFolderElement(CaseFolderElement caseFolderElement)
        {
            // Reordenamos los elementos posteriores
            var fields = this.FindAllCaseFolderElements().Where(x => x.CaseFolderType == caseFolderElement.CaseFolderType && x.Position > caseFolderElement.Position);

            foreach (var f in fields)
            {
                f.Position--;
                CaseFolderElementRepository.Update(f);
            }
        }

        public void ToogleCaseFolderElementPosition(CaseFolderElement fromElementPosition, CaseFolderElement toElementPosition)
        {
            if (fromElementPosition != null && toElementPosition != null && fromElementPosition.Position > 0 && toElementPosition.Position > 0)
            {
                int auxPosition = fromElementPosition.Position;
                fromElementPosition.Position = toElementPosition.Position;
                toElementPosition.Position = auxPosition;

                CaseFolderElementRepository.SaveOrUpdate(fromElementPosition);
                CaseFolderElementRepository.SaveOrUpdate(toElementPosition);
            }
        }

        public IQueryable<CaseFolderElement> FindAllCaseFolderElements()
        {
            return CaseFolderElementRepository.FindAll();
        }

        public IQueryable<CaseFolderElement> FindAllCaseFolderElementsByCode(string code)
        {
            return CaseFolderElementRepository.FindAll().Where(x => x.Code == code);
        }

        public IList<CaseFolderElement> FindCaseFolderElementsByType(CaseFolderType caseFolderType)
        {
            return CaseFolderElementRepository.FindAll().Where(x => x.CaseFolderType == caseFolderType).ToList();
        }

        public bool IsCaseFolderElementCodeEditable()
        {
            var generator = this.CodeGenerationProvider.GetGenerator(typeof(CaseFolderElement));

            if (generator != null)
            {
                return generator.IsEditable();
            }

            return false;
        }

        public IList<CaseFolderElement> FindCaseFolderElementsByCodeExceptActual(string code, int id)
        {
            return this.CaseFolderElementRepository.FindAll().Where(content => content.Code == code && content.Id != id).ToList();
        }

        public CaseFolderHolder GetCaseFolderHolder(Guid id)
        {
            return CaseFolderHolderRepository.Get(id);
        }

        public CaseFolderHolder GetCaseFolderHolderByDocumentAndCaseFolder(Document document, CaseFolder caseFolder)
        {
            try
            {
                return CaseFolderHolderRepository.FindAllQueryOver().Where(x => x.Document.Id == document.Id && x.CaseFolder.Id == caseFolder.Id).List().FirstOrDefault();// .SingleOrDefault();
            }
            catch(Exception)
            {
                return null;
            }
            
        }

        public CaseFolderHolder GetCaseFolderHolderByDocumentAndCaseFolderById(Guid documentId, Guid caseFolderId)
        {
            try
            {
                return CaseFolderHolderRepository.FindAllQueryOver().Where(x => x.Document.Id == documentId && x.CaseFolder.Id == caseFolderId).List().FirstOrDefault();//.SingleOrDefault();
            }
            catch(Exception)
            {
                return null;
            }
            
        }

        public IQueryable<CaseFolderHolder> FindAllCaseFolderHolderByDocument(Document document)
        {
            return CaseFolderHolderRepository.FindAll().Where(x => x.Document == document);
        }

        public CaseFolderHolder SaveCaseFolderHolder(CaseFolderHolder caseFolderHolder)
        {
            return CaseFolderHolderRepository.SaveOrUpdate(caseFolderHolder);
        }

        public void DeleteCaseFolderHolder(CaseFolderHolder holder)
        {
            CaseFolderHolderRepository.Delete(holder);
        }

        public CaseFolder AssignDocumentToHolder(CaseFolder caseFolder, Document document, string holderCode)
        {
            return AssignDocumentToHolder(caseFolder, document, holderCode, false);
        }

        public CaseFolder AssignDocumentToHolder(CaseFolder caseFolder, Document document, string holderCode, bool overwrite)
        {
            if (caseFolder == null) throw new ArgumentNullException("El parámetro caseFolder no puede ser nulo");
            if (document == null) throw new ArgumentNullException("El parámetro document no puede ser nulo");
            if (string.IsNullOrEmpty(holderCode)) throw new ArgumentNullException("El parámetro holderCode no puede ser nulo o vácio");

            var cft = caseFolder.EntityType as CaseFolderType;
            if (cft == null) throw new ArgumentNullException("Error en el tipo del expediente");

            var cfe = GetCaseFolderElement(holderCode);
            if (cfe == null) throw new ArgumentNullException("El parámetro holderCode no corresponde a un holder válido");
            if (cfe.CaseFolderType.Id != cft.Id) throw new ArgumentNullException("El parámetro holderCode no corresponde a un holder válido para este expediente");

            var activeVersion = GetActiveVersion(document.VersionSerieId);
            var isduplicated = false;
            if (caseFolder.CaseFolderHolders != null)
            {
                var cfh = caseFolder.CaseFolderHolders.Where(x => x.CaseFolderElement.Code == holderCode);
                var cfhDuplicated = cfh.FirstOrDefault(x => x.Document != null && x.Document.VersionSerieId == activeVersion.VersionSerieId);
                if (cfhDuplicated != null)
                {
                    isduplicated = true;
                    cfhDuplicated.Document = activeVersion;
                    cfhDuplicated.IsReference = false;

                }
                else if (cfe.Cardinality > 0 && cfe.Cardinality == cfh.Count())
                {
                    if (!overwrite)
                    {
                        throw new ArgumentNullException("No se realizó la operación, porque ya se completó la cardinalidad de este hueco");
                    }
                    else
                    {
                        //Se debe eliminar el holder que tenga el documento más antiguo para darle espacio al nuevo
                        var cfhOld = cfh.OrderBy(x => x.Document.DateCreated).FirstOrDefault();
                        caseFolder.CaseFolderHolders.Remove(cfhOld);
                        SaveCaseFolder(caseFolder);
                        CaseFolderHolderRepository.Delete(cfhOld);
                    }
                }
                else
                {
                    //
                }
            }

            if (!isduplicated)
            {
                // Eliminamos su hueco si es que se encuentra en uno
                var cs = document.Parent as CaseFolder;
                if (cs != null)
                {
                    var holders = FindAllCaseFoldeHolders().Where(x => x.Document != null && x.Document.Id == activeVersion.Id && !x.IsReference);

                    if (holders.Any())
                    {
                        cs.CaseFolderHolders.Remove(holders.FirstOrDefault());
                        SaveCaseFolder(cs);
                        CaseFolderHolderRepository.Delete(holders.FirstOrDefault());
                    }
                }

                activeVersion.Parent = caseFolder;

                var holder = new CaseFolderHolder
                {
                    CaseFolder = caseFolder,
                    CaseFolderElement = cfe,
                    Document = activeVersion,
                    IsLabeled = false,
                    IsReference = false
                };

                // Inicializmos los holders
                if (caseFolder.CaseFolderHolders == null)
                    caseFolder.CaseFolderHolders = new List<CaseFolderHolder>();

                // Guardamos el holder
                caseFolder.CaseFolderHolders.Add(holder);
            }
            else
            {
                activeVersion.Parent = caseFolder;
            }

            //Cambiamos la fecha de modificación del expediente
            var parent = caseFolder;
            parent.DateModified = DateTime.Now;
            FolderRepository.SaveOrUpdate(parent);

            // Borramos cache de permisos
            AuthorizationService.DeletePermissionCache(activeVersion);

            // Guardamos el expediente actual
            var savedCaseFolder = SaveCaseFolder(caseFolder, false);

            //Volvemos a calcular la jerarquía
            AuthorizationService.RebuildHierarchie(activeVersion);

            //Volvemos a calcular la cache de permisos del documento movido
            AuthorizationService.RebuildPermissionCache(activeVersion);

            var allDocumentVersions = GetAllDocumentVersions(document.Code);
            var notActiveVersions = allDocumentVersions.Where(x => !x.IsActiveVersion);

            foreach (var doc in notActiveVersions)
            {
                doc.Parent = caseFolder;
                SaveDocument(doc, true);
            }

            return savedCaseFolder;
        }

        public CaseFolder AssignDocumentToHolderFromDocumentType(CaseFolder caseFolder, Document document)
        {
            if (caseFolder == null) throw new ArgumentNullException("El parámetro caseFolder no puede ser nulo");
            if (document == null) throw new ArgumentNullException("El parámetro document no puede ser nulo");

            var cft = caseFolder.EntityType as CaseFolderType;
            if (cft == null) throw new ArgumentNullException("Error en el tipo del expediente");

            var cfe = CaseFolderElementRepository.FindAll().Where(x => x.CaseFolderType.Id == caseFolder.EntityType.Id);
            if (cfe == null || !cfe.Any()) throw new ArgumentNullException("La serie documental no tiene un holders asociados");

            var caseFolderElements = cfe.Where(x => x.DocumentType.Id == document.EntityType.Id);
            if (!caseFolderElements.Any()) throw new ArgumentNullException("El expediente no tiene huecos con el tipo documental (" + document.EntityType.Name.ToString() + ")");

            var activeVersion = GetActiveVersion(document.VersionSerieId);

            // Eliminamos su hueco si es que se encuentra en uno
            var cs = document.Parent as CaseFolder;
            if (cs != null)
            {
                var holders = FindAllCaseFoldeHolders().Where(x => x.Document != null && x.Document.Id == activeVersion.Id && !x.IsReference);

                if (holders.Any())
                {
                    cs.CaseFolderHolders.Remove(holders.FirstOrDefault());
                    SaveCaseFolder(cs);
                    CaseFolderHolderRepository.Delete(holders.FirstOrDefault());
                }
            }

            activeVersion.Parent = caseFolder;

            var holder = new CaseFolderHolder
            {
                CaseFolder = caseFolder,
                CaseFolderElement = caseFolderElements.FirstOrDefault(),
                Document = activeVersion,
                IsLabeled = false,
                IsReference = false
            };

            // Inicializmos los holders
            if (caseFolder.CaseFolderHolders == null)
                caseFolder.CaseFolderHolders = new List<CaseFolderHolder>();

            // Guardamos el holder
            caseFolder.CaseFolderHolders.Add(holder);

            //Cambiamos la fecha de modificación del expediente
            var parent = holder.CaseFolder;
            parent.DateModified = DateTime.Now;
            FolderRepository.SaveOrUpdate(parent);

            // Borramos cache de permisos
            AuthorizationService.DeletePermissionCache(activeVersion);

            // Guardamos el expediente actual
            var SavedCaseFolder = SaveCaseFolder(caseFolder, false);

            //Volvemos a calcular la jerarquía
            AuthorizationService.RebuildHierarchie(activeVersion);

            //Volvemos a calcular la cache de permisos del documento movido
            AuthorizationService.RebuildPermissionCache(activeVersion);

            var allDocumentVersions = GetAllDocumentVersions(document.Code);
            var notActiveVersions = allDocumentVersions.Where(x => !x.IsActiveVersion);

            foreach (var doc in notActiveVersions)
            {
                doc.Parent = holder.CaseFolder;
                SaveDocument(doc, true);
            }

            return SavedCaseFolder;
        }

        public IQueryable<CaseFolderHolder> FindAllCaseFoldeHolders()
        {
            return CaseFolderHolderRepository.FindAll();
        }

        public IQueryOver<CaseFolderHolder, CaseFolderHolder> FindAllCaseFolderHoldersQueryOver()
        {
            return CaseFolderHolderRepository.FindAllQueryOver();
        }

        /// <summary>
        /// Devuelve un código de carpeta generado a partir del código de la carpeta padre
        /// </summary>
        /// <param name="parentFolder">Carpeta padre</param>
        /// <returns></returns>
        public string GenerateFolderCode(Folder parentFolder)
        {
            return GenerateFolderCode(parentFolder, false);

        }

        /// <summary>
        /// Devuelve un código de carpeta generado a partir del código de la carpeta padre
        /// </summary>
        /// <param name="parentFolder">Carpeta padre</param>
        /// <returns></returns>
        public string GenerateFolderCode(Folder parentFolder, bool commit)
        {
            string initialCode = parentFolder.Code;
            bool updateEntity = false;
            if (parentFolder.TrdVersionId != Guid.Empty)
            {
                TrdVersion trd = TrdVersionService.GetTrdVersion(parentFolder.TrdVersionId);
                if (trd != null && !trd.IsActive)
                {
                    string versionLabel = $"{trd.VersionLabel}.";
                    parentFolder.Code = parentFolder.Code.Replace(versionLabel, string.Empty);
                    updateEntity = true;
                }
            }


            var context = new FolderCodeGenerationContext(parentFolder);

            string code = this.ContentCodeGenerator.Generate(typeof(Folder), DocumentSettings.Current.FoldersCodeGenerator,
                                             context, commit);

            if (updateEntity)
            {
                parentFolder.Code = initialCode;
            }


            return code;

        }

        /// <summary>
        /// Devuelve un código de carpeta generado a partir del código de la carpeta padre
        /// </summary>
        /// <param name="parentFolder">Carpeta padre</param>
        /// <returns></returns>
        public string GenerateFolderCode(FolderCodeGenerationContext context, bool commit)
        {
            return this.ContentCodeGenerator.Generate(typeof(Folder), DocumentSettings.Current.FoldersCodeGenerator, context, commit);
        }

        public string GenerateCaseFolderElementCode(CaseFolderType caseFolderType)
        {
            var code = string.Empty;

            var generator = this.CodeGenerationProvider.GetGenerator(typeof(CaseFolderElement));
            var context = new CaseFolderElementCodeGenerationContext(caseFolderType);

            if (generator != null)
            {
                code = generator.Generate(context);
            }

            return code;
        }

        public string GetNextChildStaticContentCode<T>(T staticContent) where T : StaticContent
        {
            int auxCode = 0;

            var lastChildren =
                StaticContentRepository.FindAll().Where(x => x.Parent == staticContent).OrderByDescending(
                    x => x.DateCreated).FirstOrDefault();

            var code = lastChildren == null ? "0" : (lastChildren).Code;

            if (code.IndexOf(".") > 0)
            {
                code = code.Substring(code.LastIndexOf(".") + 1, code.Length - code.LastIndexOf(".") - 1);
            }

            int codeInt;
            if (int.TryParse(code, out codeInt) && codeInt > auxCode)
            {
                auxCode = codeInt;
            }

            auxCode++;
            return auxCode.ToString("00");
        }

        /// <summary>
        /// Determina si existe algún documento con ese código
        /// </summary>
        /// <param name="code">Código del documento</param>
        /// <returns></returns>
        public bool ExistDocument(string code)
        {
            return GetDocument(code) != null;
        }

        public bool IsCodeEditable()
        {
            var generator = this.CodeGenerationProvider.GetGenerator(typeof(Document), DocumentSettings.Current.DocumentsCodeGenerator);

            if (generator != null)
            {
                return generator.IsEditable();
            }

            return false;
        }

        public void LabelDocument(Document document)
        {
            var e = new SaveEventArgs();

            IEnumerable<Document> allDocumentVersions = GetAllDocumentVersions(document.Code);

            foreach (var doc in allDocumentVersions)
            {
                OnBeforeLabelDocument(doc, e);

                // Marcamos documento como etiquetado

                doc.IsLabeled = true;
                doc.LabeledDate = DateTime.Now;

                SaveDocumentRepository(doc, false);

                OnAfterLabelDocument(doc, e);
            }
        }

        public void UndoLabelDocument(Document document)
        {
            var e = new SaveEventArgs();

            // Marcamos documento como etiquetado

            IEnumerable<Document> allDocumentVersions = GetAllDocumentVersions(document.Code);

            foreach (var doc in allDocumentVersions)
            {
                OnBeforeUndoLabelDocument(doc, e);

                doc.IsLabeled = false;
                doc.LabeledDate = null;

                SaveDocumentRepository(doc, false);

                OnAfterUndoLabelDocument(doc, e);
            }
        }

        public string GenerateDocumentCode(EntityTypeBase documentType, Folder folder)
        {
            return GenerateDocumentCode(documentType, folder, DocumentRegistryMode.Normal);
        }

        public string GenerateDocumentCode(EntityTypeBase documentType, Folder folder, DocumentRegistryMode mode)
        {
            return GenerateDocumentCode(documentType, folder, mode, false);
        }

        public string GenerateDocumentCode(EntityTypeBase documentType, Folder folder, DocumentRegistryMode mode, bool commit)
        {
            return GenerateDocumentCode(documentType, folder, mode, commit, true, null);
        }
        public string GenerateDocumentCode(EntityTypeBase documentType, Folder folder, DocumentRegistryMode mode, bool commit, Class clase)
        {
            return GenerateDocumentCode(documentType, folder, mode, commit, true, clase);
        }
        public string GenerateDocumentCode(EntityTypeBase documentType, Folder folder, DocumentRegistryMode mode, bool commit, bool withProtection)
        {
            string initialCode = documentType.Code;
            bool updateEntity = false;
            if (documentType.TrdVersionId != Guid.Empty)
            {
                TrdVersion trd = TrdVersionService.GetTrdVersion(documentType.TrdVersionId);
                if (trd != null && !trd.IsActive)
                {
                    string versionLabel = $"{trd.VersionLabel}.";
                    documentType.Code = documentType.Code.Replace(versionLabel, string.Empty);
                    updateEntity = true;
                }
            }
            var context = new DocumentCodeGenerationContext(documentType as DocumentType, folder, mode, documentType.Class);
            string code = this.ContentCodeGenerator.Generate(typeof(Document), DocumentSettings.Current.DocumentsCodeGenerator, context, commit, withProtection);
            if (updateEntity)
            {
                documentType.Code = initialCode;
            }

            return code;
        }

        public string GenerateDocumentCode(EntityTypeBase documentType, Folder folder, DocumentRegistryMode mode, bool commit, bool withProtection, Class clase)
        {
            if (clase == null || clase.Id == Guid.Empty)
            {
                clase = documentType.Class;
            }

            string initialCode = documentType.Code;
            bool updateEntity = false;
            if (documentType.TrdVersionId != Guid.Empty)
            {
                TrdVersion trd = TrdVersionService.GetTrdVersion(documentType.TrdVersionId);
                if (trd != null && !trd.IsActive)
                {
                    string versionLabel = $"{trd.VersionLabel}.";
                    documentType.Code = documentType.Code.Replace(versionLabel, string.Empty);
                    updateEntity = true;
                }
            }

            var context = new DocumentCodeGenerationContext(documentType as DocumentType, folder, mode, clase);
            string code = this.ContentCodeGenerator.Generate(typeof(Document), DocumentSettings.Current.DocumentsCodeGenerator, context, commit, withProtection);
            if (updateEntity)
            {
                documentType.Code = initialCode;
            }
            return code;
        }

        public string GenerateDocumentCode(DocumentCodeGenerationContext context, bool commit)
        {
            string initialCode = context.DocumentType != null ? context.DocumentType.Code : string.Empty;
            bool updateEntity = false;
            if (context.DocumentType != null && context.DocumentType.TrdVersionId != Guid.Empty)
            {
                TrdVersion trd = TrdVersionService.GetTrdVersion(context.DocumentType.TrdVersionId);
                if (trd != null && !trd.IsActive)
                {
                    string versionLabel = $"{trd.VersionLabel}.";
                    context.DocumentType.Code = context.DocumentType.Code.Replace(versionLabel, string.Empty);
                    updateEntity = true;
                }
            }

            var contextFinal = new DocumentCodeGenerationContext(context.DocumentType, context.Folder, context.Mode, "hist");

            string code = this.ContentCodeGenerator.Generate(typeof(Document), DocumentSettings.Current.DocumentsCodeGenerator, contextFinal, commit);

            if (updateEntity)
            {
                contextFinal.DocumentType.Code = initialCode;
            }

            return code;
        }
        public Tuple<int, int> GetDocumentCodeMultiple(string Entity, string Class, string Mode, int Increment)
        {
            return this.ContentCodeGenerator.GetEvaluatorForMultiple(Entity, Class, Mode, typeof(Document), DocumentSettings.Current.DocumentsCodeGenerator, Increment);
        }
        public bool SetEvaluatorMultiple(string Entity, string Class, string Mode, string Id, int Last, int New)
        {
            return this.ContentCodeGenerator.SetEvaluatorMultiple(Entity, Class, Mode, Id, Last, New, typeof(Document), DocumentSettings.Current.DocumentsCodeGenerator);
        }
        public string GenerateDocumentCode(DocumentCodeGenerationContext context, bool commit, bool withProtection)
        {
            return this.ContentCodeGenerator.Generate(typeof(Document), DocumentSettings.Current.DocumentsCodeGenerator, context, commit, withProtection);
        }

        /// <summary>
        /// Determina si existe algún tipo documental con ese código
        /// </summary>
        /// <param name="code">Código del tipo</param>
        /// <returns></returns>
        public bool ExistDocumentType(string code)
        {
            return GetDocumentType(code) != null;
        }

        public bool ExistCaseFolderType(string code)
        {
            return GetCaseFolderType(code) != null;
        }
        public bool ExistFolder(string code)
        {
            return GetFolder(code) != null;
        }

        public string GenerateDocumentTypeCode(EntityTypeBase parentDocumentType)
        {
            var code = string.Empty;

            var generator = this.CodeGenerationProvider.GetGenerator(typeof(DocumentType), DocumentSettings.Current.DocumentTypesCodeGenerator);
            var context = new DocumentTypeCodeGenerationContext(parentDocumentType as DocumentType);

            if (generator != null)
            {
                code = generator.Generate(context);
            }

            return code;
        }

        public string GenerateCaseFolderCode(CaseFolderType caseFolderCode, Folder folder)
        {
            var context = new CaseFolderCodeGenerationContext(caseFolderCode, folder);

            return this.ContentCodeGenerator.Generate(typeof(CaseFolder), DocumentSettings.Current.CaseFoldersCodeGenerator, context);

        }

        public string GenerateCaseFolderTypeCode(CaseFolderType caseFolderType)
        {
            var code = string.Empty;

            var generator = this.CodeGenerationProvider.GetGenerator(typeof(CaseFolderType), DocumentSettings.Current.CaseFolderTypesCodeGenerator);
            var context = new CaseFolderTypeCodeGenerationContext(caseFolderType);

            if (generator != null)
            {
                code = generator.Generate(context);
            }

            return code;
        }

        /// <summary>
        /// Obtiene un listado con todos los documentos de la misma serie de versión
        /// </summary>
        /// <param name="versionSerieId">Identificador de la serie</param>
        /// <returns></returns>
        public IEnumerable<Document> GetVersionDocuments(Guid versionSerieId)
        {
            return (from doc in DocumentRepository.FindAll()
                    where doc.VersionSerieId == versionSerieId
                    orderby doc.DateCreated descending
                    select doc);
        }

        /// <summary>
        /// Obtiene el documento con la última versión de la serie
        /// </summary>
        /// <param name="versionSerieId">Identificador de la serie</param>
        /// <returns></returns>
        public Document GetActiveVersion(Guid versionSerieId)
        {
            return (from doc in FindAllDocuments()
                    where doc.IsActiveVersion && doc.VersionSerieId == versionSerieId
                    select doc).FirstOrDefault();
        }

        public void ActivateVersion(Document doc)
        {
            if (doc != null && !doc.Folder.IsClosed)
            {
                var dateCreated = doc.DateCreated;
                var versionSerieId = doc.VersionSerieId;

                CaseFolderHolder holder = null;

                // A la versión activa, le quitamos la marca de activa, sin archivarla                
                var previousActiveVersion = GetActiveVersion(versionSerieId);

                if (previousActiveVersion != null)
                {
                    previousActiveVersion.IsActiveVersion = false;

                    SaveDocument(previousActiveVersion, false);

                    var caseFolder = previousActiveVersion.Parent as CaseFolder;

                    if (caseFolder != null)
                    {
                        // Si el documento pertenece a un hueco del expediente
                        var caseFolderHolder = GetCaseFolderHolderByDocumentAndCaseFolder(previousActiveVersion,
                            caseFolder);

                        if (caseFolderHolder != null)
                        {
                            holder = caseFolderHolder;
                        }
                    }
                }

                // Archivamos todas las versiones anteriores
                var documents = GetVersionDocuments(versionSerieId)
                    .Where(x => x.DateCreated < dateCreated).ToList();

                foreach (var document in documents.Where(document => !document.IsArchived))
                {
                    document.IsActiveVersion = false;

                    this.ArchiveDocument(document);
                }


                // Activamos la versión actual
                doc.IsActiveVersion = true;
                doc.IsArchived = false;

                SaveDocument(doc, false);

                if (holder != null)
                {
                    // Asociamos la nueva versión activa al hueco del expediente
                    holder.Document = doc;

                    SaveCaseFolderHolder(holder);
                }
            }
        }

        public Document GetActiveDocumentVersionByCode(string code)
        {
            return DocumentRepository.FindOne(x => x.Code == code && x.IsActiveVersion);
        }

        public Document GetLatestDocumentVersion(Guid versionSerieId)
        {
           var documents = FindAllDocuments().Where(x => x.VersionSerieId == versionSerieId);


            var maxDate = DateTime.MinValue;
            Document latestDocumentVersion = null;
            foreach (var doc in documents)
            {
                string format = "MM/dd/yyyy HH:mm:ss"; // Formato de la cadena
                if ((bool.TryParse(ConfigurationManager.AppSettings.Get("SortDocumentVersionByCaptureDate"), out bool b) && b) && (DateTime.TryParseExact(doc.GetFieldValue("captureDate")?.RawValue, format, null, DateTimeStyles.None, out DateTime r)))
                {
                    if (r > maxDate)
                    {
                        latestDocumentVersion = doc;
                        maxDate = r;
                    }
                }
                else
                {
                    if (doc.DateCreated > maxDate)
                    {
                        latestDocumentVersion = doc;
                        maxDate = doc.DateCreated;
                    }
                }

            }

            return latestDocumentVersion;
        }
        public Document GetLatestDocumentVersionIsAnonimo(Guid versionId)
        {
            var documents = FindAllDocuments().Where(x => x.VersionSerieId == versionId);

            var maxDate = DateTime.MinValue;
            Document latestDocumentVersion = null;
            foreach (var doc in documents)
            {
                if (doc.DateCreated > maxDate)
                {
                    if (doc.VersionLabel.Contains("ANONIMIZADA"))
                    {
                        latestDocumentVersion = doc;
                    }
                    maxDate = doc.DateCreated;
                }
            }

            return latestDocumentVersion;
        }

        public Document GetDocumentByCodeAndVersion(string code, string version)
        {
            return DocumentRepository.FirstOrDefault(x => x.Code == code && x.VersionLabel == version);
        }

        public Document GetNewVersion(Guid versionSerieId, bool majorVersion, string description, bool anonimoVersion = false)
        {
            return GetNewVersion(versionSerieId, majorVersion, description, true, anonimoVersion);
        }

        public Document GetNewVersion(Guid versionSerieId, bool majorVersion, string description, bool createAnnex, bool anonimoVersion = false)
        {
            var original = GetLatestDocumentVersion(versionSerieId);

            var newVersion = BaseDocumentCopy(original);

            // Actualizamos datos de captura
            SetCaptureValues(newVersion, "newVersionAbox", "Nueva versión desde abox");
            SetRegistryCaptureValues(newVersion, "newVersionAbox", newVersion.Code);

            // Asignamos siguiente número de versión
            newVersion.VersionLabel = GetNextVersionLabel(versionSerieId, majorVersion, anonimoVersion);

            newVersion.VersionDetail = description;

            //se copia anexo principal?
            if (!createAnnex)
            {
                newVersion.MainFile = null;
            }

            //Se actualiza la fecha de alta necesaria para crear una nueva versión
            newVersion.DateCreated = DateTime.Now.ToUniversalTime();

            Document saved = DocumentRepository.SaveOrUpdate(newVersion);

            if (saved.MainFile != null)
            {
                var stream = RepositoryService.GetRepository(DocumentModule.DocumentRepository).GetContent(saved.MainFile.Path);

                if (stream != null)
                {
                    File mainFileClone = (File)original.MainFile.Clone();

                    mainFileClone.Path = new Guid(newVersion.Id.ToString()) + "_" + mainFileClone.Name;
                    mainFileClone.Code = newVersion.Code + "_" + DateTime.Now.Ticks;

                    RepositoryService.GetRepository(DocumentModule.DocumentRepository).SaveContent(stream, mainFileClone);
                    ContentService.SaveFile(mainFileClone, true);

                    newVersion.MainFile = mainFileClone;
                    DocumentRepository.SaveOrUpdate(newVersion);
                }
            }

            DuplicateRelations(original, newVersion);

            DuplicateKeywords(original, newVersion);

            // Crear una nueva versión no implica que sea la versión válida en ese momento
            newVersion.IsActiveVersion = false;

            newVersion.IsArchived = false;

            // Reseteamos workflow
            newVersion.WorkflowState = GetAnInitialWorkflowState(newVersion);
            newVersion.WorkflowStateDate = DateTime.Now;

            if (newVersion.WorkflowId != Guid.Empty)
            {
                var wrapper = new HttpContextWrapper(HttpContext.Current);
                var context = new WorkflowContextBase()
                {
                    Content = newVersion,
                    User = HttpContext.Current.User,
                    HttpContext = wrapper,
                    Comments = new CultureString(CultureInfo.CurrentUICulture.Name, "Inicio del workflow")/*Este mensaje debe ser reemplazado por Html.Resource("Document, WorkflowInit")
                                                                                                           , pero como hasta ahora no se ha implementado un sistema para el manejo de las estiquetas
                                                                                                           en la capa de negocio, se ha colocado la cadena fija*/
                };

                WorkflowService.OnCreateItemWithWorkflow(newVersion, context);

            }

            return newVersion;
        }

        public void SetCaptureValues(Document document, string deviceCode, string deviceName)
        {
            // Código del dispositivo
            var deviceCodeFieldValue = document.FieldValues.FirstOrDefault(x => x.Field.Code == DocumentCaptureMetadata.DeviceCode);
            if (deviceCodeFieldValue == null)
            {
                var field = FieldRepository.FindOne(x => x.Code == DocumentCaptureMetadata.DeviceCode);
                if (field != null)
                {
                    document.FieldValues.Add(new FieldValue { Field = field, Value = deviceCode });
                }

            }
            else
            {
                if (string.IsNullOrEmpty(deviceCodeFieldValue.Value))
                    deviceCodeFieldValue.Value = deviceCode;
            }

            // Nombre del dispositivo
            var deviceNameFieldValue = document.FieldValues.FirstOrDefault(x => x.Field.Code == DocumentCaptureMetadata.DeviceName);
            if (deviceNameFieldValue == null)
            {
                var field = FieldRepository.FindOne(x => x.Code == DocumentCaptureMetadata.DeviceName);

                if (field != null)
                {
                    document.FieldValues.Add(new FieldValue { Field = field, Value = deviceName });
                }
            }
            else
            {
                if (string.IsNullOrEmpty(deviceNameFieldValue.Value))
                    deviceNameFieldValue.Value = deviceName;
            }

            // Versión abox
            var assembly = System.Reflection.Assembly.GetExecutingAssembly();

            var deviceVersion = assembly.GetName().Version.ToString();

            var deviceVersionFieldValue = document.FieldValues.FirstOrDefault(x => x.Field.Code == DocumentCaptureMetadata.DeviceVersion);
            if (deviceVersionFieldValue == null)
            {
                var field = FieldRepository.FindOne(x => x.Code == DocumentCaptureMetadata.DeviceVersion);

                if (field != null)
                {
                    document.FieldValues.Add(new FieldValue { Field = field, Value = deviceVersion });
                }
            }
            else
            {
                if (string.IsNullOrEmpty(deviceVersionFieldValue.Value))
                    deviceVersionFieldValue.Value = deviceVersion;
            }

            // Fecha de captura
            var captureDateFieldValue = document.FieldValues.FirstOrDefault(x => x.Field.Code == DocumentCaptureMetadata.CaptureDate);
            if (captureDateFieldValue == null)
            {
                var field = FieldRepository.FindOne(x => x.Code == DocumentCaptureMetadata.CaptureDate);

                if (field != null)
                {
                    document.FieldValues.Add(new FieldValue { Field = field, Value = DateTime.Now.ToString(Thread.CurrentThread.CurrentCulture) });
                }
            }
            else
            {
                if (string.IsNullOrEmpty(captureDateFieldValue.Value) || document.Id == Guid.Empty)
                    captureDateFieldValue.Value = DateTime.Now.ToString(Thread.CurrentThread.CurrentCulture);
            }

            // Ip cliente
            var captureIpFieldValue = document.FieldValues.FirstOrDefault(x => x.Field.Code == DocumentCaptureMetadata.CaptureIp);
            if (captureIpFieldValue == null)
            {
                var field = FieldRepository.FindOne(x => x.Code == DocumentCaptureMetadata.CaptureIp);

                if (field != null)
                {
                    document.FieldValues.Add(new FieldValue { Field = field, Value = HttpContext.Current != null ? HttpContext.Current.Request.RealUserHostAddress() : string.Empty });
                }
            }
            else
            {
                if (string.IsNullOrEmpty(captureIpFieldValue.Value))
                    captureIpFieldValue.Value = HttpContext.Current != null ? HttpContext.Current.Request.RealUserHostAddress() : string.Empty;
            }

            // MAC cliente
            var macFieldValue = document.FieldValues.FirstOrDefault(x => x.Field.Code == DocumentCaptureMetadata.CaptureMac);
            if (macFieldValue == null)
            {
                var field = FieldRepository.FindOne(x => x.Code == DocumentCaptureMetadata.CaptureMac);

                if (field != null)
                {
                    document.FieldValues.Add(new FieldValue { Field = field, Value = HttpContext.Current != null ? NetworkHelper.GetMAC(NetworkHelper.GetIP(HttpContext.Current.Request.RealUserHostAddress())) : string.Empty });
                }
            }
            else
            {
                if (string.IsNullOrEmpty(macFieldValue.Value))
                    macFieldValue.Value = HttpContext.Current != null ? NetworkHelper.GetMAC(NetworkHelper.GetIP(HttpContext.Current.Request.RealUserHostAddress())) : string.Empty;
            }

            // Obtenemos el generador de códigos de configuración
            var codeGeneratorValue = document.FieldValues.FirstOrDefault(x => x.Field.Code == DocumentCaptureMetadata.CodeGenerator);
            if (codeGeneratorValue == null)
            {
                var field = FieldRepository.FindOne(x => x.Code == DocumentCaptureMetadata.CodeGenerator);

                if (field != null)
                {
                    document.FieldValues.Add(new FieldValue { Field = field, Value = DocumentSettings.Current.DocumentsCodeGenerator });
                }
            }
            else
            {
                if (string.IsNullOrEmpty(codeGeneratorValue.Value))
                    codeGeneratorValue.Value = DocumentSettings.Current.DocumentsCodeGenerator;
            }

            // Formato original (si existe fichero principal)
            if (document.MainFile != null)
            {
                var originalFormat = document.FieldValues.SingleOrDefault(x => x.Field.Code == DocumentCaptureMetadata.OriginalFormat);
                if (originalFormat == null)
                {
                    var field = FieldRepository.FindOne(x => x.Code == DocumentCaptureMetadata.OriginalFormat);

                    if (field != null)
                    {
                        document.FieldValues.Add(new FieldValue { Field = field, Value = document.MainFile.MimeType });
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(originalFormat.Value))
                        originalFormat.Value = document.MainFile.MimeType;
                }
            }
        }

        public void SetRegistryCaptureValues(Document document, string deviceCode, string previousDocumentCode)
        {
            // Fecha en que el documento pasa por registro de E/S
            var registryDateFieldValue = document.FieldValues.FirstOrDefault(x => x.Field.Code == DocumentCaptureMetadata.RegistryCaptureDate);
            if (registryDateFieldValue == null)
            {
                var field = FieldRepository.FindOne(x => x.Code == DocumentCaptureMetadata.RegistryCaptureDate);

                if (field != null)
                {
                    if (field.Type != "MirrorField")
                    {
                        document.FieldValues.Add(new FieldValue { Field = field, Value = DateTime.Now.ToString(Thread.CurrentThread.CurrentCulture) });
                    }
                }
            }
            else
            {
                if (string.IsNullOrEmpty(registryDateFieldValue.Value))
                    registryDateFieldValue.Value = DateTime.Now.ToString(Thread.CurrentThread.CurrentCulture);
            }

            // Author
            var registryAuthorFieldValue = document.FieldValues.FirstOrDefault(x => x.Field.Code == DocumentCaptureMetadata.RegistryAuthor);
            if (registryAuthorFieldValue == null)
            {
                var field = FieldRepository.FindOne(x => x.Code == DocumentCaptureMetadata.RegistryAuthor);

                if (field != null && HttpContext.Current != null && HttpContext.Current.User.Identity.IsAuthenticated)
                {
                    document.FieldValues.Add(new FieldValue { Field = field, Value = HttpContext.Current.User.Identity.Name });
                }
            }
            else
            {
                if (HttpContext.Current != null && HttpContext.Current.User.Identity.IsAuthenticated)
                {
                    if (string.IsNullOrEmpty(registryAuthorFieldValue.Value))
                        registryAuthorFieldValue.Value = HttpContext.Current.User.Identity.Name;
                }
            }

            // Código del dispositivo de captura
            var registryDeviceCodeFieldValue = document.FieldValues.FirstOrDefault(x => x.Field.Code == DocumentCaptureMetadata.RegistryDeviceCode);
            if (registryDeviceCodeFieldValue == null)
            {
                var field = FieldRepository.FindOne(x => x.Code == DocumentCaptureMetadata.RegistryDeviceCode);

                if (field != null)
                {
                    document.FieldValues.Add(new FieldValue { Field = field, Value = deviceCode });
                }
            }
            else
            {
                if (string.IsNullOrEmpty(registryDeviceCodeFieldValue.Value))
                     registryDeviceCodeFieldValue.Value = deviceCode;
            }

            // Código del documento antes del registro
            var registryPreviousCodeFieldValue = document.FieldValues.FirstOrDefault(x => x.Field.Code == DocumentCaptureMetadata.RegistryPreviousCode);
            if (registryPreviousCodeFieldValue == null)
            {
                var field = FieldRepository.FindOne(x => x.Code == DocumentCaptureMetadata.RegistryPreviousCode);

                if (field != null)
                {
                    document.FieldValues.Add(new FieldValue { Field = field, Value = previousDocumentCode });
                }
            }
            else
            {
                if (string.IsNullOrEmpty(registryPreviousCodeFieldValue.Value))
                    registryPreviousCodeFieldValue.Value = previousDocumentCode;
            }
        }

        public int GetChildDocumentsCount(Folder folder, IPrincipal user)
        {
            var count = 0;

            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            foreach (var content in folder.Contents)
            {
                var document = content as Document;

                if (document != null)
                {
                    // Comprobación de permisos para el usuario actual
                    if (authorizationService.CheckStaticAccess("View", user, document))
                    {
                        count++;
                    }
                }
                else
                {
                    // Llamada recursiva para contar los hijos
                    var f = content as Folder;
                    if (f != null)
                    {
                        count += GetChildDocumentsCount(f, user);
                    }
                }
            }

            return count;
        }

        public Document CreateAndSaveDocumentCopy(Document original, Folder folder, IPrincipal user)
        {
            return CreateAndSaveDocumentCopy(original, folder, user, Guid.NewGuid());
        }

        public Document CreateAndSaveDocumentCopy(Document original, Folder folder, IPrincipal user, bool createAnnex)
        {
            return CreateAndSaveDocumentCopy(original, folder, user, Guid.NewGuid(), createAnnex);
        }

        public ErrorResult ValidateVersion(string version)
        {
            var result = FirstVersionValidation(version);

            if (!string.IsNullOrEmpty(result))
            {
                return new ErrorResult { IsSuccess = false, Message = result };
            }

            return new ErrorResult { IsSuccess = true, Message = result };
        }

        public ErrorResult ValidateExistingVersion(Guid versionSerieId, string version)
        {
            var result = FirstVersionValidation(version);

            if (!string.IsNullOrEmpty(result))
            {
                return new ErrorResult { IsSuccess = false, Message = result };
            }

            result = ExistingVersionValidation(versionSerieId, version);

            if (!string.IsNullOrEmpty(result))
            {
                return new ErrorResult { IsSuccess = false, Message = result };
            }

            return new ErrorResult { IsSuccess = true, Message = result };
        }

        public ErrorResult ValidateExistingVersion(string code, string version)
        {
            var result = FirstVersionValidation(version);

            if (!string.IsNullOrEmpty(result))
            {
                return new ErrorResult { IsSuccess = false, Message = result };
            }

            result = ExistingVersionValidation(code, version);

            if (!string.IsNullOrEmpty(result))
            {
                return new ErrorResult { IsSuccess = false, Message = result };
            }

            return new ErrorResult { IsSuccess = true, Message = result };

        }

        private static string FirstVersionValidation(string version)
        {
            if (string.IsNullOrEmpty(version))
            {
                return "EmptyVersion";
            }

            //const string pattern = @"^[^ ]+(\.[^ ]+)?$";
            const string pattern = @"^\w+(\.\w+)?$";
            var rgx = new Regex(pattern, RegexOptions.IgnoreCase);
            var isMatch = rgx.IsMatch(version);

            if (!isMatch)
            {
                return "WrongVersion";
            }

            return string.Empty;
        }

        private string ExistingVersionValidation(Guid versionSerieId, string version)
        {
            var versionDocuments = GetVersionDocuments(versionSerieId);
            var existingVersions = versionDocuments.ToList();

            if (existingVersions.Any(doc => doc.VersionLabel == version))
            {
                return "RepeatedVersionError";
            }

            return string.Empty;
        }

        private string ExistingVersionValidation(string code, string version)
        {
            var allDocumentVersions = GetAllDocumentVersions(code);
            var isRepeated = allDocumentVersions.Any(x => x.VersionLabel == version);

            if (isRepeated)
            {
                return "RepeatedVersionError";
            }

            return string.Empty;
        }

        /// <summary>
        /// Genera un nuevo documento que es una copia del pasado como parámetro
        /// </summary>
        /// <param name="original">Documento original</param>
        /// <param name="folder">Carpeta donde se guardará la copia del documento</param>
        /// <param name="user">usuario que ha copiado el documento</param>
        /// <param name="versionSerieId">Id de la serie (versiones) a la que pertenecerá el documento</param>
        /// <returns>The Document Cloned</returns>
        public Document CreateAndSaveDocumentCopy(Document original, Folder folder, IPrincipal user, Guid versionSerieId)
        {
            return CreateAndSaveDocumentCopyWithRegistryMode(original, folder, user, versionSerieId, original.Mode);
        }

        /// <summary>
        /// Genera un nuevo documento que es una copia del pasado como parámetro
        /// </summary>
        /// <param name="original">Documento original</param>
        /// <param name="folder">Carpeta donde se guardará la copia del documento</param>
        /// <param name="user">usuario que ha copiado el documento</param>
        /// <param name="versionSerieId">Id de la serie (versiones) a la que pertenecerá el documento</param>
        /// <param name="createAnnex">Copiar anexos</param>
        /// <returns>The Document Cloned</returns>
        public Document CreateAndSaveDocumentCopy(Document original, Folder folder, IPrincipal user, Guid versionSerieId, bool createAnnex)
        {
            return CreateAndSaveDocumentCopyWithRegistryMode(original, folder, user, versionSerieId, original.Mode, createAnnex);
        }

        /// <summary>
        /// Genera un nuevo documento que es una copia del pasado como parámetro teniendo en cuenta el modo de registro
        /// </summary>
        /// <param name="original">Documento original</param>
        /// <param name="folder">Carpeta donde se guardará la copia del documento</param>
        /// <param name="user">usuario que ha copiado el documento</param>
        /// <param name="mode">Modo de registro con el que se creará el documento</param>
        /// <returns></returns>
        public Document CreateAndSaveDocumentCopyWithRegistryMode(Document original, Folder folder, IPrincipal user, DocumentRegistryMode mode)
        {
            return CreateAndSaveDocumentCopyWithRegistryMode(original, folder, user, Guid.NewGuid(), mode);
        }

        /// <summary>
        /// Genera un nuevo documento que es una copia del pasado como parámetro teniendo en cuenta el modo de registro
        /// </summary>
        /// <param name="original">Documento original</param>
        /// <param name="folder">Carpeta donde se guardará la copia del documento</param>
        /// <param name="user">usuario que ha copiado el documento</param>
        /// <param name="versionSerieId">Id de la serie (versiones) a la que pertenecerá el documento</param>
        /// <param name="mode">Modo de registro con el que se creará el documento</param>
        /// <returns></returns>
        public Document CreateAndSaveDocumentCopyWithRegistryMode(Document original, Folder folder, IPrincipal user, Guid versionSerieId, DocumentRegistryMode mode)
        {
            return CreateAndSaveDocumentCopyWithRegistryMode(original, folder, user, versionSerieId, mode, true);
        }

        /// <summary>
        /// Genera un nuevo documento que es una copia del pasado como parámetro teniendo en cuenta el modo de registro
        /// </summary>
        /// <param name="original">Documento original</param>
        /// <param name="folder">Carpeta donde se guardará la copia del documento</param>
        /// <param name="user">usuario que ha copiado el documento</param>
        /// <param name="versionSerieId">Id de la serie (versiones) a la que pertenecerá el documento</param>
        /// <param name="mode">Modo de registro con el que se creará el documento</param>
        /// <param name="createAnnex">Copiar anexos</param>
        /// <returns></returns>
        public Document CreateAndSaveDocumentCopyWithRegistryMode(Document original, Folder folder, IPrincipal user, Guid versionSerieId, DocumentRegistryMode mode, bool createAnnex)
        {
            return CreateAndSaveDocumentCopyWithRegistryMode(original, folder, user, versionSerieId, mode, createAnnex, true);
        }
        /// <summary>
        /// Genera un nuevo documento que es una copia del pasado como parámetro teniendo en cuenta el modo de registro
        /// </summary>
        /// <param name="original">Documento original</param>
        /// <param name="folder">Carpeta donde se guardará la copia del documento</param>
        /// <param name="user">usuario que ha copiado el documento</param>
        /// <param name="versionSerieId">Id de la serie (versiones) a la que pertenecerá el documento</param>
        /// <param name="mode">Modo de registro con el que se creará el documento</param>
        /// <param name="createAnnex">Copiar anexos</param>
        /// <param name="duplicateRelations">Copiar relaciones</param>
        /// <returns></returns>
        public Document CreateAndSaveDocumentCopyWithRegistryMode(Document original, Folder folder, IPrincipal user, Guid versionSerieId, DocumentRegistryMode mode, bool createAnnex, bool duplicateRelations)
        {
            Class _class = original.Class != null ? original.Class : original.EntityType.Class;
            return CreateAndSaveDocumentCopyWithClass(original, folder, user, versionSerieId, mode, createAnnex, true, _class);
        }
        /// <summary>
        /// Genera un nuevo documento que es una copia del pasado como parámetro teniendo en cuenta la clase
        /// </summary>
        /// <param name="original">Documento original</param>
        /// <param name="folder">Carpeta donde se guardará la copia del documento</param>
        /// <param name="user">usuario que ha copiado el documento</param>
        /// <param name="versionSerieId">Id de la serie (versiones) a la que pertenecerá el documento</param>
        /// <param name="mode">Modo de registro con el que se creará el documento</param>
        /// <param name="createAnnex">Copiar anexos</param>
        /// <param name="duplicateRelations">Copiar relaciones</param>
        /// <param name="_class">Clase</param>
        /// <returns></returns>
        public Document CreateAndSaveDocumentCopyWithClass(Document original, Folder folder, IPrincipal user, Guid versionSerieId, DocumentRegistryMode mode, bool createAnnex, bool duplicateRelations, Class _class, EntityTypeBase entityTypeBase = null)
        {
            var e = new SaveEventArgs();

            OnBeforeCopingDocument(original, e);

            var copy = BaseDocumentCopy(original);

            copy.Class = _class;

            copy.EntityType = entityTypeBase != null ? entityTypeBase : copy.EntityType;

            copy.Code = GenerateDocumentCode(copy.EntityType, folder, mode, true, _class);
            copy.Author = user.Identity.Name;

            // Se le asigna el modo de registro enviado por parámetro.
            copy.Mode = mode;

            copy.DateCreated = DateTime.Now;
            copy.DateModified = DateTime.Now;

            // Reseteamos workflow
            copy.WorkflowState = GetAnInitialWorkflowState(copy);
            copy.WorkflowStateDate = DateTime.Now.ToUniversalTime();
            //#4623
            // Renombramos si ya existe otro documento con el mismo nombre
            //if (folder.GetContents<Document>().Any(x => x.Code != copy.Code && x.Name == copy.Name))
            //{
            //    RenameDocument(copy, folder, "(copia)");
            //}

            copy.VersionSerieId = versionSerieId;
            copy.IsActiveVersion = original.IsActiveVersion;
            if (!createAnnex)
            {
                copy.MainFile = null;
            }

            // Actualizamos datos de captura
            SetCaptureValues(copy, "newCopyAbox", "Copia de documento");
            SetRegistryCaptureValues(copy, "newVersionAbox", copy.Code);


            //Añadimos el nuevo documento a la carpeta correspondiente donde se va a guardar la copia.
            folder.AddChildren(copy);

            SaveDocument(copy, false);

            // Duplicamos fichero principal
            if (!copy.IsDraft && createAnnex)
            {
                var clonedAnnex = original.MainFile.Clone() as File;

                if (clonedAnnex != null)
                {
                    var repository = RepositoryService.GetRepository(DocumentModule.DocumentRepository);

                    var stream = repository.GetContent(clonedAnnex.Path);

                    if (stream != null)
                    {
                        clonedAnnex.Path = copy.Id + "_" + clonedAnnex.Name;
                        clonedAnnex.Code = copy.Code + "_" + DateTime.Now.Ticks;

                        if (clonedAnnex.Code.Length > 60)
                        {
                            clonedAnnex.Code = clonedAnnex.Code.Shorten(60).Sanitize();
                        }

                        clonedAnnex.Parent = copy;

                        repository.SaveContent(stream, clonedAnnex);

                        clonedAnnex = ContentService.SaveFile(clonedAnnex, false, true);

                        copy.AddChildren(clonedAnnex);

                        copy.MainFile = clonedAnnex;

                        SaveDocument(copy, true);
                    }
                }
            }

            // Duplicamos los anexos
            DuplicateAnnexes(original, copy);


            //Duplicamos las Keywords
            DuplicateKeywords(original, copy);

            // Duplicamos las relaciones
            if (duplicateRelations) DuplicateRelations(original, copy);

            OnAfterCopingDocument(original, e);

            // Duplicamos los permisos
            AuthorizationService.DuplicateContentPermissions(original, copy);
            AuthorizationService.RebuildPermissionCache(copy);

            return copy;
        }

        /// <summary>
        /// Si el documento tenía workflow, establecemos un estado inicial
        /// Primero obtenemos el workflow que aplica al documento (puede venir heredado) 
        /// </summary>
        /// <returns>state name</returns>
        private static string GetAnInitialWorkflowState(Document copy)
        {
            var documentType = copy.EntityType;

            if (documentType == null)
            {
                return string.Empty;
            }

            while (documentType.Workflow == null && documentType.Parent != null)
            {
                if (documentType.Parent != null)
                {
                    documentType = documentType.Parent;
                }
            }

            if (documentType.Workflow != null)
            {
                var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();

                var initialState = workflowService.GetAllPossibleInitialStates(copy).FirstOrDefault();
                if (initialState != null)
                {
                    return initialState.StateName;
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// Realiza un clon del documento y los campos variables.
        /// Función base utilizada al copiar documentos y al crear nuevas versiones
        /// </summary>
        /// <param name="original"></param>
        /// <returns></returns>
        private Document BaseDocumentCopy(Document original)
        {
            var copy = original.Clone() as Document;

            if (copy != null)
            {
                // Duplicamos campos variables
                foreach (var fieldValue in original.FieldValues)
                {
                    var newFieldValue = (FieldValue)fieldValue.Clone();

                    FieldValueRepository.SaveOrUpdate(newFieldValue);

                    copy.FieldValues.Add(newFieldValue);

                    // TODO :: si el campo variable es de tipo fichero, ¿se duplica el fichero?
                }


                // Anotamos el id del documento original en el metadato de captura copySourceId
                var copySourceFieldValue =
                    copy.FieldValues.FirstOrDefault(x => x.Field.Code == DocumentCaptureMetadata.CopySourceId);
                if (copySourceFieldValue == null)
                {
                    var field = FieldRepository.FindOne(x => x.Code == DocumentCaptureMetadata.CopySourceId);

                    if (field != null)
                    {
                        copy.FieldValues.Add(new FieldValue { Field = field, Value = original.Id.ToString() });
                    }
                }
                else
                {
                    copySourceFieldValue.Value = original.Id.ToString();
                }
            }

            return copy;
        }

        public Folder CreateAndSaveFolderCopy(Folder original, Folder folderParent, IPrincipal user)
        {
            return CreateAndSaveFolderCopy(original, folderParent, string.Empty, user);
        }

        /// <summary>
        /// Devuelve una nueva carpeta que es una copia de la pasada como parámetro
        /// </summary>
        /// <param name="original">Carpeta original</param>
        /// <param name="folderParent">Carpeta donde se guardará la nueva copia</param>
        /// <param name="actionName">Nombre de la acción que se se está ejecutando (para presentación).</param>
        /// <param name="user">usuario registrado en la aplicación</param>
        /// <returns>La nueva carpeta copiada de la original.</returns>
        public Folder CreateAndSaveFolderCopy(Folder original, Folder folderParent, string actionName, IPrincipal user)
        {
            var e = new SaveEventArgs();

            OnBeforeCopingFolder(original, e);

            var folderCopy = (Folder)original.Clone();

            folderCopy.Code = GenerateFolderCode(folderParent, true);

            folderCopy.DateCreated = DateTime.Now;
            folderCopy.DateModified = DateTime.Now;
            folderCopy.Author = user.Identity.Name;

            if (original.Parent == folderParent || folderParent.GetContents<Folder>().Any(x => x.Code != folderCopy.Code && x.Name == original.Name))
            {
                RenameFolder(folderCopy, folderParent, actionName);
            }


            folderParent.AddChildren(folderCopy);


            // Duplicamos campos variables
            foreach (var fieldValue in original.FieldValues)
            {
                var newFieldValue = (FieldValue)fieldValue.Clone();

                FieldValueRepository.SaveOrUpdate(newFieldValue);

                folderCopy.FieldValues.Add(newFieldValue);

                // TODO :: si el campo variable es de tipo fichero, ¿se duplica el fichero?
            }

            // Duplicamos también las carpetas hijas
            foreach (var folder in original.Children.OrderBy(x => x.Code))
            {
                if (folder is CaseFolder)
                {
                    CreateAndSaveCaseFolderCopy(folder as CaseFolder, folderCopy, user);

                }
                else
                {
                    if (folder != null)
                    {
                        CreateAndSaveFolderCopy(folder, folderCopy, user);
                    }
                }
            }

            SaveFolderRepository(folderCopy, false);

            // Duplicamos los documentos
            foreach (var document in original.Documents)
            {
                CreateAndSaveDocumentCopy(document, folderCopy, user);

            }

            //Duplicamos las palabras clave
            if (original.Keywords != null)
            {
                if (folderCopy.Keywords == null)
                {
                    folderCopy.Keywords = new List<Keyword>();
                }

                foreach (var keyword in original.Keywords)
                {
                    folderCopy.Keywords.Add(keyword);
                }
            }

            SaveFolderRepository(folderCopy, false);

            // Duplicamos los permisos
            AuthorizationService.DuplicateContentPermissions(original, folderCopy);

            //Reconstruimos la cache

            AuthorizationService.DeleteHierarchie(folderCopy, false);
            AuthorizationService.RebuildHierarchie(folderCopy);
            AuthorizationService.RebuildPermissionCache(folderCopy);

            OnAfterCopingFolder(original, e);

            return folderCopy;
        }

        public void RenameFolder(Folder folderCopy, Folder folderParent, string actionName)
        {
            var nameValues = folderCopy.Title.Languages.ToDictionary(language => language, language => string.Format("{0} {1}", folderCopy.Title.ToString(language), actionName));

            folderCopy.Title = new CultureString(nameValues, folderCopy.Title.DefaultLanguage);

            if (folderParent.GetContents<Folder>().Any(x => x.Code != folderCopy.Code && x.Name == folderCopy.Name))
            {
                RenameFolder(folderCopy, folderParent, actionName);
            }
        }

        public void RenameDocument(Document documentCopy, Folder folderParent, string actionName)
        {
            if (actionName.Contains("[code]")) actionName = actionName.Replace("[code]", documentCopy.Code);

            var nameValues = documentCopy.Title.Languages.ToDictionary(language => language, language => string.Format("{0} {1}", documentCopy.Title.ToString(language), actionName));

            documentCopy.Title = new CultureString(nameValues, documentCopy.Title.DefaultLanguage);
            //documentCopy.Name = documentCopy.Name;
            var listDoc = ContentService.GetChildren(folderParent, documentCopy.GetType()).Cast<Document>();
            if (listDoc.Any(x => x.Code != documentCopy.Code && x.Title.SingleString.Equals(documentCopy.Title.SingleString) && !x.IsRemoved))
            {
                RenameDocument(documentCopy, folderParent, actionName);
            }
        }

        /// <summary>
        /// Obtiene el siguiente número de versión en función si es una versión mayor (1.2 -> 2.0) o menor (1.2 -> 1.3)
        /// </summary>
        /// <param name="versionSerieId">id de la serie</param>
        /// <param name="isMajor"></param>
        /// <returns></returns>
        public string GetNextVersionLabel(Guid versionSerieId, bool isMajor, bool isAnonimo = false)
        {
            var latestDocumentVersion = GetLatestDocumentVersion(versionSerieId);
            var version = latestDocumentVersion.VersionLabel;
            var latestDocumentVersionAnonima = GetLatestDocumentVersionIsAnonimo(versionSerieId);
            var versionanonima = "";

            var newVersion = string.Empty;
            if (isAnonimo)
            {


                if (latestDocumentVersionAnonima == null)
                {

                    newVersion = string.Concat("ANONIMIZADA", "1");

                }
                else
                {
                    versionanonima = latestDocumentVersionAnonima.VersionLabel;
                    if (versionanonima.Contains("ANONIMIZADA"))
                    {

                        var versionParts = versionanonima.Split('.');
                        var anonimaVersionPart = versionParts[0];
                        newVersion = GetNextVersion(anonimaVersionPart);
                    }
                }


            }


            if (version.Contains("."))
            {
                var versionParts = version.Split('.');

                if (isMajor)
                {
                    var majorVersionPart = versionParts[0];
                    newVersion = string.Concat(GetNextVersion(majorVersionPart), ".", versionParts[1]);
                }
                else
                {
                    if (isAnonimo)
                    {
                        newVersion = string.Concat(newVersion);

                    }
                    else
                    {
                        var minorVersionPart = versionParts[1];
                        newVersion = string.Concat(versionParts[0], ".", GetNextVersion(minorVersionPart));
                    }
                }
            }
            else
            {
                if (isMajor)
                {
                    newVersion = GetNextVersion(version);
                }
                else
                {
                    if (isAnonimo)
                    {
                        newVersion = string.Concat(newVersion);
                    }
                    else
                    {
                        newVersion = string.Concat(version, ".1");
                    }
                }
            }

            return newVersion;
        }

        private string GetNextVersion(string version)
        {
            var newVersion = string.Empty;
            var lastVersionDigits = GetLastVersionDigits(version);

            if (!string.IsNullOrEmpty(lastVersionDigits))
            {
                var versionWithoutNumberLength = version.Length - lastVersionDigits.Length;
                var digits = int.Parse(lastVersionDigits);
                newVersion = string.Concat(version.Substring(0, versionWithoutNumberLength), (digits + 1));
            }
            else
            {
                newVersion = string.Concat(version, "1");
            }

            return newVersion;
        }

        private string GetLastVersionDigits(string version)
        {
            var reverseVersion = ReverseString(version);
            var lastDigits = string.Empty;

            for (int i = 0; i <= reverseVersion.Length - 1; i++)
            {
                if (Char.IsNumber(reverseVersion[i]))
                    lastDigits += reverseVersion[i];
                else
                    break;
            }

            return ReverseString(lastDigits);
        }

        private string ReverseString(string str)
        {
            var strArray = str.ToCharArray();
            Array.Reverse(strArray);
            return new string(strArray);
        }

        /// <summary>
        /// Duplica las relaciones que un documento tiene con otros (en ambas direcciones)
        /// </summary>
        /// <param name="source">Documento original</param>
        /// <param name="target">Documento al que se van a establecer las nuevas relaciones</param>
        public void DuplicateRelations(Document source, Document target)
        {
            var sourceRelations = ContentRelationRepository.FindAll().Where(x => x.Source == source || x.Target == source).OrderBy(x => x.Position);

            foreach (var sourceRelation in sourceRelations)
            {
                var newRelation = new ContentRelation();

                if (sourceRelation.Source == source)
                {
                    newRelation.Source = target;
                    newRelation.Target = sourceRelation.Target;
                    newRelation.RelationType = sourceRelation.RelationType;
                }

                if (sourceRelation.Target == source)
                {
                    newRelation.Source = sourceRelation.Source;
                    newRelation.Target = target;
                    newRelation.RelationType = sourceRelation.RelationType;
                }

                ContentRelationRepository.SaveOrUpdate(newRelation);
            }

            if (sourceRelations.Count() > 0 && !target.HasRelations)
            {
                target.HasRelations = true;
                SaveDocument(target, false);
            }
        }

        /// <summary>
        /// Duplica las keywords de un documento al documento copia
        /// </summary>
        /// <param name="source">Documento original</param>
        /// <param name="target">Documento al que se van a copiar las keywords</param>
        public void DuplicateKeywords(Document source, Document target)
        {
            if (source.Keywords != null)
            {
                foreach (var keyword in source.Keywords)
                {
                    target.Keywords.Add(keyword);
                }
            }
        }

        public void UnlockDocument(Document doc)
        {
            var e = new SaveEventArgs();

            OnBeforeUnLockDocument(doc, e);

            doc.IsLocked = false;
            doc.LockedBy = string.Empty;
            SaveDocumentRepository(doc, false);

            OnAfterUnlockDocument(doc, e);
        }

        public bool LockDocument(Document doc)
        {
            var e = new SaveEventArgs();

            OnBeforeLockDocument(doc, e);

            doc.IsLocked = true;
            doc.LockedBy = HttpContext.Current.User.Identity.Name;
            SaveDocumentRepository(doc, false);

            OnAfterLockDocument(doc, e);

            return true;
        }

        public void UnlockDocumentType(DocumentType documentType)
        {
            documentType.IsLocked = false;

            SaveDocumentType(documentType);
        }

        public void LockDocumentType(DocumentType documentType)
        {
            documentType.IsLocked = true;

            SaveDocumentType(documentType);
        }

        public void UnlockCaseFolderType(CaseFolderType caseFolderType)
        {
            caseFolderType.IsLocked = false;

            SaveCaseFolderType(caseFolderType);
        }

        public void LockCaseFolderType(CaseFolderType caseFolderType)
        {
            caseFolderType.IsLocked = true;

            SaveCaseFolderType(caseFolderType);
        }

        public void ArchiveDocument(Document document)
        {
            var e = new SaveEventArgs();

            OnBeforeArchiveDocument(document, e);

            document.IsArchived = true;

            SaveDocumentRepository(document, false);

            OnAfterArchiveDocument(document, e);
        }

        public void UnArchiveDocument(Document document)
        {
            var e = new SaveEventArgs();

            OnBeforeUnArchiveDocument(document, e);

            document.IsArchived = false;

            SaveDocumentRepository(document, false);

            OnAfterUnArchiveDocument(document, e);
        }

        public void CreateUserFolder(string folderDescription, string username)
        {
            var user = UserRepository.FindOne(x => x.UserName == username);

            //Verificamos que esten activas la creación de carpetas para usuarios
            var folderCode = DocumentSettings.Current.FolderCodeToUserFolders;
            if (folderCode.IsNullOrEmpty()) return;
            var parentFolder = GetFolder(folderCode);

            // Si es superuser o partner no creamos la carpeta de Mis Documentos
            if (user != null && parentFolder != null)
            {
                var cultures = GlobalSettings.Current.AvailableCultures.ToDictionary(culture => culture, culture => string.Format("Mis documentos ({0})", username));

                var folderType = parentFolder.EntityType;

                // Creamos carpeta para el usuario
                var folder = new Folder
                {
                    Parent = parentFolder,
                    //this.GetFolder(Folder.RootFolder),
                    EntityType = folderType,
                    Author = username,
                    Code = string.Format(Folder.UserFolderCode, username),
                    Description = new CultureString(GlobalSettings.Current.AvailableCultures[0], string.Format("{1} {0}", username, folderDescription)),
                    Title = new CultureString(cultures, GlobalSettings.Current.AvailableCultures[0]),
                    IsProtected = false,
                    NoInheritPermissions = true
                };

                SaveFolder(folder);

                if (!HttpContext.Current.User.IsInRole(Role.SuperUser) &&
                    !HttpContext.Current.User.IsInRole(Role.Partner))
                {
                    var userService = ServiceLocator.Current.GetInstance<IUserService>();

                    // Comprobamos si existe el role del usuario para asignarle permisos
                    var userRole = userService.GetOrCreateHiddenRoleForUser(user);

                    if (userRole.Code == "u" + user.Id)
                    {
                        // Asignamos permisos a la carpeta para el usuario
                        var permission = new ContentPermission
                        {
                            ViewPermission = true,
                            EditPermission = true,
                            DeletePermission = true,
                            Role = userRole,
                            StaticContent = folder
                        };

                        ContentPermissionRepository.SaveOrUpdate(permission);
                    }

                    AuthorizationService.RebuildHierarchie(folder);
                    AuthorizationService.RebuildPermissionCache(folder);
                }
            }
        }

        public void DocumentToRecord(Document document)
        {
            if (!document.IsRecord && !document.IsDraft)
            {
                document.IsRecord = true;
                document.RecordDateCreated = DateTime.Now.ToUniversalTime();
                document.RecordDateHashChecked = DateTime.Now.ToUniversalTime();

                if (HttpContext.Current != null)
                {
                    document.RecordAuthor = HttpContext.Current.User.Identity.Name;
                }

                ContentService.SaveFile(document.MainFile);

                // Si estaba bloqueado, lo desbloqueo, ya que en Record no tiene sentido estar bloqueado
                //document.IsLocked = false;
                DocumentRepository.Update(document);
            }
        }

        public void RecordToDocument(Document document)
        {
            // TODO :: realizar operaciones para requeridas para pasar a document

            if (document.IsRecord)
            {
                document.IsRecord = false;

                var file = document.MainFile;

                if (file != null)
                {
                    document.MainFile.Hash = null;
                    file.Hash = null;
                    ContentService.SaveFileWithoutHash(file);
                }

                DocumentRepository.Update(document);
            }
        }

        public void DocumentToDraft(Document document)
        {
            // Borramos fichero físico
            RepositoryService.DeleteFile(DocumentModule.DocumentRepository, document.MainFile.Id);

            // FileRepository.Delete(document.MainFile);
            document.RemoveChildren(document.MainFile);
            document.MainFile = null;

            // Borramos estado del documento -- Ya esto no es necesario porque los borradores tambien manejan wfs
            // document.WorkflowState = string.Empty;

            SaveDocument(document, false);
        }
        public void UpdateDocumentCodeInConfig(string code)
        {
            var documentCodeEntry = ConfigurationEntryRepository.FindOne(x => x.Section == "Document" && x.Keyword == "LastDocumentCode");

            documentCodeEntry.Value = code;

            ConfigurationEntryRepository.Update(documentCodeEntry);

            // Actualizo fecha último código
            var documentCodeDateEntry = ConfigurationEntryRepository.FindOne(x => x.Section == "Document" && x.Keyword == "LastDocumentCodeDate");

            documentCodeDateEntry.Value = DateTime.Now.ToString(Thread.CurrentThread.CurrentCulture);

            ConfigurationEntryRepository.Update(documentCodeDateEntry);
        }


        public void SaveNotificationLog(IEnumerable<StaticContent> contents, IMultipleAddress multipleAddress, IList<UserGroup> listUserGroup, string message)
        {
            // Get IP
            var currentIP = "127.0.0.1"; // Localhost, if not hosted

            if (System.Web.Hosting.HostingEnvironment.IsHosted)
            {
                currentIP = HttpContext.Current.Request.UserHostAddress;
            }

            foreach (var staticContent in contents)
            {
                var description = new StringBuilder(string.Format("Usuarios: {0}", multipleAddress.Addresses.Aggregate(string.Empty,
                                                                     (current, recipient) =>
                                                                     current +
                                                                     string.Format("{0} <{1}>, ", recipient.Name,
                                                                                   recipient.Address))));
                var listString = new List<string>();
                if (listUserGroup.Any())
                {
                    listString.AddRange(listUserGroup.Select(userGroup => userGroup.Name));
                    description.Append(string.Format(" Grupos de usuario: {0}", string.Join(",", listString)));
                }

                var log = new EventLog
                {
                    Action = EventAction.SendMail,
                    Date = DateTime.Now.ToUniversalTime(),
                    Ip = currentIP,
                    Target = GetTargetForLog(staticContent.GetType()),
                    TargetName = staticContent.Name.Length >= 255 ? string.Format("{0}...", staticContent.Name.Substring(0, 250)) : staticContent.Name,
                    TargetId = staticContent.Id,
                    Module = DocumentModule.ModuleName,
                    UserName = HttpContext.Current.User.Identity.Name,
                    Description = description.ToString(),
                    Parameters = new XmlData("<data><item><name>Texto enviado</name><type>String</type><value>" + message + "</value><oldValue></oldValue></item></data>")
                };

                EventLogRepository.SaveOrUpdate(log);
            }
        }

        public void SaveSendByMailLog(IEnumerable<StaticContent> contents, IMultipleAddress multipleAddress, IList<UserGroup> listUserGroup, string message, Boolean annexSecondary, List<String> listEmail)
        {
            // Get IP
            var currentIP = "127.0.0.1"; // Localhost, if not hosted

            if (System.Web.Hosting.HostingEnvironment.IsHosted)
            {
                currentIP = HttpContext.Current.Request.UserHostAddress;
            }

            foreach (Document document in contents)
            {
                var description = new StringBuilder();
                if (multipleAddress.Addresses.Any())
                {
                    var aux = multipleAddress.Addresses;
                    if (listEmail != null) aux = multipleAddress.Addresses.Where(x => !listEmail.Contains(x.Address));

                    description.Append(string.Format("Usuarios : {0}", string.Join(",", aux.Select(addres => string.Format("{0} <{1}>", addres.Name, addres.Address)).ToList())));
                }
                //var description = new StringBuilder(string.Format("Usuarios: {0}", multipleAddress.Addresses.Aggregate(string.Empty,(current, recipient) =>current +string.Format("{0} <{1}>, ", recipient.Name,recipient.Address))));

                if (listUserGroup.Any())
                {
                    description.Append(string.Format(" Grupos de usuario: {0}", string.Join(",", listUserGroup.Select(userGroup => userGroup.Name).ToList())));
                }

                if (document.MainFile != null)
                {
                    description.Append(string.Format(" Anexo principal: {0}", document.MainFile.Name));
                }

                if (annexSecondary && document.Files.Any())
                {
                    description.Append(string.Format(" Anexo secundario: {0}", string.Join(",", document.Files.Select(file => file.Name).ToList())));
                }

                if (listEmail.Any())
                {
                    description.Append(string.Format(" Correos externos: {0}", string.Join(",", listEmail)));
                }

                var log = new EventLog
                {
                    Action = EventAction.SendMail,
                    Date = DateTime.Now.ToUniversalTime(),
                    Ip = currentIP,
                    Target = GetTargetForLog(document.GetType()),
                    TargetName = document.Name,
                    TargetId = document.Id,
                    Module = DocumentModule.ModuleName,
                    UserName = HttpContext.Current.User.Identity.Name,
                    Description = description.ToString(),
                    Parameters = new XmlData("<data><item><name>Texto enviado</name><type>String</type><value>" + message + "</value><oldValue></oldValue></item></data>")
                };

                EventLogRepository.SaveOrUpdate(log);
            }
        }

        private string GetTargetForLog(Type type)
        {
            var target = string.Empty;
            if (type != null)
            {
                target = type.AssemblyQualifiedName;
                if (!string.IsNullOrEmpty(target))
                {
                    var parts = target.Split(',');
                    if (parts.Length > 1)
                    {
                        target = string.Format("{0}, {1}", parts[0], parts[1]);
                    }
                }
            }
            return target;
        }

        public Document CreateFileToTemplate(Document doc, File templateFile, string formMetadata, string nameTemplate)
        {
            return CreateFileToTemplate(doc, templateFile, formMetadata, nameTemplate, string.Empty,false);
        }

        private Dictionary<string, string> _ListOrgWithMetadata = new Dictionary<string, string>();

        public Document CreateFileToTemplate(Document doc, File templateFile, string formMetadata, string nameTemplate, string annextype, bool isDynamicTemplate = false, string codeTemplate = "", string body = "", bool withEvents = true)
        {
            if (templateFile != null)
            {
                _ListOrgWithMetadata = new Dictionary<string, string>();

                var values = new List<TemplateFieldValue>();

                var templateType = Path.GetExtension(templateFile.Path);

                var fieldValuesOfTemplate = new Dictionary<string, FieldValue>();

                CheckMetadataFieldFromDocumentType(doc);

                GetFieldValuesOfTemplate(templateType, templateFile, doc, fieldValuesOfTemplate, isDynamicTemplate);

                LoadListTemplateFieldValue(values, fieldValuesOfTemplate.Any() ? fieldValuesOfTemplate : doc.FieldValues.ToDictionary(x => x.Field.Code, x => x), templateFile, doc);

                //Se añade la descripción a piñon
                values.Add(new TemplateFieldValue("html", "this.description", doc.Description.SingleString));
                //Se añade la body a piñon
                values.Add(new TemplateFieldValue("html", "this.body", body));
                //Se añade el código del doc a piñon para codigo de barras
                values.Add(new TemplateFieldValue("Image", "barcode[this.code]", doc.Code));
                //Se añade el código de la plantilla utilizada 
                values.Add(new TemplateFieldValue(TemplateFieldType.Text, "template[this.code]", codeTemplate));
                //Se añade el nombre de la plantilla utilizada 
                values.Add(new TemplateFieldValue(TemplateFieldType.Text, "template[this.name]", nameTemplate));


                if (doc.Parent != null)
                {
                    _ListOrgWithMetadata = new Dictionary<string, string>();

                    var parent = ((StaticContent)doc.Parent);
                    CheckMetadataFieldFromDocumentType(parent);
                    GetFieldValuesOfTemplate(templateType, templateFile, parent, fieldValuesOfTemplate, isDynamicTemplate);
                    LoadListTemplateFieldValue(values, fieldValuesOfTemplate.Any() ? fieldValuesOfTemplate : parent.FieldValues.ToDictionary(x => x.Field.Code, x => x), templateFile, parent, "parent.");
                }

                // Se establece documentPath
                var documentPath = SetDocumentPath(doc, templateType);

                // Se aplica el proceso del motor de plantillas
                ApplyTemplate(templateType, templateFile, documentPath, values, isDynamicTemplate);

                // Se crea y guarda el anexo principal del documento
                CreateAndSaveDocumentFile(doc, nameTemplate, documentPath, annextype);
            }

            // Asignamos datos de captura
            SetCaptureValues(doc, "formNewAbox", formMetadata);
            SetRegistryCaptureValues(doc, "newVersionAbox", doc.Code);

            if (withEvents)
            {
                SaveDocument(doc, false);
            }
            else
            {
                SaveDocument(doc, false,false);
            }


            
            return doc;
        }

        private void GetFieldValuesOfTemplate(string templateType, File templateFile, StaticContent sc, Dictionary<string, FieldValue> fieldValuesOfTemplate, bool isDynamicTemplate = false)
        {
            var templateEngine = TemplateEngineFactory.GetTemplateEngine(templateType);

            var templateName = "";

            if (isDynamicTemplate)
            {
                templateName = string.Format("{0}{1}",
                    RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).
                        RootPath,
                    templateFile.Path);
            }
            else
            {
                templateName = string.Format("{0}{1}",
                    RepositoryService.GetRepository(NetworkModule.TemplateRepository).
                        RootPath,
                    templateFile.Path);
            }

            var metadatasCodes = templateEngine.GetMetadataCodes(templateName);
            if (metadatasCodes.Any())
            {
                foreach (var code in metadatasCodes)
                {
                    var _code = code;

                    if (code.Contains("[") && code.Contains("]") && code.ToLower().Contains("parse=>"))
                    {

                        var metadata = code.Split('[');

                        _code = metadata[0];

                        var split = _code.Split('|');
                        if (split.Length > 1)
                        {
                            _code = split[0];

                            List<string> list = split.ToList();
                            list.Remove(_code);

                            if (!_ListOrgWithMetadata.ContainsKey(code))
                            {
                                _ListOrgWithMetadata.Add(code, string.Join(",", list));
                            }
                        }

                        var fieldValue = sc.FieldValues.FirstOrDefault(x => x.Field.Code == Regex.Replace(_code, @"^parent.", ""));
                        if (fieldValue != null) fieldValuesOfTemplate.Add(code, fieldValue);

                    }
                    else
                    {
                        var split = code.Split('|');
                        if (split.Length > 1)
                        {
                            _code = split[0];

                            List<string> list = split.ToList();
                            list.Remove(_code);

                            if (!_ListOrgWithMetadata.ContainsKey(code))
                            {
                                _ListOrgWithMetadata.Add(code, string.Join(",", list));
                            }
                        }

                        var fieldValue = sc.FieldValues.FirstOrDefault(x => x.Field.Code == Regex.Replace(_code, @"^parent.", ""));
                        if (fieldValue != null) fieldValuesOfTemplate.Add(code, fieldValue);
                    }

                }
            }
        }

        private void LoadListTemplateFieldValue(List<TemplateFieldValue> values, Dictionary<string, FieldValue> listFieldValues, File templateFile, StaticContent content, string prefixCode = "")
        {

            var controllerContext = new ControllerContext();
            var helper = GetNewHtmlHelper(controllerContext);
            var value = string.Empty;
            foreach (var item in listFieldValues)
            {
                var fieldValue = item.Value;

                if (fieldValue.Field.Type == TemplateFieldType.Image)
                {
                    value = string.Empty;

                    Guid imageGuid;

                    if (fieldValue.Value != null && Guid.TryParse(fieldValue.Value, out imageGuid))
                    {
                        var image = ContentService.GetFile(imageGuid);

                        if (image != null)
                        {
                            var ext = Path.GetExtension(templateFile.Path);
                            if (ext == ".docx" || ext == ".xlsx")
                            {
                                value = RepositoryService.GetRepository(Core.Contents.FileRepository.CustomFileRepository).RootPath + image.Path;
                            }
                            else
                            {
                                if (ext == ".html")
                                {
                                    value = string.Format("{1}/Data/FormPhotos/{0}", image.Path, BaseUrlHelper.GetBaseUrl(controllerContext.HttpContext));
                                }
                            }
                        }
                    }

                    try
                    {
                        values.Add(new TemplateFieldValue(fieldValue.Field.Type, prefixCode + fieldValue.Field.Code,
                                                          fieldValue.Field.ViewValue(helper, value, null).
                                                              ToHtmlString()));
                    }
                    catch (Exception)
                    {
                    }

                }
                else if (fieldValue.Field.Type == TemplateFieldType.Boolean)
                {

                    try
                    {
                        value = "_" + fieldValue.RawValue;
                        values.Add(new TemplateFieldValue(fieldValue.Field.Type, prefixCode + fieldValue.Field.Code,
                                                          fieldValue.Field.ViewValue(helper, value, null).
                                                              ToHtmlString()));
                    }
                    catch (Exception)
                    {
                    }
                }
                else if (fieldValue.Field.Type == TemplateFieldType.Currency)
                {
                    value = fieldValue.Value;
                    try
                    {
                        values.Add(new TemplateFieldValue(fieldValue.Field.Type, prefixCode + fieldValue.Field.Code,
                                                          fieldValue.Field.ViewValue(helper, value, content).
                                                              ToHtmlString()));
                    }
                    catch (Exception)
                    {
                    }
                }
                else if (fieldValue.Field.Type == FieldType.Organization
                    || fieldValue.Field.Type == FieldType.OrganizationDataBaseLink
                    || fieldValue.Field.Type == FieldType.CustomOrganizationDataBaseLink)
                {
                    try
                    {
                        value = fieldValue.RawValue;

                        if (_ListOrgWithMetadata.ContainsKey(item.Key))
                        {
                            var listMetadata = _ListOrgWithMetadata[item.Key].Split(',').ToList();

                            var stringValue = StringValueOrganization(value, listMetadata, content, helper);

                            if (!string.IsNullOrEmpty(stringValue))
                            {
                                values.Add(new TemplateFieldValue(fieldValue.Field.GetFieldType(value, content), prefixCode + item.Key, stringValue));
                            }
                            else
                            {
                                values.Add(new TemplateFieldValue(fieldValue.Field.GetFieldType(value, content), prefixCode + fieldValue.Field.Code,
                                                        fieldValue.Field.StringValue(helper, value, content)));
                            }
                        }
                        else
                        {
                            values.Add(new TemplateFieldValue(fieldValue.Field.GetFieldType(value, content), prefixCode + fieldValue.Field.Code,
                                                        fieldValue.Field.StringValue(helper, value, content)));
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
                else if (fieldValue.Field.Type == FieldType.Email)
                {
                    try
                    {
                        value = fieldValue.RawValue;

                        values.Add(new TemplateFieldValue(fieldValue.Field.GetFieldType(value, content), prefixCode + fieldValue.Field.Code,
                                                            StripFormat(fieldValue.Field.StringValue(helper, value, content), "<.*?>").Trim()));
                    }
                    catch (Exception)
                    {

                    }
                }
                else if (fieldValue.Field.Type == FieldType.MasterList ||
                    fieldValue.Field.Type == FieldType.MultipleMasterList)
                {
                    try
                    {
                        value = fieldValue.RawValue;

                        values.Add(new TemplateFieldValue(fieldValue.Field.GetFieldType(value, content), prefixCode + fieldValue.Field.Code,
                                                            StripFormat(fieldValue.Field.StringValue(helper, value, content), "\\[.*?\\]").Trim()));
                    }
                    catch (Exception)
                    {

                    }
                }
                else if (fieldValue.Field.Type == "Table")
                {
                    try
                    {
                        value = fieldValue.RawValue;
                        var split = item.Key.Split('|');
                        var valueFromTable = "";

                        if (split.Length > 2)
                        {
                            var existPosition = false;
                            var positionX = 0;
                            var positionY = 0;
                            if (int.TryParse(split[1], out positionX))
                            {
                                existPosition = true;
                            }
                            if (int.TryParse(split[2], out positionY))
                            {
                                existPosition = true;
                            }

                            if (existPosition)
                            {
                                valueFromTable = GetValueFromTableField(fieldValue, positionX, positionY);
                            }
                        }

                        if (!valueFromTable.IsNullOrEmpty())
                        {
                            values.Add(new TemplateFieldValue(fieldValue.Field.GetFieldType(value, content), prefixCode + item.Key, valueFromTable));
                        }
                        else
                        {
                            values.Add(new TemplateFieldValue(fieldValue.Field.GetFieldType(value, content), prefixCode + fieldValue.Field.Code,
                                                            fieldValue.Field.StringValue(helper, value, content)));
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
                if (fieldValue.Field.Type == FieldType.ContactDataBaseLink)
                {
                    try
                    {
                        value = fieldValue.RawValue;
                        var Type = fieldValue.Field.GetFieldType(value, content);
                        var codigo = prefixCode + fieldValue.Field.Code;
                        string datos = string.Empty;

                        var contact = CustomFieldService.GetValueMetadataContactDataBaseLink(fieldValue, false);
                        if (contact == null) continue;

                        var split = item.Key.Split('|');

                        foreach (var prop in split)
                        {
                            if (prop == split[0])
                            {
                                continue;
                            }

                            var objResult = GetPropertyValue(contact, prop, out bool t);

                            if (t)
                            {
                                if (prop.ToLower() == "country")
                                {
                                    objResult = CustomFieldService.GetCountryViewValue(objResult.ToString());
                                }

                                datos = datos + " " + objResult.ToString();
                            }

                        }

                        if (datos != string.Empty)
                        {
                            values.Add(new TemplateFieldValue(Type, item.Key, datos.ToString()));
                        }
                        else
                        {
                            values.Add(new TemplateFieldValue(Type, item.Key, value));
                        }

                    }
                    catch (Exception)
                    {

                    }

                }
                else
                {

                    try
                    {
                        value = fieldValue.RawValue;

                        var name = item.Key;

                        if (name.Contains("[") && name.Contains("]") && name.ToLower().Contains("parse=>"))
                        {
                            var split = name.Split('>');
                            string format = split[1];
                            format = format.Replace("]", string.Empty);

                            if (fieldValue.Field.Type == FieldType.Date)
                            {
                                var dt = DateTime.ParseExact(value, "MM/dd/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                value = dt.ToString(format);
                            }
                            else if (fieldValue.Field.Type == FieldType.AdvancedDate)
                            {
                                var dt = DateTime.Parse(fieldValue.RawValue);
                                value = dt.ToString(format);
                            }
                            else if (fieldValue.Field.Type == "MirrorField")
                            {
                                string rawValue = fieldValue.Field.StringValue(helper, value, content);
                                var dt = DateTime.Parse(rawValue);
                                value = dt.ToString(format);
                            }

                            //var t = fieldValue.Field.StringValue(helper, value, content);
                            values.Add(new TemplateFieldValue("Text", prefixCode + name, value));
                        }
                        else
                        {
                            values.Add(new TemplateFieldValue(fieldValue.Field.GetFieldType(value, content), prefixCode + fieldValue.Field.Code,
                                                            fieldValue.Field.StringValue(helper, value, content)));
                        }


                    }
                    catch (Exception)
                    {
                    }
                }
            }
        }

        private string GetValueFromTableField(FieldValue tableFv, int rowPosition, int columnPosition)
        {

            var rowTitle = "";

            //Obtener los nombres de las columnas
            if (!string.IsNullOrEmpty(tableFv.Field.RawDefaultValue))
            {
                var columns = tableFv.Field.RawDefaultValue.TrimEnd('#').Split('#');

                foreach (var column in columns)
                {
                    var values = column.TrimEnd(';').Split(';');

                    if (values.Length == 3)
                    {
                        if (rowTitle != "")
                        {
                            rowTitle = string.Format("{0};{1}", rowTitle, values[0]);
                        }
                        else
                        {
                            rowTitle = string.Format("{0}", values[0]);
                        }
                    }
                }
            }

            var rows = tableFv.Value.TrimEnd('#').Split('#').ToList();

            //Agregamos la fila que contiene los titulos de las columnas
            rows.Insert(0, rowTitle);

            for (int rowIndex = 0; rowIndex < rows.Count(); rowIndex++)
            {
                if (!string.IsNullOrWhiteSpace(rows[rowIndex].TrimEnd(';').Trim())) // Significa que hay algún dato en la fila
                {
                    var currentRow = rows[rowIndex];

                    if (rows[rowIndex].EndsWith(";"))
                    {
                        currentRow = rows[rowIndex].TrimEnd(';');
                    }

                    var columnValues = currentRow.Split(';');

                    for (int columnIndex = 0; columnIndex < columnValues.Count(); columnIndex++)
                    {
                        if (rowIndex == rowPosition && columnIndex == columnPosition)
                        {
                            return columnValues[columnIndex];
                        }
                    }
                }
            }

            return string.Empty;

        }

        private string StripFormat(string input, string format)
        {
            return Regex.Replace(input, format, String.Empty);
        }

        private string StringValueOrganization(string value, List<string> listMetadata, StaticContent content, HtmlHelper helper)
        {
            var iden = value;

            if (value.EndsWith(","))
            {
                iden = value.Substring(0, value.Length - 1);
            }

            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            Guid id;
            Organization org;

            org = Guid.TryParse(iden, out id) ? userService.GetOrganization(id) : userService.GetOrganization(iden);

            if (org != null)
            {
                var stringBuilder = new StringBuilder();
                stringBuilder.AppendLine(string.Format("{0}", org.Name));

                var orgFieldValues = org.Content.FieldValues;

                if (orgFieldValues != null)
                {
                    foreach (var codeMetadata in listMetadata)
                    {
                        IEnumerable<FieldValue> orgFieldvalues = orgFieldValues.Where(x => x.Field.Code == codeMetadata);
                        if (orgFieldvalues.Count() > 0)
                        {
                            var orgFieldValue = orgFieldvalues.FirstOrDefault();
                            var stringV = orgFieldValue.Field.StringValue(helper, orgFieldValue.RawValue, content);

                            if (!string.IsNullOrEmpty(stringV))
                            {
                                stringBuilder.AppendLine(string.Format("{0}", stringV));
                            }
                        }
                    }
                }

                return stringBuilder.ToString().TrimEnd('\n');
            }

            return string.Empty;
        }

        public void ResetWorkflowCasefolder(CaseFolder caseFolder, Guid targetId)
        {
            ResetWorkflow(caseFolder, targetId);
            return;
        }

        public void ResetWorkflow(StaticContent content, Guid targetId)
        {
            ResetWorkflow(content, targetId, HttpContext.Current.User);
        }

        public void ResetWorkflow(StaticContent content, Guid targetId, IPrincipal user)
        {
            var contentW = (IWorkflableContent)content;
            var statesInfo = WorkflowService.GetAllPossibleInitialStates(contentW);

            if (statesInfo != null && statesInfo.Count > 0)
            {
                // Eliminamos los logs anteriores sobre cambios de estado
                foreach (var log in WorkflowService.FindWorkflowLogs(content))
                {
                    WorkflowService.DeleteWorkflowLog(log);
                }

                // Eliminamos tareas asociadas al expediente
                foreach (var task in TaskService.FindAllTasks().Where(x => x.SourceId == content.Id))
                {
                    TaskService.DeleteTask(task);
                }

                // Actualizamos expediente
                contentW.WorkflowState = statesInfo[0].StateName;
                contentW.WorkflowStateDate = DateTime.Now;

                ContentService.SaveContent(content, true);

                // Guardamos log del cambio del nuevo estado
                var workflowLog = new WorkflowLog
                {
                    DateState = DateTime.Now.ToUniversalTime(),
                    PreviousState = null,
                    CurrentState = statesInfo[0].StateName,
                    TargetId = targetId,
                    TransitionName = string.Empty,
                    UserName = user.Identity.Name,
                    Comments = new CultureString("es-ES", "Estado inicial")
                };

                WorkflowService.SaveWorkflowLog(workflowLog);

                // Compruebo si hay acciones a ejecutar del workflow
                var context = new WorkflowContextBase()
                {
                    Content = contentW,
                    User = user,
                    Comments = new CultureString("es-ES", "Estado inicial")
                };

                WorkflowService.OnCreateItemWithWorkflow(contentW, context);
            }
        }

        private HtmlHelper GetNewHtmlHelper(ControllerContext controllerContext)
        {
            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                                    new WebFormView(controllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            return helper;
        }

        private string SetDocumentPath(Document doc, string templateType)
        {
            var guid = Guid.NewGuid();
            var documentName = string.Format("{0}{1}_{2}",
                                             RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).
                                                 RootPath,
                                             guid, doc.Code);

            var documentPath = documentName + templateType;
            return documentPath;
        }

        private void ApplyTemplate(string templateType, File templateFile, string documentPath, List<TemplateFieldValue> values, bool isDynamicTemplate)
        {
            var engine = TemplateEngineFactory.GetTemplateEngine(templateType);

            var templateName = "";

            if (isDynamicTemplate)
            {
                templateName = string.Format("{0}{1}",
                    RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).
                        RootPath,
                    templateFile.Path);
            }
            else
            {
                templateName = string.Format("{0}{1}",
                    RepositoryService.GetRepository(NetworkModule.TemplateRepository).
                        RootPath,
                    templateFile.Path);
            }

            engine.ApplyTemplate(templateName, documentPath, values);
        }

        private File CreateAndSaveDocumentFile(Document doc, string templateType, string documentPath, string annextype)
        {
            var ext = Path.GetExtension(documentPath);
            var newDocName = string.Format("{0}", doc.Code + ext);

            Stream stream = RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).GetContent(documentPath);

            var file = new File
            {
                Size = stream.Length,
                MimeType = MimeHelper.MimeType(documentPath),
                Code = string.Format("{0}-{1}", doc.Code, DateTime.Now.Ticks),
                Path = Path.GetFileName(documentPath),
                Name = newDocName.Shorten(250),
                RepositoryName = DocumentModule.DocumentRepository,
                DateCreated = DateTime.Now.ToUniversalTime()
            };

            RepositoryService.GetRepository(DocumentModule.DocumentRepository).SaveContent(stream, file);

            stream.Close();

            if (!annextype.IsNullOrEmpty())
            {
                switch (annextype.ToLower())
                {
                    case "primario":
                        if (doc.IsRecord != true)
                        {
                            SetMainFile(doc, file);
                        }
                        break;
                    case "secundario":
                        file.Parent = doc;
                        doc.AddChildren(file);
                        break;
                }

            }
            else
            {
                if (doc.MainFile != null)
                {
                    //mover anexo principal a secundario
                    var annexToMove = doc.MainFile;
                    annexToMove.Parent = doc;
                    doc.AddChildren(annexToMove);
                    ContentService.SaveFile(annexToMove, true);
                    doc.MainFile = null;
                    //establecer nuevo anexo principal
                    file.Parent = doc;
                    doc.MainFile = file;

                }
                else
                {
                    file.Parent = doc;
                    doc.MainFile = file;
                }
            }

            RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).RemoveContent(documentPath);
            ContentService.SaveFile(file);
            //var myFile = RepositoryService.GetRepository(DocumentModule.DocumentRepository).GetContent(documentPath);
            //file.Size = myFile.Length;
            //myFile.Close();
            //ContentService.SaveFile(file);
            return file;
        }

        private void SetMainFile(Document doc, File file)
        {
            if (doc.MainFile != null /*&& doc.MainFile.Path != file.Path*/)
            {
                RepositoryService.DeleteFile(DocumentModule.DocumentRepository, doc.MainFile.Id);
                if (doc.Children.Contains(doc.MainFile))
                {
                    doc.RemoveChildren(doc.MainFile);
                    ContentService.SaveFile(doc.MainFile, true, false);
                    //se coloca true en isChild para que no entre al metodo de crear permisos, igual esta entidad ya viene con el permiso
                    //Solo se Actualiza para luego Borrar El registro por Tools
                    //doc.MainFile.Parent = doc;
                    //ContentService.DeleteFile(doc.MainFile);
                }
                file.Parent = doc;
                doc.MainFile = file;
            }
            else /*if(doc.MainFile == null)*/
            {
                file.Parent = doc;
                doc.MainFile = file;
            }
        }

        public EventLog SaveEventLog(EventLog eventLog)
        {
            return EventLogRepository.SaveOrUpdate(eventLog);
        }

        public bool HasPendingPrerequisites(CaseFolder caseFolder, CaseFolderElement caseFolderElement)
        {
            if (caseFolder != null)
            {
                return caseFolder.HasPendingPrerequisites(caseFolderElement);
            }

            return false;
        }

        public void AfterDocumentNotification(Document document, IList<User> recipients, User sender)
        {
            var e = new NotifyEventArgs
            {
                Recipients = recipients,
                Sender = sender
            };

            OnAfterNotifyingDocument(document, e);
        }

        public void AfterCaseFolderNotification(CaseFolder caseFolder, IList<User> recipients, User sender)
        {
            var e = new NotifyEventArgs
            {
                Recipients = recipients,
                Sender = sender
            };

            this.OnAfterNotifyingCaseFolder(caseFolder, e);
        }

        public DocumentType DuplicateDocumentType(DocumentType docType, DocumentType parent)
        {
            var cloneDocType = new DocumentType();
            cloneDocType.Name = new CultureString(docType.Name.ToXmlString());
            cloneDocType.Code = GenerateDocumentTypeCode(parent);
            cloneDocType.IsLocked = docType.IsLocked;
            cloneDocType.Record = docType.Record;
            cloneDocType.Versionable = docType.Versionable;
            cloneDocType.IsProtected = docType.IsProtected;
            cloneDocType.OnlyForms = docType.OnlyForms;
            cloneDocType.Description = docType.Description;
            cloneDocType.DefaultFolder = docType.DefaultFolder;
            cloneDocType.Parent = parent;
            cloneDocType.Image = docType.Image;
            cloneDocType.Workflow = docType.Workflow;
            cloneDocType.NoInheritWorkflow = docType.NoInheritWorkflow;
            foreach (var template in docType.FormTemplates)
            {
                if (cloneDocType.FormTemplates == null)
                {
                    cloneDocType.FormTemplates = new List<Template>();
                }
                cloneDocType.FormTemplates.Add(template);
            }

            cloneDocType.Template = docType.Template;
            cloneDocType.ListSummaryTemplate = docType.ListSummaryTemplate;
            cloneDocType.MailingSummaryTemplate = docType.MailingSummaryTemplate;
            cloneDocType.NoInheritListSummaryTemplate = docType.NoInheritListSummaryTemplate;
            cloneDocType.NoInheritMailingSummaryTemplate = docType.NoInheritMailingSummaryTemplate;
            cloneDocType.NoInheritTemplate = docType.NoInheritTemplate;
            cloneDocType.Reason = docType.Reason;
            foreach (var schema in docType.Schemas)
            {
                cloneDocType.AddSchema(schema);
            }

            SaveDocumentType(cloneDocType);
            parent.AddChildren(cloneDocType);
            UpdateDocumentType(parent);
            foreach (DocumentType child in docType.Children)
            {
                cloneDocType.AddChildren(DuplicateDocumentType(child, cloneDocType));
            }
            SaveDocumentType(cloneDocType);

            return cloneDocType;
        }

        public CaseFolderType DuplicateCaseFolderType(CaseFolderType cfType, CaseFolderType parent)
        {
            var cloneCfType = new CaseFolderType();
            cloneCfType.Name = new CultureString(cfType.Name.ToXmlString());
            cloneCfType.Code = GenerateCaseFolderTypeCode(parent);
            cloneCfType.IsLocked = cfType.IsLocked;
            cloneCfType.OrderChildrenByDate = cfType.OrderChildrenByDate;
            cloneCfType.DefaultFolder = cfType.DefaultFolder;
            cloneCfType.IsProtected = cfType.IsProtected;
            cloneCfType.Image = cloneCfType.Image;
            cloneCfType.Description = cfType.Description;
            cloneCfType.Parent = parent;
            cloneCfType.Workflow = cfType.Workflow;
            cloneCfType.NoInheritWorkflow = cfType.NoInheritWorkflow;
            cloneCfType.Reason = cfType.Reason;
            foreach (var schema in cfType.Schemas)
            {
                cloneCfType.AddSchema(schema);
            }
            SaveCaseFolderType(cloneCfType);
            DuplicateCaseFolderTypeImage(cfType, cloneCfType);
            var listPrerequis = new List<string>();
            foreach (var element in cfType.CaseFolderElements)
            {
                var clone = new CaseFolderElement();
                clone.Name = element.Name;
                clone.Code = GenerateCaseFolderElementCode(cloneCfType);
                clone.Cardinality = element.Cardinality;
                clone.Description = element.Description;
                clone.DocumentType = element.DocumentType;
                clone.Mandatory = element.Mandatory;
                clone.Position = element.Position;
                clone.CaseFolderType = cloneCfType;
                SaveCaseFolderElement(clone);
                cloneCfType.AddCaseFolderElement(clone);
                if (element.Prerequisite != null)
                {
                    listPrerequis.Add(string.Format("{0}", element.Code));
                }
            }
            //agregar los prerequisitos
            foreach (var preRequi in listPrerequis)
            {
                var elementOrig = cfType.CaseFolderElements.FirstOrDefault(x => x.Code == preRequi);
                var elementClone = cloneCfType.CaseFolderElements.FirstOrDefault(x => x.Position == elementOrig.Position);
                elementClone.Prerequisite = cloneCfType.CaseFolderElements.FirstOrDefault(x => x.Position == elementOrig.Prerequisite.Position);
            }
            SaveCaseFolderType(cloneCfType);
            parent.AddChildren(cloneCfType);
            UpdateCaseFolderType(parent);
            foreach (CaseFolderType child in cfType.Children)
            {
                cloneCfType.AddChildren(DuplicateCaseFolderType(child, cloneCfType));
            }
            SaveCaseFolderType(cloneCfType);

            return cloneCfType;
        }

        private void DuplicateCaseFolderTypeImage(CaseFolderType orig, CaseFolderType clone)
        {
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            var smallFilledOrig = contentService.GetFile(string.Format("{0}_{1}", orig.Id.ToString(), CaseFolderType.SmallFilledCaseFolderImage));
            if (smallFilledOrig != null)
            {
                CopyFile(smallFilledOrig, clone.Id.ToString(), CaseFolderType.SmallFilledCaseFolderImage);
            }
            var smallEmptyOrig = contentService.GetFile(string.Format("{0}_{1}", orig.Id.ToString(), CaseFolderType.SmallEmptyCaseFolderImage));
            if (smallEmptyOrig != null)
            {
                CopyFile(smallEmptyOrig, clone.Id.ToString(), CaseFolderType.SmallEmptyCaseFolderImage);
            }
            var largeFilledOrig = contentService.GetFile(string.Format("{0}_{1}", orig.Id.ToString(), CaseFolderType.LargeFilledCaseFolderImage));
            if (largeFilledOrig != null)
            {
                CopyFile(largeFilledOrig, clone.Id.ToString(), CaseFolderType.LargeFilledCaseFolderImage);
            }
            var largeEmptyOrig = contentService.GetFile(string.Format("{0}_{1}", orig.Id.ToString(), CaseFolderType.LargeEmptyCaseFolderImage));
            if (largeEmptyOrig != null)
            {
                CopyFile(largeEmptyOrig, clone.Id.ToString(), CaseFolderType.LargeEmptyCaseFolderImage);
            }
        }

        private void CopyFile(File fileOrig, string id, string suffix)
        {
            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
            var root = repositoryService.GetRepository(Core.Contents.FileRepository.ImageTypeRepository).RootPath;
            var pathOri = Path.Combine(root, fileOrig.Path);

            var stream = System.IO.File.Open(pathOri, FileMode.Open);

            var ext = Path.GetExtension(stream.Name);
            var file = new File
            {
                Name = string.Format("{0}_{1}", id, suffix),
                Code = string.Format("{0}_{1}", id, suffix),
                Path = string.Format("{0}_{1}{2}", id, suffix, ext),
                Size = fileOrig.Size,
                MimeType = fileOrig.MimeType,
                RepositoryName = Core.Contents.FileRepository.ImageTypeRepository
            };

            repositoryService.GetRepository(Core.Contents.FileRepository.ImageTypeRepository).SaveContent(stream, file);
            stream.Close();
            ContentService.SaveFile(file);
        }

        public List<Document> GetDocumentsToCaseFolderOrderByExplored(CaseFolder caseFolder, IPrincipal user)
        {
            var docList = new List<Document>();
            var caseFolderType = caseFolder.EntityType as CaseFolderType;
            foreach (var elem in caseFolderType.CaseFolderElements.OrderBy(x => x.Position))
            {
                var holders = caseFolder.CaseFolderHolders;

                if (holders != null && holders.Any(x => x.CaseFolderElement == elem))
                {
                    foreach (var hol in holders.Where(x => x.CaseFolderElement == elem))
                    {
                        docList.Add(hol.Document);
                    }
                }
            }

            var docs = this.DocumentRepository.FindAllFiltered(x => x.Parent == caseFolder, user, ContentPermissionType.View.ToString());

            var activedocs = docs.Where(x => x.IsActiveVersion);

            //Obtenemos los docmentos que estan dentro de un hueco para excluirlos
            var filledexpecteddocs = caseFolder.CaseFolderHolders.Where(x => x.IsFilled).Select(x => x.Document);

            //Excluimos los documentos que ya están en un hueco.
            var result =
                activedocs.WhereRestrictionOn(x => x.Id).Not.IsIn(filledexpecteddocs.Select(x => x.Id).ToArray());

            foreach (var document in result.List())
            {
                docList.Add(document);
            }
            if (DocumentSettings.Current.OrderHoldersListToCreateDocumentDate)
            {
                return docList.OrderBy(x => x.DateCreated).ToList();
            }
            return docList;
        }

        public bool GetCaseFolderContentReport(CaseFolder caseFolder, Controller controller, string templatePath, string outputPath)
        {

            string templateFile = templatePath;
            string outputFile = outputPath;

            var controllerContext = new ControllerContext();
            var helper = GetNewHtmlHelper(controllerContext);

            if (System.IO.File.Exists(templateFile))
            {
                if (System.IO.File.Exists(outputFile))
                    System.IO.File.Delete(outputFile);

                System.IO.File.Copy(templateFile, outputFile, true);

                using (var pck = new ExcelPackage(new FileInfo(outputFile)))
                {
                    //Config
                    var ws = pck.Workbook.Worksheets.FirstOrDefault();

                    if (ws != null)
                    {
                        var refRowIndexParam = ws.Cells[100, 1].Value;
                        var refColumnIndexParam = ws.Cells[100, 2].Value;
                        var refColumnMaxIndexParam = ws.Cells[100, 3].Value;

                        var refRowIndex = 12;
                        var refColumnIndex = 1;
                        var refColumnMaxIndex = 7;

                        if (refRowIndexParam != null && !string.IsNullOrEmpty(refRowIndexParam.ToString()))
                        {
                            int.TryParse(refRowIndexParam.ToString(), out refRowIndex);
                            ws.Cells[100, 1].Value = "";
                        }
                        if (refColumnIndexParam != null && !string.IsNullOrEmpty(refColumnIndexParam.ToString()))
                        {
                            int.TryParse(refColumnIndexParam.ToString(), out refColumnIndex);
                            ws.Cells[100, 2].Value = "";
                        }
                        if (refColumnMaxIndexParam != null && !string.IsNullOrEmpty(refColumnMaxIndexParam.ToString()))
                        {
                            int.TryParse(refColumnMaxIndexParam.ToString(), out refColumnMaxIndex);
                            ws.Cells[100, 3].Value = "";
                        }

                        //Replacing all values
                        var valuesCells = ws.Cells.Where(x => x.Value != null && x.Value.ToString().Contains("adapting.value."));
                        foreach (var cell in valuesCells)
                        {
                            if (cell.Value.ToString().Contains("||"))
                            {
                                var resultValue = "";
                                foreach (var value in cell.Value.ToString().Split("||".ToCharArray()))
                                {
                                    if (value.Contains("adapting.value."))
                                    {
                                        var result = GetValue(caseFolder, value.Replace("adapting.value.", ""));
                                        resultValue += result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                                    }
                                    else
                                    {
                                        resultValue += value;
                                    }
                                }
                                cell.Value = resultValue;
                            }
                            else
                            {
                                var result = GetValue(caseFolder, cell.Value.ToString().Replace("adapting.value.", ""));
                                cell.Value = result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                            }
                        }

                        //Reading config
                        var listCftConfig = new Dictionary<int, string>();
                        for (var i = 0; i < refColumnMaxIndex; i++)
                        {
                            if (ws.Cells[refRowIndex, refColumnIndex + i].Value != null)
                            {
                                var value = ws.Cells[refRowIndex, refColumnIndex + i].Value.ToString();
                                if (value.Contains("adapting.list."))
                                {
                                    listCftConfig.Add(i, value.Replace("adapting.list.", ""));
                                }
                            }
                        }
                        ws.DeleteRow(refRowIndex);

                        var listDtConfig = new Dictionary<int, string>();
                        for (var i = 0; i < refColumnMaxIndex; i++)
                        {
                            if (ws.Cells[refRowIndex, refColumnIndex + i].Value != null)
                            {
                                var value = ws.Cells[refRowIndex, refColumnIndex + i].Value.ToString();
                                if (value.Contains("adapting.list."))
                                {
                                    listDtConfig.Add(i, value.Replace("adapting.list.", ""));
                                }
                            }
                        }
                        ws.DeleteRow(refRowIndex);

                        var mandatory = false;

                        foreach (var caseFolderElement in ((CaseFolderType)caseFolder.EntityType).CaseFolderElements.OrderBy(x => x.Mandatory).ThenByDescending(x => x.Position))
                        {
                            var linkedHolders = from cf in caseFolder.CaseFolderHolders
                                                where cf.CaseFolderElement == caseFolderElement
                                                select cf;

                            if (mandatory != caseFolderElement.Mandatory)
                            {
                                mandatory = caseFolderElement.Mandatory;
                                ws.InsertRow(refRowIndex, 1, refRowIndex);
                                ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                                ws.InsertRow(refRowIndex, 1, refRowIndex);
                            }

                            var cfeRows = new List<int>();
                            var i = 0;
                            var isFake = false;
                            var listHolders = linkedHolders.ToList();

                            if (!listHolders.Any())
                            {
                                isFake = true;
                                listHolders.Add(new CaseFolderHolder()
                                {
                                    CaseFolderElement = caseFolderElement
                                });
                            }

                            foreach (var linkedHolder in listHolders)
                            {
                                i++;
                                #region Escribir linea en blanco

                                ws.InsertRow(refRowIndex, 1, refRowIndex);

                                ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border
                                    .Bottom
                                    .Style = ExcelBorderStyle.Thin;
                                ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border
                                    .Right
                                    .Style = ExcelBorderStyle.Thin;

                                #endregion

                                ws.InsertRow(refRowIndex, 1, refRowIndex);

                                var isLast = i == listHolders.Count;

                                foreach (var itemConfig in listCftConfig)
                                {
                                    var value = GetValue(linkedHolder, itemConfig.Value);
                                    if (itemConfig.Value.Contains("CaseFolderElement"))
                                    {
                                        if (!cfeRows.Contains(itemConfig.Key)) cfeRows.Add(itemConfig.Key);
                                    }
                                    else
                                    {
                                        ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key].Value = isFake ? "" : itemConfig.Value.Contains("WorkflowState") && !value.IsNullOrEmpty() ?
                                            controller != null ? controller.Resource("Workflow, " + value) : helper.Resource("Workflow, " + value) : value;
                                    }
                                }

                                if (isLast)
                                {
                                    foreach (var cfeRow in cfeRows)
                                    {
                                        ws.Cells[refRowIndex, refColumnIndex + cfeRow, refRowIndex + listHolders.Count * 2 - 1, refColumnIndex + cfeRow].Merge = true;
                                        ws.Cells[refRowIndex, refColumnIndex + cfeRow, refRowIndex + listHolders.Count * 2 - 1, refColumnIndex + cfeRow].Style.WrapText = true;
                                        var boldText = ws.Cells[refRowIndex, refColumnIndex + cfeRow].RichText.Add(GetValue(linkedHolder, listCftConfig[cfeRow]));
                                        boldText.Bold = true;
                                        var normalText = ws.Cells[refRowIndex, refColumnIndex + cfeRow].RichText.Add("\n" + string.Format(" {0} de {1} documentos esperados", isFake ? 0 : listHolders.Count, caseFolderElement.GetCardinalityText));
                                        normalText.Bold = false;
                                    }

                                    if (caseFolderElement.Mandatory)
                                    {
                                        ws.Cells[refRowIndex, refColumnIndex,
                                            refRowIndex + listHolders.Count * 2 - 1,
                                            refColumnIndex + refColumnMaxIndex - 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                        ws.Cells[refRowIndex, refColumnIndex,
                                                refRowIndex + listHolders.Count * 2 - 1,
                                                refColumnIndex + refColumnMaxIndex - 1].Style.Fill.BackgroundColor
                                            .SetColor((isFake || listHolders.Count < caseFolderElement.Cardinality) ? ColorTranslator.FromHtml("#F6CECE") : ColorTranslator.FromHtml("#ACDA7F"));


                                    }
                                }

                                ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnIndex + refColumnMaxIndex - 1].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                            }
                        }

                        if (((CaseFolderType)caseFolder.EntityType).CaseFolderElements.Any())
                        {
                            ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        }

                        pck.Save();
                        return true;
                    }
                }
            }

            return false;
        }


        public bool GetCaseFolderContentReportSpreadSheet(XmlFoliationSerializer caseFolderFoliation, Controller controller, string templatePath, string outputPath, CaseFolder caseFolder)
        {
            string templateFile = templatePath;
            string outputFile = outputPath;

            var controllerContext = new ControllerContext();
            var helper = GetNewHtmlHelper(controllerContext);

            if (System.IO.File.Exists(templateFile))
            {
                if (System.IO.File.Exists(outputFile))
                    System.IO.File.Delete(outputFile);

                System.IO.File.Copy(templateFile, outputFile, true);

                using (var pck = new ExcelPackage(new FileInfo(outputFile)))
                {
                    //Config
                    var ws = pck.Workbook.Worksheets.FirstOrDefault();

                    if (ws != null)
                    {
                        var refRowIndexParam = ws.Cells[100, 1].Value;
                        var refColumnIndexParam = ws.Cells[100, 2].Value;
                        var refColumnMaxIndexParam = ws.Cells[100, 3].Value;

                        var refRowIndex = 11;
                        var refColumnIndex = 1;
                        var refColumnMaxIndex = 13;

                        if (refRowIndexParam != null && !string.IsNullOrEmpty(refRowIndexParam.ToString()))
                        {
                            int.TryParse(refRowIndexParam.ToString(), out refRowIndex);
                            ws.Cells[100, 1].Value = "";
                        }
                        if (refColumnIndexParam != null && !string.IsNullOrEmpty(refColumnIndexParam.ToString()))
                        {
                            int.TryParse(refColumnIndexParam.ToString(), out refColumnIndex);
                            ws.Cells[100, 2].Value = "";
                        }
                        if (refColumnMaxIndexParam != null && !string.IsNullOrEmpty(refColumnMaxIndexParam.ToString()))
                        {
                            int.TryParse(refColumnMaxIndexParam.ToString(), out refColumnMaxIndex);
                            ws.Cells[100, 3].Value = "";
                        }

                        //Replacing all values
                        var valuesCells = ws.Cells.Where(x => x.Value != null && x.Value.ToString().Contains("adapting.value."));
                        foreach (var cell in valuesCells)
                        {
                            if (cell.Value.ToString().Contains("||"))
                            {
                                var resultValue = "";
                                foreach (var value in cell.Value.ToString().Split("||".ToCharArray()))
                                {
                                    if (value.Contains("adapting.value."))
                                    {
                                        var result = GetValue(caseFolder, value.Replace("adapting.value.", ""));
                                        if (value.Contains("adapting.value.TodayNow"))
                                        {
                                            result = DateTime.Now.ToLocalTime().ToString();
                                        }
                                        resultValue += result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                                    }
                                    else
                                    {
                                        resultValue += value;
                                    }
                                }
                                cell.Value = resultValue;
                            }
                            else
                            {
                                var result = GetValue(caseFolder, cell.Value.ToString().Replace("adapting.value.", ""));
                                cell.Value = result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                            }
                        }
                        var fieldValue_metadata = CustomFieldService.GetFieldValueContent(caseFolder, "Esq.Exp.Tramite.FechaInicioTramite");
                        var valuesCellsMetadata = ws.Cells.Where(x => x.Value != null && x.Value.ToString().Contains("adapting.metadata."));
                        foreach (var cell in valuesCellsMetadata)
                        {
                            if (cell.Value.ToString().Contains("||"))
                            {
                                var resultValue = "";
                                foreach (var value in cell.Value.ToString().Split("||".ToCharArray()))
                                {
                                    if (value.Contains("adapting.metadata."))
                                    {
                                        if (fieldValue_metadata != null)
                                        {
                                            if (!string.IsNullOrEmpty(fieldValue_metadata.RawValue))
                                            {
                                                var result = GetValue(fieldValue_metadata, value.Replace("adapting.metadata.", ""));
                                                resultValue += result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                                            }
                                            else
                                            {
                                                var result = string.Empty;
                                                resultValue += result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                                            }
                                        }
                                        else
                                        {
                                            var result = string.Empty;
                                        }
                                    }
                                    else
                                    {
                                        resultValue += value;
                                    }
                                }
                                cell.Value = resultValue;
                            }
                            else
                            {
                                var result = GetValue(caseFolder, cell.Value.ToString().Replace("adapting.value.", ""));
                                cell.Value = result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                            }
                        }

                        //Reading config
                        var listCftConfig = new Dictionary<int, string>();
                        for (var i = 0; i < refColumnMaxIndex; i++)
                        {
                            if (ws.Cells[refRowIndex, refColumnIndex + i].Value != null)
                            {

                                var value = ws.Cells[refRowIndex, refColumnIndex + i].Value.ToString();
                                if (value.Contains("adapting.list."))
                                {
                                    listCftConfig.Add(i, value.Replace("adapting.list.", ""));
                                }
                            }
                        }
                        ws.DeleteRow(refRowIndex);

                        //Replacing all values
                        var mandatory = false;
                        if (!mandatory)
                        {
                            var linkedHolders = caseFolderFoliation.Contents;
                            var cfeRows = new List<int>();
                            var i = 0;
                            var isFake = false;
                            var listHolders = linkedHolders.ToList();
                            listHolders.Reverse();
                            foreach (var linkedHolder in listHolders)
                            {
                                i++;
                                #region Escribir linea en blanco

                                //ws.InsertRow(refRowIndex, 1, refRowIndex);

                                ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border
                                    .Bottom
                                    .Style = ExcelBorderStyle.Thin;
                                ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border
                                    .Right
                                    .Style = ExcelBorderStyle.Thin;

                                #endregion

                                ws.InsertRow(refRowIndex, 1, refRowIndex);

                                var isLast = i == listHolders.Count;

                                foreach (var itemConfig in listCftConfig)
                                {
                                    var value = GetValue(linkedHolder, itemConfig.Value);
                                    if (itemConfig.Value.Contains("CaseFolderElement"))
                                    {
                                        if (!cfeRows.Contains(itemConfig.Key)) cfeRows.Add(itemConfig.Key);
                                    }
                                    else
                                    {
                                        ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key].Value = isFake ? "" : itemConfig.Value.Contains("WorkflowState") && !value.IsNullOrEmpty() ?
                                            controller != null ? controller.Resource("Workflow, " + value) : helper.Resource("Workflow, " + value) : value;
                                    }
                                }

                                ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnIndex + refColumnMaxIndex - 1].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                                ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                            }
                        }
                        if (!mandatory)// (((CaseFolderType)caseFolder.EntityType).CaseFolderElements.Any())
                        {
                            User user_ = null;
                            var valuesCellsField = ws.Cells.Where(x => x.Value != null && x.Value.ToString().Contains("adapting.field."));
                            foreach (var cell in valuesCellsField)
                            {
                                if (cell.Value.ToString().Contains("||"))
                                {
                                    var resultValue = "";
                                    foreach (var value in cell.Value.ToString().Split("||".ToCharArray()))
                                    {
                                        if (value.Contains("adapting.field."))
                                        {
                                            string result = string.Empty;
                                            string caseFolderMetadataValue = string.Empty;
                                            var caseFolderMetadata = CustomFieldService.GetFieldValueContent(caseFolder, value.Replace("adapting.field.", ""));
                                            if (caseFolderMetadata != null)
                                            {
                                                if (string.IsNullOrEmpty(caseFolderMetadata.Value)) { resultValue = string.Empty; continue; }
                                                caseFolderMetadataValue = caseFolderMetadata.Field.StringValue(null, caseFolderMetadata.Value, caseFolder);
                                            }

                                            if (caseFolderMetadata != null)
                                            {
                                                var tipoField = caseFolderMetadata.Field.Type;
                                                switch (tipoField)
                                                {
                                                    case "RoleLink":
                                                        var userGuid = caseFolderMetadata.RawValue;
                                                        if (!string.IsNullOrEmpty(userGuid))
                                                        {
                                                            if (userGuid.StartsWith("u_"))
                                                            {
                                                                if (userGuid.Contains(","))
                                                                {
                                                                    userGuid = userGuid.Split(',')[0];
                                                                }

                                                                user_ = UserService.GetUser(Guid.Parse(userGuid.Replace("u_", "")));

                                                                if (user_ != null)
                                                                {
                                                                    result = user_.FullName;
                                                                    resultValue += result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            result = "";
                                                            resultValue += result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                                                        }
                                                        break;
                                                    case "MirrorField":
                                                        if (!string.IsNullOrEmpty(caseFolderMetadataValue))
                                                        {
                                                            result = caseFolderMetadataValue;
                                                            resultValue += result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                                                        }
                                                        else
                                                        {
                                                            resultValue += string.Empty;
                                                        }
                                                        break;
                                                    default:
                                                        resultValue += string.Empty;
                                                        break;
                                                }
                                            }
                                            else
                                            {
                                                resultValue += string.Empty;
                                            }
                                        }
                                        else
                                        {
                                            resultValue += value;
                                        }
                                    }
                                    cell.Value = resultValue;
                                }
                                else
                                {
                                    var result = GetValue(caseFolder, cell.Value.ToString().Replace("adapting.value.", ""));
                                    cell.Value = result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                                }
                            }

                            var userLog = UserService.GetUser(HttpContext.Current.User.Identity.Name);

                            var fieldValue_2Log = CustomFieldService.GetFieldValueContent(userLog.Content, "signatureGraph");
                            var valuesCellsUserLog = ws.Cells.Where(x => x.Value != null && x.Value.ToString().Contains("adapting.user."));
                            foreach (var cell in valuesCellsUserLog)
                            {
                                if (cell.Value.ToString().Contains("||"))
                                {
                                    var resultValue = "";
                                    foreach (var value in cell.Value.ToString().Split("||".ToCharArray()))
                                    {
                                        if (value.Contains("adapting.user."))
                                        {
                                            if (fieldValue_2Log != null)
                                            {
                                                if (!string.IsNullOrEmpty(fieldValue_2Log.RawValue))
                                                {
                                                    var cellSignature = cell.ToString();
                                                    var cellNumber = Regex.Match(cellSignature, "(\\d+)");
                                                    var rowIndex = cellNumber.Value;
                                                    int height = 150;
                                                    int width = 50;
                                                    var file = ContentService.GetFile(Guid.Parse(fieldValue_2Log.RawValue));
                                                    //var nameImage = file.Name.Split('.');
                                                    //var name = nameImage[0];
                                                    var repo = RepositoryService.GetRepository(file.RepositoryName);
                                                    var root = repo.RootPath;
                                                    var completed = System.IO.Path.Combine(root, file.Path);
                                                    Image img = Image.FromFile(completed);
                                                    var result = ws.Drawings.AddPicture(file.Path, img);
                                                    //cell.Value =
                                                    result.SetPosition((int.Parse(rowIndex) - 2), 0, 10, 0);
                                                    result.SetSize(height, width);
                                                    ws.Protection.IsProtected = false;
                                                    ws.Protection.AllowSelectLockedCells = false;
                                                    cell.Value = string.Empty;

                                                }
                                                else
                                                {
                                                    cell.Value = string.Empty;
                                                }
                                            }
                                            else
                                            {
                                                cell.Value = string.Empty;
                                            }
                                        }
                                        else
                                        {
                                            resultValue += value;
                                        }
                                    }
                                }
                                else
                                {
                                    var result = GetValue(caseFolder, cell.Value.ToString().Replace("adapting.value.", ""));
                                    cell.Value = result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                                }
                            }

                            FieldValue fieldValue_2 = null;
                            if (user_ != null)
                            {
                                fieldValue_2 = CustomFieldService.GetFieldValueContent(user_.Content, "signatureGraph");
                            }

                            ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                            var valuesCellsSignature = ws.Cells.Where(x => x.Value != null && x.Value.ToString().Contains("adapting.signature"));
                            foreach (var cell in valuesCellsSignature)
                            {
                                if (cell.Value.ToString().Contains("||"))
                                {
                                    var resultValue = "";
                                    foreach (var value in cell.Value.ToString().Split("||".ToCharArray()))
                                    {
                                        if (value.Contains("adapting.signature"))
                                        {
                                            if (fieldValue_2 != null)
                                            {
                                                if (!string.IsNullOrEmpty(fieldValue_2.RawValue))
                                                {
                                                    var cellSignature = cell.ToString();
                                                    var cellNumber = Regex.Match(cellSignature, "(\\d+)");
                                                    var rowIndex = cellNumber.Value;
                                                    int height = 151;
                                                    int width = 50;
                                                    var file = ContentService.GetFile(Guid.Parse(fieldValue_2.RawValue));
                                                    //var newName = Regex.Split(file.Name, "(\\\\|\\/)").Last();
                                                    //nameImage = newName.Split('.');
                                                    //var name = nameImage[0];
                                                    var repo = RepositoryService.GetRepository(file.RepositoryName);
                                                    var root = repo.RootPath;
                                                    var completed = System.IO.Path.Combine(root, file.Path);
                                                    Image img = Image.FromFile(completed);
                                                    var result = ws.Drawings.AddPicture(file.Path + "1", img);
                                                    //cell.Value =
                                                    result.SetPosition((int.Parse(rowIndex) - 2), 0, 5, 0);
                                                    result.SetSize(height, width);
                                                    ws.Protection.IsProtected = false;
                                                    ws.Protection.AllowSelectLockedCells = false;
                                                    cell.Value = string.Empty;

                                                }
                                                else
                                                {
                                                    cell.Value = string.Empty;
                                                }
                                            }
                                            else
                                            {
                                                cell.Value = string.Empty;
                                            }
                                        }
                                        else
                                        {
                                            resultValue += value;
                                        }
                                    }
                                }
                                else
                                {
                                    var result = GetValue(caseFolder, cell.Value.ToString().Replace("adapting.value.", ""));
                                    cell.Value = result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                                }
                            }

                        }
                        pck.Save();
                        return true;

                    }
                }
            }

            return false;
        }


        public bool GetCaseFolderContentReportControlSheet(XmlFoliationSerializer caseFolderFoliation, Controller controller, string templatePath, string outputPath, CaseFolder caseFolder)
        {
            string templateFile = templatePath;
            string outputFile = outputPath;
            Content contentsOld = null;
            Content contents = null;
            var entityType = CustomFieldService.GetEntityType(caseFolder.EntityType.Id);
            var caracteres = entityType?.Code.Length;

            if (caseFolderFoliation.Contents.Count > 0)
            {
                contentsOld = caseFolderFoliation.Contents.First();
                contents = caseFolderFoliation.Contents.Last();
            }

            var controllerContext = new ControllerContext();
            var helper = GetNewHtmlHelper(controllerContext);

            if (System.IO.File.Exists(templateFile))
            {
                if (System.IO.File.Exists(outputFile))
                    System.IO.File.Delete(outputFile);

                System.IO.File.Copy(templateFile, outputFile, true);

                using (var pck = new ExcelPackage(new FileInfo(outputFile)))
                {
                    //Config
                    var ws = pck.Workbook.Worksheets.FirstOrDefault();

                    if (ws != null)
                    {
                        var refRowIndexParam = ws.Cells[100, 1].Value;
                        var refColumnIndexParam = ws.Cells[100, 2].Value;
                        var refColumnMaxIndexParam = ws.Cells[100, 3].Value;

                        var refRowIndex = 15;
                        var refColumnIndex = 1;
                        var refColumnMaxIndex = 9;

                        if (refRowIndexParam != null && !string.IsNullOrEmpty(refRowIndexParam.ToString()))
                        {
                            int.TryParse(refRowIndexParam.ToString(), out refRowIndex);
                            ws.Cells[100, 1].Value = "";
                        }
                        if (refColumnIndexParam != null && !string.IsNullOrEmpty(refColumnIndexParam.ToString()))
                        {
                            int.TryParse(refColumnIndexParam.ToString(), out refColumnIndex);
                            ws.Cells[100, 2].Value = "";
                        }
                        if (refColumnMaxIndexParam != null && !string.IsNullOrEmpty(refColumnMaxIndexParam.ToString()))
                        {
                            int.TryParse(refColumnMaxIndexParam.ToString(), out refColumnMaxIndex);
                            ws.Cells[100, 3].Value = "";
                        }

                        #region escribir parametros .value
                        //Replacing all values
                        var valuesCells = ws.Cells.Where(x => x.Value != null && x.Value.ToString().Contains("adapting.value."));
                        foreach (var cell in valuesCells)
                        {
                            if (cell.Value.ToString().Contains("||"))
                            {
                                var resultValue = string.Empty;
                                var result = string.Empty;
                                foreach (var value in cell.Value.ToString().Split("||".ToCharArray()))
                                {
                                    if (value.Contains("adapting.value."))
                                    {
                                        switch (value.Replace("adapting.value.", ""))
                                        {
                                            case "OfficialDate":
                                                if (contentsOld != null)
                                                {
                                                    result = contentsOld.OfficialDate.ToString();
                                                }
                                                break;
                                            case "Seccion":
                                                if (entityType != null)
                                                {
                                                    try
                                                    {
                                                        if (!entityType.Code.Contains("."))
                                                        {
                                                            result = entityType?.Name.SingleString + "(" + entityType.Code + ")";
                                                        }
                                                        else if (caracteres >= 9 && entityType.Code != "80201.3022" && entityType.Code != "RootCaseFolderType")
                                                        {
                                                            result = entityType?.Parent.Parent.Name.SingleString + "(" + entityType?.Parent.Parent.Code + ")";
                                                        }
                                                        else
                                                        {
                                                            result = entityType?.Parent.Name.SingleString + "(" + entityType.Parent.Code + ")";
                                                        }
                                                    }
                                                    catch (Exception)
                                                    {

                                                        result = string.Empty;
                                                    }
                                                }
                                                break;
                                            case "ExpirationDate":
                                                if (contentsOld != null)
                                                {
                                                    result = contents.OfficialDate.ToString();
                                                }
                                                break;
                                            case "Serie":
                                                if (entityType != null)
                                                {
                                                    try
                                                    {
                                                        if (caracteres <= 8 || entityType.Code == "80201.302")
                                                        {
                                                            result = entityType?.Name.SingleString + "(" + entityType.Code + ")";
                                                        }
                                                        else
                                                        {
                                                            if (!entityType.Parent.Code.Contains("."))
                                                            {
                                                                result = entityType?.Name.SingleString + "(" + entityType.Code + ")";
                                                            }
                                                            else
                                                            {
                                                                result = entityType?.Parent.Name.SingleString + "(" + entityType.Parent.Code + ")";
                                                            }

                                                        }
                                                    }
                                                    catch (Exception)
                                                    {

                                                        result = string.Empty;
                                                    }
                                                }
                                                break;
                                            case "Subserie":
                                                if (entityType != null)
                                                {
                                                    try
                                                    {
                                                        if (caracteres >= 9 && entityType.Code != "80201.3022" && entityType.Code != "RootCaseFolderType")
                                                        {
                                                            result = entityType?.Name.SingleString + "(" + entityType.Code + ")";
                                                        }
                                                    }
                                                    catch (Exception)
                                                    {
                                                        result = string.Empty;
                                                    }
                                                }
                                                break;
                                            default:
                                                result = GetValue(caseFolder, value.Replace("adapting.value.", ""));
                                                break;
                                        }
                                        resultValue += result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                                    }
                                    else
                                    {
                                        resultValue += value;
                                    }
                                }

                                cell.Value = resultValue;
                            }
                            else
                            {
                                var result = GetValue(caseFolder, cell.Value.ToString().Replace("adapting.value.", ""));
                                cell.Value = result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                            }

                        }

                        #endregion


                        //Reading config
                        var listCftConfig = new Dictionary<int, string>();
                        for (var i = 0; i < refColumnMaxIndex; i++)
                        {
                            if (ws.Cells[refRowIndex, refColumnIndex + i].Value != null)
                            {
                                var value = ws.Cells[refRowIndex, refColumnIndex + i].Value.ToString();
                                if (value.Contains("adapting.list."))
                                {
                                    listCftConfig.Add(i, value.Replace("adapting.list.", ""));
                                }
                            }
                        }
                        ws.DeleteRow(refRowIndex);

                        //Replacing all values
                        var mandatory = false;
                        if (!mandatory)
                        {
                            var linkedHolders = caseFolderFoliation.Contents;
                            var cfeRows = new List<int>();
                            var i = 0;
                            var isFake = false;
                            var listHolders = linkedHolders.ToList();
                            listHolders.Reverse();
                            foreach (var linkedHolder in listHolders)
                            {
                                i++;
                                #region Escribir linea en blanco

                                //ws.InsertRow(refRowIndex, 1, refRowIndex);

                                ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border
                                    .Bottom
                                    .Style = ExcelBorderStyle.Thin;
                                ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border
                                    .Right
                                    .Style = ExcelBorderStyle.Thin;

                                #endregion

                                ws.InsertRow(refRowIndex, 1, refRowIndex);

                                foreach (var itemConfig in listCftConfig)
                                {
                                    string value = string.Empty;
                                    value = GetValue(linkedHolder, itemConfig.Value);

                                    ws.Cells[refRowIndex, refColumnIndex + itemConfig.Key].Value = isFake ? "" : itemConfig.Value.Contains("WorkflowState") && !value.IsNullOrEmpty() ?
                                       controller != null ? controller.Resource("Workflow, " + value) : helper.Resource("Workflow, " + value) : value;
                                }

                                ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnIndex + refColumnMaxIndex - 1].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                                ws.Cells[refRowIndex, refColumnIndex, refRowIndex, refColumnMaxIndex].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                            }
                        }

                        pck.Save();
                        return true;

                    }
                }
            }

            return false;
        }
        public bool GetGenerateStickert(string templatePath, string outputPath, CaseFolder caseFolder, XmlFoliationSerializer caseFolderFoliation)
        {
            string templateFile = templatePath;
            string outputFile = outputPath;
            Content contentsOld = null;
            Content contents = null;
            var entityType = CustomFieldService.GetEntityType(caseFolder.EntityType.Id);
            var caracteres = entityType?.Code.Length;

            if (caseFolderFoliation.Contents.Count > 0)
            {
                contentsOld = caseFolderFoliation.Contents.First();
                contents = caseFolderFoliation.Contents.Last();
            }

            var controllerContext = new ControllerContext();
            var helper = GetNewHtmlHelper(controllerContext);

            if (System.IO.File.Exists(templateFile))
            {
                if (System.IO.File.Exists(outputFile))
                    System.IO.File.Delete(outputFile);

                System.IO.File.Copy(templateFile, outputFile, true);

                using (var pck = new ExcelPackage(new FileInfo(outputFile)))
                {
                    //Config
                    var ws = pck.Workbook.Worksheets.FirstOrDefault();

                    if (ws != null)
                    {
                        #region parametros .value
                        //Replacing all values
                        var valuesCells = ws.Cells.Where(x => x.Value != null && x.Value.ToString().Contains("adapting.value."));
                        foreach (var cell in valuesCells)
                        {
                            if (cell.Value.ToString().Contains("||"))
                            {
                                var resultValue = string.Empty;
                                var result = string.Empty;
                                foreach (var value in cell.Value.ToString().Split("||".ToCharArray()))
                                {
                                    if (value.Contains("adapting.value."))
                                    {
                                        switch (value.Replace("adapting.value.", ""))
                                        {
                                            case "InitialDate":
                                                if (contentsOld != null)
                                                {
                                                    result = contentsOld.OfficialDate.ToString();
                                                }
                                                break;
                                            case "Dependencia":
                                                if (entityType != null)
                                                {
                                                    try
                                                    {
                                                        if (!entityType.Code.Contains("."))
                                                        {
                                                            result = entityType?.Name.SingleString + "(" + entityType.Code + ")";
                                                        }
                                                        else if (caracteres >= 9 && entityType.Code != "80201.3022" && entityType.Code != "RootCaseFolderType")
                                                        {
                                                            result = entityType?.Parent.Parent.Name.SingleString + "(" + entityType?.Parent.Parent.Code + ")";
                                                        }
                                                        else
                                                        {
                                                            result = entityType?.Parent.Name.SingleString + "(" + entityType.Parent.Code + ")";
                                                        }
                                                    }
                                                    catch (Exception)
                                                    {

                                                        result = string.Empty;
                                                    }
                                                }
                                                break;
                                            case "FinalDate":
                                                if (contents != null)
                                                {
                                                    result = contents.OfficialDate.ToString();
                                                }
                                                break;
                                            case "Serie":
                                                if (entityType != null)
                                                {
                                                    try
                                                    {
                                                        if (caracteres <= 8 || entityType.Code == "80201.302" && entityType.Code != "RootCaseFolderType")
                                                        {
                                                            result = entityType?.Name.SingleString + "(" + entityType.Code + ")";
                                                        }
                                                        else
                                                        {
                                                            if (!entityType.Parent.Code.Contains("."))
                                                            {
                                                                result = entityType?.Name.SingleString + "(" + entityType.Code + ")";
                                                            }
                                                            else
                                                            {
                                                                result = entityType?.Parent.Name.SingleString + "(" + entityType.Parent.Code + ")";
                                                            }

                                                        }
                                                    }
                                                    catch (Exception)
                                                    {

                                                        result = string.Empty;
                                                    }
                                                }
                                                break;
                                            case "Subserie":
                                                if (entityType != null)
                                                {
                                                    try
                                                    {
                                                        if (caracteres >= 9 && entityType.Code != "80201.3022" && entityType.Code != "RootCaseFolderType")
                                                        {
                                                            result = entityType?.Name.SingleString + "(" + entityType.Code + ")";
                                                        }
                                                    }
                                                    catch (Exception)
                                                    {
                                                        result = string.Empty;
                                                    }
                                                }
                                                break;
                                            default:
                                                result = GetValue(caseFolder, value.Replace("adapting.value.", ""));
                                                break;
                                        }
                                        resultValue += result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                                    }
                                    else
                                    {
                                        resultValue += value;
                                    }
                                }

                                cell.Value = resultValue;
                            }
                            else
                            {
                                var result = GetValue(caseFolder, cell.Value.ToString().Replace("adapting.value.", ""));
                                cell.Value = result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                            }

                        }

                        #endregion

                        #region parametros .metadata
                        //Replacing all values
                        var valuesCellsMetadata = ws.Cells.Where(x => x.Value != null && x.Value.ToString().Contains("adapting.metadata."));
                        foreach (var cell in valuesCellsMetadata)
                        {
                            if (cell.Value.ToString().Contains("||"))
                            {
                                var resultValue = "";
                                foreach (var value in cell.Value.ToString().Split("||".ToCharArray()))
                                {
                                    if (value.Contains("adapting.metadata."))
                                    {
                                        FieldValue fieldValueMetadata = null;
                                        string result = string.Empty;
                                        switch (value.Replace("adapting.metadata.", ""))
                                        {
                                            case "Exp.UbicFisica.Folios":
                                             
                                                Field field = CustomFieldService.GetField("Exp.UbicFisica.Folios");
                                                if (field != null)
                                                {
                                                    caseFolder.SetFieldValue(field, contents.EndPage);
                                                    SaveCaseFolder(caseFolder);
                                                    fieldValueMetadata = caseFolder.GetFieldValue("Exp.UbicFisica.Folios");
                                                    if (fieldValueMetadata != null)
                                                    {
                                                        bool convert = int.TryParse((!string.IsNullOrEmpty(fieldValueMetadata.RawValue) ? fieldValueMetadata.RawValue : "0"), out int number);
                                                        if (convert)
                                                        {
                                                            if (number <= 0)
                                                            {
                                                                fieldValueMetadata.RawValue = "1";
                                                            }
                                                        }
                                                        else
                                                        {
                                                            fieldValueMetadata.RawValue = "1";
                                                        }

                                                        result = fieldValueMetadata.RawValue;
                                                        resultValue += result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                                                    }
                                                    else
                                                    {
                                                        resultValue = string.Empty;
                                                    }
                                                }
                                                else
                                                {
                                                    resultValue = string.Empty;
                                                }
                                                
                                                break;
                                            case "Exp.UbicFisica.Caja":
                                                fieldValueMetadata = caseFolder.GetFieldValue("Exp.UbicFisica.Caja");
                                                if (fieldValueMetadata != null)
                                                {
                                                    result = fieldValueMetadata.RawValue;
                                                    resultValue += result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                                                }
                                                else
                                                {
                                                    resultValue = string.Empty;
                                                }
                                                break;
                                            case "Exp.UbicFisica.Tomos":
                                                if (caseFolder.Children.Count >= 1)
                                                {

                                                    result = caseFolder.Children.Count.ToString();
                                                    resultValue += result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                                                }
                                                else
                                                {
                                                    var valueTomo = caseFolder.GetFieldValue("Exp.UbicFisica.Tomos");
                                                    if (valueTomo != null)
                                                    {
                                                        result = !string.IsNullOrEmpty(valueTomo.RawValue) ? valueTomo.RawValue.Split(';').First() : string.Empty;
                                                        resultValue += result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                                                    }
                                                    else
                                                    {
                                                        resultValue = string.Empty;
                                                    }
                                                }
                                                break;
                                            case "AboxReportCaseFolderBasicData.Parent":
                                                fieldValueMetadata = caseFolder.GetFieldValue("AboxReportCaseFolderBasicData.Parent");
                                                if (fieldValueMetadata != null)
                                                {
                                                    result = fieldValueMetadata.RawValue;
                                                    resultValue += result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                                                }
                                                else
                                                {
                                                    resultValue = string.Empty;
                                                }
                                                break;

                                            default:
                                                var metadata = value.Replace("adapting.metadata.", "");
                                                fieldValueMetadata = caseFolder.GetFieldValue(metadata);
                                                if (fieldValueMetadata != null)
                                                {
                                                    result = fieldValueMetadata.RawValue;
                                                    resultValue += result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                                                }
                                                else
                                                {
                                                    resultValue = string.Empty;
                                                }
                                                break;
                                        }

                                    }
                                    else
                                    {
                                        resultValue += value;
                                    }

                                }
                                cell.Value = resultValue;
                            }
                            else
                            {
                                var result = GetValue(caseFolder, cell.Value.ToString().Replace("adapting.value.", ""));
                                cell.Value = result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                            }
                        }

                        #endregion
                        //Replacing all values
                        var valuesCellsBarcode = ws.Cells.Where(x => x.Value != null && x.Value.ToString().Contains("adapting.barcode."));
                        foreach (var cell in valuesCellsBarcode)
                        {
                            if (cell.Value.ToString().Contains("||"))
                            {
                                var resultValue = "";
                                foreach (var value in cell.Value.ToString().Split("||".ToCharArray()))
                                {
                                    if (value.Contains("adapting.barcode."))
                                    {
                                        int height = 300;
                                        int width = 70;
                                        var cellNumber = Regex.Match(cell.ToString(), "(\\d+)");
                                        Image img = BarCodeImage(caseFolder);
                                        var result = ws.Drawings.AddPicture("Barcode", img);
                                        result.SetPosition((int.Parse(cellNumber.Value)), 0, 2, 0);
                                        result.SetSize(height, width);
                                        ws.Protection.IsProtected = false;
                                        ws.Protection.AllowSelectLockedCells = false;
                                        resultValue = caseFolder.Code;

                                    }
                                    else
                                    {
                                        resultValue += value;
                                    }
                                }
                                cell.Value = resultValue;
                            }
                            else
                            {
                                var result = GetValue(caseFolder, cell.Value.ToString().Replace("adapting.barcode.", ""));
                                cell.Value = result.ToLower() == "false" ? "No" : result.ToLower() == "true" ? "Si" : result;
                            }
                        }
                        pck.Save();
                        return true;

                    }
                }
            }

            return false;
        }



        private static string GetValue(object obj, string value)
        {
            try
            {
                var parameters = value.Split('|');
                if (parameters.Length == 0)
                {
                    return "Debe colocar un parametro";
                }

                var propertyValue = GetPropertyValue(obj, parameters[0], out var valuefound);
                if (!valuefound) return "Propiedad " + parameters[0] + " no encontrado";

                if (parameters.Length == 1) return propertyValue == null ? "" : propertyValue.ToString();

                var resultMethod = propertyValue;
                for (var i = 1; i < parameters.Length; i++)
                {
                    bool error;
                    resultMethod = ResolveMethod(parameters[i].Split('.'), resultMethod, out error);
                    if (error) throw new Exception(resultMethod.ToString());
                }
                return resultMethod.ToString();
            }
            catch (Exception e)
            {
                return "ERROR: " + e.Message;
            }
        }

        public static object ResolveMethod(string[] methodVector, object propertyValue, out bool error)
        {
            var numOfParams = 0;
            if (methodVector.Length > 1)
            {
                numOfParams = methodVector.Skip(1).Count();
            }

            var method = propertyValue.GetType().GetMethods().FirstOrDefault(
                m => m.Name == methodVector[0] &&
                     m.GetParameters().Length == numOfParams &&
                     m.GetParameters()
                         .All(x => x.ParameterType == typeof(string) || x.ParameterType == typeof(int)));

            if (method == null)
            {
                error = true;
                return "Metodo " + methodVector[0] + " con " + numOfParams + " parametros, no encontrado";
            }
            if (methodVector.Length == 1)
            {
                error = false;
                return method.Invoke(propertyValue, null).ToString();
            }

            var methodParams = methodVector.Skip(1).Select(TryToParse).ToArray();
            try
            {
                var result = method.Invoke(propertyValue, methodParams);
                error = false;
                return result;
            }
            catch (Exception)
            {
                error = false;
                return "";
            }
        }

        public static object TryToParse(string value)
        {
            if (value == null) return "";
            int tint;
            if (int.TryParse(value, out tint)) return tint;
            return value;
        }

        public static object GetPropertyValue(object src, string propName, out bool valueFound)
        {
            if (src == null) throw new ArgumentException("Value cannot be null.", nameof(src));
            if (propName == null) throw new ArgumentException("Value cannot be null.", nameof(propName));

            if (propName.Contains("."))//complex type nested
            {
                var temp = propName.Split(new char[] { '.' }, 2);
                return GetPropertyValue(GetPropertyValue(src, temp[0], out valueFound), temp[1], out valueFound);
            }
            else
            {
                PropertyInfo prop;
                try
                {
                    prop = src.GetType().GetProperty(propName);
                }
                catch (Exception e)
                {
                    prop = e is System.Reflection.AmbiguousMatchException ? src.GetType().GetProperties().FirstOrDefault(x => x.Name == propName) : null;
                }
                valueFound = prop != null;
                return valueFound ? prop.GetValue(src, null) : null;
            }
        }


        public string GetSignInfoJson(Guid FileId)
        {
            //var objResult = new List<SignInfo>();
            var file = ContentService.GetFile(FileId);

            if (file == null)
            {
                throw new NullReferenceException("No se encuentra el fichero con id: " + FileId);
            }

            var repository = RepositoryService.GetRepository(file.RepositoryName).RootPath;

            var newFileName = Path.ChangeExtension(file.Path, ".pdf");

            var newPath = Path.Combine(repository, newFileName);

            var objResult = VerifySignatures(newPath);
            return objResult.Any() ? JsonConvert.SerializeObject(objResult) : string.Empty;
        }

        public bool AssignCaseFolderToContainer(Guid containerId, Guid caseFolderId)
        {
            if (containerId != Guid.Empty && caseFolderId != Guid.Empty)
            {
                var container = new ContainerCaseFolder()
                {
                    CaseFolderId = containerId,
                    ContainerId = caseFolderId
                };

                ContainerCaseFolderRepository.SaveOrUpdate(container);

                return true;
            }

            return false;
        }

        public bool RemoveCaseFolderToContainer(Guid caseFolderId)
        {
            var container = GetContainerByCaseFolder(caseFolderId);

            if (container != null)
            {
                ContainerCaseFolderRepository.Delete(container);

                return true;
            }

            return false;
        }

        public ContainerCaseFolder GetContainerByCaseFolder(Guid caseFolderId)
        {
            return ContainerCaseFolderRepository.FindAll().FirstOrDefault(x => x.CaseFolderId == caseFolderId);
        }

        public ServiceCasefolderState GetServiceByCaseFolder(Guid caseFolderId)
        {
            return ServiceContainerStateRepository.FindAll().FirstOrDefault(x => x.FolderId == caseFolderId);
        }

        private class SignInfo
        {
            public string Id;
            public string Name;
            public string NameSubjectDn;
            public string WasValid;
            public string ValidNow;
            public string SignDate;
            public string Reason;
            public string IssuerDn;
            public string SubjectDn;
            public string MoreInfo;
            public List<CertificateInfo> Certifications;
        }

        private class CertificateInfo
        {
            public string Name;
            public string SubjectDn;
            public string IssuerDn;
            public string NotBefore;
            public string NotAfter;
            public string MoreInfo;
            public string Valid;
        }

        private List<SignInfo> VerifySignatures(String path)
        {
            var objResult = new List<SignInfo>();
            using (PdfReader reader = new PdfReader(path))
            {
                AcroFields fields = reader.AcroFields;
                List<String> names = fields.GetSignatureNames();
                var i = 0;
                foreach (string name in names)
                {
                    var sign = VerifySignature(fields, name);
                    sign.Id = i.ToString("00");
                    objResult.Add(sign);
                    i++;
                }
                reader.Close();
            }
            return objResult;
        }

        private SignInfo VerifySignature(AcroFields fields, String name)
        {
            PdfPKCS7 pkcs7 = fields.VerifySignature(name);
            X509Certificate[] certs = pkcs7.SignCertificateChain;
            DateTime cal = pkcs7.SignDate;

            X509Certificate signCert = certs[0];
            X509Certificate issuerCert = (certs.Length > 1 ? certs[1] : null);
            //=== Checking validity of the document at the time of signing ===
            var verificationsInDateResult = "";
            try
            {
                var verificationsInDate = CheckRevocation(pkcs7, signCert, issuerCert, cal);
                verificationsInDateResult = verificationsInDate.Any() ? "Valida" : "No se ha podido verificar";

            }
            catch (Exception e)
            {
                verificationsInDateResult = "No se ha podido verificar: " + e.Message;
            }

            //=== Checking validity of the document today ===
            var verificationsNowResult = "";
            try
            {
                var verificationsNow = CheckRevocation(pkcs7, signCert, issuerCert, DateTime.Now);
                verificationsNowResult = verificationsNow.Any() ? "Valida" : "No se ha podido verificar";

            }
            catch (Exception e)
            {
                verificationsNowResult = "No se ha podido verificar: " + e.Message;
            }

            var sign = new SignInfo()
            {
                Name = name,
                NameSubjectDn = signCert.SubjectDN.ToString().Split(',').FirstOrDefault(x => x.ToLower().StartsWith("cn="))?.Replace("CN=", "") ?? signCert.SubjectDN.ToString().Split(',').FirstOrDefault(x => x.ToLower().StartsWith("o="))?.Replace("O=", ""),
                ValidNow = verificationsNowResult,
                WasValid = verificationsInDateResult,
                SignDate = pkcs7.SignDate.ToLocalTime().ToString("G"),
                Reason = pkcs7.Reason,
                IssuerDn = GetDnInfo(signCert.IssuerDN.ToString()),
                SubjectDn = GetDnInfo(signCert.SubjectDN.ToString()),
                MoreInfo = HttpUtility.JavaScriptStringEncode(signCert.ToString())
            };

            if (certs.Length > 1)
            {
                if (sign.Certifications == null) sign.Certifications = new List<CertificateInfo>();
                for (var i = 1; i < certs.Length; i++)
                {
                    sign.Certifications.Add(new CertificateInfo()
                    {
                        Name = certs[i].SubjectDN.ToString().Split(',').FirstOrDefault(x => x.ToLower().StartsWith("cn="))?.Replace("CN=", "") ?? certs[i].SubjectDN.ToString().Split(',').FirstOrDefault(x => x.ToLower().StartsWith("o="))?.Replace("O=", ""),
                        SubjectDn = GetDnInfo(certs[i].SubjectDN.ToString()),
                        IssuerDn = GetDnInfo(certs[i].IssuerDN.ToString()),
                        NotBefore = certs[i].NotBefore.ToLocalTime().ToString("G"),
                        NotAfter = certs[i].NotAfter.ToLocalTime().ToString("G"),
                        MoreInfo = HttpUtility.JavaScriptStringEncode(certs[i].ToString())
                    });
                }
            }

            var timestampCerts = CheckTimestamp(pkcs7.TimeStampToken);

            if (timestampCerts.Any())
            {
                sign.SignDate += " con TSA";
                if (sign.Certifications == null) sign.Certifications = new List<CertificateInfo>();
                foreach (var cert in timestampCerts)
                {
                    sign.Certifications.Add(new CertificateInfo()
                    {
                        Name = "TSA - " + (cert.SubjectDN.ToString().Split(',').FirstOrDefault(x => x.ToLower().StartsWith("cn="))?.Replace("CN=", "") ?? cert.SubjectDN.ToString().Split(',').FirstOrDefault(x => x.ToLower().StartsWith("o="))?.Replace("O=", "")),
                        SubjectDn = GetDnInfo(cert.SubjectDN.ToString()),
                        IssuerDn = GetDnInfo(cert.IssuerDN.ToString()),
                        NotBefore = cert.NotBefore.ToLocalTime().ToString("G"),
                        NotAfter = cert.NotAfter.ToLocalTime().ToString("G"),
                        MoreInfo = HttpUtility.JavaScriptStringEncode(cert.ToString()),
                        Valid = "Validado"
                    });
                    try
                    {
                        pkcs7.TimeStampToken.Validate(cert);
                    }
                    catch (Exception e)
                    {
                        sign.Certifications.Last().Valid = e.Message;
                    }
                }
            }

            /*Para tener en cuenta
                pkcs7.SignName
                signCert.IsValid()
                signCert.IsValidNow
                signCert.NotBefore
                signCert.NotAfter
            */

            return sign;
            //return pkcs7;
        }

        private List<VerificationOK> CheckRevocation(PdfPKCS7 pkcs7, X509Certificate signCert, X509Certificate issuerCert, DateTime date)
        {
            List<BasicOcspResp> ocsps = new List<BasicOcspResp>();
            if (pkcs7.Ocsp != null)
                ocsps.Add(pkcs7.Ocsp);
            OcspVerifier ocspVerifier = new OcspVerifier(null, ocsps);
            List<VerificationOK> verification =
                ocspVerifier.Verify(signCert, issuerCert, date);
            if (verification.Count == 0)
            {
                List<X509Crl> crls = new List<X509Crl>();
                if (pkcs7.CRLs != null)
                    foreach (X509Crl crl in pkcs7.CRLs)
                        crls.Add(crl);
                CrlVerifier crlVerifier = new CrlVerifier(null, crls);
                verification.AddRange(crlVerifier.Verify(signCert, issuerCert, date));
            }

            return verification;
            /* if (verification.Count == 0)
                 Console.WriteLine("The signing certificate couldn't be verified with the example");
             else
                 foreach (VerificationOK v in verification)
                     Console.WriteLine(v);
 
 
             //Code not in the example, added by me
             //This way, I can find out if the certificate is revoked or not (through CRL). Not sure if it's the right way though
             if (verification.Count == 0 && pkcs7.CRLs != null && pkcs7.CRLs.Count != 0)
             {
                 bool revoked = false;
                 foreach (X509Crl crl in pkcs7.CRLs)
                 {
                     revoked = crl.IsRevoked(pkcs7.SigningCertificate);
                     if (revoked)
                         break;
                 }
 
                 return "Is certificate revoked?: " + revoked.ToString();
             }
             return "Ño se";*/
        }

        private string GetDnInfo(string Dn)
        {
            var info = Dn.Split(',');
            if (info.Any())
            {
                var cn = info.Select(x => x + " ").FirstOrDefault(x => x.ToLower().StartsWith("cn="))?.Replace("CN=", "");
                var email = info.Select(x => "&lt;" + x + "&gt;").FirstOrDefault(x => x.ToLower().StartsWith("&lt;e="))?.Replace("E=", "");
                var o = info.FirstOrDefault(x => x.ToLower().StartsWith("o="))?.Replace("O=", "");

                var result = (cn + email).Trim();
                o = (!string.IsNullOrWhiteSpace(result) && !string.IsNullOrWhiteSpace(o)) ? "<br/>" + o : o;
                return result + o;
            }

            return string.Empty;
        }

        public List<X509Certificate> CheckTimestamp(TimeStampToken tts)
        {
            List<X509Certificate> result = new List<X509Certificate>();
            if (tts == null) return result;
            string s = tts.TimeStampInfo.Tsa.Name.ToString();
            // this line returns null
            // var dt = tts.SignerID.Certificate?.NotAfter;

            // Define a selector matching issuer and serial number
            X509CertStoreSelector selector = new X509CertStoreSelector();
            selector.Issuer = tts.SignerID.Issuer;
            selector.SerialNumber = tts.SignerID.SerialNumber;

            // Retrieve the matching certificates from the time stamp certificate collection
            System.Collections.ICollection certs = tts.GetCertificates("COLLECTION").GetMatches(selector);

            // Assuming at most one match, retrieve this matching certificate
            var enumCerts = certs.GetEnumerator();
            if (enumCerts.MoveNext())
            {
                result.Add((X509Certificate)enumCerts.Current);
                //
                //X509Certificate cert = (X509Certificate)enumCerts.Current;

                // Verify that this is the correct certificate by verifying the time stamp token
                //tts.Validate(cert);

                // Extracting information from the now verified tsa certificate
                //result.AppendLine(String.Format("Not before: {0}", cert.NotBefore));
                //result.AppendLine(String.Format("Not after: {0}", cert.NotAfter));
            }

            return result;
        }
        public Class GetClass(Guid id)
        {
            return ClassRepository.Get(id);
        }
        public Class GetClass(string Code)
        {
            return (from classes in ClassRepository.FindAll()
                    where classes.Code == Code
                    select classes).FirstOrDefault();

        }
        public List<Class> GetClass()
        {
            return ClassRepository.FindAll().ToList();

        }

        public Boolean IsGreaterThanLimit(int numero)
        {
            var appSettings = ConfigurationManager.AppSettings;
            string key = string.Empty;
            try
            {
                key = appSettings["LimitFormActionsMultiples"];
                if (!string.IsNullOrEmpty(key))
                {
                    int numLimit = int.Parse(key);
                    if (numero > numLimit)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }

            return false;
        }
        public string KeywordsCodeGenerator()
        {
            var context = new KeywordsCodeCodeGenerationContext(this);
            return this.ContentCodeGenerator.Generate(typeof(Keyword), GlobalSettings.Current.CodeGenerateKeywordsNetwork, context, false);
        }

        #region "Eventos"

        public static event EventHandler<SaveEventArgs> BeforeSavingDocumentType;

        public void OnBeforeSavingDocumentType(DocumentType documentType, SaveEventArgs e)
        {
            if (BeforeSavingDocumentType != null)
            {
                BeforeSavingDocumentType(documentType, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingDocumentType;

        public void OnAfterSavingDocumentType(DocumentType documentType, SaveEventArgs e)
        {
            if (AfterSavingDocumentType != null)
            {
                AfterSavingDocumentType(documentType, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingCaseFolderType;

        public void OnBeforeSavingCaseFolderType(CaseFolderType caseFolderType, SaveEventArgs e)
        {
            if (BeforeSavingCaseFolderType != null)
            {
                BeforeSavingCaseFolderType(caseFolderType, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingCaseFolderType;

        public void OnAfterSavingCaseFolderType(CaseFolderType caseFolderType, SaveEventArgs e)
        {
            if (AfterSavingCaseFolderType != null)
            {
                AfterSavingCaseFolderType(caseFolderType, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingFolderType;

        public void OnBeforeSavingFolderType(FolderType folderType, SaveEventArgs e)
        {
            if (BeforeSavingFolderType != null)
            {
                BeforeSavingFolderType(folderType, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingFolderType;

        public void OnAfterSavingFolderType(FolderType folderType, SaveEventArgs e)
        {
            if (AfterSavingFolderType != null)
            {
                AfterSavingFolderType(folderType, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingCaseFolder;

        public void OnBeforeSavingCaseFolder(CaseFolder caseFolder, SaveEventArgs e)
        {
            if (BeforeSavingCaseFolder != null)
            {
                BeforeSavingCaseFolder(caseFolder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingCaseFolder;

        public void OnAfterSavingCaseFolder(CaseFolder caseFolder, SaveEventArgs e)
        {
            if (AfterSavingCaseFolder != null)
            {
                AfterSavingCaseFolder(caseFolder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingDocument;

        public void OnBeforeSavingDocument(Document document, SaveEventArgs e)
        {
            if (BeforeSavingDocument != null)
            {
                BeforeSavingDocument(document, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingDocument;

        public void OnAfterSavingDocument(Document document, SaveEventArgs e)
        {
            if (AfterSavingDocument != null)
            {
                AfterSavingDocument(document, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> DeletingDocumentValidation;

        public void OnDeletingDocumentValidation(Document document, DeleteEventArgs e)
        {
            if (DeletingDocumentValidation != null)
            {
                DeletingDocumentValidation(document, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> BeforeDeletingDocument;

        public void OnBeforeDeletingDocument(Document document, DeleteEventArgs e)
        {
            //Eliminamos Anexo principal solamente
            if (!GlobalSettings.Current.UseRecycleBin && document.MainFile != null)
            {
                DocumentToDraft(document);
            }

            //Si el documento no es la versión activa se elimina aunque este activa la papepelera
            if (!document.IsActiveVersion || !CheckDeleteOrReycleBin(document, e))
            {
                if (BeforeDeletingDocument != null)
                {
                    BeforeDeletingDocument(document, e);
                }
            }

        }

        public static event EventHandler<DeleteEventArgs> DeletingFolderValidation;

        public void OnDeletingFolderValidation(Folder folder, DeleteEventArgs e)
        {
            if (DeletingFolderValidation != null)
            {
                DeletingFolderValidation(folder, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> BeforeDeletingFolder;

        public void OnBeforeDeletingFolder(Folder folder, DeleteEventArgs e)
        {
            if (BeforeDeletingFolder != null)
            {
                BeforeDeletingFolder(folder, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> DeletingCaseFolderValidation;

        public void OnDeletingCaseFolderValidation(CaseFolder casefolder, DeleteEventArgs e)
        {
            if (DeletingCaseFolderValidation != null)
            {
                DeletingCaseFolderValidation(casefolder, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> BeforeDeletingCaseFolder;

        public void OnBeforeDeletingCaseFolder(CaseFolder casefolder, DeleteEventArgs e)
        {
            if (!CheckDeleteOrReycleBin(casefolder, e))
            {
                if (BeforeDeletingCaseFolder != null)
                {
                    BeforeDeletingCaseFolder(casefolder, e);
                }
            }
        }

        public static event EventHandler<DeleteEventArgs> DeletingDocumentTypeValidation;

        public void OnDeletingDocumentTypeValidation(DocumentType documentType, DeleteEventArgs e)
        {
            if (DeletingDocumentTypeValidation != null)
            {
                DeletingDocumentTypeValidation(documentType, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> BeforeDeletingDocumentType;

        public void OnBeforeDeletingDocumentType(DocumentType documentType, DeleteEventArgs e)
        {
            if (BeforeDeletingDocumentType != null)
            {
                BeforeDeletingDocumentType(documentType, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> DeletingKeywordValidation;

        public void OnDeletingKeywordValidation(Keyword keyword, DeleteEventArgs e)
        {
            if (DeletingKeywordValidation != null)
            {
                DeletingKeywordValidation(keyword, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> BeforeDeletingKeyword;

        public void OnBeforeDeletingKeyword(Keyword keyword, DeleteEventArgs e)
        {
            if (BeforeDeletingKeyword != null)
            {
                BeforeDeletingKeyword(keyword, e);
            }
        }

        public static event EventHandler<NotifyEventArgs> AfterNotifyingDocument;

        public void OnAfterNotifyingDocument(Document document, NotifyEventArgs e)
        {
            if (AfterNotifyingDocument != null)
            {
                AfterNotifyingDocument(document, e);
            }
        }

        public static event EventHandler<NotifyEventArgs> AfterNotifyingCaseFolder;

        public void OnAfterNotifyingCaseFolder(CaseFolder caseFolder, NotifyEventArgs e)
        {
            if (AfterNotifyingCaseFolder != null)
            {
                AfterNotifyingCaseFolder(caseFolder, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> DeletingCaseFolderTypeValidation;

        public void OnDeletingCaseFolderTypeValidation(CaseFolderType caseFolderType, DeleteEventArgs e)
        {
            if (DeletingCaseFolderTypeValidation != null)
            {
                DeletingCaseFolderTypeValidation(caseFolderType, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> BeforeDeletingCaseFolderType;

        public void OnBeforeDeletingCaseFolderType(CaseFolderType caseFolderType, DeleteEventArgs e)
        {
            if (BeforeDeletingCaseFolderType != null)
            {
                BeforeDeletingCaseFolderType(caseFolderType, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> DeletingFolderTypeValidation;

        public void OnDeletingFolderTypeValidation(FolderType folderType, DeleteEventArgs e)
        {
            if (DeletingFolderTypeValidation != null)
            {
                DeletingFolderTypeValidation(folderType, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> BeforeDeletingFolderType;

        public void OnBeforeDeletingFolderType(FolderType folderType, DeleteEventArgs e)
        {
            if (BeforeDeletingFolderType != null)
            {
                BeforeDeletingFolderType(folderType, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingFolder;

        public void OnBeforeSavingFolder(Folder folder, SaveEventArgs e)
        {
            if (BeforeSavingFolder != null)
            {
                BeforeSavingFolder(folder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingFolder;

        public void OnAfterSavingFolder(Folder folder, SaveEventArgs e)
        {
            if (AfterSavingFolder != null)
            {
                AfterSavingFolder(folder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeMovingDocumentToCaseFolder;

        public void OnBeforeMovingDocumentToCaseFolder(CaseFolder casefolder, SaveEventArgs e)
        {
            if (BeforeMovingDocumentToCaseFolder != null)
            {
                BeforeMovingDocumentToCaseFolder(casefolder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterMovingDocumentToCaseFolder;

        public void OnAfterMovingDocumentToCaseFolder(CaseFolder casefolder, SaveEventArgs e)
        {
            if (AfterMovingDocumentToCaseFolder != null)
            {
                AfterMovingDocumentToCaseFolder(casefolder, e);
            }
        }

        public void OnAfterMovingDocumentToCaseFolder(Document document, SaveEventArgs e)
        {
            if (AfterMovingDocumentToCaseFolder != null)
            {
                AfterMovingDocumentToCaseFolder(document, e);
            }
        }
        public static event EventHandler<SaveEventArgs> BeforeCopingDocument;

        public void OnBeforeCopingDocument(Document document, SaveEventArgs e)
        {
            if (BeforeCopingDocument != null)
            {
                BeforeCopingDocument(document, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterCopingDocument;

        public void OnAfterCopingDocument(Document document, SaveEventArgs e)
        {
            if (AfterCopingDocument != null)
            {
                AfterCopingDocument(document, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeMovingDocumentToFolder;

        public void OnBeforeMovingDocumentToFolder(Folder folder, SaveEventArgs e)
        {
            if (BeforeMovingDocumentToFolder != null)
            {
                BeforeMovingDocumentToFolder(folder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterMovingDocumentToFolder;

        public void OnAfterMovingDocumentToFolder(Folder folder, SaveEventArgs e)
        {
            if (AfterMovingDocumentToFolder != null)
            {
                AfterMovingDocumentToFolder(folder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterLabelDocument;

        public void OnAfterLabelDocument(Document document, SaveEventArgs e)
        {
            if (AfterLabelDocument != null)
            {
                AfterLabelDocument(document, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeLabelDocument;

        public void OnBeforeLabelDocument(Document document, SaveEventArgs e)
        {
            if (BeforeLabelDocument != null)
            {
                BeforeLabelDocument(document, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterUndoLabelDocument;

        public void OnAfterUndoLabelDocument(Document document, SaveEventArgs e)
        {
            if (AfterUndoLabelDocument != null)
            {
                AfterUndoLabelDocument(document, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeUndoLabelDocument;

        public void OnBeforeUndoLabelDocument(Document document, SaveEventArgs e)
        {
            if (BeforeUndoLabelDocument != null)
            {
                BeforeUndoLabelDocument(document, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterLabelCaseFolder;

        public void OnAfterLabelCaseFolder(CaseFolder caseFolder, SaveEventArgs e)
        {
            if (AfterLabelCaseFolder != null)
            {
                AfterLabelCaseFolder(caseFolder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeLabelCaseFolder;

        public void OnBeforeLabelCaseFolder(CaseFolder caseFolder, SaveEventArgs e)
        {
            if (BeforeLabelCaseFolder != null)
            {
                BeforeLabelCaseFolder(caseFolder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterUndoLabelCaseFolder;

        public void OnAfterUndoLabelCaseFolder(CaseFolder caseFolder, SaveEventArgs e)
        {
            if (AfterUndoLabelCaseFolder != null)
            {
                AfterUndoLabelCaseFolder(caseFolder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeUndoLabelCaseFolder;

        public void OnBeforeUndoLabelCaseFolder(CaseFolder caseFolder, SaveEventArgs e)
        {
            if (BeforeUndoLabelCaseFolder != null)
            {
                BeforeUndoLabelCaseFolder(caseFolder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterUnlockDocument;

        public void OnAfterUnlockDocument(Document document, SaveEventArgs e)
        {
            if (AfterUnlockDocument != null)
            {
                AfterUnlockDocument(document, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeUnLockDocument;

        public void OnBeforeUnLockDocument(Document document, SaveEventArgs e)
        {
            if (BeforeUnLockDocument != null)
            {
                BeforeUnLockDocument(document, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterLockDocument;

        public void OnAfterLockDocument(Document document, SaveEventArgs e)
        {
            if (AfterLockDocument != null)
            {
                AfterLockDocument(document, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeLockDocument;

        public void OnBeforeLockDocument(Document document, SaveEventArgs e)
        {
            if (BeforeLockDocument != null)
            {
                BeforeLockDocument(document, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterArchiveDocument;

        public void OnAfterArchiveDocument(Document document, SaveEventArgs e)
        {
            if (AfterArchiveDocument != null)
            {
                AfterArchiveDocument(document, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeArchiveDocument;

        public void OnBeforeArchiveDocument(Document document, SaveEventArgs e)
        {
            if (BeforeArchiveDocument != null)
            {
                BeforeArchiveDocument(document, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterUnArchiveDocument;

        public void OnAfterUnArchiveDocument(Document document, SaveEventArgs e)
        {
            if (AfterUnArchiveDocument != null)
            {
                AfterUnArchiveDocument(document, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeUnArchiveDocument;

        public void OnBeforeUnArchiveDocument(Document document, SaveEventArgs e)
        {
            if (BeforeUnArchiveDocument != null)
            {
                BeforeUnArchiveDocument(document, e);
            }
        }


        public static event EventHandler<SaveEventArgs> AfterMovingFolderToFolder;

        public void OnAfterMovingFolderToFolder(Folder folder, SaveEventArgs e)
        {
            if (AfterMovingFolderToFolder != null)
            {
                AfterMovingFolderToFolder(folder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeMovingFolderToFolder;

        public void OnBeforeMovingFolderToFolder(Folder folder, SaveEventArgs e)
        {
            if (BeforeMovingFolderToFolder != null)
            {
                BeforeMovingFolderToFolder(folder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterMovingFolderToCaseFolder;

        public void OnAfterMovingFolderToCaseFolder(Folder folder, SaveEventArgs e)
        {
            if (AfterMovingFolderToCaseFolder != null)
            {
                AfterMovingFolderToCaseFolder(folder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeMovingFolderToCaseFolder;

        public void OnBeforeMovingFolderToCaseFolder(Folder folder, SaveEventArgs e)
        {
            if (BeforeMovingFolderToCaseFolder != null)
            {
                BeforeMovingFolderToCaseFolder(folder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterCopingCaseFolder;

        public void OnAfterCopingCaseFolder(CaseFolder casefolder, SaveEventArgs e)
        {
            if (AfterCopingCaseFolder != null)
            {
                AfterCopingCaseFolder(casefolder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeCopingCaseFolder;

        public void OnBeforeCopingCaseFolder(CaseFolder casefolder, SaveEventArgs e)
        {
            if (BeforeCopingCaseFolder != null)
            {
                BeforeCopingCaseFolder(casefolder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterCopingFolder;

        public void OnAfterCopingFolder(Folder folder, SaveEventArgs e)
        {
            if (AfterCopingFolder != null)
            {
                AfterCopingFolder(folder, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeCopingFolder;

        public void OnBeforeCopingFolder(Folder folder, SaveEventArgs e)
        {
            if (BeforeCopingFolder != null)
            {
                BeforeCopingFolder(folder, e);
            }
        }

        #endregion


        #region "Recycle Bin"

        private bool CheckDeleteOrReycleBin(StaticContent content, DeleteEventArgs e)
        {
            if (GlobalSettings.Current.UseRecycleBin)
            {
                if (!content.IsRemoved)
                {
                    var parent = content.Parent as CaseFolder;
                    if (parent != null)
                    {
                        //// Si esta asociado a algún hueco del expediente pasamos el documento como esperado
                        //var caseFolderHolder = FindAllCaseFoldeHolders().Where(x => x.Document != null && x.Document.Id == content.Id);
                        //foreach (var holder in caseFolderHolder)
                        //{
                        //    holder.Document = null;
                        //    SaveCaseFolderHolder(holder);
                        //    parent.CaseFolderHolders.Remove(holder);
                        //    SaveCaseFolder(parent, false);
                        //    DeleteCaseFolderHolder(holder);
                        //}
                    }
                    var doc = content as Document;
                    if (doc != null)
                    {
                        var description = doc.Description?.SingleString;
                        description += $" Entidad enviada a papelera de reciclaje con codificación: [{content.Code}]";
                        doc.Description = new CultureString(Thread.CurrentThread.CurrentCulture.ToString(), description);
                        content.Code += "_" + DateTime.Now.ToString("dd_MM_yyyy");
                    }
                    var casefolder = content as CaseFolder;
                    if (casefolder != null)
                    {
                        var description = casefolder.Description?.SingleString;
                        description += $" Entidad enviada a papelera de reciclaje con codificación: [{content.Code}]";
                        casefolder.Description = new CultureString(Thread.CurrentThread.CurrentCulture.ToString(), description);
                        content.Code += "_" + DateTime.Now.ToString("dd_MM_yyyy");
                    }

                    var controllerContext = new ControllerContext();
                    var helper = GetNewHtmlHelper(controllerContext);

                    e.Cancel = true;
                    e.Message = helper.Resource("Messages, DeleteDocumentsRecycle");
                    e.MessageType = MessageType.Success;
              
                    content.IsRemoved = true;
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return false;
        }

        public Image BarCodeImage(CaseFolder caseFolderConvert)
        {
            Barcode128 code128 = new Barcode128();
            code128.Code = caseFolderConvert.Code;
            code128.StartStopText = true;
            code128.GenerateChecksum = false;
            code128.Extended = true;

            Image img = code128.CreateDrawingImage(System.Drawing.Color.Black, System.Drawing.Color.White);

            return img;
        }

        #endregion
    }
}