

namespace Adapting.Document.Controllers
{
    using Adapting.Common.Attributes;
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
    using Adapting.Core.Web.Controllers;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Adapting.Core.Workflow;
    using Adapting.Document.Domain;
    using Adapting.Document.Serializers;
    using Adapting.Document.Services;
    using Adapting.Network.Models;
    using Adapting.Network.Services;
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
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Diagnostics;
    using System.Drawing;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Security.Principal;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Threading;
    using System.Web.Mvc;
    using System.Xml;
    using System.Xml.Serialization;
    using File = Adapting.Core.Contents.File;
    [Area("Document")]
    [ManagesEntity("AdvancedImporterValidate")]
    [HandlerSerializerNotFound("Error", Order = 1)]
    public class AdvancedImporterValidateController : BaseController<DataImporterModel>
    {
        public bool IsTest = true;
        public IAuditService auditService { get; set; }
        private IAuditService AuditService { get { return this.auditService ?? (this.auditService = ServiceLocator.Current.GetInstance<IAuditService>()); } }
        private IWorkflowService workflowService;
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
        public IContentService contentService { get; set; }
        private IContentService ContentService { get { return this.contentService ?? (this.contentService = ServiceLocator.Current.GetInstance<IContentService>()); } }

        private IUserService userServices;
        private IUserService UserServices { get { return this.userServices ?? (this.userServices = ServiceLocator.Current.GetInstance<IUserService>()); } }
        private IImporterLogService importlogServices;
        private IImporterLogService ImporterLogService { get { return this.importlogServices ?? (this.importlogServices = ServiceLocator.Current.GetInstance<IImporterLogService>()); } }
        public IDocumentService documentService { get; set; }

        private IDocumentService DocumentService { get { return this.documentService ?? (this.documentService = ServiceLocator.Current.GetInstance<IDocumentService>()); } }

        public ICustomFieldService customfieldservice { get; set; }
        private IUserService _userService;

        
        private IUserService UserService
        {
            get { return this._userService ?? (this._userService = ServiceLocator.Current.GetInstance<IUserService>()); }
        }

        private ICustomFieldService CustomFieldService { get { return this.customfieldservice ?? (this.customfieldservice = ServiceLocator.Current.GetInstance<ICustomFieldService>()); } }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("View")]
        [IsVisible]
        public ActionResult AdvancedImportValidate(string entity, string overwrite, string batch)
        {
            var model = new AdvancedImportValidateModel
            {
                IsImportValid = false,
                init=1,
                Entities = LoadEntitiesAdvanced(KnowTypes.ImportableTypes),
                AjaxEntities = LoadEntitiesAdvanced(KnowTypes.ImportableAjaxTypes),
                PageInfo = new PageInfo { Title = this.Resource("Core, Import") }
            };

            return View("AdvancedImportValidate", model);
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
        private Domain.Document GetDocument(string code)
        {
            return DocumentService.ExistDocument(code) ? DocumentService.GetDocument(code) : null;
        }
        
        public Tuple<File,bool, List<string>> SaveMainFile(string path,bool IsValid,bool IsTest,List<string> message, string TempFilesPath="",string FilesPath="",string ImportCode="")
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

            if (!System.IO.File.Exists(fullPath))
            {
                if (!System.IO.File.Exists(datafullPath))
                {
                   return new Tuple<File, bool, List<string>>(null, IsValid, message);
                }
            }
            return new Tuple<File, bool, List<string>>(null, IsValid, message);
        }
        private Tuple<Document, bool, List<string>> GetNewDocumentValidated(XmlDocumentSerializer documentSerialized, bool IsValid, bool IsTest, List<string> message, string TempImportPath = "")
        {
            var document = documentSerialized.GetDocument();
            document.EntityType = !string.IsNullOrEmpty(documentSerialized.DocumentType) ? GetDocumentType(documentSerialized.DocumentType) : null;

            if (document.EntityType == null)
            {
                message.Add(string.Format("<em><span style='color: red;'>{1}</span> No existe el tipo documental {0}. </em>", documentSerialized.DocumentType, this.Resource("Messages, ErrorImport")));
            }
            else
            {
                if (document.EntityType.IsLocked)
                {
                    message.Add(string.Format("<em><span style='color: red;'>{1}</span> No se puede dar de alta documentos en el tipo documental bloqueado {0}.</em>", document.EntityType.Name.ToString(), this.Resource("Messages, ErrorImport")));
                }
                // MainFile
                if (!string.IsNullOrEmpty(documentSerialized.MainFile))
                {
                    (_, IsValid, message) = SaveMainFile(documentSerialized.MainFile, IsValid, IsTest, message);
                }              
            }
            (IsValid, message) = CommonOperations(documentSerialized, document, true, IsValid, IsTest, message);
            // Folder
            (IsValid, message) = ValidateAndSetFolder(documentSerialized, document, IsTest, IsValid, message);

            // Modo de alta
            try
            {
                document.Mode = (DocumentRegistryMode)Enum.Parse(typeof(DocumentRegistryMode), documentSerialized.Mode);
            }
            catch (Exception)
            {
                document.Mode = DocumentRegistryMode.Normal;
            }
            document.VersionSerieId = Guid.NewGuid();

            document.VersionLabel = documentSerialized.VersionCode != null ? documentSerialized.VersionCode : "1.0";
            document.VersionDetail = "Original document";
            document.IsActiveVersion = true;

            return new Tuple<Document, bool, List<string>>(document, IsValid, message);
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

            htmlMessage = "<span>" + htmlMessage + "</p>";
            return htmlMessage;


        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        [IsVisible]

        public ActionResult AdvancedImportValidate(AdvancedImportValidateModel model)
        {
            var Message = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(model.ImportId) || model.Xml != null)
                {
                    ImporterLog ImportId = ImporterLogService.GetImport(model.ImportId);
                    if (ImportId != null)
                    {
                        bool IsValidImportId = true;

                        switch (ImportId.StateImport)
                        {
                            case (int)StateImport.Generate:
                                IsValidImportId = false;
                                Message = this.Resource("Messages, StateGenerate");
                                break;
                            case (int)StateImport.Executed:
                                IsValidImportId = true;
                                Message = this.Resource("Messages, StateExecuted");
                                break;
                            case (int)StateImport.Failed:
                                IsValidImportId = false;
                                Message = this.Resource("Messages, StateFailed");
                                break;
                            case (int)StateImport.Completed:
                                IsValidImportId = false;
                                Message = this.Resource("Messages, StateCompleted");
                                break;
                            default:
                                IsValidImportId = true;
                                break;
                        }
                        if (IsValidImportId)
                        {
                            model.AjaxEntities = LoadEntitiesAdvanced(KnowTypes.ImportableAjaxTypes);
                            model.Entities = LoadEntitiesAdvanced(KnowTypes.ImportableTypes);
                            bool final = false;
                            bool IsValid = true;
                            var ImportMessages = new List<string>();
                            var DocumentsToClone = new Dictionary<Domain.Document, string>();
                            var importCount = 0;
                            int importTotal = 1;
                            model.fin = model.init + model.batchsize - 1;
                            const int batchSize = 0;
                            var timer = Stopwatch.StartNew();
                            ImportMessages.Clear();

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
                                IsValid = false;
                            }
                            catch (XmlException ex)
                            {
                                ImportMessages.Add(string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, ex.InnerException.Message));
                                IsValid = false;
                            }
                            catch (InvalidOperationException ex)
                            {
                                IsValid = false;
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
                            if (documentsSerialized != null)
                            {
                                importTotal = documentsSerialized.Documents.Count;
                                if (ImportId.Solicited != importTotal)
                                {
                                    return Json(new
                                    {
                                        initial = model.init,
                                        batchSizeValue = batchSize,
                                        final = true,
                                        valid = IsValid,
                                        message = "el total de Documentos validados no coincide con el total de codigos generados en la solicitud del importador",
                                    });
                                }
                                ImportMessages.Add(this.SendMessageWithMoreInfo("(" + model.init + "-" + (model.fin <= importTotal ? model.fin : importTotal) + " / " + importTotal + ") Iniciando...", batchSize, model.init, importTotal, importCount, true ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));
                                foreach (var documentSerialized in documentsSerialized.Documents)
                                {
                                    try
                                    {
                                        importCount++;
                                        if (model.fin != 0 && (model.init > importCount || importCount > model.fin)) continue;
                                        if (model.fin != 0 && importCount > model.fin) break;
                                        if (documentSerialized.Code.IsNullOrEmpty())
                                        {
                                            documentSerialized.Code = "";
                                            ImportMessages.Add(string.Format("<em><span style='color: red;'>{0}</span>No Existe un Codigo para este documento</em>", this.Resource("Messages, ErrorImport")));
                                            IsValid = false;
                                        }
                                        else
                                        {
                                            ImportMessages.Add(string.Format("Comprobando los datos del documento {0}", documentSerialized.Code));
                                        }
                                        if (!ValidateCodeImport(ImportId, documentSerialized.Code))
                                        {
                                            ImportMessages.Add(string.Format("<em><span style='color: red;'>{1}</span> El Codigo {0} no coincide con los generados para esta importacion</em>", documentSerialized.Code, this.Resource("Messages, ErrorImport")));
                                            IsValid = false;
                                        }
                                        var document = GetDocument(documentSerialized.Code);
                                        bool rebuildPermissions = false;
                                        bool isNew = document == null;
                                        //si viene sin codigo se pregunta si el importid es igual al ultimo documento guardado 
                                        var actions = documentSerialized.Actions;
                                        var importId = actions.FirstOrDefault(x => x.Key.ToLower() == "importid");
                                        if (isNew)
                                        {
                                            if (!importId.Value.IsNullOrEmpty() && importId.Value != "0")
                                            {
                                                // El documento no existe, se trata de un alta de documento
                                                (document, IsValid, ImportMessages) = GetNewDocumentValidated(documentSerialized, IsValid, IsTest, ImportMessages);
                                                rebuildPermissions = true;
                                            }
                                        }
                                        else
                                        {
                                            // El documento ya existe, comprobamos si se ha indicado actualizar sus datos
                                                // Actualización del documento
                                                (rebuildPermissions, IsValid, ImportMessages) = GetUpdatedDocumentValidated(documentSerialized, document, IsValid, IsTest, ImportMessages);
                                                ImportMessages.Add(string.Format("<em><span style='color: red;'>{1}</span> Ya existe un documento con código {0} en el sistema. </em>",
                                                                                  documentSerialized.Code, this.Resource("Messages, ErrorImport")));
                                        }
                                        // Validamos y actualizamos Roles, Organizaciones y Metadatos
                                        var documentType = documentService.GetDocumentType(documentSerialized.DocumentType);
                                        if (documentType==null)
                                        {
                                            ImportMessages.Add($"<em><span style='color: red;'>{this.Resource("Messages, ErrorImport")}</span> No existe el tipo documental indicado {documentSerialized.DocumentType}</em>");
                                        }
                                        // Metadatos
                                        var resultMetadata = CustomFieldService.SetSerializedMetadata(documentSerialized.Metadata, document, documentType, IsTest);
                                        if (resultMetadata != null)
                                        {
                                            foreach (var message in resultMetadata.WarningMessages)
                                            {
                                                ImportMessages.Add($"<em><span style='color: red;'>{this.Resource("Messages, ErrorImport")}</span> {message}</em>");
                                            }
                                        }  
                                        //workflowstate TODO::validar que pueda cambiar de estado, y que el estado sea uno de los permitidos
                                        if (!string.IsNullOrEmpty(documentSerialized.WorkflowState) && !documentSerialized.WorkflowState.Equals("[ResetWorkflow]"))
                                        {
                                            var workflow = GetWorkflow(document.WorkflowId) ?? document.EntityType.AssociatedWorkflow;
                                            if (workflow != null)
                                            {
                                                var states = GetAllStates(workflow);
                                                var exist = states.Any(x => x.StateName == documentSerialized.WorkflowState);
                                                if (!exist)
                                                {
                                                    ImportMessages.Add(string.Format("<em><span style='color: red;'>{2}</span> No existe el estado ({0}) en el workflow ({1}).</em>",
                                                                                        documentSerialized.WorkflowState, workflow.Name.ToString(), this.Resource("Messages, ErrorImport")));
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
                                                ImportMessages.Add(string.Format("<em><span style='color: red;'>{1}</span> No existe la clase {0}.</em>", documentSerialized.Class, this.Resource("Messages, ErrorImport")));
                                            }
                                        }
                                        else
                                        {
                                            if (IsTest)
                                            {
                                                var messagecreateHolder = string.Empty;
                                                bool crearHolder = false;
                                                //Se revisa si se va a incluir dentro del holder de un expediente y si se puede hacer
                                                var casefolder = document.Folder as CaseFolder;
                                                if (!string.IsNullOrEmpty(documentSerialized.CaseFolderElementCode) && casefolder != null && casefolder.CaseFolderHolders != null)
                                                {
                                                    var cfe = documentService.GetCaseFolderElement(documentSerialized.CaseFolderElementCode);
                                                    if (cfe == null)
                                                    {
                                                        ImportMessages.Add(string.Format("<em><span style='color: red;'>{1}</span> No existe el holder {0}.</em>", documentSerialized.CaseFolderElementCode, this.Resource("Messages, ErrorImport")));
                                                    }
                                                    if (cfe != null && cfe.DocumentType.Equals(document.EntityType))
                                                    {
                                                        // Obtengo los huecos libres que quedan
                                                        var caseFolderHolder = DocumentService.FindAllCaseFoldeHolders().FirstOrDefault(x => x.CaseFolder.Code == document.Folder.Code && x.CaseFolderElement.Code == documentSerialized.CaseFolderElementCode);
                                                        //Validamos si el entityType del xml es diferente del casefolderType
                                                        if (document.Folder.EntityType.Id != cfe.CaseFolderType.Id)
                                                        {
                                                            ImportMessages.Add(string.Format("<em><span style='color: Red;'>{3}</span> No se asignara al holder {0} debido a que su tipo ({1}) no coincide con el del Folder ({2}).</em>", documentSerialized.CaseFolderElementCode, cfe.CaseFolderType.Code, document.Folder.EntityType.Code, this.Resource("Messages, ErrorImport")));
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
                                                                        if (cfh.Any(x => x.Document == null))
                                                                        {
                                                                            messagecreateHolder = string.Format("<em><span style='color: red;'>{1}</span> No se asignara al holder {0} debido a que el expediente no lo permite.</em>", documentSerialized.CaseFolderElementCode, this.Resource("Messages, ErrorImport"));
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            if (!crearHolder)
                                                            {
                                                                if (isNew)
                                                                {
                                                                    ImportMessages.Add(string.Format("<em><span style='color: Red;'>{1}</span> No se creara el documento debido a que la cardinalidad del holder {0} está completa</em>", documentSerialized.CaseFolderElementCode, this.Resource("Messages, ErrorImport")));
                                                                }
                                                                else
                                                                {
                                                                    if (!messagecreateHolder.Equals("")) ImportMessages.Add(messagecreateHolder);
                                                                }
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (cfe != null)
                                                        {
                                                            ImportMessages.Add(string.Format("<em><span style='color: red;'>{3}</span> No se asignó al holder {0} debido a que su tipo ({1}) no coincide con el del documento ({2}).</em>", documentSerialized.CaseFolderElementCode, cfe.DocumentType.Code, document.EntityType.Code, this.Resource("Messages, ErrorImport")));
                                                        }
                                                        else
                                                        {
                                                            ImportMessages.Add(string.Format("<em><span style='color: red;'>{1}</span> No se asignó al holder {0} debido a que su tipo No Existe.</em>", documentSerialized.CaseFolderElementCode, this.Resource("Messages, ErrorImport")));
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    if (!string.IsNullOrEmpty(documentSerialized.CaseFolderElementCode) && casefolder == null)
                                                    {
                                                        ImportMessages.Add(string.Format("<em><span style='color: red;'>{1}</span> El folder con codigo {0} no es un CaseFolder o no existe</em>", documentSerialized.Folder, this.Resource("Messages, ErrorImport")));
                                                    }
                                                    else
                                                    {
                                                        if (document.MainFile != null)
                                                        {
                                                            bool status = VerificMainFile(document);
                                                            if (!status)
                                                            {
                                                                ImportMessages.Add(string.Format("<em><span style='color: red;'>{0}</span> El fichero presenta errores</em>", this.Resource("Messages, ErrorImport")));
                                                            }
                                                        }
                                                    }
                                                }
                                                if (!string.IsNullOrEmpty(documentSerialized.ExternalCaseFolderCodeForReference))
                                                {
                                                    if (documentSerialized.ExternalCaseFolderCodeForReference.ToLower() == "[null]")
                                                    {
                                                        documentSerialized.ExternalCaseFolderCodeForReference = string.Empty;
                                                    }
                                                    else
                                                    {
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
                                                            ImportMessages = MultipleReferences(listCaseFolderFound, document.Code, ImportMessages);
                                                        }
                                                    }
                                                }
                                                // AnnexFile: Cada vez que lea la ruta, crea un nuevo anexo
                                                if (!string.IsNullOrEmpty(documentSerialized.AnnexFile))
                                                {
                                                    // Asociamos el archivo al documento
                                                    (IsValid, ImportMessages) = SaveSecondAnnexFileAdvancedImport(document, documentSerialized.AnnexFile, documentSerialized.AnnexAutor, documentSerialized.AnnexDescription, documentSerialized.AnnexDateCreated, documentSerialized.Author, IsValid, IsTest, ImportMessages);
                                                }
                                                ImportMessages.Add(this.SendMessageWithMoreInfo("Validado documento con código: " + document.Code, batchSize, model.init, importTotal, importCount, false ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));
                                            }
                                        }

                                    }
                                    catch (Exception e)
                                    {
                                        IsValid = false;
                                        ImportMessages.Add($"\nMessage ---\n{e.Message}" +
                                            $"\nStackTrace ---\n{e.StackTrace}");
                                    }
                                    ImportMessages.Add("</br> ");
                                }
                                final = (importTotal <= model.fin || model.fin == 0);
                            }
                            else
                            {
                                IsValid = false;
                                final = true;
                                ImportMessages.Add(this.SendMessageWithMoreInfo("Error = No hay Documentos", batchSize, model.init, importTotal, importCount, false ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement));

                            }

                            timer.Stop();

                            var totalTime = GetTotalTime(timer.ElapsedMilliseconds);

                            if (final)
                            {
                                ImportMessages.Add(string.Format("Fin de la validación ({1}). Se habrían validado un total de {0}{2} documentos", string.Empty, totalTime, importTotal));
                            }
                            
                            var htmlMessage = "";
                            if (ImportMessages.Any())
                            {
                                htmlMessage = string.Join("</br> ", ImportMessages);
                            }
                            var result = new
                            {
                                valid = IsValid,
                                initial = model.init + model.batchsize,
                                batchSizeValue = batchSize,
                                final,
                                message = htmlMessage,
                            };
                            model.ResultMessages = ImportMessages;
							
                            if (IsValid) {
                                if (ImportId.StateImport != (int)StateImport.Validate)
                                {
                                    ImportId.StateImport = (int)StateImport.Validate;
                                    ImportId.DateModified = DateTime.Now;
                                    importlogServices.SaveImport(ImportId);
                                }
                            }
                            else
                            {
                                    ImportId.StateImport = (int)StateImport.Generate;
                                    ImportId.DateModified = DateTime.Now;
                                    importlogServices.SaveImport(ImportId);
                            }
                            

                            return Json(result, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            return Json(new
                            {
                                initial = model.init,
                                batchSizeValue = model.batchsize,
                                final = true,
                                message = "No se puede Importar porque no ha sido descargado los codigos solicitados para la importacion",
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
                            message = "No existe el Id de importacion, verifique y vuelva a intentarlo",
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
                        message = "Campo ImportId  e Fichero XML no pueden estar vacio",
                        IsValid = false,
                    });
                    
                }

            }
            catch (Exception e)
            {
                return Json(new
                {
                    initial = model.init,
                    batchSizeValue = model.batchsize,
                    final = true,
                    message = $"\nMessage ---\n{e.Message}" +
                                $"\nHelpLink ---\n{e.HelpLink}" +
                                $"\nSource ---\n{e.Source}" +
                                $"\nStackTrace ---\n{e.StackTrace}" +
                                $"\nTargetSite ---\n{e.TargetSite}",
                    IsValid = false,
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
                ContentService.SaveFile(file, true);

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
                var dataPath = ConfigurationManager.AppSettings["UNCDataAnexosSec"];

                var datafullPath = Path.Combine(string.Empty/*TempFilesPath*/, path);

                var fileDataFullPath = Path.Combine(dataPath, path);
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
                   return new Tuple<bool, List<string>>(IsValid, message);
                }

                return new Tuple<bool, List<string>>(IsValid, message);
            }
            catch (Exception)
            {
                return new Tuple<bool, List<string>>(IsValid, message);
            }

        }
        /// <summary>
        /// toma un fichero y lo agrega como anexxo secundario, tiene en cuenta el formato del fichero segun los permitidos
        /// por abox en la parametrizacion
        /// </summary>
        /// <spanaram name="doc">Documento al cual se agregara el anexo secundario </param>
        /// <spanaram name="fileWin">ruta del archivo fisico</param>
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
        public List<string> MultipleReferences(List<CaseFolder> caseFolders, string Code,List<string>message)
        {

            var CodeHolder = DocumentSettings.Current.CodeHolderForReferenceMultiple;
            var Doc = this.DocumentService.GetDocument(Code);
            string registroError = string.Empty;

            if (Doc != null)
            {
                if (DocumentService.IsGreaterThanLimit(caseFolders.Count()))
                {
                    message.Add($"<em><span style='color: red;'>{this.Resource("Messages, ErrorImport")}</span> Se ha superado la cantidad maxima de referencias multiples.</em>");
                    return new List<string>(message);
                }

                foreach (var expt in caseFolders)
                {
                    string errorMessage = string.Empty;

                    if (expt is CaseFolder)
                    {

                        if (expt.IsClosed)
                        {
                            message.Add(string.Format("<em><span style='color: Red;'{3}</span>{0} : {1} [{2}]  esta cerrado </em>", this.Resource("Messages, TheExpedient"), expt.Name.ToString(), expt.Code.ToString(), this.Resource("Messages, ErrorImport")));
                            return new List<string>(message);
                        }

                        if (expt.CaseFolderHolders != null && expt.CaseFolderHolders.Count() != 0)
                        {
                            var docHolder = expt.CaseFolderHolders.FirstOrDefault(x => x.Document.Id == Doc.Id);

                            if (docHolder != null)
                            {
                                message.Add(string.Format("<em><span style='color: Red;'>{2}</span>" + this.Resource("Messages, DocumentExistsReferencesExp") + " {0} [{1}] </em>", expt.Name.ToString(), expt.Code.ToString(), this.Resource("Messages, ErrorImport")));
                                return new List<string>(message);
                            }
                        }
                        var CaseFolderElements = GetFolderElementByCaseFolderRegex(CodeHolder, expt);

                        foreach (var item in CaseFolderElements.OrderBy(x => x.Name))
                        {

                            var holder = new CaseFolderHolder
                            {
                                Document = null,
                                CaseFolder = DocumentService.GetCaseFolder(expt.Id),
                                CaseFolderElement = item,
                                IsReference = false,
                                IsLabeled = false
                            };

                            string msg = ValidateReferenceCaseFolderHolder(expt, holder, Doc);


                            if (msg != string.Empty)
                            {
                                message.Add(string.Format("<span style='color: Red;'>{3}</span>{0} [{1}] : {2} <br>", expt.Name, expt.Code, msg, this.Resource("Messages, ErrorImport")));
                            }

                        }

                        if (CaseFolderElements.Count() == 0)
                        {
                            message.Add(string.Format("<em><span style='color: red;'>{3}</span> No se encontro Holder que coincida con la expresión: {0}, en el expediente: {1} [{2}]  </em> ", CodeHolder.ToString(), expt.Name.ToString(), expt.Code.ToString(), this.Resource("Messages, ErrorImport")));
                        }

                    }
                }

                if (string.IsNullOrEmpty(registroError))
                {
                    return new List<string>(message);
                }
                else
                {
                    new List<string>(message);
                }
            }
            else
            {
                new List<string>(message);
            }

            return new List<string>(message);
        }
        private IEnumerable<StateInfo> GetAllStates(Core.Workflow.Workflow workflow)
        {
            var states = WorkflowService.GetAllStates(workflow);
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

        private DocumentType GetDocumentType(string code)
        {


            var documentType = DocumentService.GetDocumentType(code);

            if (documentType != null)
            {
                return documentType;
            }
            return null;


        }
        private Tuple<Domain.Document, bool, List<string>> GetNewDocumentValidated(XmlDocumentSerializer documentSerialized, bool IsValid, List<string> message, string idTempTemplate, string TempFilesPath, string FilesPath, string TempImportPath = "")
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
                                document.FileAnnexes.Add(mainFile);
                            }

                        }
                        var file = SaveMainFile(documentSerialized.MainFile, idTempTemplate, TempFilesPath, FilesPath);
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
            (IsValid, message) = CommonOperations(documentSerialized, document, true, IsValid,IsTest, message);
            // Folder
            (IsValid, message) = ValidateAndSetFolder(documentSerialized, document,IsTest, IsValid, message);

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

            return new Tuple<Domain.Document, bool, List<string>>(document, IsValid, message);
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
        private Tuple<bool, List<string>> UpdateIsRecord(XmlDocumentSerializer documentSerialized, Document document, bool IsTest, bool IsValid, List<string> message)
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
                else
                {
                    var isRecord = Boolean.Parse(documentSerialized.IsRecord);
                    if (document.IsRecord != isRecord)
                    {
                        if (isRecord)
                        {
                            if (document.MainFile == null)
                            {
                                IsValid = false;
                                message.Add("El documento debe tener un anexo principal asignado para poder ser convertido a record");
                            }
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
                                message.Add(string.Format("El valor {0} del campo IsRecord, no tiene un formato Booleano.", documentSerialized.IsRecord));
                            }
                        }
                    }
                }
            }
            return new Tuple<bool, List<string>>(IsValid, message);
        }
        /// <summary>
        /// Busca el workflow en la caché, si no está la busca en BD
        /// </summary>
        private Core.Workflow.Workflow GetWorkflow(Guid guid)
        {
            var workflow = WorkflowService.GetWorkflow(guid);

            return workflow;
        }
        public Core.Contents.File SaveMainFile(string path, string idTempTemplate, string tempFilesPath, string filesPath)
        {
            try
            {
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
                                Language = CultureInfo.CurrentCulture.IetfLanguageTag
                            };

                            var savedFile = ContentService.SaveFile(file);

                            // Lo almacenamos en el directorio definitivo
                            RepositoryService.GetRepository(DocumentModule.DocumentRepository).SaveContent(fileStream, file);
                            fileStream.Close();
                            return savedFile;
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
                        Language = CultureInfo.CurrentCulture.IetfLanguageTag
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
            }
            catch (Exception)
            {
                return null;
            }

        }
        private Domain.Document RelateDocToDocuments(Domain.Document doc, string documentcodes)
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

            var documents = new List<Domain.Document>();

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

        private string ValidateReferenceCaseFolderHolder(CaseFolder caseFolder, CaseFolderHolder holder, Domain.Document document)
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

        private string ConvertToPDFA(Domain.Document doc)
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
                    break;
            }
            return "ok";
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
        private void MoveAnnex(Core.Contents.File file, Domain.Document doc)
        {
            doc.AddChildren(doc.MainFile);

            file.Parent = doc;
            doc.MainFile = file;

            SetDocumentFormatField(doc);
        }

        private void SetDocumentFormatField(Domain.Document document)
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

        private string ApplyTransitionDirect(Domain.Document doc, XmlDocumentSerializer docSer)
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
        private Tuple<bool, bool, List<string>> GetUpdatedDocumentValidated(XmlDocumentSerializer documentSerialized, Document document, bool IsValid, bool IsTest, List<string> message)
        {
            //documentType
            //Se cambia de primero el tipo documental, si así lo indica la importación, para que independientemente lo que el tipo diga, lo que prevalece es lo que diga la columna IsReport.
            if (!string.IsNullOrEmpty(documentSerialized.DocumentType) && document.EntityType.Code != documentSerialized.DocumentType)
            {
                var newDocumentType = GetDocumentType(documentSerialized.DocumentType);

                if (newDocumentType == null)
                {
                    message.Add(string.Format("<em><span style='color: red;'>{1}</span> No existe el tipo de documento {0}.</em>", documentSerialized.DocumentType, this.Resource("Messages, ErrorImport")));
                }
                else
                {
                    if (newDocumentType.IsLocked)
                    {
                            message.Add(
                            string.Format(
                            "<em><span style='color: red;'>{1}</span>No se puede asignar un tipo documental bloqueado (documento {0}) </em>",
                            documentSerialized.Code, this.Resource("Messages, ErrorImport")));
                    }
                }
            }

            // MainFile
            //Se asigna el anexo principal si el documento no es record o si le van a anular el record o si no tiene ningún archivo asignado
            if (!string.IsNullOrEmpty(documentSerialized.MainFile))
            {

                File file = new File();
                (file, IsValid, message) = SaveMainFile(documentSerialized.MainFile, IsValid, IsTest, message);

            }

            (IsValid, message) = CommonOperations(documentSerialized, document, false, IsValid, IsTest, message);
            (IsValid, message) = ValidateAndSetFolder(documentSerialized, document, IsTest, IsValid, message);
            // folder
            return new Tuple<bool, bool, List<string>>(false, IsValid, message);
        }
        private Tuple<bool, List<string>> ValidateAndSetFolder(XmlDocumentSerializer documentSerialized, Document document, bool IsTest, bool IsValid, List<string> message)
        {

            //Si el código viene vacio entonces solo se asigna el defautl cuando aún no tiene ninguno asignado.
            if (string.IsNullOrEmpty(documentSerialized.Folder))
            {

                   var folder = document.EntityType != null ? ((DocumentType)document.EntityType).DefaultFolder : this.GetFolder(Folder.InboxCode);

                        document.Folder = folder;
                
                message.Add($"<em><span style='color: red;'>{this.Resource("Messages, ErrorImport")}</span> No se ha indicado un folder</em>");
            }
            else
            {
                var newFolder = this.GetFolder(documentSerialized.Folder);

                if (newFolder == null)
                {
                    message.Add(string.Format("<em><span style='color: red;'>{1}</span> No existe ninguna carpeta con código {0}.</em>", documentSerialized.Folder, this.Resource("Messages, ErrorImport")));
                }
                else
                {
                    document.Folder = newFolder;
                }
            }

            if (document.Folder != null && document.Folder.IsClosed)
            {
                message.Add(string.Format("<em><span style='color: red;'>{1}</span>No se puede dar de alta documentos en la carpeta cerrada {0}.</em>", document.Folder.Name, this.Resource("Messages, ErrorImport")));
            }

            return new Tuple<bool, List<string>>(IsValid, message);
        }

        /// <summary>
        /// Busca la carpeta en la caché, si no está la busca en BD
        /// </summary>
        private Folder GetFolder(string code)
        {

            var folder = DocumentService.GetFolder(code);

            if (folder != null)
            {
                return folder;
            }

            return null;
        }

        /// <summary>
        /// Validaciones comunes al alta y a la edición
        /// </summary>        
        private Tuple<bool, List<string>> CommonOperations(XmlDocumentSerializer documentSerialized, Document document, bool IsNew, bool IsValid, bool IsTest, List<string> message)
        {
            // Título
            if (string.IsNullOrEmpty(documentSerialized.Title))
            {
                if (IsNew)
                {
                    message.Add(string.Format("<em><span style='color: red;'>{0}</span> Es obligatorio indicar el título del documento.</em>", this.Resource("Messages, ErrorImport")));
                }
            }
            // Keywords
            message.Add(SetDocumentKeywords(documentSerialized, document, IsTest));
            return new Tuple<bool, List<string>>(IsValid, message);
        }

        /// <summary>
        /// Establece las palabras clave si existen en el sistema
        /// </summary>
        private string SetDocumentKeywords(XmlDocumentSerializer documentSerialized, Document document, bool IsTest)
        {


            if (string.IsNullOrEmpty(documentSerialized.KeyWords)) return string.Empty;
            return string.Empty;
        }

        public string ChangeDocumentType(Domain.Document document, string documentTypeCode)
        {
            var errores = "";
            try
            {
                var allDocumentVersions = documentService.GetAllDocumentVersions(document.Code);
                var documentType = documentService.GetDocumentType(documentTypeCode);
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

                    var existState = WorkflowService.GetAllStates(documentType.AssociatedWorkflow).Any(x => x.StateName == doc.WorkflowState);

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
                    documentService.SaveDocument(doc, false);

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

        private string ApplyTransition(Domain.Document doc, XmlDocumentSerializer docSer)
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
        public Tuple<List<int>, int> ValidateGenerateCode(int Min, int Max, string Class, List<int> UseCode)
        {
            var Documents = documentService.FindAllDocuments().Where(x => x.DateCreated >= DateTime.Now.AddMinutes(-10));
            var Solicited = 0;
            foreach (var code in Documents.Where(x => x.Code.Substring(x.Code.Length - 1, 1) == Class))
            {
                if (int.Parse(code.Code.Substring(7, 6)) >= Min && int.Parse(code.Code.Substring(7, 6)) <= Max)
                {
                    Solicited++;
                    UseCode.Add(int.Parse(code.Code.Substring(7, 6)));
                }
            }
            return new Tuple<List<int>, int>(UseCode, Solicited);
        }
    }
}
