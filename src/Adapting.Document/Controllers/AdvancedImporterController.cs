using Adapting.Common.Attributes;
using Adapting.Core.Web.Controllers;
using Adapting.Network.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Document.Controllers
{
    using Adapting.Common.Culture;
    using Adapting.Common.Interfaces;
    using Adapting.Common.NH;
    using Adapting.Common.Providers;
    using Adapting.Common.Serializers;
    using Adapting.Common.Util;
    using Adapting.Common.Validation;
    using Adapting.Core.Application;
    using Adapting.Core.Contents;
    using Adapting.Core.ImporterLog;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.Template;
    using Adapting.Core.Web.ActionFilters;
    using Adapting.Core.Web.ActionResults;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Adapting.Core.Web.Settings;
    using Adapting.Core.Workflow;
    using Adapting.Document.Serializers;
    using Adapting.Document.Services;
    using Adapting.Network.Services;
    using Domain;
    using iTextSharp.text.pdf;
    using Microsoft.Practices.ServiceLocation;
    using Syncfusion.DocIO.DLS;
    using Syncfusion.DocToPDFConverter;
    using Syncfusion.OfficeChartToImageConverter;
    using Syncfusion.Pdf;
    using Syncfusion.Pdf.Graphics;
    using Syncfusion.Pdf.Interactive;
    using Syncfusion.Pdf.Parsing;
    using Syncfusion.Presentation;
    using Syncfusion.PresentationToPdfConverter;
    using System.Configuration;
    using System.Diagnostics;
    using System.Drawing;
    using System.Globalization;
    using System.IO;
    using System.Security.Principal;
    using System.Text.RegularExpressions;
    using System.Threading;
    using System.Web;
    using System.Web.Mvc;
    using System.Xml;
    using System.Xml.Serialization;
    using Network.Web.Helpers;
    using System.Web.Mvc.Html;
    using Adapting.Common.Logging;

    [Area("Document")]
    [ManagesEntity("AdvancedImporter")]
    [HandlerSerializerNotFound("Error", Order = 1)]
    public class AdvancedImporterController : BaseController<DataImporterModel>
    {
        private IDictionary<string, Folder> FoldersCache { get; set; }
        private IDictionary<string, Class> ClassCache { get; set; }
        private IDictionary<string, Document> DocumentsCache { get; set; }
        private IDictionary<string, Core.Contents.File> FileCache { get; set; }
        private IDictionary<string, Core.Template.Template> TemplateCache { get; set; }
        //GetCaseFolderElement
        private IDictionary<string, CaseFolderElement> CaseFolderElementCache {get;set;}
        private IDictionary<string, DocumentType> DocumentsTypesCache { get; set; }

        private IDictionary<string, Field> FieldCache { get; set; }

        private IDictionary<Guid, Workflow> WorkflowCache { get; set; }

        private IDictionary<Workflow, IList<StateInfo>> StatesCache { get; set; }

        private readonly ILogger logger;
        public AdvancedImporterController()
        {
            this.logger = LogService.GetLogger(typeof(DocumentImportSerializer));
        }
        public IContentService ContentsService { get; set; }
        public IRegisterTransitionMassiveService RegisterTransitionMassiveService { get; set; }
        private IRegisterTransitionMassiveService registerTransitionMassiveService { get { return this.RegisterTransitionMassiveService ?? (this.RegisterTransitionMassiveService = ServiceLocator.Current.GetInstance<IRegisterTransitionMassiveService>()); } }
        public IImporterLogService importerLogService { get; set; }
        private IImporterLogService ImporterLogService { get { return this.importerLogService ?? (this.importerLogService = ServiceLocator.Current.GetInstance<IImporterLogService>()); } }
        public IAuditService auditService { get; set; }
        private IAuditService AuditService { get { return this.auditService ?? (this.auditService = ServiceLocator.Current.GetInstance<IAuditService>()); } }
        public IRepositoryService repositoryService { get; set; }
        private IRepositoryService RepositoryService { get { return this.repositoryService ?? (this.repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>()); } }
        public IContentService contentService { get; set; }
        private IContentService ContentService { get { return this.contentService ?? (this.contentService = ServiceLocator.Current.GetInstance<IContentService>()); } }
        private IDocumentService documentService;

        private IDocumentService DocumentService
        {
            get
            {
                return this.documentService ??
                       (this.documentService = ServiceLocator.Current.GetInstance<IDocumentService>());
            }
        }
        private IUserService _userService;

        public ControllerContext controllerContext = new ControllerContext();
        private IUserService UserService
        {
            get { return this._userService ?? (this._userService = ServiceLocator.Current.GetInstance<IUserService>()); }
        }
        public IPersistentUtil _PersistentUtil { get; set; }
        private IPersistentUtil PersistentUtil
        {
            get { return this._PersistentUtil ?? (this._PersistentUtil = ServiceLocator.Current.GetInstance<IPersistentUtil>()); }
        }
        private ITemplateService templateService;
        private ITemplateService TemplateService
        {
            get
            {
                return this.templateService ??
                       (this.templateService = ServiceLocator.Current.GetInstance<ITemplateService>());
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
        private ICustomFieldService customFieldService;

        private ICustomFieldService CustomFieldService
        {
            get
            {
                return this.customFieldService ??
                       (this.customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>());
            }
        }
        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("View")]
        [IsVisible]
        public ActionResult AdvancedImport(string entity, string overwrite, string batch)
        {
            var model = new AdvancedImportModel
            {
                Entities = LoadEntitiesAdvanced(KnowTypes.ImportableTypes),
                AjaxEntities = LoadEntitiesAdvanced(KnowTypes.ImportableAjaxTypes),
                PageInfo = new PageInfo { Title = this.Resource("Core, Import") }
            };



            if (!string.IsNullOrEmpty(entity))
            {
                model.Entity = EntityRegistry.GetType(KnowTypes.ImportableTypes, entity);
            }

            if (!string.IsNullOrEmpty(overwrite))
            {
                model.Overwrite = overwrite.Equals("true");
            }
            model.IsImportValid = false;
            model.batchSizeAdvancedImport = !string.IsNullOrEmpty(batch) ? Int32.Parse(batch) : 1;
            model.Cultures = GlobalSettings.Current.AvailableCultures;
            model.Body = new CultureString(Thread.CurrentThread.CurrentCulture.ToString(), "");


            return View("AdvancedImport", model);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("View")]
        [IsVisible]
        public ActionResult AdvancedImport(AdvancedImportModel model)
        {

            try
            {
                var ImportMessages = new List<string>();
                if (!model.final)
                {
                    if (!model.IsImportValid)
                    {
                        if (!string.IsNullOrEmpty(model.ImportId))
                        {
                            model.importerLog = ImporterLogService.GetImport(model.ImportId);
                            if (model.importerLog != null)
                            {
                                switch (model.importerLog.StateImport)
                                {
                                    case (int)StateImport.Executed:
                                        if (!model.Overwrite)
                                        {
                                            return Json(new
                                            {
                                                initial = model.init,
                                                batchSizeValue = model.batchsize,
                                                final = true,
                                                message = "Ya se ha Ejecutado anteriormente esta Importacion, si desea sobreescribirla aplique el parametro overwrite",
                                                IsValid = false,
                                            });
                                        }
                                        break;
                                    case (int)StateImport.Generate:
                                    case (int)StateImport.Downloads:
                                        return Json(new
                                        {
                                            initial = model.init,
                                            batchSizeValue = model.batchsize,
                                            final = true,
                                            message = "No se ha validado la importación o no fue satisfactoria.",
                                            IsValid = false,
                                        });
                                }
                            }
                            else
                            {
                                return Json(new
                                {
                                    initial = model.init,
                                    batchSizeValue = model.batchsize,
                                    final = true,
                                    message = "No existe una importacion registrada con ese Id",
                                    IsValid = false,
                                });
                            }

                        }
                        else
                        {
                            return Json(new
                            {
                                initial = model.init,
                                batchSizeValue = model.batchsize,
                                final = true,
                                message = "Ingrese el Id de la importacion para continuar el proceso",
                                IsValid = false,
                            });
                        }
                    }
                    model.IsImportValid = true;
                    var WarningMessages = new List<string>();
                    var Summary = new List<string>();
                    ImportMessages.Clear();
                    var DocumentsToClone = new Dictionary<Document, string>();
                    var importCount = 0;
                    int importTotal = 1;
                    bool IsValid;
                    var timer = Stopwatch.StartNew();
                    var body = model.Body.SingleString;
                    var idTempTemplate = model.IdTempFile;
                    WarningMessages.Clear();
                    Summary.Clear();
                    
                    model.fin = model.init + model.batchsize - 1;

                    var serializer = new XmlSerializer(typeof(XmlDocumentsSerializer));

                    var reader = XmlReader.Create(model.Xml);

                    XmlDocumentsSerializer documentsSerialized = null;
                    try
                    {
                        documentsSerialized = serializer.Deserialize(reader) as XmlDocumentsSerializer;
                    }
                    catch (FormatException ex)
                    {
                        ImportMessages.Add(string.Format("Error en el formato de los datos: {0}", ex.Message));
                    }
                    catch (XmlException ex)
                    {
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

                    var TempImportPath = Path.Combine(tempRepository.RootPath, string.Format("Import_{0}", ""));

                    var TempFilesPath = Path.Combine(TempImportPath, "documents");

                    var dataRepository = RepositoryService.GetRepository(FileRepository.DataRepository);

                    var FilesPath = Path.Combine(dataRepository.RootPath, "Document");

                    var documentsCount = 0;

                    if (documentsSerialized != null)
                    {
                        importTotal = documentsSerialized.Documents.Count;
                        foreach (var documentSerialized in documentsSerialized.Documents)
                        {
                            try
                            {
                                importCount++;
                                if (model.fin != 0 && (model.init > importCount || importCount > model.fin)) continue;
                                if (model.fin != 0 && importCount > model.fin) break;

                                var totalWarningMessages = WarningMessages.Count;
                                IsValid = true;
                                const bool MainFilePathIsADirectory = false;
                                if (documentSerialized.Code.IsNullOrEmpty())
                                {
                                    documentSerialized.Code = "";
                                }
                                //se quitan los espacios
                                documentSerialized.Code = documentSerialized.Code.Replace(" ", "");
                                var document = GetDocument(documentSerialized.Code);
                                bool rebuildPermissions = false;

                                bool isNew = document == null;
                                //si viene sin codigo se pregunta si el importid es igual al ultimo documento guardado 
                                var actions = documentSerialized.Actions;
                                var importId = actions.FirstOrDefault(x => x.Key.ToLower() == "importid");


                                if (isNew)
                                {
                                    // El documento no existe, se trata de un alta de documento

                                    (document, IsValid, ImportMessages) = GetNewDocumentValidated(documentSerialized, IsValid, ImportMessages, TempFilesPath, idTempTemplate, TempImportPath, FilesPath);
                                    ImportMessages.Add(this.SendMessageWithMoreInfo("Realizando la creacion del documento con código: " + document.Code, model.batchsize, model.init, importTotal, importCount, false ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));
                                    rebuildPermissions = true;

                                }
                                else
                                {
                                    // El documento ya existe, comprobamos si se ha indicado actualizar sus datos

                                    // Actualización del documento
                                    ImportMessages.Add(this.SendMessageWithMoreInfo("Actualizando el documento con código: " + document.Code, model.batchsize, model.init, importTotal, importCount, false ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));
                                    (rebuildPermissions, IsValid, ImportMessages) = GetUpdatedDocumentValidated(documentSerialized, document, IsValid, ImportMessages, idTempTemplate, TempFilesPath, FilesPath);

                                }


                                // Validamos y actualizamos Roles, Organizaciones y Metadatos
                                if (IsValid && (isNew || model.Overwrite))
                                {
                                    var documentType = GetDocumentType(documentSerialized.DocumentType);
                                    if (documentType==null)
                                    {
                                        IsValid = false;
                                        ImportMessages.Add($"No existe el tipo documental: {documentSerialized.DocumentType}, documento: {documentSerialized.Code}");
                                    }
                                    // Metadatos
                                    var resultMetadata = CustomFieldService.SetSerializedMetadata(documentSerialized.Metadata, document, documentType, false);

                                    if (resultMetadata != null)
                                    {
                                        if (!resultMetadata.IsValid)
                                        {
                                            IsValid = false;
                                        }

                                        foreach (var message in resultMetadata.WarningMessages)
                                        {
                                            ImportMessages.Add(message);
                                        }
                                    }

                                    // Establecemos metadatos de captura

                                    DocumentService.SetCaptureValues(document, string.IsNullOrEmpty(string.Empty) ? "WebImporter" : "HotImporter", "Importador de documentos");
                                    DocumentService.SetRegistryCaptureValues(document, string.IsNullOrEmpty(string.Empty) ? "WebImporter" : "HotImporter", document.Code);
                                }
                                // Validamos el estado del workflow
                                if (!string.IsNullOrWhiteSpace(documentSerialized.Class))
                                {
                                    Class clase = GetClass(documentSerialized.Class);
                                    

                                    if (clase == null)
                                    {
                                        IsValid = false;
                                        ImportMessages.Add(string.Format("No existe la clase {0}.", documentSerialized.Class));
                                    }
                                    else
                                    {

                                        document.Class = clase;
                                    }
                                }
                                else
                                {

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


                                // Finalmente actualizamos el documento en BD
                                if (IsValid)
                                {
                                    documentsCount++;

                                    if (!string.IsNullOrEmpty(documentSerialized.WorkflowState))
                                    {
                                        document.WorkflowState = documentSerialized.WorkflowState;
                                    }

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
                                            var cfe = GetCaseFolderElement(documentSerialized.CaseFolderElementCode);

                                            if (cfe != null && cfe.DocumentType.Equals(document.EntityType))
                                            {
                                                // Obtengo los huecos libres que quedan
                                                var caseFolderHolder = DocumentService.FindAllCaseFoldeHolders().FirstOrDefault(x => x.CaseFolder.Code == document.Folder.Code && x.CaseFolderElement.Code == documentSerialized.CaseFolderElementCode);


                                                //Validamos si el entityType del xml es diferente del casefolderType
                                                if (document.Folder.EntityType.Id != cfe.CaseFolderType.Id)
                                                {
                                                    ImportMessages.Add(string.Format("No se asignó al holder {0} debido a que su tipo ({1}) no coincide con el del Folder ({2}).", documentSerialized.CaseFolderElementCode, cfe.CaseFolderType.Code, document.Folder.EntityType.Code));
                                                    DocumentService.SaveDocument(document, rebuildPermissions, true);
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
                                                                    if (model.Overwrite)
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
                                                }
                                                else
                                                {
                                                    ImportMessages.Add(string.Format("No se asignó al holder {0} debido a que su tipo No Existe.", documentSerialized.CaseFolderElementCode));
                                                }

                                            }
                                        }
                                        else
                                        {
                                            if (!string.IsNullOrEmpty(documentSerialized.CaseFolderElementCode) && casefolder == null)
                                            {
                                                ImportMessages.Add(string.Format("El Folder con Codigo {0} No es un CaseFolder", documentSerialized.Folder));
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
                                                    }
                                                }
                                                else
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
                                                    DocumentService.SaveDocument(document, rebuildPermissions, true);
                                                }
                                            }

                                        }

                                        //Si el documento es nuevo, solo después de haberlo guardado se asigna un estado inicial y se puede convertir a record                                                             
                                        if (isNew)
                                        {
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
                                                            (validation,ImportMessages) = MultipleReferences(listCaseFolderFound, document.Code,ImportMessages);

                                                            if (!validation)
                                                            {
                                                                IsValid = false;
                                                                ImportMessages.Add("No se pudo establecer referencias del documento");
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
                                                (IsValid, ImportMessages) = UpdateIsRecord(documentSerialized, document, IsValid, ImportMessages);
                                            }
                                        }

                                        //Documentos a relacionar
                                        if (!string.IsNullOrEmpty(documentSerialized.RelationsCode))
                                        {
                                            if(!string.IsNullOrEmpty(documentSerialized.TypeRelation))
                                            {
                                                (document, ImportMessages) = RelateDocToDocuments(document, documentSerialized.RelationsCode, ImportMessages, contentService.FindAllRelationsTypesGroup().Where(x => x.Name == documentSerialized.TypeRelation).FirstOrDefault());
                                            }
                                            else
                                            {
                                                (document, ImportMessages) = RelateDocToDocuments(document, documentSerialized.RelationsCode, ImportMessages);
                                            }
                                            
                                        }

                                        // AnnexFile: Cada vez que lea la ruta, crea un nuevo anexo
                                        if (!string.IsNullOrEmpty(documentSerialized.AnnexFile))
                                        {
                                            // Asociamos el archivo al documento
                                            (IsValid, ImportMessages) = SaveSecondAnnexFileAdvancedImport(document, documentSerialized.AnnexFile, documentSerialized.AnnexAutor, documentSerialized.AnnexDescription, documentSerialized.AnnexDateCreated, documentSerialized.Author, IsValid, false, ImportMessages);
                                        }

                                    }


                                    //leemos infoFields
                                    ImportMessages.Add(this.SendMessageWithMoreInfo("Leyendo InfoFields", model.batchsize, model.init, importTotal, importCount, false ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));
                                    if (!string.IsNullOrEmpty(body))
                                    {
                                        var info = documentSerialized.InfoFields != null ? documentSerialized.InfoFields : null;
                                        if (info != null)
                                        {
                                            foreach (var infofield in info)
                                            {
                                                body = body.Replace('{' + infofield.Key + '}', infofield.Value);
                                            }
                                        }

                                        body = body.Replace("{_", "{");
                                        if (documentSerialized.Metadata != null)
                                        {
                                            foreach (var Metadata in documentSerialized.Metadata)
                                            {
                                                body = body.Replace('{' + Metadata.Key + '}', Metadata.Value);
                                            }
                                        }
                                        if (documentSerialized.Actions != null)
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
                                    }

                                    Guid.TryParse(idTempTemplate, out Guid idTemp);
                                    if (!idTemp.Equals(Guid.Empty))
                                    {
                                        try
                                        {
                                            Core.Contents.File temp = GetFile(idTemp);

                                            if (temp == null)
                                            {
                                                var resul = GetTemplate(idTemp);
                                                if (resul != null)
                                                {
                                                    
                                                    temp = resul.TemplateFiles?.FirstOrDefault();
                                                    ImportMessages.Add(this.SendMessageWithMoreInfo("Creando anexo por plantilla ", model.batchsize, model.init, importTotal, importCount, false ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));
                                                    documentService.RecordToDocument(document);
                                                    document = DocumentService.CreateFileToTemplate(document, temp, "AdvancedImport", temp.Name, "primario", false, resul.Code, body,false);
                                                }
                                                    
                                            }
                                            
                                            else
                                            {
                                                ImportMessages.Add(this.SendMessageWithMoreInfo("Creando anexo por plantilla ", model.batchsize, model.init, importTotal, importCount, false ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));

                                                documentService.RecordToDocument(document);
                                                document = DocumentService.CreateFileToTemplate(document, temp, "AdvancedImport", temp.Name, "primario", true, "", body, false);
                                            }
                                        }
                                        catch (Exception e)
                                        {
                                            ImportMessages.Add($"Create To Template: idtemp{idTemp!=null}"+e.Message);
                                        }
                                    }

                                    //se convierte a pdfa
                                    if (document.MainFile != null)
                                    {
                                        var pdfa = actions.FirstOrDefault(x => x.Key.ToLower() == "converttopdfa");
                                        if (pdfa.Value != null && pdfa.Value == "1")
                                        {

                                            ImportMessages.Add(this.SendMessageWithMoreInfo("Se convierte a PDFA ", model.batchsize, model.init, importTotal, importCount, false ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));
                                            var a = ConvertToPDFA(document);
                                            if (!string.IsNullOrEmpty(a))
                                            {
                                                ImportMessages.Add(a);
                                            }
                                        }
                                    }

                                    //IsRecord: Solo se puede convertir a record, no anular record, verificando que tenga un anexo principal. 
                                    //Para esto, si la columna IsRecord viene vacia se hace caso a lo que diga el tipo documental, sino lo que diga la columna
                                    if (!string.IsNullOrWhiteSpace(documentSerialized.IsRecord))
                                    {
                                        if (documentSerialized.IsRecord.Equals("true") || documentSerialized.IsRecord.Equals("1"))
                                            (IsValid, ImportMessages) = UpdateIsRecord(documentSerialized, document, IsValid, ImportMessages);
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
                                            }
                                        }
                                    }

                                    ImportMessages.Add(this.SendMessageWithMoreInfo(string.Format($"Se ha importado el documento con código: <a href='{Geturl(true) + document.Code}'>{document.Code}</a>"), model.batchsize, model.init, importTotal, importCount, false ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));

                                    if (totalWarningMessages != WarningMessages.Count)
                                    {
                                        ImportMessages.Add(this.SendMessageWithMoreInfo("Error = Documento " + document.Code + ". " + WarningMessages.LastOrDefault(), model.batchsize, model.init, importTotal, importCount, false ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));

                                    }
                                }
                                try
                                {
                                    RegisterTransitionMassive register = new RegisterTransitionMassive()
                                    {
                                        Code = documentSerialized.Code,
                                        Author = document.Author,
                                        DateCreated = DateTime.Now,
                                        ImportId = model.ImportId,
                                        DateExecution = DateTime.Now,
                                        State = RegisterTransitionMassive.StateApplyTransition.Pending,
                                        Transition = string.IsNullOrEmpty(documentSerialized.ApplyTransitions) ? string.IsNullOrEmpty(documentSerialized.ApplyTransitionsDirect) ? string.Empty : documentSerialized.ApplyTransitionsDirect : documentSerialized.ApplyTransitions,
                                        StateWorkflow = documentSerialized.WorkflowState
                                    };
                                    RegisterTransitionMassiveService.SaveRegisterTransitionMassive(register);
                                }
                                catch (Exception e)
                                {
                                    this.logger.Error("Save RegisterTransitionMassive Failed "+ e.Message);
                                }
                            }
                            catch (Exception e)
                            {
                                string Excepcion = $"Message ---\n{e.Message}</br>" +
                                    $"\nStackTrace ---\n{e.StackTrace}";
                                return Json(new
                                {
                                    initial = model.init,
                                    batchSizeValue = model.batchsize,
                                    model.final,
                                    message = Excepcion,
                                    IsValid = model.IsImportValid,
                                });
                                
                            }
                        }
                        model.final /*final*/ = (importTotal <= model.init || model.fin == 0);
                    }
                    else
                    {
                        model.final = true;
                        ImportMessages.Add(this.SendMessageWithMoreInfo("Error = No hay Documentos para importar", model.batchsize, model.init, importTotal, importCount, false ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));
                    }

                    timer.Stop();

                    var totalTime = GetTotalTime(timer.ElapsedMilliseconds);

                    ImportMessages.Add(this.SendMessageWithMoreInfo("Tiempo total: (" + totalTime + ")", model.batchsize, model.init, importTotal, model.init, false ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));



                    importCount = 0;
                }
                
                if (model.final)
                {
                    model.importerLog = ImporterLogService.GetImport(model.ImportId);
                    model.importerLog.StateImport = (int)StateImport.Executed;
                    model.importerLog.DateModified = DateTime.Now;
                    importerLogService.SaveImport(model.importerLog);
                    const string moduleName = "Document";
                    model.Xml.Position = 0;
                    var EventLog=CreateEventLogAndSaveFile(model);
                    ImportMessages.Add(string.Format("Importación de entidad ({0}) - Nombre del fichero: {1} - Tamaño del fichero:  {2} - Autor: {3} -  <a href='{4}'>Ir a la Auditoria</a>",
                        moduleName, model.xmlFileName, model.xmlsize, HttpContext.User.Identity.Name, Geturl(false) + EventLog.Id));
                    // Guardamos log de la importación
                    model.TotalResultMessages  = model.TotalResultMessages +"|"+ string.Join("   ", ImportMessages);
                    SaveLogFile(model.TotalResultMessages, EventLog);
                    
                    
                }
                var htmlMessage = "";
                if (ImportMessages.Any())
                {
                    htmlMessage = string.Join("</br> ", ImportMessages);
                }
                var result = new
                {
                    initial = model.init + model.batchsize,
                    batchSizeValue = model.batchsize,
                    model.final,
                    message = htmlMessage,
                    IsValid = model.IsImportValid,
                };
                return Json(result);
            }
            catch (Exception e)
            {

                string Excepcion = $"Message ---\n{e.Message}</br>" +
                                    $"\nStackTrace ---\n{e.StackTrace}";
                return Json(new
                {
                    initial = model.init,
                    batchSizeValue = model.batchsize,
                    model.final,
                    message = Excepcion,
                    IsValid = model.IsImportValid,
                });
            }
            
            
        }
        public string Geturl(bool IsDocument)
        {
            var url = HttpContext.Request.Url.ToString();
            if (IsDocument)
            {
                
                var NewUrl = url.Split('/');
                NewUrl[NewUrl.Length - 2] = "Documents";
                NewUrl[NewUrl.Length - 1] = "Show";
                var last = string.Empty;
                foreach (var e in NewUrl)
                {
                    last += string.Format($"{e}/");
                }
                return last;
            }
            else
            {
                var NewUrl = url.Split('/');
                NewUrl[NewUrl.Length - 3] = "Core";
                NewUrl[NewUrl.Length - 2] = "EventLog";
                NewUrl[NewUrl.Length - 1] = "Show";
                var last = string.Empty;
                foreach (var e in NewUrl)
                {
                    last += string.Format($"{e}/");
                }
                return last;
            }
            
        }
        private Core.Application.EventLog CreateEventLogAndSaveFile(AdvancedImportModel model)
        {
            //Obtener modulo de la entidad a importar 
            const string moduleName = "Document";
            

            Core.Application.EventLog eventLog;

            var urlHelper = new UrlHelper(System.Web.HttpContext.Current.Request.RequestContext);

            // Guardamos log de la importación
            if (!model.xmlFileName.IsNullOrEmpty())
            {
                eventLog = AuditService.RegisterAction(HttpContext.User, EventAction.AdvancedImport, typeof(Document), moduleName, string.Format("Importación de entidad ({0}) - Nombre del fichero: {1} - Tamaño del fichero:  {2} - Autor: {3}",
                       moduleName, model.xmlFileName, model.xmlsize, HttpContext.User.Identity.Name));
            }
            else
            {
                eventLog = AuditService.RegisterAction(HttpContext.User, EventAction.AdvancedImport, typeof(Document), moduleName, string.Format("Importación avanzada de entidad ({0})", typeof(Document).Name));
            }

            //Guardar fichero Xml de importación en abox
            if (eventLog != null)
            {
                var file = new Adapting.Core.Contents.File
                {
                    Code = eventLog.Id.ToString(),
                    Size = model.Xml.Length,
                    Name = model.xmlFileName,
                    MimeType = MimeHelper.MimeType(model.xmlFileName),
                    Path = eventLog.Id + "_ImportFile.xml",
                    RepositoryName = FileRepository.ImportRepository
                };

                RepositoryService.GetRepository(FileRepository.ImportRepository).SaveContent(model.Xml, file);

                // Guardamos en BD
                ContentsService.SaveFile(file, true);

            }

            return eventLog;
        }
        public HtmlHelper GetNewHtmlHelper(ControllerContext controllerContext)
        {
            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                        new WebFormView(controllerContext, "View"),
                        new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            return helper;
        }
        private void SaveLogFile(string resultMessages, Core.Application.EventLog eventLog)
        {
            var importLog = Path.Combine(RepositoryService.GetRepository(FileRepository.ImportRepository).RootPath, eventLog.Id + "_ImportFile.log");
            using (var sw = new StreamWriter(importLog, true))
            {
                
                    if (!resultMessages.IsNullOrEmpty())
                    {
                        sw.WriteLine(DeleteHtmlTags(resultMessages).Trim());
                    }
                
            }
        }
        private string DeleteHtmlTags(string message)
        {
            return message.Replace("|", "\n");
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
            catch
            {
                return false;
            }
        }
        public Tuple<bool, List<string>> SaveSecondAnnexFileAdvancedImport(Document doc, string path, string autor, string description, string dateCreated, string MainAuthor, bool IsValid, bool IsTest, List<string> message)
        {
            try
            {
                message.Add("Guardando anexos secundarios");
                var dataPath = ConfigurationManager.AppSettings["UNCDataAnexosSec"];

                var datafullPath = Path.Combine(string.Empty/*TempFilesPath*/, path);

                var fileDataFullPath = Path.Combine(dataPath, path);

                if (System.IO.File.Exists(datafullPath))
                {
                    var result = AddFileAboutAnnexSecondary(doc, datafullPath, autor, description, dateCreated, MainAuthor);
                    if (result != null)
                    {
                        doc = result;
                    }
                    return new Tuple<bool, List<string>>(IsValid, message);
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
            catch (Exception e)
            {
                message.Add($"Se presento un problema al guardar el anexo secundario: {e.Message}");
                return new Tuple<bool, List<string>>(IsValid, message);
            }

        }
        /// <summary>
        /// toma un fichero y lo agrega como anexxo secundario, tiene en cuenta el formato del fichero segun los permitidos
        /// por abox en la parametrizacion
        /// </summary>
        /// <param name="doc">Documento al cual se agregara el anexo secundario </param>
        /// <param name="fileWin">ruta del archivo fisico</param>
        private Document AddFileAboutAnnexSecondary(Document doc, string fileWin, string author, string descriptionAnnex, string dateCreatedAnnex, string MainAuthorAnnex)
        {
            var as_fileName = Path.GetFileName(fileWin);
            if (!ValidationHelpers.IsSupportedExtension(as_fileName, DocumentSettings.Current.SupportedDocumentExtensions))
            {
                return null;
            }
            FileStream as_fileStream = new FileStream(fileWin, FileMode.Open, FileAccess.Read);


            var file = new Core.Contents.File
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Description = string.Empty,
                Name = as_fileName,
                Size = as_fileStream.Length,
                RepositoryName = DocumentModule.DocumentRepository,
                MimeType = MimeHelper.MimeType(as_fileName),
                Code = string.Format("{0}_{1}", string.Empty, DateTime.Now.Ticks),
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
        public Tuple<bool,List<string>> MultipleReferences(List<CaseFolder> caseFolders, string Code, List<string> message)
        {
            try
            {
                message.Add("Validando referencias multiples");
                var CodeHolder = DocumentSettings.Current.CodeHolderForReferenceMultiple;
                var Doc = this.DocumentService.GetDocument(Code);
                string registroError = string.Empty;

                if (Doc != null)
                {
                    if (DocumentService.IsGreaterThanLimit(caseFolders.Count()))
                    {
                        return new Tuple<bool,List<string>> (false, message);
                    }

                    foreach (var expt in caseFolders)
                    {
                        Boolean success = false;
                        string errorMessage = string.Empty;
                        int count = 0;

                        if (expt is CaseFolder)
                        {

                            if (expt.IsClosed)
                            {
                                return new Tuple<bool, List<string>>(true, message);

                            }

                            if (expt.CaseFolderHolders != null && expt.CaseFolderHolders.Count() != 0)
                            {
                                var docHolder = expt.CaseFolderHolders.FirstOrDefault(x => x.Document.Id == Doc.Id);

                                if (docHolder != null)
                                {
                                    return new Tuple<bool, List<string>>(true, message);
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
                                    AuditService.RegisterEntityAction(EventAction.Reference, HttpContext.User, holder.Document, holder.Document.Id, string.Format("Referenciado en el expediente: {0} [{1}] - Documento esperado: {2} [{3}]", holder.CaseFolder.Name, holder.CaseFolder.Code, holder.CaseFolderElement.Name, holder.CaseFolderElement.Code));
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
                        return new Tuple<bool, List<string>>(true, message);
                    }
                    else
                    {
                        return new Tuple<bool, List<string>>(false, message);
                    }
                }
                else
                {
                    return new Tuple<bool, List<string>>(false, message);
                }
            }
            catch (Exception e)
            {
                message.Add($"Se ha presentado un problema al agregar las referencias multiples {e.Message}");
                return new Tuple<bool, List<string>>(false, message);
            }
            

        }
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
        private Class GetClass(string code)
        {
            Class clase;
            if (ClassCache == null)
            {
                ClassCache = new Dictionary<string, Class>();
            }

            if (ClassCache.ContainsKey(code))
            {
                return ClassCache[code];
            }

            try
            {
                clase = documentService.GetClass(Guid.Parse(code));
            }
            catch (Exception)
            {

                clase = documentService.GetClass(code);
            }

            if (clase != null)
            {
                ClassCache.Add(code, clase);
            }

            return clase;
        }
        private CaseFolderElement GetCaseFolderElement(string code)
        {
            if (CaseFolderElementCache == null)
            {
                CaseFolderElementCache = new Dictionary<string, CaseFolderElement>();
            }

            if (CaseFolderElementCache.ContainsKey(code))
            {
                return CaseFolderElementCache[code];
            }

            var CaseFolderElement = DocumentService.GetCaseFolderElement(code);

            if (CaseFolderElement != null)
            {
                CaseFolderElementCache.Add(code, CaseFolderElement);
            }

            return CaseFolderElement;
        }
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
        private Tuple<Document, bool, List<string>> GetNewDocumentValidated(XmlDocumentSerializer documentSerialized, bool IsValid, List<string> message, string idTempTemplate, string TempFilesPath, string FilesPath, string TempImportPath = "")
        {
            var document = documentSerialized.GetDocument();
            document.EntityType = !string.IsNullOrEmpty(documentSerialized.DocumentType) ? GetDocumentType(documentSerialized.DocumentType) : null;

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

                if (IsValid)
                {
                    // MainFile
                    if (!string.IsNullOrEmpty(documentSerialized.MainFile))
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
                        Core.Contents.File file;
                        (file, message) = SaveMainFile(documentSerialized.MainFile, idTempTemplate, TempFilesPath, FilesPath, message, documentSerialized.Author);
                        if (file != null)
                        {

                            document.MainFile = null;
                            document.MainFile = file;
                        }
                    }
                }
            }

            try
            {
                var authorFile = Path.Combine(TempImportPath, string.Empty + ".txt");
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
                            if (HttpContext != null)
                            {
                                document.Author = HttpContext.User.Identity.Name;
                            }
                        }
                    }
                    else
                    {
                        if (HttpContext != null)
                        {
                            document.Author = HttpContext.User.Identity.Name;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                
                message.Add($"Message ---\n{e.Message}</br>" +
                                    $"\nStackTrace ---\n{e.StackTrace}");
                //WarningMessages.Add(e.Message);--- No va comentado
            }
            (IsValid, message) = CommonOperations(documentSerialized, document, true, IsValid, message);
            // Folder
            (_, IsValid, message) = ValidateAndSetFolder(documentSerialized, document, IsValid, message);

            // Modo de alta
            try
            {
                document.Mode = (DocumentRegistryMode)Enum.Parse(typeof(DocumentRegistryMode), documentSerialized.Mode);
            }
            catch (Exception)
            {
                document.Mode = DocumentRegistryMode.Normal;
            }

            // Si el tipo y la carpeta son válidos, obtenemos el código
            if (IsValid)
            {
                if (ContentService.GetContentByCode(documentSerialized.Code) != null || string.IsNullOrEmpty(documentSerialized.Code))
                {
                    document.Code = DocumentService.GenerateDocumentCode(document.EntityType, document.Folder, document.Mode, true, document.Class);
                }
            }


            document.VersionSerieId = Guid.NewGuid();

            document.VersionLabel = documentSerialized.VersionCode != null ? documentSerialized.VersionCode : "1.0";
            document.VersionDetail = "Original document";
            document.IsActiveVersion = true;

            return new Tuple<Document, bool, List<string>>(document, IsValid, message);
        }
        private IDictionary<string, string> LoadEntitiesAdvanced(KnowTypes types)
        {
            var result = new Dictionary<string, string>();

            foreach (var key in EntityRegistry.GetKeys(types))
            {
                var moduleName = EntityRegistry.GetModuleName(types, key);

                if (moduleName == "document" && key == "document")
                {
                    result.Add(key, this.Resource(string.Format("{0}, {1}", moduleName, key)));
                }

            }
            return result;
        }
        /// <summary>
        /// Busca el documento en la caché, si no está la busca en BD
        /// </summary>
        /// 
        private Document GetDocument(string code)
        {
            return DocumentService.ExistDocument(code) ? DocumentService.GetDocument(code) : null;
        }
        private string SendMessageWithMoreInfo(string message, int batchSize, int initialElement, int elementsSize, int elementIndex, SerializerFormatMessage formatMessage)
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
            return htmlMessage;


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
        private Tuple<bool, List<string>> UpdateIsRecord(XmlDocumentSerializer documentSerialized, Document document, bool IsValid, List<string> message)
        {
            try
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
            catch (Exception)
            {
                if (!documentSerialized.IsRecord.Equals(document.IsRecord + ""))
                {
                    if (documentSerialized.IsRecord.Trim().Equals("1") && !document.IsRecord)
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
                        if (documentSerialized.IsRecord.Trim().Equals("0") && document.IsRecord)
                        {
                           
                            DocumentService.RecordToDocument(document);
                            

                        }
                    }
                }
            }
            return new Tuple<bool, List<string>>(IsValid, message);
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
        public Tuple<Core.Contents.File,List<string>> SaveMainFile(string path, string idTempTemplate, string tempFilesPath, string filesPath,List<string> message, string author)
        {
            try
            {
                message.Add("Guardando Fichero...");
                Core.Template.Template template = null;
                string datafullPath = string.Empty;
                string fullPath = string.Empty;

                var dataPath = ConfigurationManager.AppSettings["AnnexMainFile"];

                if (!string.IsNullOrEmpty(idTempTemplate))
                {
                    Guid.TryParse(idTempTemplate, out Guid idTemp);
                    template = TemplateService.GetTemplate(idTemp);
                }

                if (template == null && dataPath != null)
                {
                    fullPath = Path.Combine(dataPath, path);
                    datafullPath = Path.Combine(filesPath, path);
                }
                else
                {
                    fullPath = Path.Combine(tempFilesPath, path);
                    datafullPath = Path.Combine(filesPath, path);
                }
               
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
                            FileStream fileStream = new FileStream(fileWin, FileMode.Open, FileAccess.Read);
                            var fileName = Path.GetFileName(fileWin);

                            var file = new Core.Contents.File
                            {
                                DateCreated = DateTime.Now,
                                DateModified = DateTime.Now,
                                Description = string.Empty,
                                Name = fileName,
                                Size = fileStream.Length,
                                RepositoryName = DocumentModule.DocumentRepository,
                                MimeType = MimeHelper.MimeType(fileName),
                                Code = string.Format("{0}_{1}", string.Empty/*ImportCode*/, DateTime.Now.Ticks),
                                Path = string.Format("{0}_{1}", Guid.NewGuid(), fileName),
                                Language = CultureInfo.CurrentCulture.IetfLanguageTag,
                                AuthorName = !string.IsNullOrEmpty(author) ? author : HttpContext.User.Identity.Name
                            };

                            var savedFile = ContentService.SaveFile(file);

                            // Lo almacenamos en el directorio definitivo
                            RepositoryService.GetRepository(DocumentModule.DocumentRepository).SaveContent(fileStream, file);
                            fileStream.Close();
                            return new Tuple<Core.Contents.File, List<string>>(savedFile, message);
                        }
                    }

                }

                if (!false)
                {
                    FileStream fileStream = null;
                    if (!isInData)
                        fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
                    var fileName = Path.GetFileName(path);

                    var file = new Core.Contents.File
                    {
                        DateCreated = DateTime.Now,
                        DateModified = DateTime.Now,
                        Description = string.Empty,
                        Name = fileName,
                        Size = isInData ? new FileInfo(datafullPath).Length : fileStream.Length,
                        RepositoryName = DocumentModule.DocumentRepository,
                        MimeType = MimeHelper.MimeType(fileName),
                        Code = string.Format("{0}_{1}", string.Empty/*ImportCode*/, DateTime.Now.Ticks),
                        Path = isInData ? path : string.Format("{0}_{1}", Guid.NewGuid(), fileName),
                        Language = CultureInfo.CurrentCulture.IetfLanguageTag,
                        AuthorName = !string.IsNullOrEmpty(author) ? author : HttpContext.User.Identity.Name
                    };

                    var savedFile = ContentService.SaveFile(file);

                    if (!isInData)
                    {
                        // Lo almacenamos en el directorio definitivo
                        RepositoryService.GetRepository(DocumentModule.DocumentRepository).SaveContent(fileStream, file);
                        fileStream.Close();
                    }

                    return new Tuple<Core.Contents.File, List<string>>(savedFile, message);
                }
            }
            catch (Exception e)
            {
                message.Add($"Problema al guardar el fichero: {e.Message}");

                return new Tuple<Core.Contents.File, List<string>> (null,message);
            }
            
        }
        private Tuple<Document,List<string>> RelateDocToDocuments(Document doc, string documentcodes,List<string> message, RelationTypeGroup relationTypeGroup = null)
        {
            message.Add("Agregando Relaciones");
            try
            {
                var listCode = new List<string>();

                if (documentcodes.IsNullOrEmpty()) return new Tuple<Document,List<string>> (doc,message);//error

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
                            if(relationTypeGroup != null)
                            {
                                var relation = new ContentRelation { Target = docRel, Source = doc, RelationType = relationTypeGroup.RelationTypeForSourceContent };

                                ContentService.SaveContentRelation(relation);

                                if (relationTypeGroup.RelationTypeIdForTargetContent != null)
                                {
                                    var oppositeRelation = new ContentRelation { Source = docRel, Target = doc, RelationType = relationTypeGroup.RelationTypeIdForTargetContent };

                                    ContentService.SaveContentRelation(oppositeRelation);
                                }
                            }
                            else
                            {
                                var relation = new ContentRelation { Target = docRel, Source = doc };
                                ContentService.SaveContentRelation(relation);
                            }
                            
                        }
                    }
                    //Se actualiza el documento indicando que tiene relaciones
                    if (!doc.HasRelations)
                    {
                        doc.HasRelations = true;
                    }
                    message.Add($"Se han agregado la relaciones");
                    return new Tuple<Document, List<string>>(doc, message);// ok
                }
                else
                {
                    message.Add($"No se encontraron documentos a relacionar");
                    return new Tuple<Document, List<string>>(doc, message);
                }
            }
            catch (Exception e )
            {
                message.Add($"Se ha presentado un problema al asignar la relacion del documento: {e.Message}, el proceso de importacion continuara");
                return new Tuple<Document, List<string>>(doc, message);
            }
            //validando parametro
            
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

        private string ConvertToPDFA(Document doc)
        {
            try
            {
                var path = string.Format("{0}\\{1}", RepositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath, doc.MainFile.Path);
                if (!System.IO.File.Exists(path))
                {
                    return string.Format("Fichero no encontrado");
                }
                var ext = Path.GetExtension(doc.MainFile.Path);
                const bool updateMain = true;
                var moveMain = false;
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

                        if (updateMain)
                        {
                            if (!moveMain)
                            {
                                SetDocumentFormatField(doc);                       
                                doc.RemoveChildren(doc.MainFile);
                                fileDocx.Parent = doc;
                                doc.MainFile = fileDocx;
                                ContentService.SaveFile(fileDocx, true);
                                break;
                            }
                            MoveAnnex(fileDocx, doc);
                            ContentService.SaveFile(fileDocx, true);
                            break;
                        }

                        doc.AddChildren(fileDocx);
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

                        if (updateMain)
                        {
                            if (!moveMain)
                            {
                                SetDocumentFormatField(doc);
                                doc.RemoveChildren(doc.MainFile);
                                fileDoc.Parent = doc;
                                doc.MainFile = fileDoc;
                                ContentService.SaveFile(fileDoc, true);
                                break;
                            }
                            MoveAnnex(fileDoc, doc);
                            ContentService.SaveFile(fileDoc, true);
                            break;
                        }

                        doc.AddChildren(fileDoc);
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

                        if (updateMain)
                        {
                            if (!moveMain)
                            {
                                SetDocumentFormatField(doc);
                                doc.RemoveChildren(doc.MainFile);
                                filePpt.Parent = doc;
                                doc.MainFile = filePpt;
                                ContentService.SaveFile(filePpt, true);
                                break;
                            }
                            MoveAnnex(filePpt, doc);
                            ContentService.SaveFile(filePpt, true);
                            break;
                        }

                        doc.AddChildren(filePpt);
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

                        if (updateMain)
                        {
                            if (!moveMain)
                            {
                                SetDocumentFormatField(doc);
                                doc.RemoveChildren(doc.MainFile);
                                filepdf.Parent = doc;
                                doc.MainFile = filepdf;
                                ContentService.SaveFile(filepdf, true);
                                break;
                            }
                            MoveAnnex(filepdf, doc);
                            ContentService.SaveFile(filepdf, true);
                            break;
                        }
                        doc.AddChildren(filepdf);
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

                        if (updateMain)
                        {
                            if (!moveMain)
                            {
                                SetDocumentFormatField(doc);
                                doc.RemoveChildren(doc.MainFile);
                                file.Parent = doc;
                                doc.MainFile = file;
                                ContentService.SaveFile(file, true);
                                break;
                            }
                            MoveAnnex(file, doc);
                            ContentService.SaveFile(file, true);
                            break;
                        }

                        doc.AddChildren(file);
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

                        if (updateMain)
                        {
                            if (!moveMain)
                            {
                                SetDocumentFormatField(doc);                          
                                doc.RemoveChildren(doc.MainFile);
                                fileTif.Parent = doc;
                                doc.MainFile = fileTif;
                                ContentService.SaveFile(fileTif, true);
                                break;
                            }
                            MoveAnnex(fileTif, doc);
                            ContentService.SaveFile(fileTif, true);
                            break;
                        }

                        doc.AddChildren(fileTif);
                        ContentService.SaveFile(fileTif, true);
                        break;
                    default:
                        return string.Format("el formato ({0}) no esta permitido.", doc.MainFile.MimeType);
                        
                }
                return string.Empty;
            }
            catch (Exception e)
            {
                return $"Se presento un problema al convertir el documento en PDF/A: {e.Message}";
            }
            
        }

        private Core.Contents.File CreateAndSaveFile(string pathPdf, string docCode, string nameFile)
        {
            var fileInfo = new FileInfo(pathPdf);
            var name = Path.GetFileName(fileInfo.Name);
            var index = name.IndexOf("_", StringComparison.Ordinal);
            var file = new Core.Contents.File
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
        private void MoveAnnex(Core.Contents.File file, Document doc)
        {
            doc.AddChildren(doc.MainFile);

            file.Parent = doc;
            doc.MainFile = file;

            SetDocumentFormatField(doc);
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
        private bool ValidateCodeImport(ImporterLog importerLog, string code)
        {

            try
            {
                var yyyy = code.Substring(0, 4);
                var dependency = code.Substring(4, 3);
                if (!dependency.Equals(importerLog.Dependency))
                {
                    return false;
                }
                var Class = code.Substring(code.Length - 1, 1);
                if (Class != importerLog.Class)
                {
                    return false;
                }
                if (!string.IsNullOrEmpty(importerLog.Consecutive))
                {

                    if (!importerLog.GetConsecutive.Contains(int.Parse(code.Substring(7, 6))))
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    if (int.Parse(code.Substring(7, 6)) >= importerLog.NumeroMin && int.Parse(code.Substring(7, 6)) <= importerLog.NumeroMax)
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
        private Tuple<bool, bool, List<string>> GetUpdatedDocumentValidated(XmlDocumentSerializer documentSerialized, Document document, bool IsValid, List<string> message, string idTempTemplate, string TempFilesPath, string FilesPath)
        {
            try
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

                // MainFile
                //Se asigna el anexo principal si el documento no es record o si le van a anular el record o si no tiene ningún archivo asignado
                if (!string.IsNullOrEmpty(documentSerialized.MainFile))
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
                    Core.Contents.File file = new Core.Contents.File();
                    (file, message) = SaveMainFile(documentSerialized.MainFile, idTempTemplate, TempFilesPath, FilesPath, message, documentSerialized.Author);
                    if (file != null)
                    {

                        document.MainFile = null;
                        document.MainFile = file;
                    }
                }

                (IsValid, message) = CommonOperations(documentSerialized, document, false, IsValid, message);
                bool validatefolder;
                (validatefolder, IsValid, message) = ValidateAndSetFolder(documentSerialized, document, IsValid, message);
                // folder
                return new Tuple<bool, bool, List<string>>(validatefolder, IsValid, message);
            }
            catch (Exception e)
            {
                message.Add($"Message ---\n{e.Message}</br>" +
                                    $"\nStackTrace ---\n{e.StackTrace}");
                return new Tuple<bool, bool, List<string>>(false, false, message);
            }
        }
        private Tuple<bool, bool, List<string>> ValidateAndSetFolder(XmlDocumentSerializer documentSerialized, Document document, bool IsValid, List<string> message)
        {

            var rebuildPermissions = false;
            try
            {
                //Si el código viene vacio entonces solo se asigna el defautl cuando aún no tiene ninguno asignado.
                if (string.IsNullOrEmpty(documentSerialized.Folder))
                {
                    if (document.Folder == null)
                    {
                        var folder = document.EntityType != null ? ((DocumentType)document.EntityType).DefaultFolder : DocumentService.GetFolder(Folder.InboxCode);


                        document.Folder = folder;

                    }
                }
                else
                {
                    var newFolder = DocumentService.GetFolder(documentSerialized.Folder);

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
                            document.Folder = newFolder;

                        }
                    }
                }

                if (document.Folder != null && document.Folder.IsClosed)
                {
                    IsValid = false;
                    message.Add(string.Format("No se puede dar de alta documentos en la carpeta cerrada {0}.", document.Folder.Name));
                }

                return new Tuple<bool, bool, List<string>>(rebuildPermissions, IsValid, message);
            }
            catch (Exception e)
            {
                message.Add($"Message ---\n{e.Message}</br>" +
                                    $"\nStackTrace ---\n{e.StackTrace}");
                return new Tuple<bool, bool, List<string>>(rebuildPermissions, false, message);
            }
            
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
        private Core.Contents.File GetFile(Guid code)
        {
            if (FileCache == null)
            {
                FileCache = new Dictionary<string, Core.Contents.File>();
            }

            if (FileCache.ContainsKey(code.ToString()))
            {
                return FileCache[code.ToString()];
            }

            Core.Contents.File file = ContentService.GetFile(code);

            if (file != null)
            {
                FileCache.Add(code.ToString(), file);
            }

            return file;
        }
        private Core.Template.Template GetTemplate(Guid code)
        {
            if (TemplateCache == null)
            {
                TemplateCache = new Dictionary<string, Core.Template.Template>();
            }

            if (FileCache.ContainsKey(code.ToString()))
            {
                return TemplateCache[code.ToString()];
            }

            Core.Template.Template template = TemplateService.GetTemplate(code);

            if (template != null)
            {
                TemplateCache.Add(code.ToString(), template);
            }

            return template;
        }
        /// <summary>
        /// Validaciones comunes al alta y a la edición
        /// </summary>        
        private Tuple<bool, List<string>> CommonOperations(XmlDocumentSerializer documentSerialized, Document document, bool IsNew, bool IsValid, List<string> message)
        {
            try
            {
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
                    if (document.Title == null)
                    {
                        document.Title = new CultureString(Thread.CurrentThread.CurrentUICulture.Name, documentSerialized.Title);
                    }
                    else
                    {
                        document.Title.AddValue(Thread.CurrentThread.CurrentUICulture.Name, documentSerialized.Title);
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
                        document.Language = documentSerialized.Language;
                    }
                    else
                    {
                        IsValid = false;
                        message.Add(string.Format("La cultura {0} no es una cultura reconocida", documentSerialized.Language));
                    }
                }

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
                // Keywords
                SetDocumentKeywords(documentSerialized, document);
                return new Tuple<bool, List<string>>(IsValid, message);
            }
            catch (Exception e)
            {
                message.Add($"Message ---\n{e.Message}</br>" +
                                    $"\nStackTrace ---\n{e.StackTrace}");
                return new Tuple<bool, List<string>>(false, message);
            }
            // Título
            
        }

        /// <summary>
        /// Establece las palabras clave si existen en el sistema
        /// </summary>
        private void SetDocumentKeywords(XmlDocumentSerializer documentSerialized, Document document)
        {
            document.Keywords.Clear();
            if (string.IsNullOrEmpty(documentSerialized.KeyWords)) return;
            foreach (var keywordName in documentSerialized.KeyWords.TrimEnd(',').Trim().Split(','))
            {
                if (string.IsNullOrEmpty(keywordName)) continue;

                var keyword = DocumentService.GetKeyword(keywordName);

                if (keyword != null)
                {
                    document.Keywords.Add(keyword);
                }
                else
                {
                    var key = new Keyword();
                    key.Word = new CultureString(CultureInfo.CurrentUICulture.Name, keywordName);
                    key.Code = key.Word.SingleString;
                    key.Name = key.Word.SingleString;
                    key.Definition = new CultureString(CultureInfo.CurrentUICulture.Name, "keyword creada desde el importador de documentos");
                    DocumentService.SaveKeyword(key);
                    document.Keywords.Add(key);
                }
            }
        }

        public string ChangeDocumentType(Document document, string documentTypeCode)
        {
            var errores = "";
            try
            {
                var allDocumentVersions = documentService.GetAllDocumentVersions(document.Code);
                var documentType = GetDocumentType(documentTypeCode);
                var result = new ChangeEntityTypeResult { IsSuccess = true };
                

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

                    var existState = GetAllStates(documentType.AssociatedWorkflow).Any(x => x.StateName == doc.WorkflowState);

                    // Si el workflow del nuevo tipo es diferente, ejecutamos acciones
                    if (isAnotherWorkflow && !existState)
                    {
                        var initialState = WorkflowService.GetAllPossibleInitialStates(doc).FirstOrDefault();

                        if (initialState != null)
                        {
                            doc.WorkflowState = initialState.StateName;
                        }

                        var context = new WorkflowContextBase(doc.WorkflowState, string.Empty, HttpContext.User)
                        {
                            Comments = new CultureString("es-ES", "Nuevo workflow"),
                            Content = doc
                        };

                        var contextResult = WorkflowService.OnCreateItemWithWorkflow(doc, context);

                        if (contextResult.IsExceptionThrown)
                        {
                            result.IsSuccess = false;
                            result.Message = string.Format("{0} V. {1}: Ha habido un error al ejecutar alguna acción o guarda del worklfow al cambiar el tipo: {2}",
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
                    documentService.SaveDocument(doc, false,false);

                    if (result.IsSuccess)
                    {
                        var userName = HttpContext != null ? HttpContext.User.Identity.Name : string.Empty;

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
                            Ip = System.Web.Hosting.HostingEnvironment.IsHosted && HttpContext != null ? HttpContext.Request.UserHostAddress : "127.0.0.1",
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
            }
            catch (Exception e)
            {
                return $"Message ---\n{e.Message}</br>" +
                                    $"\nStackTrace ---\n{e.StackTrace}";
            }
            
            return errores;
        }

        private string ApplyTransition(Document doc, XmlDocumentSerializer docSer)
        {
            try
            {
                
                if (!string.IsNullOrEmpty(docSer.ApplyTransitions))
                {
                    var transiciones = WorkflowService.GetWorkflowTransitions(HttpContext.User, doc, null);
                    foreach (var transitionInfo in transiciones)
                    {
                        var exprRegular = new Regex(@"^" + docSer.ApplyTransitions + "$").IsMatch(transitionInfo.TransitionName);
                        if (exprRegular && !transitionInfo.GuardFails)
                        {
                            var contextWf = new WorkflowContextBase(doc.WorkflowState, transitionInfo.TransitionName, HttpContext.User);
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
            catch (Exception e)
            {
                return e.Message;
            }
            
        }
    }

    


}
