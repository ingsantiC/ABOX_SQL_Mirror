namespace Adapting.Document.Serializers
{
    using System.Diagnostics;
    using System.Globalization;
    using System.Text.RegularExpressions;
    using Common.Logging;
    using Common.NH;
    using Core.Membership;
    using Common.Serializers;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using System.Web;
    using System.Xml;
    using System.Xml.Serialization;
    using Common.Attributes;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Util;
    using Core.Contents;
    using Core.Metadata;
    using Core.Workflow;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Services;
    using Common.Validation;
    using File = Core.Contents.File;
    using iTextSharp.text.pdf;
    using System.Drawing;
    using Adapting.Core.Template;
    using Syncfusion.Pdf;
    using Syncfusion.DocIO.DLS;
    using Syncfusion.DocToPDFConverter;
    using Syncfusion.Presentation;
    using Syncfusion.OfficeChartToImageConverter;
    using Syncfusion.PresentationToPdfConverter;
    using Syncfusion.Pdf.Parsing;
    using Syncfusion.Pdf.Interactive;
    using Syncfusion.Pdf.Graphics;
    using System.Configuration;
    using System.Security.Principal;
    using Adapting.Core.Application;

    [Importable(typeof(Document))]
    public class DocumentImportSerializer : HubImportSerializer, IImportSerializer
    {
        private readonly ILogger logger;
        private ITemplateService templateService;
        private ITemplateService TemplateService
        {
            get
            {
                return this.templateService ??
                       (this.templateService = ServiceLocator.Current.GetInstance<ITemplateService>());
            }
        }

        private IDocumentService documentService;

        private IDocumentService DocumentService
        {
            get {
                return this.documentService ??
                       (this.documentService = ServiceLocator.Current.GetInstance<IDocumentService>());
            }
        }

        private ICustomFieldService customFieldService;

        private ICustomFieldService CustomFieldService
        {
            get {
                return this.customFieldService ??
                       (this.customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>());
            }
        }

        private IContentService contentService;

        private IContentService ContentService
        {
            get {
                return this.contentService ??
                       (this.contentService = ServiceLocator.Current.GetInstance<IContentService>());
            }
        }

        private IWorkflowService workflowService;

        private IWorkflowService WorkflowService
        {
            get {
                return this.workflowService ??
                       (this.workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>());
            }
        }

        private IRepositoryService repositoryService;

        private IRepositoryService RepositoryService
        {
            get {
                return this.repositoryService ??
                       (this.repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>());
            }
        }

        private IUserService _userService;
        private IUserService UserService
        {
            get { return this._userService ?? (this._userService = ServiceLocator.Current.GetInstance<IUserService>()); }
        }

        public IAuditService _AuditService { get; set; }

        private IAuditService AuditService
        {
            get { return this._AuditService ?? (this._AuditService = ServiceLocator.Current.GetInstance<IAuditService>()); }
        }
        public IPersistentUtil _PersistentUtil { get; set; }

        private IPersistentUtil PersistentUtil
        {
            get { return this._PersistentUtil ?? (this._PersistentUtil = ServiceLocator.Current.GetInstance<IPersistentUtil>()); }
        }
        private ITrdVersionService _trdVersionService;

        private ITrdVersionService TrdVersionService
        {
            get
            {
                return _trdVersionService ??
                    (_trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>());
            }
        }

        private int _init = 0;

        private int _fin = 0;

        private int _batchSize = 0;  
      
        /// <summary>
        /// Contiene los files a guadar cuando la importación haya sido validada
        /// </summary>
        private IList<File> FilesToImport { get; set; }

        private List<string> WarningMessages { get; set; }      

        private IList<string> ImportMessages { get; set; }
        

        private IList<string> Summary { get; set; }

        private bool final;

        /// <summary>
        /// Indica si el documento actual que se esta importando es válido
        /// </summary>
        private bool IsValid { get; set; }

        /// <summary>
        /// Indica si se trata de una prueba de importación. No modificará nada de la BD.
        /// </summary>
        private bool IsTest { get; set; }

        /// <summary>
        /// Contiene el identificador de la importación. Utilizado desde importadores externos
        /// </summary>
        private string ImportCode { get; set; }

        /// <summary>
        /// Indica si el path del anexo principal es un directorio, por lo que habrá que crear tantos documentos iguales como ficheros haya en el directorio
        /// </summary>
        private bool MainFilePathIsADirectory { get; set; }

        /// <summary>
        /// Contiene los documentos a clonar por haberse indicado en el path del mainfile un directorio [#1884]
        /// </summary>
        private IDictionary<Document, string> DocumentsToClone { get; set; }

        /// <summary>
        /// Directorio temporal de la importación
        /// </summary>
        private string TempImportPath { get; set; }

        /// <summary>
        /// Directorio temporal donde se encuentran los ficheros a importar (subdirectorio de TempImportPath)
        /// </summary>
        private string TempFilesPath { get; set; }

        /// <summary>
        /// Directorio donde se encuentran los ficheros a importar (ya se encuentran en Data y no se copian)
        /// </summary>
        private string FilesPath { get; set; }

        /// <summary>
        /// Cache para las carpetas, de modo que si hay varios documentos a importar a la misma carpeta solo hacemos 1 consulta a bd
        /// Key = Código de carpeta, Value = Carpeta
        /// </summary>
        private IDictionary<string, Folder> FoldersCache { get; set; }

        private IDictionary<string, Document> DocumentsCache { get; set; }

        private IDictionary<string, DocumentType> DocumentsTypesCache { get; set; }

        private IDictionary<string, Field> FieldCache { get; set; }

        private IDictionary<Guid, Workflow> WorkflowCache { get; set; }

        private IDictionary<Workflow, IList<StateInfo>> StatesCache { get; set; }

        private string _htmlMessage = "";

        private bool _busy;

        private int importCount = 0;

        private int importTotal = 1;

        public DocumentImportSerializer()
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();
            FilesToImport = new List<File>();
            DocumentsToClone = new Dictionary<Document, string>();
            this.logger = LogService.GetLogger(typeof(DocumentImportSerializer));
        }

        public ImportResult ValidateDeserialization(Stream stream, bool overwrite, string importCode, int init, int batchSize, bool updateClosed = false)
        {
            IsTest = true;

            _init = init;

            _fin = init + batchSize - 1;

            _batchSize = batchSize;

            var importResult = ImportDocuments(stream, overwrite);

            return importResult;
        }
        public AdvancedImportResult ValidateDeserializationAdvancedImport(Stream stream, bool overwrite, string body, string idTempTemplate, string lastId = "", string LastImportId ="")
        {
            IsTest = true;

            _init = 0;

            _fin = 0;

            _batchSize = 0;

            var importResult = AdvancedImportDocuments(stream, overwrite, body, idTempTemplate,true,"",0,0,0);

            return importResult;
        }

        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int batchSize, bool updateClosed = false)
        {
            IsTest = false;
            ImportCode = importCode;

            _init = init;

            _fin = init + batchSize - 1;

            _batchSize = batchSize;

            var importResult = ImportDocuments(stream, overwrite);

            return importResult;
        }
        public AdvancedImportResult AdvancedImportDeserialize(Stream stream, bool overwrite, string importCode, int init, int batchSize, string body, string idTempTemplate,string lastId="",string LastImportId="")
        {
            IsTest = false;
            ImportCode = importCode;

            _init = init;

            _fin = init + batchSize - 1;

            _batchSize = batchSize;

            var importResult = AdvancedImportDocuments(stream, overwrite, body, idTempTemplate, false, importCode, init, (init + batchSize - 1), batchSize, lastId, LastImportId);

            return importResult;
        }
        private ImportResult ImportDocuments(Stream stream, bool overwrite)
        {
            if (this.DocumentsCache != null)
            {
                this.DocumentsCache.Clear();
            }

            if (this.FoldersCache != null)
            {
                this.FoldersCache.Clear();
            }

            if (this.DocumentsTypesCache != null)
            {
                this.DocumentsTypesCache.Clear();
            }

            if (this.FieldCache != null)
            {
                this.FieldCache.Clear();
            }

            if (this.WorkflowCache != null)
            {
                this.WorkflowCache.Clear();
            }

            if (this.StatesCache != null)
            {
                this.StatesCache.Clear();
            }

            importCount = 0;

            _htmlMessage = "";

            var timer = Stopwatch.StartNew();

            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlDocumentsSerializer));

            var reader = XmlReader.Create(stream);

            XmlDocumentsSerializer documentsSerialized = null;
            try
            {
                documentsSerialized = serializer.Deserialize(reader) as XmlDocumentsSerializer;                
            }
            catch (FormatException ex)
            {
                WarningMessages.Add(string.Format("Error en el formato de los datos: {0}", ex.Message));
            }
            catch (XmlException ex)
            {
                WarningMessages.Add(string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, ex.InnerException.Message));
            }
            catch (InvalidOperationException ex)
            {
                var innerExceptionMessage = ex.InnerException.Message;

                if (innerExceptionMessage.StartsWith("Carácter no válido"))
                {
                    innerExceptionMessage += " Asegúrese que el xml está codificado como UTF-8 y no ANSI.";
                }
                WarningMessages.Add(string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, innerExceptionMessage));
            }
            finally
            {
                reader.Close();
            }

            var tempRepository = RepositoryService.GetRepository(FileRepository.TempRepository);

            TempImportPath = Path.Combine(tempRepository.RootPath, string.Format("Import_{0}", ImportCode));

            TempFilesPath = Path.Combine(TempImportPath, "documents");

            var dataRepository = RepositoryService.GetRepository(FileRepository.DataRepository);

            FilesPath = Path.Combine(dataRepository.RootPath, "Document");

            var documentsCount = 0;

            if (documentsSerialized != null)
            {
                importTotal = documentsSerialized.Documents.Count;
                this.SetMessage("(" + _init +"-" + ( _fin <= importTotal ? _fin : importTotal ) + " / " + importTotal + ") Iniciando...", true);
                this.logger.Info("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...");
                foreach (var documentSerialized in documentsSerialized.Documents)
                {
                    importCount++;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;
                    if (_fin != 0 && importCount > _fin) break;
                    var totalWarningMessages = WarningMessages.Count;
                    IsValid = true;
                    MainFilePathIsADirectory = false;
                    if (documentSerialized.Code.IsNullOrEmpty())
                    {
                        documentSerialized.Code = "";
                    }
                    //Por prevensión, se quitan los espacios
                    documentSerialized.Code = documentSerialized.Code.Replace(" ", "");

                    var document = GetDocument(documentSerialized.Code);
                    var documentType = documentService.GetDocumentType(documentSerialized.DocumentType);

                    bool rebuildPermissions = false;

                    bool isNew = document == null;

                    if (isNew)
                    {
                        // El documento no existe, se trata de un alta de documento
                        (document,IsValid,WarningMessages) = GetNewDocumentValidated(documentSerialized,IsValid,IsTest, WarningMessages,TempImportPath);
                        rebuildPermissions = true;
                    }
                    else
                    {
                        // El documento ya existe, comprobamos si se ha indicado actualizar sus datos
                        if (overwrite)
                        {
                            // Actualización del documento
                            (rebuildPermissions, IsValid, WarningMessages) = GetUpdatedDocumentValidated(documentSerialized, document,IsValid,IsTest, WarningMessages);
                        }
                        else
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Ya existe un documento con código {0} en el sistema.",
                                                              documentSerialized.Code));
                        }
                    }

                    // Validamos y actualizamos Roles, Organizaciones y Metadatos
                    if (IsValid && (isNew || overwrite))
                    {
                        // Metadatos
                        var resultMetadata = CustomFieldService.SetSerializedMetadata(documentSerialized.Metadata, document, documentType, IsTest);

                        if (resultMetadata != null)
                        {
                            if (!resultMetadata.IsValid)
                            {
                                IsValid = false;
                            }

                            foreach (var message in resultMetadata.WarningMessages)
                            {
                                WarningMessages.Add(message);
                            }
                        }

                        // Establecemos metadatos de captura
                        if (!IsTest)
                        {
                            DocumentService.SetCaptureValues(document, string.IsNullOrEmpty(ImportCode) ? "WebImporter" : "HotImporter", "Importador de documentos");
                            DocumentService.SetRegistryCaptureValues(document, string.IsNullOrEmpty(ImportCode) ? "WebImporter" : "HotImporter", document.Code);
                            AuditForMetadata(document, documentSerialized.Metadata);
                        }
                    }
                    // Validamos el estado del workflow
                    if (IsValid)
                    {
                        //workflowstate TODO::validar que pueda cambiar de estado, y que el estado sea uno de los permitidos
                        if (!string.IsNullOrEmpty(documentSerialized.WorkflowState) && !documentSerialized.WorkflowState.Equals("[ResetWorkflow]"))
                        {
                            var workflow = GetWorkflow(document.WorkflowId) ?? document.EntityType.AssociatedWorkflow;
                            if (workflow != null)
                            {
                                var states = GetAllStates(workflow);
                                var exist = states.Any(x => x.StateName == documentSerialized.WorkflowState);
                                if (exist)
                                {
                                    if(!IsTest)
                                    {
                                        document.WorkflowState = documentSerialized.WorkflowState;
                                        document.WorkflowStateDate = DateTime.Now.ToUniversalTime();
                                    }
                                }
                                else
                                {
                                    IsValid = false;
                                    WarningMessages.Add(string.Format("No existe el estado ({0}) en el workflow ({1}).",
                                                                      documentSerialized.WorkflowState, workflow.Name.ToString()));
                                }
                            }
                            else
                            {
                                IsValid = false;
                                WarningMessages.Add("El documento no tiene workflow.");
                            }
                        }
                    }

					if (IsValid)		   
                    {
                        if (!string.IsNullOrEmpty(documentSerialized.OfficialDate))
                        {
                            DateTime valOfficalDate;
                            if (DateTime.TryParse(documentSerialized.OfficialDate, out valOfficalDate))
                            {
                                document.OfficialDate = !string.IsNullOrEmpty(documentSerialized.OfficialDate)
                                                           ? valOfficalDate.ToUniversalTime()
                                                           : DateTime.Now.ToUniversalTime();
                            }
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(documentSerialized.Class))
                    {
                        Class clase;
                        try
                        {
                            clase = documentService.GetClass(Guid.Parse(documentSerialized.Class));
                        }
                        catch (Exception)
                        {

                            clase = documentService.GetClass(documentSerialized.Class);
                        }

                        if (clase == null)
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("No existe la clase {0}.", documentSerialized.Class));
                        }
                        else
                        {
                            if (!IsTest)
                                document.Class = clase;
                        }
                    }
                    else
                    {
                        if (!IsTest)
                            document.Class = null;
                    }
                    //Antes de guardar, comprobamos si se va a cambiar el código
                    if (IsValid && !isNew && !IsTest && overwrite && !document.Code.Equals(documentSerialized.NewCode) && !string.IsNullOrEmpty(documentSerialized.NewCode))
                    {
                        var documentWithCode = DocumentService.GetDocument(documentSerialized.NewCode);
                        if (documentWithCode == null)
                        {
                            document.Code = documentSerialized.NewCode;
                        }
                        else
                        {
                            WarningMessages.Add(string.Format("{0}: Ya existe un documento con código {1}.", document.Code, documentSerialized.NewCode));
                            IsValid = false;
                        }
                    }

                    // Finalmente actualizamos el documento en BD
                    if (IsValid)
                    {
                        documentsCount++;
                        
                        if (!IsTest)
                        {
                            if (MainFilePathIsADirectory)
                            {
                                // Guardamos el documento para después crear tantas copias como ficheros haya en al ruta
                                DocumentsToClone.Add(document, documentSerialized.MainFile);
                            }
                            else
                            {
                                var messagecreateHolder = string.Empty;
                                bool crearHolder = false;
                                //Se revisa si se va a incluir dentro del holder de un expediente y si se puede hacer

                                var casefolder = document.Parent as CaseFolder;
                                if (!string.IsNullOrEmpty(documentSerialized.CaseFolderElementCode) && casefolder != null && casefolder.CaseFolderHolders != null)
                                {
                                    var cfe = documentService.GetCaseFolderElement(documentSerialized.CaseFolderElementCode);

                                    if (cfe != null && cfe.DocumentType.Equals(document.EntityType))
                                    {
                                        // Obtengo los huecos libres que quedan
                                        var caseFolderHolder = DocumentService.FindAllCaseFoldeHolders().FirstOrDefault(x => x.CaseFolder.Code == document.Folder.Code && x.CaseFolderElement.Code == documentSerialized.CaseFolderElementCode);
                                         
                                        
                                        //Validamos si el entityType del xml es diferente del casefolderType
                                        if (document.Folder.EntityType.Id != cfe.CaseFolderType.Id)
                                        {
                                            WarningMessages.Add(string.Format("No se asignó al holder {0} debido a que su tipo ({1}) no coincide con el del Folder ({2}).", documentSerialized.CaseFolderElementCode, cfe.CaseFolderType.Code, document.Folder.EntityType.Code));
                                        }
                                        else
                                        {                                            
                                            //Si no se ha asignado ningún documento a este holder:
                                            if (caseFolderHolder == null)
                                            {
                                                crearHolder = true;
                                            }
                                            else
                                            {
                                                var cfh = casefolder.CaseFolderHolders.Where(x => x.CaseFolderElement.Code.Equals(documentSerialized.CaseFolderElementCode));

                                                //Si el documento no hace parte de los holders del expediente, se actualiza
                                                if (!cfh.Any(x => x.Document.Code.Equals(documentSerialized.Code)))
                                                {
                                                    //Si no se ha completado la cardinalidad de este hueco
                                                    if (cfe.Cardinality == 0 || cfe.Cardinality != cfh.Count())
                                                    {
                                                        crearHolder = true;
                                                    }
                                                    else
                                                    {
                                                        //Cuando están todos en null es porque el expediente no permite holders
                                                        if (cfh.Any(x => x.Document != null))
                                                        {
                                                            //Si overwrite entonces se asigna el holder reemplazando al que tiene el documento más viejo. Ojo ese documento no se elimina, solo se desvincula del hueco
                                                            if (overwrite)
                                                            {
                                                                crearHolder = true;
                                                                messagecreateHolder = "overwrite";
                                                            }
                                                            else
                                                            {
                                                                messagecreateHolder = string.Format("No se asignó al holder {0} debido a que está completa su cardinalidad", documentSerialized.CaseFolderElementCode);
                                                            }
                                                        }
                                                        else
                                                        {
                                                            messagecreateHolder = string.Format("No se asignó al holder {0} debido a que el expediente no lo permite.", documentSerialized.CaseFolderElementCode);
                                                        }
                                                    }
                                                }
                                            }
                                            if (crearHolder)
                                            {
                                                DocumentService.SaveDocument(document, rebuildPermissions, true);
                                                if (messagecreateHolder.Equals("overwrite"))
                                                {
                                                    DocumentService.AssignDocumentToHolder(document.Folder as CaseFolder, document, documentSerialized.CaseFolderElementCode, true);
                                                }
                                                else
                                                {
                                                    DocumentService.AssignDocumentToHolder(document.Folder as CaseFolder, document, documentSerialized.CaseFolderElementCode, false);
                                                }
                                            }
                                            else
                                            {
                                                if (isNew)
                                                {
                                                    WarningMessages.Add(string.Format("No se creó el documento debido a que la cardinalidad del holder {0} está completa", documentSerialized.CaseFolderElementCode));
                                                }
                                                else
                                                {
                                                    if (!messagecreateHolder.Equals("")) WarningMessages.Add(messagecreateHolder);
                                                    DocumentService.SaveDocument(document, rebuildPermissions, true);
                                                }
                                            }
                                        }
                                    }
                                    else{
                                        if (cfe != null)
                                        {
                                            WarningMessages.Add(string.Format("No se asignó al holder {0} debido a que su tipo ({1}) no coincide con el del documento ({2}).", documentSerialized.CaseFolderElementCode, cfe.DocumentType.Code, document.EntityType.Code));
                                        }
                                        else
                                        {
                                            WarningMessages.Add(string.Format("No se asignó al holder {0} debido a que su tipo No Existe.", documentSerialized.CaseFolderElementCode));
                                        }
                                       
                                    }
                                }
                                else 
                                {
                                    if (!string.IsNullOrEmpty(documentSerialized.CaseFolderElementCode) && casefolder == null)
                                    {
                                        WarningMessages.Add(string.Format("El Folder con Codigo {0} No es un CaseFolder", documentSerialized.Folder));
                                    }
                                    else
                                    {
                                        if (document.MainFile != null)
                                        {
                                            bool status = VerificMainFile(document);
                                            if (status)
                                            {
                                                DocumentService.SaveDocument(document, rebuildPermissions, true);
                                            }
                                            else
                                            {
                                                WarningMessages.Add(string.Format("El Fichero Presenta errores"));
                                            }
                                        }
                                        else
                                        {
                                            DocumentService.SaveDocument(document, rebuildPermissions, true);
											if (!string.IsNullOrEmpty(documentSerialized.OfficialDate))
                                            {
                                                DateTime valOfficalDate;
                                                if (DateTime.TryParse(documentSerialized.OfficialDate, out valOfficalDate))
                                                {
                                                    if (!string.IsNullOrEmpty(documentSerialized.OfficialDate))
                                                    {
                                                        document.OfficialDate = valOfficalDate.ToUniversalTime();
                                                    }
                                                    else
                                                    {
                                                        document.OfficialDate = DateTime.Now.ToUniversalTime();
                                                    }

                                                    DocumentService.SaveDocument(document, rebuildPermissions, true);
                                                }
                                            }
                                        }
                                    }
                                  
                                }
                                
                                //Si el documento es nuevo, solo después de haberlo guardado se asigna un estado inicial y se puede convertir a record                                                             
                                if (isNew)
                                {
                                    if (!document.Id.Equals(Guid.Empty))
                                    {
                                        // WorkflowState: Si es vacio o resetworkflow entonces se asigna un estado inicial
                                        if (string.IsNullOrEmpty(documentSerialized.WorkflowState) || documentSerialized.WorkflowState.Equals("[ResetWorkflow]"))
                                        {
                                            var initialStates = WorkflowService.GetAllPossibleInitialStates(document);

                                            if (initialStates != null && initialStates.Any())
                                            {
                                                document.WorkflowState = initialStates[0].StateName;
                                                document.WorkflowStateDate = DateTime.Now;
                                                var userService = ServiceLocator.Current.GetInstance<IUserService>();
                                                try
                                                {
                                                    var context = new WorkflowContextBase()
                                                    {
                                                        Content = document,
                                                        User = new UserPrincipal(userService.GetUser(document.Author)),
                                                        Comments = new CultureString("es-ES","Nuevo documento desde importaciones")
                                                    };

                                                    WorkflowService.OnCreateItemWithWorkflow(document, context);
                                                }
                                                catch (Exception)
                                                {
                                                    //Código para capturar excepción
                                                }
                                            }
                                        }
                                        if (IsValid)
                                        {
                                            if (!string.IsNullOrEmpty(documentSerialized.ExternalCaseFolderCodeForReference))
                                            {
                                                if (documentSerialized.ExternalCaseFolderCodeForReference.ToLower() == "[null]")
                                                {
                                                    documentSerialized.ExternalCaseFolderCodeForReference = string.Empty;
                                                }
                                                else
                                                {
                                                    bool validation = true;
                                                    List<CaseFolder> listCaseFolderFound = new List<CaseFolder>();
                                                    var caseFolder = documentSerialized.ExternalCaseFolderCodeForReference.Split(',');

                                                    foreach (var item in caseFolder)
                                                    {
                                                        var listCaseFolder = documentService.GetCaseFolder(item);
                                                        if (listCaseFolder != null)
                                                        {
                                                            listCaseFolderFound.Add(listCaseFolder);
                                                        }
                                                    }
                                                    if (listCaseFolderFound.Count > 0)
                                                    {
                                                        validation = MultipleReferences(listCaseFolderFound, document.Code);

                                                        if (!validation)
                                                        {
                                                            IsValid = false;
                                                            WarningMessages.Add("No se pudo establecer referencias del documento");
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        //IsRecord: Solo se puede convertir a record, no anular record, verificando que tenga un anexo principal. 
                                        //Para esto, si la columna IsRecord viene vacia se hace caso a lo que diga el tipo documental, sino lo que diga la columna
                                        if (!string.IsNullOrWhiteSpace(documentSerialized.IsRecord))
                                        {
                                            if (documentSerialized.IsRecord.Equals("true") || documentSerialized.IsRecord.Equals("1"))
                                                (IsValid,WarningMessages) = UpdateIsRecord(documentSerialized, document, IsTest, IsValid,WarningMessages);
                                        }
                                        else
                                        {
                                            if (((DocumentType) document.EntityType).Record)
                                            {
                                                if (document.MainFile != null)
                                                    DocumentService.DocumentToRecord(document);
                                                else
                                                {
                                                    IsValid = false;
                                                    WarningMessages.Add("El documento debe tener un anexo principal asignado para poder ser convertido a record");
                                                }
                                            }
                                        }
                                    }
                                    //validamos la fecha de alta que se envia por el xml
                                    if (!string.IsNullOrEmpty(documentSerialized.DateCreated))
                                    {
                                        DateTime valDate;
                                        if (DateTime.TryParse(documentSerialized.DateCreated, out valDate))
                                        document.DateCreated = !string.IsNullOrEmpty(documentSerialized.DateCreated)
                                                                   ? valDate.ToUniversalTime()
                                                                   : DateTime.Now.ToUniversalTime();
                                    }
                                    
                                }
                                else
                                {
                                    if (documentSerialized.WorkflowState != null && documentSerialized.WorkflowState.Equals("[ResetWorkflow]"))
                                    {
                                        DocumentService.ResetWorkflow(document, document.Id);
                                    }

                                    if (IsValid)
                                    {
                                        if (!string.IsNullOrEmpty(documentSerialized.ExternalCaseFolderCodeForReference))
                                        {
                                            if (documentSerialized.ExternalCaseFolderCodeForReference.ToLower() == "[null]")
                                            {
                                                var holdersbyDocument = DocumentService.FindAllCaseFolderHolderByDocument(document).ToList();
                                                foreach (var item in holdersbyDocument)
                                                {
                                                   DocumentService.DeleteCaseFolderHolder(item);
                                                }
                                            
                                            }
                                            else
                                            {
                                                bool validation = true;
                                                List<CaseFolder> listCaseFolderFound = new List<CaseFolder>();
                                                var caseFolder = documentSerialized.ExternalCaseFolderCodeForReference.Split(',');

                                                foreach (var item in caseFolder)
                                                {
                                                    var listCaseFolder = documentService.GetCaseFolder(item);
                                                    if (listCaseFolder != null)
                                                    {
                                                        listCaseFolderFound.Add(listCaseFolder);
                                                    }
                                                }
                                                if (listCaseFolderFound.Count > 0)
                                                {
                                                    validation = MultipleReferences(listCaseFolderFound, document.Code);
                                                    if (!validation)
                                                    {
                                                        IsValid = false;
                                                        WarningMessages.Add("No se pudo establecer referencias del documento");
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    //IsRecord
                                    //Se vuelve record o se anula, según lo que indique la columna IsRecord.
                                    if (!string.IsNullOrWhiteSpace(documentSerialized.IsRecord))
                                    {
                                        (IsValid,WarningMessages)=UpdateIsRecord(documentSerialized, document,IsTest,IsValid,WarningMessages);
                                    }
                                }

                                //Documentos a relacionar
                                if (!string.IsNullOrEmpty(documentSerialized.RelationsCode))
                                {
                                    document = RelateDocToDocuments(document, documentSerialized.RelationsCode);
                                }

                                // AnnexFile: Cada vez que lea la ruta, crea un nuevo anexo
                                if (!string.IsNullOrEmpty(documentSerialized.AnnexFile))
                                {
                                    var guidMainFile = document.MainFile?.Id;
                                    if (documentSerialized.AnnexFile.ToLower() == "[null]")
                                    {
                                        if (document.FileAnnexes != null)
                                        {
                                            foreach (var annexRemove in document.FileAnnexes)
                                            {
                                                if (annexRemove.Id != guidMainFile)
                                                {
                                                    document.RemoveChildren(annexRemove);
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
  										// Asociamos el archivo al documento
                                        SaveSecondAnnexFile(document, documentSerialized.AnnexFile, documentSerialized.AnnexAutor, documentSerialized.AnnexDescription, documentSerialized.AnnexDateCreated, documentSerialized.Author);
                                    }
                                  
                                    
                                }
            
                            }

                            //ejecutar transicion del documento creado
                            var resultTransDirect = ApplyTransitionDirect(document, documentSerialized);
                            if (!string.IsNullOrEmpty(resultTransDirect))
                            {
                                WarningMessages.Add(resultTransDirect);
                            }
                            var resultTrans = ApplyTransition(document, documentSerialized);
                            if (!string.IsNullOrEmpty(resultTrans))
                            {
                                WarningMessages.Add(resultTrans);
                            }
                            


                        }
                        else
                        {
                            var folder = DocumentService.GetFolder(documentSerialized.Folder);
                            if (!string.IsNullOrEmpty(documentSerialized.CaseFolderElementCode))
                            {
                                var cfe = documentService.GetCaseFolderElement(documentSerialized.CaseFolderElementCode);
                                if (!string.IsNullOrEmpty(documentSerialized.CaseFolderElementCode) && folder.EntityDiscriminator != "casefolder")
                                {
                                    WarningMessages.Add(string.Format("El Folder con Codigo {0} No es un CaseFolder", documentSerialized.Folder));
                                }
                                if (cfe != null)
                                {
                                    if (folder.EntityType.Id != cfe.CaseFolderType.Id)
                                    {
                                        WarningMessages.Add(string.Format("Error al validar el holder {0} debido a que su tipo ({1}) no coincide con el del Folder ({2}).", documentSerialized.CaseFolderElementCode, cfe.CaseFolderType.Code, folder.EntityType.Code));
                                    }

                                }
                                else
                                {
                                    WarningMessages.Add(string.Format("No se asignó al holder {0} debido a que su tipo No Existe.", documentSerialized.CaseFolderElementCode));
                                }
                            }
                                           
                        }
                    }

                    if(totalWarningMessages != WarningMessages.Count)
                    {
                        this.SetMessage("Error = Documento " + document.Code + ". " + WarningMessages.LastOrDefault());
                        this.logger.Error("(" + importCount + "/" + importTotal + ") Documento " + document.Code + ". " + WarningMessages.LastOrDefault());
                    }
                }
                final = (importTotal <= _fin || _fin == 0);
            }
            else
            {
                final = true;
                this.SetMessage("Error = " + WarningMessages.LastOrDefault());
                this.logger.Error(WarningMessages.LastOrDefault());
            }

            if (DocumentsToClone.Count > 0)
            {
                documentsCount += CloneDocuments();
                DocumentsToClone.Clear();
            }

            timer.Stop();
            var totalTime = GetTotalTime(timer.ElapsedMilliseconds);
            this.SetMessage("Tiempo total: (" + totalTime + ")", true);
            this.logger.Info("Tiempo total: (" + totalTime + ")", true);

            if (importTotal == _init)
            {
                if (!IsTest)
                {
                    WarningMessages.Add(string.Format("Se han {0} un total de {1} documentos ({2}).", overwrite ? "importado/actualizado" : "importado", documentsCount, totalTime));
                    ImportMessages.Add(string.Format("Se han {0} un total de {1} documentos ({2}).", overwrite ? "importado/actualizado" : "importado", documentsCount, totalTime));
                }
                else
                {
                    WarningMessages.Add(string.Format("Fin de la validación ({2}). Se habrían {0} un total de {1} documentos", overwrite ? "importado/actualizado" : "importado", documentsCount, totalTime));
                    ImportMessages.Add(string.Format("Fin de la validación ({2}). Se habrían {0} un total de {1} documentos", overwrite ? "importado/actualizado" : "importado", documentsCount, totalTime));
                }
            }

            var result = new ImportResult
            {
                Summary = Summary,
                WarningMessages = WarningMessages,
                ImportMessages = ImportMessages,
                IsValid = true,
                final = final
            };
            if (WarningMessages.Count == 1)
            {
                result.IsSuccess = true;
            }


            return result;
        }
        
        private AdvancedImportResult AdvancedImportDocuments(Stream stream, bool overwrite, string body, string idTempTemplate, bool IsTest, string importCode, int init, int fin, int batchsize,string lastId = "", string LastImportId ="")
        {
            if (this.DocumentsCache != null)
            {
                this.DocumentsCache.Clear();
            }

            if (this.FoldersCache != null)
            {
                this.FoldersCache.Clear();
            }

            if (this.DocumentsTypesCache != null)
            {
                this.DocumentsTypesCache.Clear();
            }

            if (this.FieldCache != null)
            {
                this.FieldCache.Clear();
            }

            if (this.WorkflowCache != null)
            {
                this.WorkflowCache.Clear();
            }

            if (this.StatesCache != null)
            {
                this.StatesCache.Clear();
            }
            var WarningMessages = new List<string>();
            var Summary = new List<string>();
            var ImportMessages = new List<string>();
            var DocumentsToClone = new Dictionary<Document, string>();
            var importCount = 0;
            int importTotal = 1;
            bool IsValid;
            var timer = Stopwatch.StartNew();

            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlDocumentsSerializer));

            var reader = XmlReader.Create(stream);

            XmlDocumentsSerializer documentsSerialized = null;
            try
            {
                documentsSerialized = serializer.Deserialize(reader) as XmlDocumentsSerializer;
            }
            catch (FormatException ex)
            {
                WarningMessages.Add(string.Format("Error en el formato de los datos: {0}", ex.Message));
                ImportMessages.Add(string.Format("Error en el formato de los datos: {0}", ex.Message));
            }
            catch (XmlException ex)
            {
                WarningMessages.Add(string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, ex.InnerException.Message));
                ImportMessages.Add(string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, ex.InnerException.Message));
            }
            catch (InvalidOperationException ex)
            {
                var innerExceptionMessage = ex.InnerException.Message;

                if (innerExceptionMessage.StartsWith("Carácter no válido"))
                {
                    innerExceptionMessage += " Asegúrese que el xml está codificado como UTF-8 y no ANSI.";
                }
                ImportMessages.Add(string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, innerExceptionMessage));
            }
            finally
            {
                reader.Close();
            }

            var tempRepository = RepositoryService.GetRepository(FileRepository.TempRepository);

            var TempImportPath = Path.Combine(tempRepository.RootPath, string.Format("Import_{0}", importCode));

            var TempFilesPath = Path.Combine(TempImportPath, "documents");

            var dataRepository = RepositoryService.GetRepository(FileRepository.DataRepository);

            var FilesPath = Path.Combine(dataRepository.RootPath, "Document");

            var documentsCount = 0;
            
            if (documentsSerialized != null)
            {
                importTotal = documentsSerialized.Documents.Count;
                ImportMessages.Add(this.SendMessageWithMoreInfo("(" + init + "-" + (fin <= importTotal ? fin : importTotal) + " / " + importTotal + ") Iniciando...", batchsize, init, importTotal, importCount, IsTest, true ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));
                this.logger.Info("(" + init + "-" + (fin <= importTotal ? fin : importTotal) + " / " + importTotal + ") Iniciando...");

                foreach (var documentSerialized in documentsSerialized.Documents)
                {
                    try
                    {
                        importCount++;
                        if (fin != 0 && (init > importCount || importCount > fin)) continue;
                        if (fin != 0 && importCount > fin) break;
                        var totalWarningMessages = WarningMessages.Count;
                        IsValid = true;
                        const bool MainFilePathIsADirectory = false;
                        if (documentSerialized.Code.IsNullOrEmpty())
                        {
                            documentSerialized.Code = "";
                        }
                        //Por prevensión, se quitan los espacios
                        documentSerialized.Code = documentSerialized.Code.Replace(" ", "");

                        var document = GetDocument(documentSerialized.Code);
                        bool rebuildPermissions = false;

                        bool isNew = document == null;
                        //si viene sin codigo se pregunta si el importid es igual al ultimo documento guardado 
                        var actions = documentSerialized.Actions;
                        var importId = actions.FirstOrDefault(x => x.Key.ToLower() == "importid");


                        if (isNew)
                        {
                            if (!importId.Value.IsNullOrEmpty() && importId.Value != "0" && importId.Value == LastImportId)
                            {
                                Guid.TryParse(lastId, out Guid guid);
                                var lastdoc = DocumentService.GetDocument(guid);
                                if (lastdoc != null)
                                {
                                    ImportMessages.Add(this.SendMessageWithMoreInfo("Creando Versión " + documentSerialized.VersionCode + " del documento: " + lastdoc.Code, batchsize, init, importTotal, importCount, IsTest, false ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));
                                    document = DocumentService.GetNewVersion(lastdoc.VersionSerieId, true, string.Empty);
                                    document.VersionLabel = documentSerialized.VersionCode;
                                }

                            }
                            else
                            {
                                // El documento no existe, se trata de un alta de documento
                                
                                (document,IsValid,ImportMessages) = GetNewDocumentValidated(documentSerialized, IsValid, IsTest, ImportMessages, TempImportPath);

                                if (!IsTest) ImportMessages.Add(this.SendMessageWithMoreInfo("Realizando alta de documento con código: " + document.Code, batchsize, init, importTotal, importCount, IsTest, false ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));
                                rebuildPermissions = true;
                            }

                        }
                        else
                        {
                            // El documento ya existe, comprobamos si se ha indicado actualizar sus datos
                            if (overwrite)
                            {
                                // Actualización del documento
                                (rebuildPermissions, IsValid, ImportMessages) = GetUpdatedDocumentValidated(documentSerialized, document, IsValid, IsTest,ImportMessages);
                            }
                            else
                            {
                                IsValid = false;
                                WarningMessages.Add(string.Format("Ya existe un documento con código {0} en el sistema.",
                                                                  documentSerialized.Code));
                            }
                        }


                        // Validamos y actualizamos Roles, Organizaciones y Metadatos
                        if (IsValid && (isNew || overwrite))
                        {
                            // Metadatos
                            var documentType = documentService.GetDocumentType(documentSerialized.DocumentType);

                            // Metadatos
                            var resultMetadata = CustomFieldService.SetSerializedMetadata(documentSerialized.Metadata, document, documentType, IsTest);

                            if (resultMetadata != null)
                            {
                                if (!resultMetadata.IsValid)
                                {
                                    IsValid = false;
                                }

                                foreach (var message in resultMetadata.WarningMessages)
                                {
                                    WarningMessages.Add(message);
                                    ImportMessages.Add(message);
                                }
                            }

                            // Establecemos metadatos de captura
                            if (!IsTest)
                            {
                                DocumentService.SetCaptureValues(document, string.IsNullOrEmpty(ImportCode) ? "WebImporter" : "HotImporter", "Importador de documentos");
                                DocumentService.SetRegistryCaptureValues(document, string.IsNullOrEmpty(ImportCode) ? "WebImporter" : "HotImporter", document.Code);
                                AuditForMetadata(document, documentSerialized.Metadata);
                            }
                        }
                        // Validamos el estado del workflow
                        if (IsValid)
                        {
                            //workflowstate TODO::validar que pueda cambiar de estado, y que el estado sea uno de los permitidos
                            if (!string.IsNullOrEmpty(documentSerialized.WorkflowState) && !documentSerialized.WorkflowState.Equals("[ResetWorkflow]"))
                            {
                                var workflow = GetWorkflow(document.WorkflowId) ?? document.EntityType.AssociatedWorkflow;
                                if (workflow != null)
                                {
                                    var states = GetAllStates(workflow);
                                    var exist = states.Any(x => x.StateName == documentSerialized.WorkflowState);
                                    if (exist)
                                    {
                                        if (!IsTest)
                                        {
                                            document.WorkflowState = documentSerialized.WorkflowState;
                                            document.WorkflowStateDate = DateTime.Now.ToUniversalTime();
                                        }
                                    }
                                    else
                                    {
                                        IsValid = false;
                                        ImportMessages.Add(string.Format("No existe el estado ({0}) en el workflow ({1}).",
                                                                          documentSerialized.WorkflowState, workflow.Name.ToString()));
                                        WarningMessages.Add(string.Format("No existe el estado ({0}) en el workflow ({1}).",
                                                                          documentSerialized.WorkflowState, workflow.Name.ToString()));
                                    }
                                }
                                else
                                {
                                    IsValid = false;
                                    ImportMessages.Add("El documento no tiene workflow.");
                                    WarningMessages.Add("El documento no tiene workflow.");
                                }
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(documentSerialized.Class))
                        {
                            Class clase;
                            try
                            {
                                clase = documentService.GetClass(Guid.Parse(documentSerialized.Class));
                            }
                            catch (Exception)
                            {

                                clase = documentService.GetClass(documentSerialized.Class);
                            }

                            if (clase == null)
                            {
                                IsValid = false;
                                ImportMessages.Add(string.Format("No existe la clase {0}.", documentSerialized.Class));
                                WarningMessages.Add(string.Format("No existe la clase {0}.", documentSerialized.Class));
                            }
                            else
                            {
                                if (!IsTest)
                                    document.Class = clase;
                            }
                        }
                        else
                        {
                            if (!IsTest)
                                document.Class = null;
                        }

                        if (IsValid)
                        {
                            if (!string.IsNullOrEmpty(documentSerialized.OfficialDate))
                            {
                                DateTime valOfficalDate;
                                if (DateTime.TryParse(documentSerialized.OfficialDate, out valOfficalDate))
                                {
                                    if (!string.IsNullOrEmpty(documentSerialized.OfficialDate))
                                    {
                                        document.OfficialDate = valOfficalDate.ToUniversalTime();
                                    }
                                    else
                                    {
                                        document.OfficialDate = DateTime.Now.ToUniversalTime();
                                    }


                                }
                            }
                        }

                        //Antes de guardar, comprobamos si se va a cambiar el código
                        if (IsValid && !isNew && !IsTest && overwrite && !document.Code.Equals(documentSerialized.NewCode) && !string.IsNullOrEmpty(documentSerialized.NewCode))
                        {
                            var documentWithCode = DocumentService.GetDocument(documentSerialized.NewCode);
                            if (documentWithCode == null)
                            {
                                document.Code = documentSerialized.NewCode;
                            }
                            else
                            {
                                ImportMessages.Add(string.Format("{0}: Ya existe un documento con código {1}.", document.Code, documentSerialized.NewCode));
                                WarningMessages.Add(string.Format("{0}: Ya existe un documento con código {1}.", document.Code, documentSerialized.NewCode));
                                IsValid = false;
                            }
                        }

                        // Finalmente actualizamos el documento en BD
                        if (IsValid)
                        {
                            documentsCount++;

                            if (!IsTest)
                            {
                                if (MainFilePathIsADirectory)
                                {
                                    // Guardamos el documento para después crear tantas copias como ficheros haya en al ruta
                                    DocumentsToClone.Add(document, documentSerialized.MainFile);
                                }
                                else
                                {
                                    var messagecreateHolder = string.Empty;
                                    bool crearHolder = false;
                                    //Se revisa si se va a incluir dentro del holder de un expediente y si se puede hacer

                                    var casefolder = document.Parent as CaseFolder;
                                    if (!string.IsNullOrEmpty(documentSerialized.CaseFolderElementCode) && casefolder != null && casefolder.CaseFolderHolders != null)
                                    {
                                        var cfe = documentService.GetCaseFolderElement(documentSerialized.CaseFolderElementCode);

                                        if (cfe != null && cfe.DocumentType.Equals(document.EntityType))
                                        {
                                            // Obtengo los huecos libres que quedan
                                            var caseFolderHolder = DocumentService.FindAllCaseFoldeHolders().FirstOrDefault(x => x.CaseFolder.Code == document.Folder.Code && x.CaseFolderElement.Code == documentSerialized.CaseFolderElementCode);


                                            //Validamos si el entityType del xml es diferente del casefolderType
                                            if (document.Folder.EntityType.Id != cfe.CaseFolderType.Id)
                                            {
                                                ImportMessages.Add(string.Format("No se asignó al holder {0} debido a que su tipo ({1}) no coincide con el del Folder ({2}).", documentSerialized.CaseFolderElementCode, cfe.CaseFolderType.Code, document.Folder.EntityType.Code));
                                                WarningMessages.Add(string.Format("No se asignó al holder {0} debido a que su tipo ({1}) no coincide con el del Folder ({2}).", documentSerialized.CaseFolderElementCode, cfe.CaseFolderType.Code, document.Folder.EntityType.Code));
                                            }
                                            else
                                            {
                                                //Si no se ha asignado ningún documento a este holder:
                                                if (caseFolderHolder == null)
                                                {
                                                    crearHolder = true;
                                                }
                                                else
                                                {
                                                    var cfh = casefolder.CaseFolderHolders.Where(x => x.CaseFolderElement.Code.Equals(documentSerialized.CaseFolderElementCode));

                                                    //Si el documento no hace parte de los holders del expediente, se actualiza
                                                    if (!cfh.Any(x => x.Document.Code.Equals(documentSerialized.Code)))
                                                    {
                                                        //Si no se ha completado la cardinalidad de este hueco
                                                        if (cfe.Cardinality == 0 || cfe.Cardinality != cfh.Count())
                                                        {
                                                            crearHolder = true;
                                                        }
                                                        else
                                                        {
                                                            //Cuando están todos en null es porque el expediente no permite holders
                                                            if (cfh.Any(x => x.Document != null))
                                                            {
                                                                //Si overwrite entonces se asigna el holder reemplazando al que tiene el documento más viejo. Ojo ese documento no se elimina, solo se desvincula del hueco
                                                                if (overwrite)
                                                                {
                                                                    crearHolder = true;
                                                                    messagecreateHolder = "overwrite";
                                                                }
                                                                else
                                                                {
                                                                    messagecreateHolder = string.Format("No se asignó al holder {0} debido a que está completa su cardinalidad", documentSerialized.CaseFolderElementCode);
                                                                }
                                                            }
                                                            else
                                                            {
                                                                messagecreateHolder = string.Format("No se asignó al holder {0} debido a que el expediente no lo permite.", documentSerialized.CaseFolderElementCode);
                                                            }
                                                        }
                                                    }
                                                }
                                                if (crearHolder)
                                                {
                                                    DocumentService.SaveDocument(document, rebuildPermissions, true);
                                                    if (messagecreateHolder.Equals("overwrite"))
                                                    {
                                                        DocumentService.AssignDocumentToHolder(document.Folder as CaseFolder, document, documentSerialized.CaseFolderElementCode, true);
                                                    }
                                                    else
                                                    {
                                                        DocumentService.AssignDocumentToHolder(document.Folder as CaseFolder, document, documentSerialized.CaseFolderElementCode, false);
                                                    }
                                                }
                                                else
                                                {
                                                    if (isNew)
                                                    {
                                                        ImportMessages.Add(string.Format("No se creó el documento debido a que la cardinalidad del holder {0} está completa", documentSerialized.CaseFolderElementCode));
                                                        WarningMessages.Add(string.Format("No se creó el documento debido a que la cardinalidad del holder {0} está completa", documentSerialized.CaseFolderElementCode));
                                                    }
                                                    else
                                                    {
                                                        if (!messagecreateHolder.Equals("")) WarningMessages.Add(messagecreateHolder);
                                                        DocumentService.SaveDocument(document, rebuildPermissions, true);
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (cfe != null)
                                            {
                                                ImportMessages.Add(string.Format("No se asignó al holder {0} debido a que su tipo ({1}) no coincide con el del documento ({2}).", documentSerialized.CaseFolderElementCode, cfe.DocumentType.Code, document.EntityType.Code));
                                                WarningMessages.Add(string.Format("No se asignó al holder {0} debido a que su tipo ({1}) no coincide con el del documento ({2}).", documentSerialized.CaseFolderElementCode, cfe.DocumentType.Code, document.EntityType.Code));
                                            }
                                            else
                                            {
                                                ImportMessages.Add(string.Format("No se asignó al holder {0} debido a que su tipo No Existe.", documentSerialized.CaseFolderElementCode));
                                                WarningMessages.Add(string.Format("No se asignó al holder {0} debido a que su tipo No Existe.", documentSerialized.CaseFolderElementCode));
                                            }

                                        }
                                    }
                                    else
                                    {
                                        if (!string.IsNullOrEmpty(documentSerialized.CaseFolderElementCode) && casefolder == null)
                                        {
                                            ImportMessages.Add(string.Format("El Folder con Codigo {0} No es un CaseFolder", documentSerialized.Folder));
                                            WarningMessages.Add(string.Format("El Folder con Codigo {0} No es un CaseFolder", documentSerialized.Folder));
                                        }
                                        else
                                        {
                                            if (document.MainFile != null)
                                            {
                                                bool status = VerificMainFile(document);
                                                if (status)
                                                {
                                                    DocumentService.SaveDocument(document, rebuildPermissions, true);
                                                }
                                                else
                                                {
                                                    ImportMessages.Add(string.Format("El Fichero Presenta errores"));
                                                    WarningMessages.Add(string.Format("El Fichero Presenta errores"));
                                                }
                                            }
                                            else
                                            {
                                                DocumentService.SaveDocument(document, rebuildPermissions, true);
                                                if (!string.IsNullOrEmpty(documentSerialized.OfficialDate))
                                                {
                                                    DateTime valOfficalDate;
                                                    if (DateTime.TryParse(documentSerialized.OfficialDate, out valOfficalDate))
                                                    {
                                                        if (!string.IsNullOrEmpty(documentSerialized.OfficialDate))
                                                        {
                                                            document.OfficialDate = valOfficalDate.ToUniversalTime();
                                                        }
                                                        else
                                                        {
                                                            document.OfficialDate = DateTime.Now.ToUniversalTime();
                                                        }

                                                        DocumentService.SaveDocument(document, rebuildPermissions, true);
                                                    }
                                                }
                                            }
                                        }

                                    }

                                    //Si el documento es nuevo, solo después de haberlo guardado se asigna un estado inicial y se puede convertir a record                                                             
                                    if (isNew)
                                    {
                                        if (!document.Id.Equals(Guid.Empty))
                                        {
                                            // WorkflowState: Si es vacio o resetworkflow entonces se asigna un estado inicial
                                            if (string.IsNullOrEmpty(documentSerialized.WorkflowState) || documentSerialized.WorkflowState.Equals("[ResetWorkflow]"))
                                            {
                                                var initialStates = WorkflowService.GetAllPossibleInitialStates(document);

                                                if (initialStates != null && initialStates.Any())
                                                {
                                                    document.WorkflowState = initialStates[0].StateName;
                                                    document.WorkflowStateDate = DateTime.Now;
                                                    var userService = ServiceLocator.Current.GetInstance<IUserService>();
                                                    try
                                                    {
                                                        var context = new WorkflowContextBase()
                                                        {
                                                            Content = document,
                                                            User = new UserPrincipal(userService.GetUser(document.Author)),
                                                            Comments = new CultureString("es-ES", "Nuevo documento desde importaciones")
                                                        };

                                                        WorkflowService.OnCreateItemWithWorkflow(document, context);
                                                    }
                                                    catch (Exception)
                                                    {
                                                        //Código para capturar excepción
                                                    }
                                                }
                                            }

                                        }
                                        //validamos la fecha de alta que se envia por el xml
                                        if (!string.IsNullOrEmpty(documentSerialized.DateCreated))
                                        {
                                            DateTime valDate;
                                            if (DateTime.TryParse(documentSerialized.DateCreated, out valDate))
                                                document.DateCreated = !string.IsNullOrEmpty(documentSerialized.DateCreated)
                                                                           ? valDate.ToUniversalTime()
                                                                           : DateTime.Now.ToUniversalTime();
                                        }
                                        if (IsValid)
                                        {
                                            if (!string.IsNullOrEmpty(documentSerialized.ExternalCaseFolderCodeForReference))
                                            {
                                                if (documentSerialized.ExternalCaseFolderCodeForReference.ToLower() == "[null]")
                                                {
                                                    documentSerialized.ExternalCaseFolderCodeForReference = string.Empty;
                                                }
                                                else
                                                {
                                                    bool validation = true;
                                                    List<CaseFolder> listCaseFolderFound = new List<CaseFolder>();
                                                    var caseFolder = documentSerialized.ExternalCaseFolderCodeForReference.Split(',');

                                                    foreach (var item in caseFolder)
                                                    {
                                                        var listCaseFolder = documentService.GetCaseFolder(item);
                                                        if (listCaseFolder != null)
                                                        {
                                                            listCaseFolderFound.Add(listCaseFolder);
                                                        }
                                                    }
                                                    if (listCaseFolderFound.Count > 0)
                                                    {
                                                        validation = MultipleReferences(listCaseFolderFound, document.Code);

                                                        if (!validation)
                                                        {
                                                            IsValid = false;
                                                            ImportMessages.Add("No se pudo establecer referencias del documento");
                                                            WarningMessages.Add("No se pudo establecer referencias del documento");
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (documentSerialized.WorkflowState != null && documentSerialized.WorkflowState.Equals("[ResetWorkflow]"))
                                        {
                                            DocumentService.ResetWorkflow(document, document.Id);
                                        }
                                        //IsRecord
                                        //Se vuelve record o se anula, según lo que indique la columna IsRecord.
                                        if (!string.IsNullOrWhiteSpace(documentSerialized.IsRecord))
                                        {
                                            (IsValid,ImportMessages)=UpdateIsRecord(documentSerialized, document,IsTest,IsValid,ImportMessages);
                                        }
                                    }

                                    //Documentos a relacionar
                                    if (!string.IsNullOrEmpty(documentSerialized.RelationsCode))
                                    {
                                        document = RelateDocToDocuments(document, documentSerialized.RelationsCode);
                                    }

                                    // AnnexFile: Cada vez que lea la ruta, crea un nuevo anexo
                                    if (!string.IsNullOrEmpty(documentSerialized.AnnexFile))
                                    {
                                        // Asociamos el archivo al documento
                                        (IsValid,ImportMessages)=SaveSecondAnnexFileAdvancedImport(document, documentSerialized.AnnexFile, documentSerialized.AnnexAutor, documentSerialized.AnnexDescription, documentSerialized.AnnexDateCreated, documentSerialized.Author,IsValid,IsTest,ImportMessages);
                                    }

                                }


                                //leemos infoFields
                                ImportMessages.Add(this.SendMessageWithMoreInfo("Leyendo InfoFields", batchsize, init, importTotal, importCount, IsTest, false ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));
                                var info = documentSerialized.InfoFields!=null ? documentSerialized.InfoFields : null;
                                if (info!=null)
                                {
                                    foreach (var infofield in info)
                                    {
                                        body = body.Replace('{' + infofield.Key + '}', infofield.Value);
                                    }
                                }
                                
                                body = body.Replace("{_", "{");
                                if (documentSerialized.Metadata!=null)
                                {
                                    foreach (var Metadata in documentSerialized.Metadata)
                                    {
                                        body = body.Replace('{' + Metadata.Key + '}', Metadata.Value);
                                    }
                                }
                                if (documentSerialized.Actions!=null)
                                {
                                    foreach (var action in documentSerialized.Actions)
                                    {
                                        body = body.Replace('{' + action.Key + '}', action.Value);
                                    }
                                }
                                
                                var doc = documentSerialized.clone();
                                foreach (var basic in doc)
                                {
                                    body = body.Replace('{' + basic.Key + '}', basic.Value);
                                }

                                body = Regex.Replace(body, "{.*?}", "");
                                Guid.TryParse(idTempTemplate, out Guid idTemp);
                                File temp = ContentService.GetFile(idTemp);
                                try
                                {
                                    if (temp == null)
                                    {
                                        var resul = TemplateService.GetTemplate(idTemp);
                                        if (resul != null)
                                        {
                                            temp = resul.TemplateFiles.FirstOrDefault();
                                            ImportMessages.Add(this.SendMessageWithMoreInfo("Creando anexo por plantilla ", batchsize, init, importTotal, importCount, IsTest, false ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));
                                            documentService.RecordToDocument(document);
                                            document = DocumentService.CreateFileToTemplate(document, temp, "AdvancedImport", temp.Name, "primario", false, resul.Code, body);

                                        }
                                    }
                                    else
                                    {
                                        ImportMessages.Add(this.SendMessageWithMoreInfo("Creando anexo por plantilla ", batchsize, init, importTotal, importCount, IsTest, false ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));

                                        documentService.RecordToDocument(document);
                                        document = DocumentService.CreateFileToTemplate(document, temp, "AdvancedImport", temp.Name, "primario", true, "", body);
                                    }
                                }
                                catch (Exception e)
                                {
                                    ImportMessages.Add(e.Message);
                                }
                                

                                //se convierte a pdfa
                                if (document.MainFile != null)
                                {
                                    var pdfa = actions.FirstOrDefault(x => x.Key.ToLower() == "converttopdfa");
                                    if (pdfa.Value != null && pdfa.Value == "1")
                                    {

                                        ImportMessages.Add(this.SendMessageWithMoreInfo("Se convierte a PDFA ", batchsize, init, importTotal, importCount, IsTest, false ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));
                                        var a = ConvertToPDFA(document);
                                    }
                                }

                                //ejecutar transicion del documento creado
                                var resultTransDirect = ApplyTransitionDirect(document, documentSerialized);
                                if (!string.IsNullOrEmpty(resultTransDirect))
                                {
                                    ImportMessages.Add(resultTransDirect);
                                    WarningMessages.Add(resultTransDirect);
                                }
                                var resultTrans = ApplyTransition(document, documentSerialized);
                                if (!string.IsNullOrEmpty(resultTrans))
                                {
                                    ImportMessages.Add(resultTransDirect);
                                    WarningMessages.Add(resultTrans);
                                }

                                if (isNew)
                                {
                                    //IsRecord: Solo se puede convertir a record, no anular record, verificando que tenga un anexo principal. 
                                    //Para esto, si la columna IsRecord viene vacia se hace caso a lo que diga el tipo documental, sino lo que diga la columna
                                    if (!string.IsNullOrWhiteSpace(documentSerialized.IsRecord))
                                    {
                                        if (documentSerialized.IsRecord.Equals("true") || documentSerialized.IsRecord.Equals("1"))
                                            (IsValid,ImportMessages)=UpdateIsRecord(documentSerialized, document,IsTest,IsValid,ImportMessages);
                                    }
                                    else
                                    {
                                        if (((DocumentType)document.EntityType).Record)
                                        {
                                            if (document.MainFile != null)
                                                DocumentService.DocumentToRecord(document);
                                            else
                                            {
                                                IsValid = false;
                                                ImportMessages.Add("El documento debe tener un anexo principal asignado para poder ser convertido a record");
                                                WarningMessages.Add("El documento debe tener un anexo principal asignado para poder ser convertido a record");
                                            }
                                        }
                                    }
                                }
                                lastId = document.Id.ToString();
                                LastImportId = importId.Value;
                            }
                            else
                            {
                                try
                                {
                                    var user = UserService.GetUser(documentSerialized.Author);
                                    if (!string.IsNullOrEmpty(documentSerialized.Author) && user == null)
                                    {
                                        ImportMessages.Add(string.Format("El Author con Codigo {0} No Existe", documentSerialized.Author));
                                        WarningMessages.Add(string.Format("El Author con Codigo {0} No Existe", documentSerialized.Author));
                                    }
                                    var documentType = DocumentService.GetDocumentType(documentSerialized.DocumentType);
                                    if (!string.IsNullOrEmpty(documentSerialized.DocumentType) && documentType == null)
                                    {
                                        ImportMessages.Add(string.Format("El tipo documental con Codigo {0} No Existe", documentSerialized.DocumentType));
                                        WarningMessages.Add(string.Format("El tipo documental con Codigo {0} No Existe", documentSerialized.DocumentType));
                                    }
                                    var folder = DocumentService.GetFolder(documentSerialized.Folder);
                                    if (!string.IsNullOrEmpty(documentSerialized.Folder) && folder == null)
                                    {
                                        ImportMessages.Add(string.Format("El tipo documental con Codigo {0} No Existe", documentSerialized.DocumentType));
                                        WarningMessages.Add(string.Format("El folder con Codigo {0} No Existe", documentSerialized.Folder));
                                    }
                                    if (!string.IsNullOrEmpty(documentSerialized.CaseFolderElementCode))
                                    {
                                        var cfe = documentService.GetCaseFolderElement(documentSerialized.CaseFolderElementCode);
                                        if (!string.IsNullOrEmpty(documentSerialized.CaseFolderElementCode) && folder.EntityDiscriminator != "casefolder")
                                        {
                                            ImportMessages.Add(string.Format("El tipo documental con Codigo {0} No Existe", documentSerialized.DocumentType));
                                            WarningMessages.Add(string.Format("El Folder con Codigo {0} No es un CaseFolder", documentSerialized.Folder));
                                        }
                                        if (cfe != null)
                                        {
                                            if (folder.EntityType.Id != cfe.CaseFolderType.Id)
                                            {
                                                ImportMessages.Add(string.Format("El tipo documental con Codigo {0} No Existe", documentSerialized.DocumentType));
                                                WarningMessages.Add(string.Format("Error al validar el holder {0} debido a que su tipo ({1}) no coincide con el del Folder ({2}).", documentSerialized.CaseFolderElementCode, cfe.CaseFolderType.Code, folder.EntityType.Code));
                                            }

                                        }
                                        else
                                        {
                                            ImportMessages.Add(string.Format("El tipo documental con Codigo {0} No Existe", documentSerialized.DocumentType));
                                            WarningMessages.Add(string.Format("No se asignó al holder {0} debido a que su tipo No Existe.", documentSerialized.CaseFolderElementCode));
                                        }
                                    }
                                }
                                catch (Exception e )
                                {
                                    ImportMessages.Add(e.Message);
                                    WarningMessages.Add(e.Message);
                                }
                                

                            }
                        }


                        if (totalWarningMessages != WarningMessages.Count)
                        {
                            ImportMessages.Add(this.SendMessageWithMoreInfo("Error = Documento " + document.Code + ". " + WarningMessages.LastOrDefault(), batchsize, init, importTotal, importCount, IsTest, false ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));
                            this.logger.Error("(" + importCount + "/" + importTotal + ") Documento " + document.Code + ". " + WarningMessages.LastOrDefault());
                        }
                    
                    }
                    catch (Exception e)
                    {
                        ImportMessages.Add($"\nMessage ---\n{e.Message}" +
                            $"\nHelpLink ---\n{e.HelpLink}" +
                            $"\nSource ---\n{e.Source}" +
                            $"\nStackTrace ---\n{e.StackTrace}" +
                            $"\nTargetSite ---\n{e.TargetSite}");
                    }
                }
                final = (importTotal <= _fin || _fin == 0);
            }
            else
            {
                final = true;
                ImportMessages.Add(this.SendMessageWithMoreInfo("Error = " + WarningMessages.LastOrDefault(), batchsize, init, importTotal, importCount, IsTest, false ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));
                this.logger.Error(WarningMessages.LastOrDefault());
            }

            if (DocumentsToClone.Count > 0)
            {
                documentsCount += CloneDocuments();
                DocumentsToClone.Clear();
            }

            timer.Stop();

            var totalTime = GetTotalTime(timer.ElapsedMilliseconds);

            if (!IsTest)
            {
                WarningMessages.Add(string.Format("Se han {0} un total de {1} documentos ({2}).", overwrite ? "importado/actualizado" : "importado", documentsCount, totalTime));
            }
            else
            {
                WarningMessages.Add(string.Format("Fin de la validación ({2}). Se habrían {0} un total de {1} documentos", overwrite ? "importado/actualizado" : "importado", documentsCount, totalTime));
            }


            ImportMessages.Add(this.SendMessageWithMoreInfo("Tiempo total: (" + totalTime + ")", batchsize, init, importTotal, importCount, IsTest, true ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));
            this.logger.Info("Tiempo total: (" + totalTime + ")", true);

            var result = new AdvancedImportResult
            {
                Summary = Summary,
                WarningMessages = WarningMessages,
                ImportMessages = ImportMessages,
                IsValid = true,
                final = final,
                LastId = lastId,
                LastImportId=LastImportId
            };
            importCount = 0;
            return result;
        }
        private File CreateAndSaveFile(string pathPdf, string docCode, string nameFile)
        {
            var fileInfo = new FileInfo(pathPdf);
            var name = Path.GetFileName(fileInfo.Name);
            var index = name.IndexOf("_", StringComparison.Ordinal);
            var file = new File
            {
                Code = docCode + "_" + DateTime.Now.Ticks,
                Size = fileInfo.Length,
                MimeType = "application/pdf",
                Name = name.Substring(index + 1, name.Length - index - 1),
                Path = nameFile + ".pdf",
                DateCreated = DateTime.Now.ToUniversalTime(),
                DateModified = DateTime.Now.ToUniversalTime(),
                Description = "Convertido a PDF/A/1b desde anexo principal con fecha " + DateTime.Now.ToLocalTime()
            };

            var stream = RepositoryService.GetRepository(FileRepository.TempRepository).GetContent(pathPdf);
            RepositoryService.GetRepository(DocumentModule.DocumentRepository).SaveContent(stream, file);
            stream.Close();
            return file;
        }
        private void SetDocumentFormatField(Document document)
        {
            var originalFormat = document.FieldValues.SingleOrDefault(x => x.Field.Code == DocumentCaptureMetadata.OriginalFormat);
            Field field;
            if (originalFormat == null)
            {
                try
                {
                    field = CustomFieldService.FindAllFields().FirstOrDefault(
                                        x => x.Code == DocumentCaptureMetadata.OriginalFormat);
                }
                catch (Exception)
                {
                    return;
                }

                if (field != null)
                {
                    document.FieldValues.Add(new FieldValue { Field = field, Value = document.MainFile.MimeType });
                }
            }
            else
            {
                originalFormat.Value = document.MainFile.MimeType;
            }
        }
        private void MoveAnnex(File file, Document doc)
        {
            doc.AddChildren(doc.MainFile);

            file.Parent = doc;
            doc.MainFile = file;

            SetDocumentFormatField(doc);
        }
        private string ConvertToPDFA(Document doc)
        {
            var path = string.Format("{0}\\{1}", RepositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath, doc.MainFile.Path);
            if (!System.IO.File.Exists(path))
            {
                return  string.Format("Fichero no encontrado");
            }
            var ext = Path.GetExtension(doc.MainFile.Path);

            var nameWithoutExt = string.Format("{0}_{1}", Guid.NewGuid(), doc.MainFile.Name.Contains(ext) ? doc.MainFile.Name.Replace(ext, "") : doc.MainFile.Name);
            switch (doc.MainFile.MimeType)
            {
                case "application/vnd.openxmlformats-officedocument.wordprocessingml.document":
                    //Mimetype de Docx
                    //Create a new document with PDF/A standard.
                    Syncfusion.Pdf.PdfDocument docxWord = new Syncfusion.Pdf.PdfDocument(PdfConformanceLevel.Pdf_A1B);

                    Stream readFileDocx = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                    WordDocument wordDocx = new WordDocument(readFileDocx);
                    DocToPDFConverter converter = new DocToPDFConverter();
                    //Convert word document into PDF document
                    docxWord = converter.ConvertToPDF(wordDocx);

                    var pathPdfDocx = string.Format("{0}\\{1}.pdf", RepositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath, nameWithoutExt);
                    docxWord.Save(pathPdfDocx);
                    docxWord.Close();

                    var fileDocx = CreateAndSaveFile(pathPdfDocx, doc.Code, nameWithoutExt);
                    MoveAnnex(fileDocx, doc);
                    ContentService.SaveFile(fileDocx, true);
                    break;
                case "application/msword":
                    //Mimetype de Doc
                    //Create a new document with PDF/A standard.
                    Syncfusion.Pdf.PdfDocument docWord = new Syncfusion.Pdf.PdfDocument(PdfConformanceLevel.Pdf_A1B);

                    Stream readFile = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                    WordDocument wordDoc = new WordDocument(readFile);
                    DocToPDFConverter Converter = new DocToPDFConverter();
                    //Convert word document into PDF document
                    docWord = Converter.ConvertToPDF(wordDoc);

                    var pathPdfDoc = string.Format("{0}\\{1}.pdf", RepositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath, nameWithoutExt);
                    docWord.Save(pathPdfDoc);
                    docWord.Close();

                    var fileDoc = CreateAndSaveFile(pathPdfDoc, doc.Code, nameWithoutExt);
                    MoveAnnex(fileDoc, doc);
                    ContentService.SaveFile(fileDoc, true);
                    break;

                case "application/vnd.openxmlformats-officedocument.presentationml.presentation":
                    IPresentation presentation = Presentation.Open(path);
                    presentation.ChartToImageConverter = new ChartToImageConverter();
                    Syncfusion.Pdf.PdfDocument PDFdocument = new Syncfusion.Pdf.PdfDocument(PdfConformanceLevel.Pdf_A1B);
                    PDFdocument = PresentationToPdfConverter.Convert(presentation);

                    var pathPdfPpt = string.Format("{0}\\{1}.pdf", RepositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath, nameWithoutExt);
                    PDFdocument.Save(pathPdfPpt);
                    PDFdocument.Close();

                    var filePpt = CreateAndSaveFile(pathPdfPpt, doc.Code, nameWithoutExt);

                   
                    MoveAnnex(filePpt, doc);
                    ContentService.SaveFile(filePpt, true);
                    break;

                case "application/pdf":
                    //Create a new document with PDF/A standard.
                    var lpdf = new PdfLoadedDocument(path);
                    //Comprobar si ya es PDFA
                    var conformance = lpdf.Conformance.ToString();
                    if (!conformance.IsNullOrEmpty() && conformance.ToLower() != "none")
                    {
                        if (conformance.Length >= 5)
                        {
                            var subConformance = conformance.Substring(0, 5).ToLower();
                            if (subConformance == "pdf_a")
                            {
                                break;
                            }
                        }
                    }

                    Syncfusion.Pdf.PdfDocument pdfA = new Syncfusion.Pdf.PdfDocument(PdfConformanceLevel.Pdf_A1B);

                    pdfA.Append(lpdf);

                    if (lpdf.Form != null)
                    {
                        foreach (PdfField field in lpdf.Form.Fields)
                        {
                            var sign = field as PdfLoadedSignatureField;
                            if (sign != null)
                            {
                                pdfA.Form.Fields.Clear();
                            }
                        }
                    }

                    var pathPdf = string.Format("{0}\\{1}.pdf", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath, nameWithoutExt);
                    pdfA.Save(pathPdf);
                    pdfA.Close();

                    var filepdf = CreateAndSaveFile(pathPdf, doc.Code, nameWithoutExt);

                    MoveAnnex(filepdf, doc);
                    ContentService.SaveFile(filepdf, true);
                    break;

                case "image/jpg":
                case "image/jpeg":
                case "image/png":

                    Syncfusion.Pdf.PdfDocument pdf = new Syncfusion.Pdf.PdfDocument(PdfConformanceLevel.Pdf_A1B);
                    PdfSection section = pdf.Sections.Add();
                    Syncfusion.Pdf.PdfPage page = section.Pages.Add();
                    PdfGraphics g = page.Graphics;

                    Syncfusion.Pdf.Graphics.PdfImage _image = new PdfBitmap(path);
                    g.DrawImage(_image, 0, 0);

                    var pathPdfPng = string.Format("{0}\\{1}.pdf", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath, nameWithoutExt);
                    pdf.Save(pathPdfPng);
                    pdf.Close();

                    var file = CreateAndSaveFile(pathPdfPng, doc.Code, nameWithoutExt);

                    MoveAnnex(file, doc);
                    ContentService.SaveFile(file, true);
                    break;
                case "image/tiff":
                case "image/x-tiff":
                    Syncfusion.Pdf.PdfDocument docTif = new Syncfusion.Pdf.PdfDocument(PdfConformanceLevel.Pdf_A1B);

                    PdfBitmap tiffImage = new PdfBitmap(path);

                    int frameCount = tiffImage.FrameCount;

                    for (int i = 0; i < frameCount; i++)
                    {
                        PdfSection sectionTif = docTif.Sections.Add();
                        Syncfusion.Pdf.PdfPage pageTif = sectionTif.Pages.Add();
                        PdfGraphics gTif = pageTif.Graphics;
                        sectionTif.PageSettings.Margins.All = 0;
                        tiffImage.ActiveFrame = i;
                        gTif.DrawImage(tiffImage, 0, 0, pageTif.Graphics.ClientSize.Width, pageTif.Graphics.ClientSize.Height);
                    }

                    var pathPdfTif = string.Format("{0}\\{1}.pdf", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath, nameWithoutExt);
                    docTif.Save(pathPdfTif);
                    docTif.Close();
                    var fileTif = CreateAndSaveFile(pathPdfTif, doc.Code, nameWithoutExt);
                    MoveAnnex(fileTif, doc);
                    ContentService.SaveFile(fileTif, true);
                    break;
                default:
                    return string.Format("el formato ({0}) no esta permitido.", doc.MainFile.MimeType);
            }
            return "ok";
        }
        private string ApplyTransition(Document doc,XmlDocumentSerializer docSer)
        {
            if (!string.IsNullOrEmpty(docSer.ApplyTransitions))
            {
                var transiciones = WorkflowService.GetWorkflowTransitions(HttpContext.Current.User, doc, null);
                foreach (var transitionInfo in transiciones)
                {
                    var exprRegular = new Regex(@"^" + docSer.ApplyTransitions + "$").IsMatch(transitionInfo.TransitionName);
                    if (exprRegular && !transitionInfo.GuardFails)
                    {
                        var contextWf = new WorkflowContextBase(doc.WorkflowState, transitionInfo.TransitionName, HttpContext.Current.User);
                        try
                        {
                            WorkflowResult executeWorkflow = workflowService.ExecuteWorkflow(doc, contextWf);
                            if (executeWorkflow.IsSuccess)
                            {
                                return string.Empty;
                            }
                            else
                            {
                                return executeWorkflow.Message;
                            }
                        }
                        catch (Exception ex)
                        {
                            return ex.Message;
                        }
                    }
                }  
            }
            
            return string.Empty;
        }
        private string ApplyTransitionDirect(Document doc, XmlDocumentSerializer docSer)
        {
            IPrincipal user = new UserPrincipal(UserService.GetUser("partner"));
            if (!string.IsNullOrEmpty(docSer.ApplyTransitionsDirect))
            {
                try
                {
                    var result = WorkflowService.ExecuteGoForwardOrBacKToState(doc, docSer.ApplyTransitionsDirect, user);
                    if (result.IsSuccess)
                    {
                        return string.Empty;
                    }
                    else
                    {
                        return result.Message;
                    }
                }
                catch (Exception ex)
                {
                    return ex.Message;
                }
                    
            }
            return string.Empty;
        }
        private int CloneDocuments()
        {
            var numDocuments = 0;
            foreach (var doc in DocumentsToClone)
            {
                var path = Path.Combine(TempFilesPath, doc.Value);

                if (Directory.Exists(path))
                {
                    foreach (var filePath in Directory.GetFileSystemEntries(path))
                    {
                        var document = doc.Key.Clone() as Document;

                        if (document == null) continue;

                        foreach (var fieldValue in doc.Key.FieldValues)
                        {
                            var newFieldValue = (FieldValue)fieldValue.Clone();

                            CustomFieldService.SaveFieldValue(newFieldValue);

                            document.FieldValues.Add(newFieldValue);
                        }

                        // generamos un código nuevo
                        document.Code = DocumentService.GenerateDocumentCode(document.EntityType, document.Folder, document.Mode, !IsTest, document.Class);

                        // mainfile
                        var c_fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);

                        var c_fileName = Path.GetFileName(filePath);

                        var file = new File
                        {
                            DateCreated = DateTime.Now,
                            DateModified = DateTime.Now,
                            Description = string.Empty,
                            Name = c_fileName,
                            Size = c_fileStream.Length,
                            RepositoryName = DocumentModule.DocumentRepository,
                            MimeType = MimeHelper.MimeType(c_fileName),
                            Code = string.Format("{0}_{1}", ImportCode, document.Code),
                            Path = string.Format("{0}_{1}", Guid.NewGuid(), c_fileName)
                        };


                        document.MainFile = ContentService.SaveFile(file);
                        document.AddChildren(document.MainFile);

                        // Lo almacenamos en el directorio definitivo
                        RepositoryService.GetRepository(DocumentModule.DocumentRepository).SaveContent(c_fileStream, file);

                        var folder = document.Folder;

                        if (folder != null)
                        {
                            //Añadimos el documento a la jerarquia de contenidos.
                            folder.AddChildren(document);
                        }
                        
                        DocumentService.SaveDocument(document, true);
                        numDocuments++;
                    }
                }
            }

            // Restamos 1 ya que el primero ya se había contado
            numDocuments -= 1;

            return numDocuments;
        }

        private void SetDocumentMetadata(XmlDocumentSerializer documentSerialized, Document document)
        {
            if (documentSerialized.Metadata != null)
            {
                foreach (var metadata in documentSerialized.Metadata)
                {
                    var fieldValue = document.GetFieldValue(metadata.Key);
                    var currentMetadata = metadata;

                    var field = fieldValue == null ? GetField(currentMetadata.Key) : fieldValue.Field;

                    if (field == null)
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("No existe ningún campo de metadatos con código {0}", metadata.Key));
                    }
                    else
                    {
                        var metadataValue = metadata.Value;

                        if (field.Type.Equals("Folder") || field.Type.Equals("Organization"))
                        {
                            metadataValue = field.FormatValue(null,metadata.Value);
                        }

                        var validationMessage = field.ValidateValue(metadataValue, document);

                        if (!string.IsNullOrEmpty(validationMessage))
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Error de validación para el campo {0} del documento {1}: {2}", field.Code, documentSerialized.Code, validationMessage));
                        }
                        else
                        {
                            // Añado o actualizo el valor del metadato
                            if (!IsTest)
                            {
                                document.SetFieldValue(field, metadataValue);
                            }
                        }
                    }
                }
            }
        }

        private Tuple<Document,bool,List<string>> GetNewDocumentValidated(XmlDocumentSerializer documentSerialized, bool IsValid, bool IsTest,List<string> message, string TempImportPath="")
        {
            var document = documentSerialized.GetDocument();
            document.EntityType = !string.IsNullOrEmpty(documentSerialized.DocumentType) ? GetDocumentType(documentSerialized.DocumentType): null;

            if (!IsTest)
            {
                if (!string.IsNullOrEmpty(documentSerialized.TrdVersion))
                {
                    var versionTrd = TrdVersionService.GetTrdVersion(documentSerialized.TrdVersion);
                    if (versionTrd != null)
                    {
                        document.TrdVersionId = versionTrd.Id;
                        
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(documentSerialized.TrdVersion)) {
                    var versionTrd = TrdVersionService.GetTrdVersion(documentSerialized.TrdVersion);
                    if (versionTrd == null)
                    {
                        IsValid = false;
                        message.Add(string.Format("No existe una trd con version: {0}.", documentSerialized.TrdVersion));
                    }
                }
                if (!string.IsNullOrEmpty(documentSerialized.TrdEntityType))
                {

                    var trdEntity = GetDocumentType(documentSerialized.TrdEntityType);
                    if (trdEntity == null)
                    {
                        message.Add(string.Format("No se existe trdEntityType: {0}.", documentSerialized.TrdEntityType));

                    }
                }

            }
            if (document.EntityType == null)
            {
                IsValid = false;
                message.Add(string.Format("No existe el tipo de documento {0}.", documentSerialized.DocumentType));
            }
            else
            {
                if (document.EntityType.IsLocked)
                {
                    IsValid = false;
                    message.Add(string.Format("No se puede dar de alta documentos en el tipo documental bloqueado {0}.", document.EntityType.Name.ToString()));
                }

                if(IsValid)
                {
                    // MainFile
                    if (!string.IsNullOrEmpty(documentSerialized.MainFile))
                    {
                        if (IsTest)
                        {
                            bool allow = true;
                            var mainFile = document.MainFile;

                            if (mainFile != null)
                            {
                                foreach (var item in document.FileAnnexes)
                                {
                                    if (item.Name.ToLower() == mainFile.Name.ToLower())
                                    {
                                        allow = false;
                                    }
                                }
                                if (allow)
                                {
                                    document.AddChildren(mainFile);
                                }
                            }

                            var file = SaveMainFile(documentSerialized.MainFile, documentSerialized.Author);
                            if (file != null)
                            {
                                document.MainFile = null;
                                document.MainFile = file;
                            }

                        }
                        else
                        {
                            bool allow = true;
                            var mainFile = document.MainFile;

                            if (mainFile != null)
                            {
                                foreach (var item in document.FileAnnexes)
                                {
                                    if (item.Name.ToLower() == mainFile.Name.ToLower())
                                    {
                                        allow = false;
                                    }
                                }
                                if (allow)
                                {
                                    document.AddChildren(mainFile);
                                }
                            }

                            var file = SaveMainFile(documentSerialized.MainFile, documentSerialized.Author);
                            if (file != null)
                            {
                                document.MainFile = null;
                                document.MainFile = file;
                            }

                        }
                    }
                }
            }

            // Autor: lo obtenemos del txt del directorio de importación
            if (!IsTest)
            {
                try
                {
                    var authorFile = Path.Combine(TempImportPath, ImportCode + ".txt");
                    if (System.IO.File.Exists(authorFile))
                    {
                        using (var reader = new StreamReader(authorFile))
                        {
                            document.Author = reader.ReadToEnd().TrimEnd('\r').Trim('\n');
                        }
                    }
                    else
                    {
                        // Si no existe se trata de una imoprtación desde web buscamos el autor en el xml si no 
                        //existe un author usamos el logeado en el sitio al momento de la importacion
                        if (!string.IsNullOrEmpty(documentSerialized.Author))
                        {
                            var author = UserService.GetUser(documentSerialized.Author);
                            if (author != null)
                            {
                                document.Author = author.Name;
                            }
                            else
                            {
                                if (HttpContext.Current != null)
                                {
                                    document.Author = HttpContext.Current.User.Identity.Name;
                                }
                            }
                        }
                        else
                        {
                            if (HttpContext.Current != null)
                            {
                                document.Author = HttpContext.Current.User.Identity.Name;
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    ImportMessages.Add(e.Message);
                    WarningMessages.Add(e.Message);
                }
                
            }

            (IsValid,message)=CommonOperations(documentSerialized, document, true,IsValid,IsTest,message);
            // Folder
            (_,IsValid,message)=ValidateAndSetFolder(documentSerialized, document,IsTest,IsValid,message);

            // Modo de alta
            try
            {
                document.Mode = (DocumentRegistryMode)Enum.Parse(typeof(DocumentRegistryMode), documentSerialized.Mode);
            }
            catch (Exception)
            {
                document.Mode = DocumentRegistryMode.Normal;
            }

            //añadimos version al documento

            document.VersionSerieId = Guid.NewGuid();
            document.VersionLabel = documentSerialized.VersionCode != null ? documentSerialized.VersionCode : "1.0";
            document.VersionDetail = "Original document";
            document.IsActiveVersion = true;

            // Si el tipo y la carpeta son válidos, obtenemos el código
            if (IsValid && !IsTest)
            {
                if (ContentService.GetContentByCode(documentSerialized.Code) != null || string.IsNullOrEmpty(documentSerialized.Code))
                {
                    document.Code = DocumentService.GenerateDocumentCode(document.EntityType, document.Folder, document.Mode, !IsTest , document.Class);
                }
            }

           

            
            return new Tuple<Document,bool,List<string>>( document,IsValid,message);
        }

        private Document RelateDocToDocuments(Document doc, string documentcodes)
        {
            //validando parametro
            var listCode = new List<string>();

            if (documentcodes.IsNullOrEmpty()) return doc;//error

            if (documentcodes.Contains(','))
            {
                listCode.AddRange(documentcodes.Split(','));
            }
            else
            {
                listCode.Add(documentcodes);
            }

            var documents = new List<Document>();

            foreach (var code in listCode)
            {
                var document = documentService.GetDocument(code);
                if (document != null) documents.Add(document);
            }

            if (documents.Count > 0)
            {
                foreach (var docRel in documents)
                {

                    // Si la relación doc-docRel ya existía no la duplico
                    if (ContentService.FindAllContentRelations(doc).Count(x => Equals(x.Target, docRel)) == 0)
                    {
                        var relation = new ContentRelation { Target = docRel, Source = doc };
                        ContentService.SaveContentRelation(relation);
                    }
                }
                //Se actualiza el documento indicando que tiene relaciones
                if (!doc.HasRelations)
                {
                    doc.HasRelations = true;
                }
                return doc;// ok
            }
            else
            {
                return doc;
            }
        }
        public File SaveMainFile(string path, string author)
        {
            string fullPath = string.Empty;
            var dataPath = ConfigurationManager.AppSettings["AnnexMainFile"];

            if (!string.IsNullOrEmpty(dataPath))
            {
                fullPath = Path.Combine(dataPath, path);
            }
            else
            {
                fullPath = Path.Combine(TempFilesPath, path);
            }
            var datafullPath = Path.Combine(FilesPath, path);
            var isInData = false;
            //ruta de directorio a usar
            var dirReally = "";
            if (Directory.Exists(fullPath))
            {
                dirReally = fullPath;
            }
            else
            {
                if (Directory.Exists(datafullPath))
                {
                    dirReally = datafullPath;
                }
            }
            
            if (!string.IsNullOrEmpty(dirReally))
            {
                foreach (var ext in DocumentSettings.Current.SupportedDocumentExtensions)
                {
                    foreach (var fileWin in Directory.GetFiles(dirReally).OrderBy(f => f))
                    {
                        if (!fileWin.EndsWith(ext)) continue;
                        if (IsTest) continue;
                        FileStream fileStream = new FileStream(fileWin, FileMode.Open, FileAccess.Read);
                        var fileName = Path.GetFileName(fileWin);

                        var file = new File
                        {
                                DateCreated = DateTime.Now,
                                DateModified = DateTime.Now,
                                Description = string.Empty,
                                Name = fileName,
                                Size = fileStream.Length,
                                RepositoryName = DocumentModule.DocumentRepository,
                                MimeType = MimeHelper.MimeType(fileName),
                                Code = string.Format("{0}_{1}", ImportCode, DateTime.Now.Ticks),
                                Path = string.Format("{0}_{1}", Guid.NewGuid(), fileName),
                                Language = CultureInfo.CurrentCulture.IetfLanguageTag,
                                AuthorName = !string.IsNullOrEmpty(author) ? author : HttpContext.Current.User.Identity.Name

                        };

                        var savedFile = ContentService.SaveFile(file);

                        // Lo almacenamos en el directorio definitivo
                        RepositoryService.GetRepository(DocumentModule.DocumentRepository).SaveContent(fileStream, file);
                        fileStream.Close();
                        return savedFile;
                    }
                }
                
            }

            
            if (!System.IO.File.Exists(fullPath))
            {
                if (!System.IO.File.Exists(datafullPath))
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("No se encuentra el fichero en la ruta especificada: ({0})", path));
                    return null;
                }
                isInData = true;
            }

            if (!IsTest)
            {
                FileStream fileStream = null;
                if (!isInData)
                    fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
                var fileName = Path.GetFileName(path);

                var file = new File
                {
                    DateCreated = DateTime.Now,
                    DateModified = DateTime.Now,
                    Description = string.Empty,
                    Name = fileName,
                    Size = isInData ? new FileInfo(datafullPath).Length : fileStream.Length,
                    RepositoryName = DocumentModule.DocumentRepository,
                    MimeType = MimeHelper.MimeType(fileName),
                    Code = string.Format("{0}_{1}", ImportCode, DateTime.Now.Ticks),
                    Path = isInData ? path : string.Format("{0}_{1}", Guid.NewGuid(), fileName),
                    Language = CultureInfo.CurrentCulture.IetfLanguageTag,
                    AuthorName = !string.IsNullOrEmpty(author) ? author : HttpContext.Current.User.Identity.Name
                };

                var savedFile = ContentService.SaveFile(file);

                if (!isInData)
                {
                    // Lo almacenamos en el directorio definitivo
                    RepositoryService.GetRepository(DocumentModule.DocumentRepository).SaveContent(fileStream, file);
                    fileStream.Close();
                }

                return savedFile;
            }
            return null;
        }

        /// <summary>
        /// Guarda el fichero secundario recuperándolo de la ruta especificada dentro de Data
        /// </summary>
        /// <returns>File guardado</returns>
        /// 
        
        public void SaveSecondAnnexFile(Document doc, string path, string autor, string description, string dateCreated, string MainAuthor)
        {
            var datafullPath = Path.Combine(TempFilesPath, path);

            var dataPath = ConfigurationManager.AppSettings["UNCDataAnexosSec"];

            var fileDataFullPath = Path.Combine(dataPath, path);

            if (System.IO.File.Exists(datafullPath))
            {
                Document result = null;
                var fileName = Path.GetFileName(datafullPath);
                if (doc.MainFile != null)
                {
                    if (doc.MainFile.Name == fileName)
                    {
                        return;
                    }
                }
                if (doc.FileAnnexes != null)
                {
                    var annexFile = doc.FileAnnexes.Where(x => x.Name == fileName).ToList();

                    if (annexFile.Count <= 0)
                    {
                        result = AddFileAboutAnnexSecondary(doc, datafullPath, autor, description, dateCreated, MainAuthor);
                        if (result != null)
                        {
                            doc = result;
                        }
                    }
                }
                else
                {
                    result = AddFileAboutAnnexSecondary(doc, datafullPath, autor, description, dateCreated, MainAuthor);
                    if (result != null)
                    {
                        doc = result;
                    }
                }
                foreach (var files in doc.FileAnnexes)
                {
                    var getHash = ContentService.CalculateFileHash(files);
                    files.Hash = getHash;
                }
                return;
            }

            if (System.IO.File.Exists(fileDataFullPath))
            {
                Document result = null;
                var fileName = Path.GetFileName(fileDataFullPath);
                if (doc.MainFile != null)
                {
                    if (doc.MainFile.Name == fileName)
                    {
                        return;
                    }
                }
                if (doc.FileAnnexes != null)
                {
                    var annexFile = doc.FileAnnexes.Where(x => x.Name == fileName).ToList();

                    if (annexFile.Count <= 0)
                    {
                        result = AddFileAboutAnnexSecondary(doc, fileDataFullPath, autor, description, dateCreated, MainAuthor);
                        if (result != null)
                        {
                            doc = result;
                        }
                    }
                }
                else
                {
                    result = AddFileAboutAnnexSecondary(doc, fileDataFullPath, autor, description, dateCreated, MainAuthor);
                    if (result != null)
                    {
                        doc = result;
                    }
                }
                foreach (var files in doc.FileAnnexes)
                {
                    var getHash = ContentService.CalculateFileHash(files);
                    files.Hash = getHash;
                }
                return;
            }

            //ruta de directorio a usar
            var dirReally = "";
            if (Directory.Exists(fileDataFullPath))
            {
                dirReally = fileDataFullPath;
            }
            else
            {
                if (Directory.Exists(datafullPath))
                {
                    dirReally = datafullPath;
                }
            }

            if (!Directory.Exists(dirReally))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("No se encuentra la carpeta en la ruta especificada: ({0})", datafullPath));
                return;
            }

            if (!IsTest)
            {
                Document result;
                foreach (var fileWin in Directory.GetFiles(dirReally).OrderBy(f => f))
                {
                   
                    var fileName = Path.GetFileName(fileWin);
                    if (doc.MainFile != null)
                    {
                        if (doc.MainFile.Name == fileName)
                        {
                            continue;
                        }
                    }
                    if (doc.FileAnnexes != null)
                    {
                        var annexFile = doc.FileAnnexes.Where(x => x.Name == fileName).ToList();

                        if (annexFile.Count > 0)
                        {
                            continue;
                        }
                        else
                        {
                            result = AddFileAboutAnnexSecondary(doc, fileWin, autor, description, dateCreated, MainAuthor);
                            if (result != null)
                            {
                                doc = result;
                            }
                        }
                    }
                    else
                    {
                        result = AddFileAboutAnnexSecondary(doc, fileWin, autor, description, dateCreated, MainAuthor);
                        if (result != null)
                        {
                            doc = result;
                        }
                    }
                }
                foreach (var files in doc.FileAnnexes)
                {
                    var getHash = ContentService.CalculateFileHash(files);
                    files.Hash = getHash;
                }
            }
        }

        /// <summary>
        /// Guarda el fichero secundario recuperándolo de la ruta especificada dentro de Data para advancedimport
        /// </summary>
        /// <returns>File guardado</returns>
        public Tuple<bool,List<string>> SaveSecondAnnexFileAdvancedImport(Document doc, string path, string autor, string description, string dateCreated, string MainAuthor,bool IsValid,bool IsTest,List<string> message)
        {
            try
            {
                var dataPath = ConfigurationManager.AppSettings["UNCDataAnexosSec"];

                var datafullPath = Path.Combine(TempFilesPath, path);

                var fileDataFullPath = Path.Combine(dataPath, path);

                if (System.IO.File.Exists(datafullPath))
                {
                    var result = AddFileAboutAnnexSecondary(doc, datafullPath, autor, description, dateCreated, MainAuthor);
                    if (result != null)
                    {
                        doc = result;
                    }
                    return new Tuple<bool,List<string>>(IsValid,message);
                }

                if (System.IO.File.Exists(fileDataFullPath))
                {

                    var result = AddFileAboutAnnexSecondary(doc, fileDataFullPath, autor, description, dateCreated, MainAuthor);
                    if (result != null)
                    {
                        doc = result;
                    }
                    foreach (var files in doc.FileAnnexes)
                    {
                        var getHash = ContentService.CalculateFileHash(files);
                        files.Hash = getHash;
                    }
                    return new Tuple<bool, List<string>>(IsValid, message);
                }

                //ruta de directorio a usar
                var dirReally = "";
                if (Directory.Exists(fileDataFullPath))
                {
                    dirReally = fileDataFullPath;
                }
                else
                {
                    if (Directory.Exists(datafullPath))
                    {
                        dirReally = datafullPath;
                    }
                }

                if (!Directory.Exists(dirReally))
                {
                    IsValid = false;
                    message.Add(string.Format("No se encuentra la carpeta en la ruta especificada: ({0})", datafullPath));
                    return new Tuple<bool, List<string>>(IsValid, message);
                }

                if (!IsTest)
                {
                    Document result;
                    foreach (var fileWin in Directory.GetFiles(dirReally).OrderBy(f => f))
                    {
                        result = AddFileAboutAnnexSecondary(doc, fileWin, autor, description, dateCreated, MainAuthor);
                        if (result != null)
                        {
                            doc = result;
                        }

                    }
                    foreach (var files in doc.FileAnnexes)
                    {
                        var getHash = ContentService.CalculateFileHash(files);
                        files.Hash = getHash;
                    }
                }
                return new Tuple<bool, List<string>>(IsValid, message);
            }
            catch ( Exception e)
            {
                message.Add(e.Message);
                return new Tuple<bool, List<string>>(IsValid, message);
            }
            
        }

        /// <summary>
        /// toma un fichero y lo agrega como anexxo secundario, tiene en cuenta el formato del fichero segun los permitidos
        /// por abox en la parametrizacion
        /// </summary>
        /// <param name="doc">Documento al cual se agregara el anexo secundario </param>
        /// <param name="fileWin">ruta del archivo fisico</param>
        private Document AddFileAboutAnnexSecondary(Document doc,string fileWin, string author, string descriptionAnnex, string dateCreatedAnnex, string MainAuthorAnnex)
        {
            var as_fileName = Path.GetFileName(fileWin);
            if (!ValidationHelpers.IsSupportedExtension(as_fileName, DocumentSettings.Current.SupportedDocumentExtensions))
            {
                return null;
            }
            FileStream as_fileStream = new FileStream(fileWin, FileMode.Open, FileAccess.Read);


            var file = new File
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Description = string.Empty,
                Name = as_fileName,
                Size = as_fileStream.Length,
                RepositoryName = DocumentModule.DocumentRepository,
                MimeType = MimeHelper.MimeType(as_fileName),
                Code = string.Format("{0}_{1}", ImportCode, DateTime.Now.Ticks),
                Path = string.Format("{0}_{1}", Guid.NewGuid(), as_fileName),
                Language = CultureInfo.CurrentCulture.IetfLanguageTag
            };

            var as_savedFile = ContentService.SaveFile(file);


            // Lo almacenamos en el directorio definitivo
            RepositoryService.GetRepository(DocumentModule.DocumentRepository).SaveContent(as_fileStream, file);
            as_fileStream.Close();
            as_savedFile.AuthorName = string.IsNullOrEmpty(author) ? MainAuthorAnnex : author;
            as_savedFile.Description = descriptionAnnex == null ? "" : descriptionAnnex;
            as_savedFile.NumberOfPages = DocumentService.GetNumberOfPagesOfAnnex(as_savedFile);
            DateTime valDate;
            if (!string.IsNullOrEmpty(dateCreatedAnnex))
            {
                if (DateTime.TryParse(dateCreatedAnnex, out valDate))
                    as_savedFile.DateCreated = !string.IsNullOrEmpty(dateCreatedAnnex)
                                               ? valDate.ToUniversalTime()
                                               : DateTime.Now.ToUniversalTime();
               
            }
           
            doc.AddChildren(as_savedFile);
            return doc;
        }

        /// <summary>
        /// Validaciones comunes al alta y a la edición
        /// </summary>        
        private Tuple<bool,List<string>> CommonOperations(XmlDocumentSerializer documentSerialized, Document document, bool IsNew,bool IsValid,bool IsTest,List<string> message)
        {
            // Título
            if (string.IsNullOrEmpty(documentSerialized.Title))
            {
                if (IsNew)
                {
                    IsValid = false;
                    message.Add(string.Format("Es obligatorio indicar el título del documento."));
                }
            }
            else
            {
                if (!IsTest)
                {
                    if (document.Title == null)
                    {
                        document.Title = new CultureString(Thread.CurrentThread.CurrentUICulture.Name, documentSerialized.Title);
                    }
                    else
                    {
                        document.Title.AddValue(Thread.CurrentThread.CurrentUICulture.Name, documentSerialized.Title);
                    }
                }
            }            

            // Idioma
            if (string.IsNullOrEmpty(documentSerialized.Language))
            {
                if (IsNew)
                {
                    IsValid = false;
                    message.Add("Es obligatorio indicar el idioma de los documentos");
                }
            }
            else
            {
                if (documentSerialized.Language.IsValidCultureName())
                {
                    if (!IsTest)
                    {
                        document.Language = documentSerialized.Language;
                    }
                }
                else
                {
                    IsValid = false;
                    message.Add(string.Format("La cultura {0} no es una cultura reconocida", documentSerialized.Language));
                }
            }

            if (!IsTest)
            {
                // Descripción
                if (!string.IsNullOrEmpty(documentSerialized.Description))
                {
                    if (document.Description == null)
                    {
                        document.Description = new CultureString(
                            Thread.CurrentThread.CurrentUICulture.Name, documentSerialized.Description);
                    }
                    else
                    {
                        document.Description.AddValue(
                            Thread.CurrentThread.CurrentUICulture.Name, documentSerialized.Description);
                    }
                }

                document.DateModified = DateTime.Now.ToUniversalTime();
            }

            // Keywords
            SetDocumentKeywords(documentSerialized, document,IsTest);
            return new Tuple<bool,List<string>>(IsValid,message);
        }

        /// <summary>
        /// Valida que exista la carpeta, o en su defecto asigna la carpeta que corresponda
        /// Si se ha cambiado la carpeta padre, se indica que se ha de reconstruir la caché
        /// </summary>        
        private Tuple<bool,bool,List<string>> ValidateAndSetFolder(XmlDocumentSerializer documentSerialized, Document document,bool IsTest,bool IsValid,List<string> message)
        {
            var rebuildPermissions = false;

            //Si el código viene vacio entonces solo se asigna el defautl cuando aún no tiene ninguno asignado.
            if (string.IsNullOrEmpty(documentSerialized.Folder))
            {
                if (document.Folder == null)
                {
                    var folder = document.EntityType != null? ((DocumentType) document.EntityType).DefaultFolder: this.GetFolder(Folder.InboxCode);

                    if (!IsTest)
                    {
                        document.Folder = folder;
                    }
                }
            }
            else
            {
                var newFolder = this.GetFolder(documentSerialized.Folder);

                if (newFolder == null)
                {
                    IsValid = false;
                    message.Add(string.Format("No existe ninguna carpeta con código {0}.", documentSerialized.Folder));
                }
                else
                {
                    if (newFolder != document.Folder)
                    {
                        rebuildPermissions = true;
                        if (!IsTest)
                        {
                            if(document.Id != Guid.Empty)
                            {
                                var cfh = DocumentService.GetCaseFolderHolderByDocumentAndCaseFolderById(document.Id, document.Folder.Id);
                                if(cfh != null)
                                    DocumentService.DeleteCaseFolderHolder(cfh);

                            }
                            
                            document.Folder = newFolder;
                            //newFolder.AddChildren(document);
                        }
                    }
                }
            }

            if (document.Folder != null && document.Folder.IsClosed)
            {
                IsValid = false;
                message.Add(string.Format("No se puede dar de alta documentos en la carpeta cerrada {0}.", document.Folder.Name));
            }

            return new Tuple<bool,bool,List<string>>(rebuildPermissions, IsValid,message);
        }

        /// <summary>
        /// Busca la carpeta en la caché, si no está la busca en BD
        /// </summary>
        private Folder GetFolder(string code)
        {
            if (FoldersCache == null)
            {
                FoldersCache = new Dictionary<string, Folder>();
            }

            if (FoldersCache.ContainsKey(code))
            {
                return FoldersCache[code];
            }

            var folder = DocumentService.GetFolder(code);

            if (folder != null)
            {
                FoldersCache.Add(code, folder);
            }

            return folder;
        }

        /// <summary>
        /// Busca el documento en la caché, si no está la busca en BD
        /// </summary>
        private Document GetDocument(string code)
        {
            // ES MUY RARO QUE EN UNA EXPORTACIÓN SE REPITAN LOS DOCUMENTOS POR ESO ES MEJOR NO CACHEARLO
            return DocumentService.ExistDocument(code) ? DocumentService.GetDocument(code) : null;
        }

        /// <summary>
        /// Busca el tipo documental en la caché, si no está la busca en BD
        /// </summary>
        private DocumentType GetDocumentType(string code)
        {
            if (DocumentsTypesCache == null)
            {
                DocumentsTypesCache = new Dictionary<string, DocumentType>();
            }

            if (DocumentsTypesCache.ContainsKey(code))
            {
                return DocumentsTypesCache[code];
            }

            var documentType = DocumentService.GetDocumentType(code);

            if (documentType != null)
            {
                DocumentsTypesCache.Add(code, documentType);
            }

            return documentType;
        }

        /// <summary>
        /// Busca el metadato en la caché, si no está la busca en BD
        /// </summary>
        private Field GetField(string code)
        {
            if (FieldCache == null)
            {
                FieldCache = new Dictionary<string, Field>();
            }

            if (FieldCache.ContainsKey(code))
            {
                return FieldCache[code];
            }

            var field = CustomFieldService.GetField(code);

            if (field != null)
            {
                FieldCache.Add(code, field);
            }

            return field;
        }

        /// <summary>
        /// Busca el workflow en la caché, si no está la busca en BD
        /// </summary>
        private Workflow GetWorkflow(Guid guid)
        {
            if (WorkflowCache == null)
            {
                WorkflowCache = new Dictionary<Guid, Workflow>();
            }

            if (WorkflowCache.ContainsKey(guid))
            {
                return WorkflowCache[guid];
            }

            var workflow = WorkflowService.GetWorkflow(guid);

            if (workflow != null)
            {
                WorkflowCache.Add(guid, workflow);
            }

            return workflow;
        }

        /// <summary>
        /// Busca los estados posibles del workflow en la caché, si no está la busca en BD
        /// </summary>
        private IEnumerable<StateInfo> GetAllStates(Workflow workflow)
        {
            if (StatesCache == null)
            {
                StatesCache = new Dictionary<Workflow, IList<StateInfo>>();
            }

            if (StatesCache.ContainsKey(workflow))
            {
                return StatesCache[workflow];
            }

            var states = WorkflowService.GetAllStates(workflow);

            if (states != null)
            {
                StatesCache.Add(workflow, states);
            }

            return states;
        }

        private Tuple<bool,bool,List<string>> GetUpdatedDocumentValidated(XmlDocumentSerializer documentSerialized, Document document,bool IsValid,bool IsTest,List<string> message)
        {
            //documentType
            //Se cambia de primero el tipo documental, si así lo indica la importación, para que independientemente lo que el tipo diga, lo que prevalece es lo que diga la columna IsReport.
            if (!string.IsNullOrEmpty(documentSerialized.DocumentType) && document.EntityType.Code != documentSerialized.DocumentType)
            {
                var newDocumentType = GetDocumentType(documentSerialized.DocumentType);

                if (newDocumentType == null)
                {
                    IsValid = false;
                    message.Add(string.Format("No existe el tipo de documento {0}.", documentSerialized.DocumentType));
                }
                else
                {
                    if (!newDocumentType.IsLocked)
                    {
                        if (!IsTest)
                        {
                            var err = ChangeDocumentType(document, documentSerialized.DocumentType);
                            if (!err.Equals(""))
                            {
                                message.Add(string.Format("{0} (documento {1})", err, documentSerialized.Code));
                            }
                            else
                            {
                                message.Add(string.Format("Al cambiar el tipo documental se pueden perder metadatos si el nuevo tipo tiene otros esquemas asociados. {0}", documentSerialized.DocumentType));
                            }
                        }
                    }
                    else
                    {
                        IsValid = false;
                        message.Add(
                            string.Format(
                                "No se puede asignar un tipo documental bloqueado (documento {0})",
                                documentSerialized.Code));
                    }
                }
            }
            if (!IsTest)
            {
                if (!string.IsNullOrEmpty(documentSerialized.TrdVersion))
                {
                    var versionTrd = TrdVersionService.GetTrdVersion(documentSerialized.TrdVersion);
                    if (versionTrd != null)
                    {
                        document.TrdVersionId = versionTrd.Id;
                    }
                }
                if (!string.IsNullOrEmpty(documentSerialized.TrdEntityType))
                {

                    var trdEntity = customFieldService.GetEntityType(documentSerialized.TrdEntityType);
                    if (trdEntity != null) {
                        document.TrdEntityType = trdEntity.Id;
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(documentSerialized.TrdVersion))
                {
                    var versionTrd = TrdVersionService.GetTrdVersion(documentSerialized.TrdVersion);
                    if (versionTrd == null)
                    {
                        IsValid = false;
                        message.Add(string.Format("No existe una trd con version: {0}.", documentSerialized.TrdVersion));
                    }
                }
                if (!string.IsNullOrEmpty(documentSerialized.TrdEntityType))
                {

                    var trdEntity = GetDocumentType(documentSerialized.TrdEntityType);
                    if (trdEntity == null)
                    {
                        message.Add(string.Format("No se existe trdEntityType: {0}.", documentSerialized.TrdEntityType));

                    }
                }
            }

            // MainFile
            //Se asigna el anexo principal si el documento no es record o si le van a anular el record o si no tiene ningún archivo asignado
            if (!string.IsNullOrEmpty(documentSerialized.MainFile))
            {
                    if (IsTest)
                    {
                        bool allow = true;
                        var mainFile = document.MainFile;

                        if (mainFile != null)
                        {
                            foreach (var item in document.FileAnnexes)
                            {
                                if (item.Name.ToLower() == mainFile.Name.ToLower())
                                {
                                    allow = false;
                                }
                            }
                            if (allow)
                            {
                                document.AddChildren(mainFile);
                            }
                        }
                        var file = SaveMainFile(documentSerialized.MainFile, documentSerialized.Author);
                        if (file != null)
                        {

                            document.MainFile = null;
                            document.MainFile = file;
                        }
                    }
                    else
                    {
                        bool allow = true;
                        var mainFile = document.MainFile;

                        if (mainFile != null)
                        {
                            foreach (var item in document.FileAnnexes)
                            {
                                if (item.Name.ToLower() == mainFile.Name.ToLower())
                                {
                                    allow = false;
                                }
                            }
                            if (allow)
                            {
                                document.AddChildren(mainFile);
                            }
                        }
                        var file = SaveMainFile(documentSerialized.MainFile, documentSerialized.Author);
                        if (file != null)
                        {
                            document.MainFile = null;
                            document.MainFile = file;
                        }
                    }
            }

            (IsValid,message)=CommonOperations(documentSerialized, document, false,IsValid,IsTest,message);
            bool validatefolder;
            (validatefolder, IsValid,message) = ValidateAndSetFolder(documentSerialized, document, IsTest, IsValid,message);
            // folder
            return new Tuple<bool,bool,List<string>>(validatefolder, IsValid,message);
        }

        /// <summary>
        /// Establece las palabras clave si existen en el sistema
        /// </summary>
        private void SetDocumentKeywords(XmlDocumentSerializer documentSerialized, Document document,bool IsTest)
        {
            if (!IsTest)
            {
                document.Keywords.Clear();
            }

            if (string.IsNullOrEmpty(documentSerialized.KeyWords)) return;

            foreach (var keywordName in documentSerialized.KeyWords.TrimEnd(',').Trim().Split(','))
            {
                if (string.IsNullOrEmpty(keywordName)) continue;

                var keyword = DocumentService.GetKeyword(keywordName);

                if (keyword != null)
                {
                    if (!IsTest)
                    {
                        document.Keywords.Add(keyword);
                    }
                }
                else
                {
                    var key = new Keyword();
                    key.Word = new CultureString(CultureInfo.CurrentUICulture.Name, keywordName);
                    key.Code = key.Word.SingleString;
                    key.Name = key.Word.SingleString;
                    key.Definition = new CultureString(CultureInfo.CurrentUICulture.Name,"keyword creada desde el importador de documentos");
                    DocumentService.SaveKeyword(key);
                    document.Keywords.Add(key);
                }
            }
        }

        public string ChangeDocumentType(Document document, string documentTypeCode)
        {
            var allDocumentVersions = documentService.GetAllDocumentVersions(document.Code);
            var documentType = documentService.GetDocumentType(documentTypeCode);
            var result = new ChangeEntityTypeResult { IsSuccess = true };
            var errores = "";

            foreach (var doc in allDocumentVersions)
            {
                doc.EntityType = documentType;
                var oldDocumentTypeName = doc.EntityType.Name;
                var isAnotherWorkflow = documentType.AssociatedWorkflowId != doc.WorkflowId;

                if (DocumentSettings.Current.HasRecords)
                {
                    // Marcamos un documento como record si el tipo acepta records y el documento tiene anexo
                    if (documentType.Record && doc.MainFile != null)
                    {
                        documentService.DocumentToRecord(doc);
                    }

                    //Si el nuevo tipo no acepta records y el documento es un record, se tiene q convertir el record a documentos
                    if (!documentType.Record && doc.IsRecord)
                    {
                        documentService.RecordToDocument(doc);
                    }
                }

                var existState = WorkflowService.GetAllStates(documentType.AssociatedWorkflow).Any(x => x.StateName == doc.WorkflowState);

                // Si el workflow del nuevo tipo es diferente, ejecutamos acciones
                if (isAnotherWorkflow && !existState)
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
                        result.Message = string.Format( "{0} V. {1}: Ha habido un error al ejecutar alguna acción o guarda del worklfow al cambiar el tipo: {2}",
                                doc.Code, doc.VersionLabel, contextResult.Exception);

                        errores += result.Message + " - ";
                    }

                    if (contextResult.IsSuccess && !string.IsNullOrEmpty(contextResult.Message))
                    {
                        result.IsSuccess = true;
                        result.Message = contextResult.Message;
                    }
                }

                doc.DateModified = DateTime.Now.ToUniversalTime();
                documentService.SaveDocument(doc, false);

                if (result.IsSuccess)
                {
                    var userName = HttpContext.Current != null ? HttpContext.Current.User.Identity.Name: string.Empty;

                    if (isAnotherWorkflow)
                    {
                        // borramos logs del workflow
                        foreach (var log in workflowService.FindWorkflowLogs(document))
                        {
                            if (log.CurrentState != doc.WorkflowState)
                                workflowService.DeleteWorkflowLog(log);
                        }
                    }

                    // Guardamos manualmente el log de auditoría
                    var eventLog = new Core.Application.EventLog
                    {
                        Action = EventAction.Update,
                        Date = DateTime.Now.ToUniversalTime(),
                        Ip = System.Web.Hosting.HostingEnvironment.IsHosted && HttpContext.Current != null ? HttpContext.Current.Request.UserHostAddress: "127.0.0.1",
                        Target = doc.GetType().FullName,
                        TargetName = doc.Name,
                        TargetId = doc.Id,
                        Module = "document",
                        UserName = userName,
                        Description = string.Empty,
                        Parameters = new XmlData(string.Format("<data><item><name>DocumentType</name><type>Adapting.Document.Domain.DocumentType</type><value>{0}</value><oldValue>{1}</oldValue></item></data>",
                                    doc.EntityType.Name.SingleString, oldDocumentTypeName.SingleString))
                    };

                    documentService.SaveEventLog(eventLog);
                }
            }
            //Si el documento está en un hueco, sacarlo porque ahora los tipos no coincidirán.
            var cf = document.Parent as CaseFolder;
            if (cf != null)
            {
                var holder = DocumentService.GetCaseFolderHolderByDocumentAndCaseFolder(document, cf);
                if (holder != null && !holder.CaseFolderElement.DocumentType.Equals(document.EntityType))
                {
                    cf.CaseFolderHolders.Remove(holder);
                    documentService.SaveCaseFolder(cf, false);
                    documentService.DeleteCaseFolderHolder(holder);
                }
            }
            return errores;
        }

       private Tuple<bool,List<string>> UpdateIsRecord(XmlDocumentSerializer documentSerialized, Document document,bool IsTest,bool IsValid,List<string> message)
        {
            try
            {
                if (!IsTest)
                {
                    var isRecord = Boolean.Parse(documentSerialized.IsRecord);
                    if (document.IsRecord != isRecord)
                    {
                        if (isRecord)
                        {
                            if (document.MainFile != null)
                            {
                                DocumentService.DocumentToRecord(document);
                            }
                            else
                            {
                                IsValid = false;
                                message.Add("El documento debe tener un anexo principal asignado para poder ser convertido a record");
                            }
                        }
                        else
                        {
                            DocumentService.RecordToDocument(document);
                        }
                    }
                }
                            
            }
            catch (Exception)
            {
                if (!documentSerialized.IsRecord.Equals(document.IsRecord + ""))
                {
                    if (documentSerialized.IsRecord.Trim().Equals("1") && !document.IsRecord)
                    {
                        if (!IsTest)
                        {
                            if (document.MainFile != null)
                            {
                                DocumentService.DocumentToRecord(document);
                            }
                            else
                            {
                                IsValid = false;
                                message.Add("El documento debe tener un anexo principal asignado para poder ser convertido a record");
                            }
                        }
                    }
                    else
                    {
                        if (documentSerialized.IsRecord.Trim().Equals("0") && document.IsRecord)
                        {
                            if (!IsTest)
                            {
                                DocumentService.RecordToDocument(document);
                            }
                            else
                            {
                                IsValid = false;
                                message.Add(string.Format("El valor {0} del campo IsRecord, no tiene un formato Booleano.",documentSerialized.IsRecord));
                            }
                        }
                    }
                }
            }
            return new Tuple<bool,List<string>>(IsValid,message);
        }

        public string GetTotalTime(long miliseconds)
        {
            var seconds = TimeSpan.FromMilliseconds(miliseconds).TotalSeconds;
            var totalTime = string.Format("00:{0}", seconds.ToString("00"));
            if (seconds > 60)
            {
                var minutes = seconds / 60;

                seconds = seconds % 60;

                totalTime = string.Format("{0}:{1}", minutes.ToString("00"), seconds.ToString("00"));
            }
            return totalTime;
        }

        public void SetMessage(string message, bool total = false)
        {
            SendMessageWithMoreInfo(message, _batchSize, _init, importTotal, importCount, IsTest, total ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement);
        }

        private string SendMessageWithMoreInfo(string message, int batchSize, int initialElement, int elementsSize, int elementIndex, bool isTest, SerializerFormatMessage formatMessage)
        {
            var batchNumber = 0;
            // Se valida si se le esta entregando lotes para validar si el mensaje es uno a uno o por lotes entregados Ticket #27961.
            if (batchSize == 1)
            {
                batchNumber = (batchSize != 0) ? (initialElement / batchSize) : 0;
            }
            else
            {
                batchNumber = (batchSize != 0) ? ((initialElement == batchSize) ? (initialElement / batchSize) : (initialElement / batchSize) + 1) : 0;
            }
            var isLast = elementIndex == elementsSize;

            var htmlMessage = string.Empty;

            var date = DateTime.Now.ToLocalTime();

            switch (formatMessage)
            {
                case SerializerFormatMessage.MessageByElement:
                    htmlMessage = string.Format("{0:s} - ({1}/{2}) {3}", date, elementIndex, elementsSize, message);
                    break;
                case SerializerFormatMessage.MessageByBatch:
                    htmlMessage = string.Format("{0:s} - Lote #{1}: {2}", date, batchNumber, message);
                    break;
            }

            htmlMessage = "<p>" + htmlMessage + "</p>";
            ImportMessages.Add(htmlMessage);
            return htmlMessage;


        }

        public bool VerificMainFile(Document doc)
        {
            var path = Path.Combine(RepositoryService.GetRepository(doc.MainFile.RepositoryName).RootPath, doc.MainFile.Path);
            try
            {
                switch (doc.MainFile.MimeType)
                {
                    case "application/pdf":
                        var pdfReader = new PdfReader(path);

                        break;
                    case "application/vnd.openxmlformats-officedocument.wordprocessingml.document":
                        var word = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Open(path, false);
                        break;
                   
                    case "application/octet-stream":

                        break;
                    case "application/vnd.openxmlformats-officedocument.presentationml.presentation":
                        var ppt = DocumentFormat.OpenXml.Packaging.PresentationDocument.Open(path, false);

                        break;
                    default:

                        break;
                }
                return true;
            }
            catch(Exception e)
            {
                return false;
            }
        }

        public bool MultipleReferences(List<CaseFolder> caseFolders, string Code)
        {

            var CodeHolder = DocumentSettings.Current.CodeHolderForReferenceMultiple;
            var Doc = this.DocumentService.GetDocument(Code);
            string registroError = string.Empty;

            if (Doc != null)
            {
                if (DocumentService.IsGreaterThanLimit(caseFolders.Count()))
                {
                    return false;
                }

                foreach (var expt in caseFolders)
                {
                    Boolean success = false;
                    string errorMessage = string.Empty;
                    int count = 0;

                    if (expt is CaseFolder)
                    {

                        if(expt.IsClosed)
                        {
                            return true;
                        }

                        if (expt.CaseFolderHolders != null && expt.CaseFolderHolders.Count() != 0)
                        {
                            var docHolder = expt.CaseFolderHolders.FirstOrDefault(x => x.Document.Id == Doc.Id);

                            if (docHolder != null)
                            {
                                return true;

                            }
                        }
                        var CaseFolderElements = GetFolderElementByCaseFolderRegex(CodeHolder, expt);

                        foreach (var item in CaseFolderElements.OrderBy(x => x.Name))
                        {
                            if (success) break;

                            var holder = new CaseFolderHolder
                            {
                                Document = null,
                                CaseFolder = DocumentService.GetCaseFolder(expt.Id),
                                CaseFolderElement = item,
                                IsReference = false,
                                IsLabeled = false
                            };

                            string msg = ValidateReferenceCaseFolderHolder(expt, holder, Doc);


                            if (msg == string.Empty)
                            {
                                holder.Document = Doc;
                                holder.IsReference = true;

                                if (expt.CaseFolderHolders == null) expt.CaseFolderHolders = new List<CaseFolderHolder>();
                                expt.CaseFolderHolders.Add(holder);
                                expt.DateModified = DateTime.Now;
                                DocumentService.SaveCaseFolder(expt, false);

                                //Se registra en auditoria la accion de referenciar
                                AuditService.RegisterEntityAction(EventAction.Reference, HttpContext.Current.User, holder.Document, holder.Document.Id, string.Format("Referenciado en el expediente: {0} [{1}] - Documento esperado: {2} [{3}]", holder.CaseFolder.Name, holder.CaseFolder.Code, holder.CaseFolderElement.Name, holder.CaseFolderElement.Code));
                                success = true;
                                count++;
                            }
                            else
                            {
                                errorMessage = errorMessage + string.Format("{0} [{1}] : {2} <br>", expt.Name, expt.Code, msg);

                            }

                        }

                        if (CaseFolderElements.Count() == 0)
                        {
                            registroError = registroError + string.Format("No se encontro Holder que coincida con la expresión: {0}, en el expediente: {1} [{2}]  <br> ", CodeHolder.ToString(), expt.Name.ToString(), expt.Code.ToString());
                        }

                        if (count == 0)
                        {
                            registroError = registroError + errorMessage;
                        }
                    }
                }

                if (string.IsNullOrEmpty(registroError))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }

        }

        public List<CaseFolderElement> GetFolderElementByCaseFolderRegex(string codeHolder, CaseFolder expediente)
        {
            var list = new List<CaseFolderElement>();

            var caseFolderType = expediente.EntityType as CaseFolderType;
            var elements = caseFolderType.CaseFolderElements.ToList();

            foreach (var e in elements)
            {
                if (Regex.IsMatch(e.Code, codeHolder))
                {
                    list.Add(e);
                }
            }

            return list;
        }

        private string ValidateReferenceCaseFolderHolder(CaseFolder caseFolder, CaseFolderHolder holder, Document document)
        {
            if (holder == null)
            {
                return "No se ha indicado el hueco a validar";
            }

            if (document == null)
            {
                return "No se ha indicado el documento a validar";
            }

            if (caseFolder == null)
            {
                return "No se ha indicado el expediente";
            }

            PersistentUtil.Inicialize(holder.CaseFolderElement);

            PersistentUtil.Inicialize(document.EntityType);

            if (caseFolder.HasPendingPrerequisites(holder.CaseFolderElement))
            {
                return string.Format("No se puede adjuntar este documento hasta que no se adjunte el documento del hueco {0} ({1})", holder.CaseFolderElement.Prerequisite.Name, holder.CaseFolderElement.Prerequisite.Code);
            }

            if (holder.CaseFolderElement != null &&
                caseFolder.CaseFolderHolders != null &&
                holder.CaseFolderElement.Cardinality > 0 &&
                caseFolder.CaseFolderHolders.Count(x => x.CaseFolderElement.Id == holder.CaseFolderElement.Id) >=
                holder.CaseFolderElement.Cardinality)
            {
                return string.Format("Hueco completo: {0} [1]", holder.CaseFolderElement.Name, holder.CaseFolderElement.Code);
            }

            return string.Empty;
        }

        public void AuditForMetadata(StaticContent content, XmlMetadataSerializer metadata)
        {
            if(content.FieldValues == null || !content.FieldValues.Any())
                return;

            if (metadata == null || !metadata.Any())
                return;

            var fv = content.FieldValues.Where(x => metadata.Any(m => m.Key == x.Field.Code));
            foreach (var item in fv)
            {
                item.AuditWithReference(content, "Actualización de metadatos.");
            }
        }
    }
}
