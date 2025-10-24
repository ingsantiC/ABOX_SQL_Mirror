using System;


namespace Adapting.Document.Serializers
{
    using System.Diagnostics;
    using System.Globalization;
    using System.Text.RegularExpressions;
    using Common.Logging;
    using Common.NH;
    using Core.Membership;
    using Common.Serializers;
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
    using Domain.Compress;
    using Microsoft.Practices.ServiceLocation;
    using Services;
    using Common.Validation;
    using File = Core.Contents.File;

    [Importable(typeof(DocumentCompressed))]
    public class DocumentCompressedImportSerializer : HubImportSerializer, IImportSerializer
    {
        private ICompressService compressService;

        private ICompressService CompressService
        {
            get
            {
                return this.compressService ??
                    (this.compressService = ServiceLocator.Current.GetInstance<ICompressService>());
            }
        }

        private readonly ILogger logger;

        private IDocumentService documentService;

        private IDocumentService DocumentService
        {
            get
            {
                return this.documentService ??
                       (this.documentService = ServiceLocator.Current.GetInstance<IDocumentService>());
            }
        }

        private ICustomFieldService customFieldService;

        private ICustomFieldService CustomFieldService
        {
            get
            {
                return this.customFieldService ??
                       (this.customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>());
            }
        }

        private IContentService contentService;

        private IContentService ContentService
        {
            get
            {
                return this.contentService ??
                       (this.contentService = ServiceLocator.Current.GetInstance<IContentService>());
            }
        }

        private IWorkflowService workflowService;

        private IWorkflowService WorkflowService
        {
            get
            {
                return this.workflowService ??
                       (this.workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>());
            }
        }

        private IRepositoryService repositoryService;

        private IRepositoryService RepositoryService
        {
            get
            {
                return this.repositoryService ??
                       (this.repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>());
            }
        }

        private IUserService _userService;
        private IUserService UserService
        {
            get { return this._userService ?? (this._userService = ServiceLocator.Current.GetInstance<IUserService>()); }
        }

        private int _init = 0;

        private int _fin = 0;

        private int _batchSize = 0;


        /// <summary>
        /// Contiene los files a guadar cuando la importación haya sido validada
        /// </summary>
        private IList<File> FilesToImport { get; set; }

        private IList<string> WarningMessages { get; set; }

        private IList<string> Summary { get; set; }

        private IList<string> ImportMessages { get; set; }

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
        private IDictionary<DocumentCompressed, string> DocumentsToClone { get; set; }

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
        private IDictionary<string, FolderCompressed> FoldersCache { get; set; }

        private IDictionary<string, DocumentCompressed> DocumentsCache { get; set; }

        private IDictionary<string, DocumentTypeCompressed> DocumentsTypesCache { get; set; }

        private IDictionary<string, DocumentFieldCompressed> FieldCache { get; set; }

        private IDictionary<Workflow, IList<StateInfo>> StatesCache { get; set; }

        private string _htmlMessage = "";

        private bool _busy;

        private int importCount = 0;

        private int importTotal = 1;

        public DocumentCompressedImportSerializer()
        {
            WarningMessages = new List<string>();
            ImportMessages = new List<string>();
            Summary = new List<string>();
            FilesToImport = new List<File>();
            DocumentsToClone = new Dictionary<DocumentCompressed, string>();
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

        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int batchSize, bool updateClosed = false)
        {
            IsTest = false;
            ImportCode = importCode;

            _init = init;

            _fin = init + batchSize - 1;

            _batchSize = batchSize;

            return ImportDocuments(stream, overwrite);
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

            importCount = 0;

            _htmlMessage = "";

            var timer = Stopwatch.StartNew();

            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlDocumentsCompressSerializer));

            var reader = XmlReader.Create(stream);

            XmlDocumentsCompressSerializer documentsSerialized = null;
            try
            {
                documentsSerialized = serializer.Deserialize(reader) as XmlDocumentsCompressSerializer;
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
            importTotal = documentsSerialized == null ? 0 : documentsSerialized.Documents.Count == 0 ? 0 : documentsSerialized.Documents.Count;

            if (importTotal  >0)
            {

                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true);
                this.logger.Info("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...");

                 foreach (var documentSerialized in documentsSerialized.Documents)
                {
                    importCount++;

                    var dataSourceCompress = CompressService.GetDataSourceCompress();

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

                    var document = GetDocumentCompressed(documentSerialized.Code);
                    bool rebuildPermissions = false;

                    bool isNew = document == null;

                    if (isNew)
                    {
                        // El documento no existe, se trata de un alta de documento
                        document = GetNewDocumentCompressedValidated(documentSerialized);
                        rebuildPermissions = true;
                    }
                    else
                    {
                        // El documento ya existe, comprobamos si se ha indicado actualizar sus datos
                        if (overwrite)
                        {
                            // Actualización del documento
                            rebuildPermissions = GetUpdatedDocumentCompressedValidated(documentSerialized, document);
                        }
                        else
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Ya existe un documento(Inactivo) con código {0} en el sistema.",
                                                              documentSerialized.Code));
                        }
                    }

                    document.DataSourceCompress = dataSourceCompress;

                    //Antes de guardar, comprobamos si se va a cambiar el código
                    if (IsValid && !isNew && !IsTest && overwrite && !document.Code.Equals(documentSerialized.NewCode) && !string.IsNullOrEmpty(documentSerialized.NewCode))
                    {
                        var documentcompressedWithCode = CompressService.GetDocumentCompressed(documentSerialized.NewCode);
                        if (documentcompressedWithCode == null)
                        {
                            document.Code = documentSerialized.NewCode;
                        }
                        else
                        {
                            WarningMessages.Add(string.Format("{0}: Ya existe una serie documental con código {1}.", document.Code, documentSerialized.NewCode));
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
                                //Se revisa si se va a incluir dentro del holder de un expediente y si se puede hacer

                                var casefolder = DocumentService.GetFolder(document.FolderCompressed.Code) as CaseFolder;
                                if (!string.IsNullOrEmpty(documentSerialized.CaseFolderElementCode) && casefolder != null && casefolder.CaseFolderHolders != null)
                                {
                                    var cfe = documentService.GetCaseFolderElement(documentSerialized.CaseFolderElementCode);

                                    if (cfe != null)
                                    {
                                        document.HolderName = cfe.Name;
                                    }

                                    document.HolderCode = documentSerialized.CaseFolderElementCode;
                                }

                                //Si el documento es nuevo, solo después de haberlo guardado se asigna un estado inicial y se puede convertir a record                                                             
                                if (isNew)
                                {
                                    if (string.IsNullOrEmpty(documentSerialized.WorkflowState) || !documentSerialized.WorkflowState.Equals("[ResetWorkflow]"))
                                    {
                                        document.WorkflowState = documentSerialized.WorkflowState;
                                        document.WorkflowStateDate = DateTime.Now;
                                    }

                                    //validamos la fecha de alta que se envia por el xml
                                    if (!string.IsNullOrEmpty(documentSerialized.DateCreated))
                                    {
                                        DateTime valDate;
                                        if (DateTime.TryParse(documentSerialized.DateCreated, out valDate))
                                        {
                                            document.DateCreated = !string.IsNullOrEmpty(documentSerialized.DateCreated)
                                                                       ? valDate
                                                                       : DateTime.Now;
                                        }
                                    }

                                    document.DateModified = document.DateCreated;
                                    document.DateCompressed = DateTime.Now;

                                }
                                if (!string.IsNullOrEmpty(documentSerialized.LevelRisk))
                                {
                                    document.LevelRisk = documentSerialized.LevelRisk;
                                }
                                CompressService.SaveOrUpdateDocumentCompressed(document);

                                SetDocumentMetadata(documentSerialized, document);

                                // AnnexFile: Cada vez que lea la ruta, crea un nuevo anexo
                                if (!string.IsNullOrEmpty(documentSerialized.AnnexFile))
                                {
                                    // Asociamos el archivo al documento
                                    SaveSecondAnnexFile(document, documentSerialized.AnnexFile);
                                }

                            }
                            //ejecutar transicion del documento creado

                        }
                    }

                    if (totalWarningMessages != WarningMessages.Count)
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
                if (importTotal == 0)
                {
                    const string message = "Error = se han encontrado 0 documentos importados";
                    this.SetMessage(message );
                    this.logger.Error(message );
                }
                else
                {
                    this.SetMessage("Error = " + WarningMessages.LastOrDefault());
                    this.logger.Error(WarningMessages.LastOrDefault());
                }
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
                        var document = CloneDocument(doc.Key);

                        var documentType = DocumentService.GetDocumentType(document.DocumentTypeCompressed.Code);
                        var folder = DocumentService.GetFolder(document.FolderCompressed.Code);

                        if (document == null) continue;

                        foreach (var fieldValue in doc.Key.DocumentFieldValuesCompressed)
                        {
                            var newFieldValue = CloneFieldValue(fieldValue);

                            document.DocumentFieldValuesCompressed.Add(newFieldValue);
                        }

                        // generamos un código nuevo
                        document.Code = DocumentService.GenerateDocumentCode(documentType, folder, DocumentRegistryMode.Normal, !IsTest);

                        // mainfile
                        var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);

                        var fileName = Path.GetFileName(filePath);

                        var file = new File
                        {
                            DateCreated = DateTime.Now,
                            DateModified = DateTime.Now,
                            Description = string.Empty,
                            Name = fileName,
                            Size = fileStream.Length,
                            RepositoryName = DocumentModule.DocumentRepository,
                            MimeType = MimeHelper.MimeType(fileName),
                            Code = string.Format("{0}_{1}", ImportCode, document.Code),
                            Path = string.Format("{0}_{1}", Guid.NewGuid(), fileName)
                        };


                        document.DocumentFilePath = ContentService.SaveFile(file).Path;

                        // Lo almacenamos en el directorio definitivo
                        RepositoryService.GetRepository(DocumentModule.DocumentRepository).SaveContent(fileStream, file);


                        CompressService.SaveOrUpdateDocumentCompressed(document);
                        numDocuments++;
                    }
                }
            }

            // Restamos 1 ya que el primero ya se había contado
            numDocuments -= 1;

            return numDocuments;
        }

        private DocumentCompressed CloneDocument(DocumentCompressed document)
        {
            return new DocumentCompressed()
            {
                Name = document.Name,
                Author = document.Author,
                Description = document.Description,
                DateCreated = document.DateCreated,
                DateModified = document.DateModified,
                Code = document.Code,
                DocumentFilePath = document.DocumentFilePath,
                AnnexesFilePath = document.AnnexesFilePath,
                DocumentFieldValuesCompressed = document.DocumentFieldValuesCompressed,
                DocumentTypeCompressed = document.DocumentTypeCompressed,
                DataSourceCompress = document.DataSourceCompress,
                Mode = document.Mode,
                FolderCompressed = document.FolderCompressed,
                DateCompressed = document.DateCompressed
            };
        }

        private DocumentFieldValueCompressed CloneFieldValue(DocumentFieldValueCompressed fieldValue)
        {
            return new DocumentFieldValueCompressed()
            {
                DocumentCompressed = fieldValue.DocumentCompressed,
                FieldCompressed = fieldValue.FieldCompressed,
                RawValue = fieldValue.RawValue,
                Value = fieldValue.Value
            };
        }

        private DocumentCompressed GetNewDocumentCompressedValidated(XmlDocumentCompressSerializer documentSerialized)
        {
            DocumentCompressed documentCompressed = new DocumentCompressed();
            var document = documentSerialized.GetDocument();

            var documentTypeCompressed = !string.IsNullOrEmpty(documentSerialized.DocumentType) ? GetDocumentType(documentSerialized.DocumentType) : null;
            var documentType = documentTypeCompressed != null ? DocumentService.GetDocumentType(documentTypeCompressed.Code) : null;

            if (documentTypeCompressed == null)
            {
                IsValid = false;
                WarningMessages.Add(string.Format("No existe el tipo de documento {0}.", documentSerialized.DocumentType));
            }
            else
            {
                documentCompressed.DocumentTypeCompressed = documentTypeCompressed;

                if (documentType.IsLocked)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("No se puede dar de alta documentos en el tipo documental bloqueado {0}.", documentType.Name.ToString()));
                }

                if (IsValid)
                {
                    // MainFile
                    if (!string.IsNullOrEmpty(documentSerialized.MainFile))
                    {
                        if (IsTest)
                        {
                            SaveMainFile(documentSerialized.MainFile, documentSerialized.Author);
                        }
                        else
                        {
                            var file = SaveMainFile(documentSerialized.MainFile, documentSerialized.Author);
                            if (file != null)
                            {
                                documentCompressed.MimeType = file.MimeType;
                                documentCompressed.DocumentFilePath = file.Path;
                            }
                        }
                    }
                }
            }

            // Autor: lo obtenemos del txt del directorio de importación
            if (!IsTest)
            {
                var authorFile = Path.Combine(TempImportPath, ImportCode + ".txt");
                if (System.IO.File.Exists(authorFile))
                {
                    using (var reader = new StreamReader(authorFile))
                    {
                        documentCompressed.Author = reader.ReadToEnd().TrimEnd('\r').Trim('\n');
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
                            documentCompressed.Author = author.Name;
                        }
                        else
                        {
                            if (HttpContext.Current != null)
                            {
                                documentCompressed.Author = HttpContext.Current.User.Identity.Name;
                            }
                        }
                    }
                    else
                    {
                        if (HttpContext.Current != null)
                        {
                            documentCompressed.Author = HttpContext.Current.User.Identity.Name;
                        }
                    }
                }
            }

            CommonOperations(documentSerialized, documentCompressed, true);

            // Folder
            ValidateAndSetFolder(documentSerialized, documentCompressed);

            // Modo de alta
            if (documentSerialized.Mode != null)
            {
                documentCompressed.Mode = documentSerialized.Mode;
            }
            else
            {
                documentCompressed.Mode = document.Mode.ToString();
            }
            documentCompressed.Code = documentSerialized.Code;

            // Si el tipo y la carpeta son válidos, obtenemos el código
            if (IsValid)
            {
                if (CompressService.GetDocumentCompressed(documentSerialized.Code) != null || string.IsNullOrEmpty(documentSerialized.Code))
                {
                    documentCompressed.Code = DocumentService.GenerateDocumentCode(documentType, document.Folder, document.Mode, !IsTest);
                }
            }

            //validamos la fecha de alta que se envia por el xml
            if (!string.IsNullOrEmpty(documentSerialized.DateCreated))
            {
                DateTime valDate;
                if (DateTime.TryParse(documentSerialized.DateCreated, out valDate))
                {
                    document.DateCreated = !string.IsNullOrEmpty(documentSerialized.DateCreated)
                                               ? valDate
                                               : DateTime.Now;
                }

                documentCompressed.DateModified = document.DateCreated;
                documentCompressed.DateModified = documentCompressed.DateCreated;
            }

            documentCompressed.DateCompressed = DateTime.Now;

            return documentCompressed;
        }

        private File SaveMainFile(string path, string author)
        {
            return new DocumentImportSerializer().SaveMainFile(path, author);
        }

        /// <summary>
        /// Guarda el fichero secundario recuperándolo de la ruta especificada dentro de Data
        /// </summary>
        /// <returns>File guardado</returns>
        private void SaveSecondAnnexFile(DocumentCompressed docComp, string path)
        {

            var datafullPath = Path.Combine(TempFilesPath, path);

            var fileDataFullPath = Path.Combine(FilesPath, path);

            if (System.IO.File.Exists(datafullPath))
            {
                var result = AddFileAboutAnnexSecondary(docComp, datafullPath);
                if (result != null)
                {
                    docComp = result;
                }
                return;
            }

            if (System.IO.File.Exists(fileDataFullPath))
            {
                var result = AddFileAboutAnnexSecondary(docComp, fileDataFullPath);
                if (result != null)
                {
                    docComp = result;
                }
                return;
            }

            //ruta de directorio a usar
            var c_dirReally = "";
            if (Directory.Exists(fileDataFullPath))
            {
                c_dirReally = fileDataFullPath;
            }
            else
            {
                if (Directory.Exists(datafullPath))
                {
                    c_dirReally = datafullPath;
                }
            }

            if (!Directory.Exists(c_dirReally))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("No se encuentra la carpeta en la ruta especificada: ({0})", datafullPath));
                return;
            }

            if (!IsTest)
            {
                foreach (var fileWin in Directory.GetFiles(c_dirReally).OrderBy(f => f))
                {
                    var fileName = Path.GetFileName(fileWin);
                    var fileNameDoc = Path.GetFileName(docComp.DocumentFilePath);

                    if (fileNameDoc == fileName)
                    {
                        continue;
                    }
                    var result = AddFileAboutAnnexSecondary(docComp, fileWin);
                    if (result != null)
                    {
                        docComp = result;
                    }

                }
            }
        }

        /// <summary>
        /// toma un fichero y lo agrega como anexxo secundario, tiene en cuenta el formato del fichero segun los permitidos
        /// por abox en la parametrizacion
        /// </summary>
        /// <param name="doc">Documento al cual se agregara el anexo secundario </param>
        /// <param name="fileWin">ruta del archivo fisico</param>
        private DocumentCompressed AddFileAboutAnnexSecondary(DocumentCompressed doc, string fileWin)
        {
            var fileName = Path.GetFileName(fileWin);
            if (!ValidationHelpers.IsSupportedExtension(fileName, DocumentSettings.Current.SupportedDocumentExtensions))
            {
                return null;
            }
            FileStream fileStream = new FileStream(fileWin, FileMode.Open, FileAccess.Read);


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
                Language = CultureInfo.CurrentCulture.IetfLanguageTag
            };

            var savedFile = ContentService.SaveFile(file);


            // Lo almacenamos en el directorio definitivo
            RepositoryService.GetRepository(DocumentModule.DocumentRepository).SaveContent(fileStream, file);
            fileStream.Close();

            doc.AnnexesFilePath = string.IsNullOrEmpty(doc.AnnexesFilePath) ? file.Path : string.Format("{0}|{1}", doc.AnnexesFilePath, file.Path);
            return doc;
        }

        /// <summary>
        /// Validaciones comunes al alta y a la edición
        /// </summary>        
        private void CommonOperations(XmlDocumentCompressSerializer documentSerialized, DocumentCompressed document, bool IsNew)
        {
            // Título
            if (string.IsNullOrEmpty(documentSerialized.Title))
            {
                if (IsNew)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("Es obligatorio indicar el título del documento."));
                }
            }
            else
            {
                if (!IsTest)
                {
                    if (document.Name == null)
                    {
                        document.Name = documentSerialized.Title;
                    }
                }

                if (!IsTest)
                {
                    // Descripción
                    if (!string.IsNullOrEmpty(documentSerialized.Description))
                    {
                        document.Description = documentSerialized.Description;
                    }

                    document.DateModified = DateTime.Now;
                }
            }
        }

        /// <summary>
        /// Valida que exista la carpeta, o en su defecto asigna la carpeta que corresponda
        /// Si se ha cambiado la carpeta padre, se indica que se ha de reconstruir la caché
        /// </summary>        
        private bool ValidateAndSetFolder(XmlDocumentCompressSerializer documentSerialized, DocumentCompressed document)
        {
            var rebuildPermissions = false;

            //Si el código viene vacio entonces solo se asigna el defautl cuando aún no tiene ninguno asignado.
            if (string.IsNullOrEmpty(documentSerialized.Folder))
            {
                if (document.FolderCompressed == null)
                {
                    var documentTypeCompressed = document.DocumentTypeCompressed != null ? GetDocumentType(document.DocumentTypeCompressed.Code) : null;
                    var documentType = documentTypeCompressed != null ? DocumentService.GetDocumentType(documentTypeCompressed.Code) : null;

                    var folder = documentType != null ? documentType.DefaultFolder : DocumentService.GetFolder(Folder.InboxCode);

                    if (!IsTest)
                    {
                        document.FolderCompressed = CompressService.GetOrCompressFolder(folder);
                    }
                }
            }
            else
            {
                var newFolder = this.GetFolder(documentSerialized.Folder);

                if (newFolder == null)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("No existe ninguna carpeta con código {0}.", documentSerialized.Folder));
                }
                else
                {
                    var foldercode = document?.FolderCompressed?.Code;
                    foldercode = string.IsNullOrEmpty(foldercode) ? "" : foldercode;

                    if (newFolder != GetFolder(foldercode))
                    {
                        rebuildPermissions = true;
                        if (!IsTest)
                        {
                            document.FolderCompressed = newFolder;
                        }
                    }
                }
            }

            return rebuildPermissions;
        }

        /// <summary>
        /// Busca la carpeta en la caché, si no está la busca en BD
        /// </summary>
        private FolderCompressed GetFolder(string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                return null;
            }

            if (FoldersCache == null)
            {
                FoldersCache = new Dictionary<string, FolderCompressed>();
            }

            if (FoldersCache.ContainsKey(code))
            {
                return FoldersCache[code];
            }

            var folder = DocumentService.GetFolder(code);

            if (folder != null)
            {
                var folderCompressed = CompressService.GetOrCompressFolder(folder);
                FoldersCache.Add(code, folderCompressed);

                return folderCompressed;
            }

            return null;
        }

        private DocumentCompressed GetDocumentCompressed(string code)
        {
            return CompressService.GetDocumentCompressed(code);
        }

        /// <summary>
        /// Busca el tipo documental en la caché, si no está la busca en BD
        /// </summary>
        private DocumentTypeCompressed GetDocumentType(string code)
        {
            if (DocumentsTypesCache == null)
            {
                DocumentsTypesCache = new Dictionary<string, DocumentTypeCompressed>();
            }

            if (DocumentsTypesCache.ContainsKey(code))
            {
                return DocumentsTypesCache[code];
            }

            var documentType = DocumentService.GetDocumentType(code);

            if (documentType != null)
            {
                var documentTypeCompressed = CompressService.GetOrCompressDocumentType(documentType);
                DocumentsTypesCache.Add(code, documentTypeCompressed);

                return documentTypeCompressed;
            }

            return null;
        }

        /// <summary>
        /// Busca el metadato en la caché, si no está la busca en BD
        /// </summary>
        private DocumentFieldCompressed GetField(string code)
        {
            if (FieldCache == null)
            {
                FieldCache = new Dictionary<string, DocumentFieldCompressed>();
            }

            if (FieldCache.ContainsKey(code))
            {
                return FieldCache[code];
            }

            var field = CustomFieldService.GetField(code);

            if (field != null)
            {
                var fieldCompressed = CompressService.GetOrCompressField(field);
                FieldCache.Add(code, fieldCompressed);

                return fieldCompressed;
            }

            return null;
        }

        private bool GetUpdatedDocumentCompressedValidated(XmlDocumentCompressSerializer documentSerialized, DocumentCompressed document)
        {
            //documentType
            //Se cambia de primero el tipo documental, si así lo indica la importación, para que independientemente lo que el tipo diga, lo que prevalece es lo que diga la columna IsReport.
            if (!string.IsNullOrEmpty(documentSerialized.DocumentType) && document.DocumentTypeCompressed.Code != documentSerialized.DocumentType)
            {
                var newDocumentTypeCompressed = GetDocumentType(documentSerialized.DocumentType);
                var newDocumentType = newDocumentTypeCompressed != null ?
                    DocumentService.GetDocumentType(newDocumentTypeCompressed.Code) : null;

                if (newDocumentTypeCompressed == null)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("No existe el tipo de documento {0}.", documentSerialized.DocumentType));
                }
                else
                {
                    if (!newDocumentType.IsLocked)
                    {
                        if (!IsTest)
                        {
                            var err = ChangeDocumentCompressedType(document, documentSerialized.DocumentType);
                            if (!err.Equals(""))
                                WarningMessages.Add(string.Format("{0} (documento {1})", err, documentSerialized.Code));
                        }
                    }
                    else
                    {
                        IsValid = false;
                        WarningMessages.Add(
                            string.Format(
                                "No se puede asignar un tipo documental bloqueado (documento {0})",
                                documentSerialized.Code));
                    }
                }
            }

            // MainFile
            //Se asigna el anexo principal si el documento no es record o si le van a anular el record o si no tiene ningún archivo asignado
            if (!string.IsNullOrEmpty(documentSerialized.MainFile))
            {
                if ((!string.IsNullOrWhiteSpace(documentSerialized.IsRecord) && (documentSerialized.IsRecord.Equals("false") || documentSerialized.IsRecord.Equals("0"))))
                {
                    if (IsTest)
                    {
                        SaveMainFile(documentSerialized.MainFile, documentSerialized.Author);
                    }
                    else
                    {
                        var file = SaveMainFile(documentSerialized.MainFile,documentSerialized.Author);
                        if (file != null)
                        {
                            document.MimeType = file.MimeType;
                            document.DocumentFilePath = file.Path;
                        }
                    }
                }
            }

            CommonOperations(documentSerialized, document, false);

            // folder
            return ValidateAndSetFolder(documentSerialized, document);
        }
        public string ChangeDocumentCompressedType(DocumentCompressed document, string documentTypeCode)
        {
            var documentType = documentService.GetDocumentType(documentTypeCode);
            var documentTypeCompressed = CompressService.GetOrCompressDocumentType(documentType);

            document.DocumentTypeCompressed = documentTypeCompressed;
            document.DateModified = DateTime.Now;

            CompressService.SaveOrUpdateDocumentCompressed(document);

            return string.Empty;
        }

        private string GetTotalTime(long miliseconds)
        {
            return new DocumentImportSerializer().GetTotalTime(miliseconds);
        }

        private void SetMessage(string message, bool total = false)
        {
            SendMessageWithMoreInfo(message, _batchSize, _init, importTotal, importCount, IsTest, total ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement);
        }

        private void SendMessageWithMoreInfo(string message, int batchSize, int initialElement, int elementsSize, int elementIndex, bool isTest, SerializerFormatMessage formatMessage)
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

        }

        private void SetDocumentMetadata(XmlDocumentCompressSerializer documentSerialized, DocumentCompressed documentCompressed)
        {
            if (documentSerialized.Metadata != null)
            {
                foreach (var metadata in documentSerialized.Metadata)
                {
                    var fieldValueCompressed = CompressService.GetDocumentFieldValueCompressed(metadata.Key, documentCompressed.Code);
                    var currentMetadata = metadata;

                    var fieldCompressed = GetField(currentMetadata.Key);

                    if (fieldCompressed != null)
                    {
                        fieldCompressed = fieldValueCompressed == null ? fieldCompressed : fieldValueCompressed.FieldCompressed;

                        if (fieldCompressed == null)
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("No existe ningún campo de metadatos con código {0}", metadata.Key));
                        }
                        else
                        {
                            var metadataValue = metadata.Value;

                            var field = CustomFieldService.GetField(currentMetadata.Key);

                            if (field.Type.Equals("Folder") || field.Type.Equals("Organization"))
                            {
                                metadataValue = field.FormatValue(null, metadata.Value);
                            }

                            // Añado o actualizo el valor del metadato
                            if (!IsTest)
                            {
                                var fieldValue = new FieldValue();
                                fieldValue.Field = field;
                                fieldValue.Value = metadataValue;
                                fieldValue.RawValue = metadataValue;

                                CompressService.CompressAndAddFieldValue(fieldValue, documentCompressed);
                            }
                        }
                    }
                }
            }
        }

        public AdvancedImportResult ValidateDeserializationAdvancedImport(Stream stream, bool overwrite, string body, string idTempTemplate, string lastId = "", string LastImportId = "")
        {
            throw new NotImplementedException();
        }

        public AdvancedImportResult AdvancedImportDeserialize(Stream stream, bool overwrite, string importCode, int init, int range, string body, string idTempTemplate, string lastId = "", string LastImportId = "")
        {
            throw new NotImplementedException();
        }
    }
}
