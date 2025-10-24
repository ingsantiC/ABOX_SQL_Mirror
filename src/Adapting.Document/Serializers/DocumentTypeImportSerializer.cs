using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Xml;
using System.Xml.Serialization;
using Adapting.Common.Culture;
using Adapting.Core.Contents;
using Adapting.Core.Metadata;
using Adapting.Core.Template;
using Adapting.Core.Workflow;
using Adapting.Document.Services;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Document.Serializers
{
    using Adapting.Common.Interfaces;
    using Adapting.Common.Logging;
    using Adapting.Common.Serializers;
    using Common.Attributes;
    using Domain;

    [Importable(typeof(DocumentType))]
    class DocumentTypeImportSerializer : HubImportSerializer, IImportSerializer
    {

        //Variables para importador masivo
        private int _init = 0;
        private int _fin = 0;
        private int _batchSize = 0;
        private int importCount = 0;
        private int importTotal = 1;
        private bool final;

        private readonly ILogger logger;

        private IDocumentService documentService;

        private IDocumentService DocumentService
        {
            get
            {
                return this.documentService
                       ?? (this.documentService = ServiceLocator.Current.GetInstance<IDocumentService>());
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

        private IContentService contentService;

        private IContentService ContentService
        {
            get
            {
                return this.contentService
                       ?? (this.contentService = ServiceLocator.Current.GetInstance<IContentService>());
            }
        }

        private ITemplateService templateService;

        private ITemplateService TemplateService
        {
            get
            {
                return this.templateService
                       ?? (this.templateService = ServiceLocator.Current.GetInstance<ITemplateService>());
            }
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

        /// <summary>
        /// Indica si se trata de una prueba de importación. No modificará nada de la BD.
        /// </summary>
        private bool IsTest { get; set; }

        private IList<string> WarningMessages { get; set; }

        private IList<string> Summary { get; set; }

        private IList<string> ImportMessages { get; set; }

        /// <summary>
        /// Indica si el documento actual que se esta importando es válido
        /// </summary>
        private bool IsValid { get; set; }

        /// <summary>
        /// Contiene el identificador de la importación. Utilizado desde importadores externos
        /// </summary>        
        private string ImportCode { get; set; }

        /// <summary>
        /// Cache para las carpetas, de modo que si hay varios tipos documentales a importar a la misma carpeta por defecto solo hacemos 1 consulta a bd
        /// Key = Código de carpeta, Value = Carpeta
        /// </summary>
        private IDictionary<string, Folder> FoldersCache { get; set; }

        /// <summary>
        /// Cache para los tipos documentales, de modo que si hay varios tipos documentales a importar como hija de otros tipos documentales solo hacemos 1 consulta a bd
        /// Key = Código del tipo documental, Value = Tipo documental
        /// </summary>
        private IDictionary<string, DocumentType> DocumentTypesCache { get; set; }

        /// <summary>
        /// Cache para los esquemas, de modo que si hay varios tipos documentales a importar con esquemas solo hacemos 1 consulta a bd
        /// Key = Código del esquema, Value = Esquema
        /// </summary>
        private IDictionary<string, Schema> SchemasCache { get; set; }

        /// <summary>
        /// Cache para los formularios, de modo que si se usan repetidamente los mismos formularios solo hacemos 1 consulta a bd
        /// Key = Código del formulario, Value = Formulario (Template)
        /// </summary>
        private IDictionary<string, Template> TemplatesCache { get; set; }

        /// <summary>
        /// Cache para los archivos, de modo que si se usan repetidamente los mismos archivos solo hacemos 1 consulta a bd
        /// Key = Código del archivo, Value = Archivo (File)
        /// </summary>
        private IDictionary<Guid, bool> FilesCache { get; set; }

        public DocumentTypeImportSerializer()
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();
            this.logger = LogService.GetLogger(typeof(DocumentTypeImportSerializer));
        }

        /// <summary>
        /// Valida que el xml a deserializar es válido
        /// </summary>
        public ImportResult ValidateDeserialization(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            IsTest = true;
            ImportCode = importCode;
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;
            return ImportDocumentTypes(stream, overwrite);
        }

        /// <summary>
        /// Importa elementos a partir de un xml
        /// </summary>
        /// <param name="stream">Stream del fichero xml con los elementos a importar</param>
        /// <param name="overwrite">Indica si se actualizan los datos de los elementos ya existentes en la BD</param>
        /// <param name="importCode">Código para localizar los ficheros físicos a importar que deberán estar en el repositorio temporal</param>
        /// <returns></returns>
        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            IsTest = updateClosed;
            ImportCode = importCode;
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;

            return ImportDocumentTypes(stream, overwrite);
        }

        private ImportResult ImportDocumentTypes(Stream stream, bool overwrite)
        {
            if (this.FoldersCache != null)
            {
                this.FoldersCache.Clear();
            }

            if (this.DocumentTypesCache != null)
            {
                this.DocumentTypesCache.Clear();
            }

            if (this.SchemasCache != null)
            {
                this.SchemasCache.Clear();
            }

            if (this.TemplatesCache != null)
            {
                this.TemplatesCache.Clear();
            }

            if (this.FilesCache != null)
            {
                this.FilesCache.Clear();
            }

            var timer = Stopwatch.StartNew();

            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlDocumentTypesSerializer));

            var reader = XmlReader.Create(stream);

            XmlDocumentTypesSerializer documentTypesSerialized = null;
            try
            {
                documentTypesSerialized = serializer.Deserialize(reader) as XmlDocumentTypesSerializer;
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

            int documentTypeCount = 0;

            importCount = 0;

            if (documentTypesSerialized != null)
            {
                importTotal = documentTypesSerialized.DocumentTypes.Count;

                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true);
                this.logger.Info("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...");
                bool importItem = false;
                foreach (var documentTypeSerialized in documentTypesSerialized.DocumentTypes)
                {
                    importCount++;
                    //if (importItem)
                    //    break;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;

                    if (_fin != 0 && importCount > _fin) break;

                    importItem = true;
                    var totalWarningMessages = WarningMessages.Count;

                    IsValid = true;

                    string dateMessageImport = "(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ")";
                    this.SetMessage(string.Format("<p><strong>{0} - Entidad con codigo: {1}</strong></p>", dateMessageImport, documentTypeSerialized.Code), true);

                    var documentType = GetDocumentType(documentTypeSerialized.Code);

                    bool isNew = documentType == null;

                    if (isNew)
                    {
                        // El tipo documental no existe, se trata de un alta de documento
                        documentType = GetNewDocumentTypeValidated(documentTypeSerialized);
                    }
                    else
                    {
                        // El tipo documental ya existe, comprobamos si se ha indicado actualizar sus datos
                        if (overwrite)
                        {
                            // Actualización del tipo documental
                            /*documentType =*/ GetUpdatedDocumentTypeValidated(documentTypeSerialized, documentType);
                        }
                        else
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Ya existe un tipo documental con código {0} en el sistema.",
                                                              documentTypeSerialized.Code));
                        }
                    }

                    bool modify = ValidateAndSetParent(documentTypeSerialized, documentType, isNew, documentTypesSerialized.DocumentTypes);

                    //Antes de guardar, comprobamos si se va a cambiar el código
                    if (IsValid && !isNew && !IsTest && overwrite && !documentType.Code.Equals(documentTypeSerialized.NewCode) && !string.IsNullOrEmpty(documentTypeSerialized.NewCode))
                    {
                        var documentTypeWithCode = DocumentService.GetDocumentType(documentTypeSerialized.NewCode);
                        if (documentTypeWithCode == null)
                        {
                            documentType.Code = documentTypeSerialized.NewCode;
                        }
                        else
                        {
                            WarningMessages.Add(string.Format("{0}: Ya existe un tipo documental con código {1}.", documentType.Code, documentTypeSerialized.NewCode));
                            IsValid = false;
                        }
                    }


                    

                    // Finalmente actualizamos el documento en BD
                    if (IsValid)
                    {
                        documentTypeCount++;

                        if (!IsTest)
                        {
                            DocumentService.SaveDocumentType(documentType);
                            
                            if(documentType.Parent != null && modify)
                            {
                                var parent = documentType.Parent as DocumentType ?? documentService.GetDocumentType(documentType.Parent.Code);
                                DocumentService.UpdateDocumentType(parent);
                            }
                        }
                    }

                    if (totalWarningMessages != WarningMessages.Count)
                    {
                        this.SetMessage("Error = Documento " + documentType.Code + ". " + WarningMessages.LastOrDefault());
                        this.logger.Error("(" + importCount + "/" + importTotal + ") Documento " + documentType.Code + ". " + WarningMessages.LastOrDefault());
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

            timer.Stop();

            var seconds = TimeSpan.FromMilliseconds(timer.ElapsedMilliseconds).TotalSeconds;
            var totalTime = string.Format("00:{0}", seconds.ToString("00"));
            if (seconds > 60)
            {
                var minutes = seconds / 60;

                seconds = seconds % 60;

                totalTime = string.Format("{0}:{1}", minutes.ToString("00"), seconds.ToString("00"));
            }
            this.SetMessage("Tiempo total: (" + totalTime + ")", true);
            this.logger.Info("Tiempo total: (" + totalTime + ")", true);
            if (importTotal == _init)
            {
                if (!IsTest)
                {
                    WarningMessages.Add(string.Format("Se han {0} un total de {1} tipos documentales ({2}).", overwrite ? "importado/actualizado" : "importado", documentTypeCount, totalTime));
                    ImportMessages.Add(string.Format("Se han {0} un total de {1} tipos documentales ({2}).", overwrite ? "importado/actualizado" : "importado", documentTypeCount, totalTime));
                }
                else
                {
                    WarningMessages.Add(string.Format("Fin de la validación ({2}). Se habrían {0} un total de {1} tipos documentales", overwrite ? "importado/actualizado" : "importado", documentTypeCount, totalTime));
                    ImportMessages.Add(string.Format("Fin de la validación ({2}). Se habrían {0} un total de {1} tipos documentales", overwrite ? "importado/actualizado" : "importado", documentTypeCount, totalTime));
                }
            }

            bool succesImport = false;
            if (IsValid)
            {
                succesImport = true;
            }


            var result = new ImportResult
            {
                Summary = Summary,
                WarningMessages = WarningMessages,
                ImportMessages = ImportMessages,
                IsValid = true,
                final = final
            };
            if (succesImport)
            {
                result.IsSuccess = true;
            }

            return result;
        }

        private DocumentType GetNewDocumentTypeValidated(XmlDocumentTypeSerializer documentTypeSerialized)
        {
            var documentType = documentTypeSerialized.GetDocumentType();
            documentType.FormTemplates = documentType.FormTemplates;
            if (!IsTest)
            {
                if (!string.IsNullOrEmpty(documentTypeSerialized.TrdVersion))
                {
                    var versionTrd = TrdVersionService.GetTrdVersion(documentTypeSerialized.TrdVersion);
                    if (versionTrd != null)
                    {
                        documentType.TrdVersionId = versionTrd.Id;
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(documentTypeSerialized.TrdVersion))
                {
                    var versionTrd = TrdVersionService.GetTrdVersion(documentTypeSerialized.TrdVersion);
                    if (versionTrd == null)
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("No existe una trd con version: {0}.", documentTypeSerialized.TrdVersion));
                    }
                }
               
            }
            CommonOperations(documentTypeSerialized, documentType);

            // Si el tipo y la carpeta son válidos, obtenemos el código
            if (IsValid)
            {
                if ((string.IsNullOrEmpty(documentTypeSerialized.Code) || GetDocumentType(documentTypeSerialized.Code) != null) && !IsTest)
                {
                    documentType.Code = documentService.GenerateDocumentTypeCode(documentType.Parent);
                }
            }

            return documentType;
        }

        /// <summary>
        /// Obtiene toda la información del tipo documental actualizada, ya validada
        /// </summary>
        private void GetUpdatedDocumentTypeValidated(XmlDocumentTypeSerializer documentTypeSerialized, DocumentType documentType)
        {
            // Modificar el nombre del tipo documental
            if (!string.IsNullOrWhiteSpace(documentTypeSerialized.Name) && 
                documentType.Name.ToString(Thread.CurrentThread.CurrentUICulture.Name) != documentTypeSerialized.Name &&
                !IsTest)
            {
                documentType.Name = new CultureString(Thread.CurrentThread.CurrentUICulture.Name,
                                                      documentTypeSerialized.Name);
            }

            // Modificar la descripción del tipo documental
            if (!string.IsNullOrWhiteSpace(documentTypeSerialized.Description) && 
                documentType.Description != documentTypeSerialized.Description &&
                !IsTest)
            {
                documentType.Description = documentTypeSerialized.Description;
            }
            if (!IsTest)
            {
                if (!string.IsNullOrEmpty(documentTypeSerialized.TrdVersion))
                {
                    var versionTrd = TrdVersionService.GetTrdVersion(documentTypeSerialized.TrdVersion);
                    if (versionTrd != null)
                    {
                        documentType.TrdVersionId = versionTrd.Id;
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(documentTypeSerialized.TrdVersion))
                {
                    var versionTrd = TrdVersionService.GetTrdVersion(documentTypeSerialized.TrdVersion);
                    if (versionTrd == null)
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("No existe una trd con version: {0}.", documentTypeSerialized.TrdVersion));
                    }
                }
            }

            CommonOperations(documentTypeSerialized, documentType);
        }

        /// <summary>
        /// Validaciones comunes al alta y a la edición
        /// </summary>        
        private void CommonOperations(XmlDocumentTypeSerializer documentTypeSerialized, DocumentType documentType)
        {
            if (!string.IsNullOrWhiteSpace(documentTypeSerialized.IsVersionable))
            {
                try
                {
                    if (!IsTest)
                        documentType.Versionable = Boolean.Parse(documentTypeSerialized.IsVersionable);
                }
                catch (Exception)
                {
                    if (documentTypeSerialized.IsVersionable.Trim().Equals("1"))
                    {
                        if (!IsTest)
                            documentType.Versionable = true;
                    }
                    else
                    {
                        if (documentTypeSerialized.IsVersionable.Trim().Equals("0"))
                        {
                            if (!IsTest)
                                documentType.Versionable = false;
                            else
                            {
                                IsValid = false;
                                WarningMessages.Add(
                                    string.Format("El valor {0} del campo Versionable, no tiene un formato Booleano.",
                                                  documentTypeSerialized.IsVersionable));
                            }
                        }
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(documentTypeSerialized.IsRecord))
            {
                try
                {
                    if (!IsTest)
                        documentType.Record = Boolean.Parse(documentTypeSerialized.IsRecord);
                }
                catch (Exception)
                {
                    if (documentTypeSerialized.IsRecord.Trim().Equals("1"))
                    {
                        if (!IsTest)
                            documentType.Record = true;
                    }
                    else
                    {
                        if (documentTypeSerialized.IsRecord.Trim().Equals("0"))
                        {
                            if (!IsTest)
                                documentType.Record = false;
                            else
                            {
                                IsValid = false;
                                WarningMessages.Add(
                                    string.Format("El valor {0} del campo Record, no tiene un formato Booleano.",
                                                  documentTypeSerialized.IsRecord));
                            }
                        }
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(documentTypeSerialized.IsNoInheritWorkflow))
            {
                try
                {
                    if (!IsTest)
                        documentType.NoInheritWorkflow = Boolean.Parse(documentTypeSerialized.IsNoInheritWorkflow);
                }
                catch (Exception)
                {
                    if (documentTypeSerialized.IsNoInheritWorkflow.Trim().Equals("1"))
                    {
                        if (!IsTest)
                            documentType.NoInheritWorkflow = true;
                    }
                    else
                    {
                        if (documentTypeSerialized.IsNoInheritWorkflow.Trim().Equals("0"))
                        {
                            if (!IsTest)
                                documentType.NoInheritWorkflow = false;
                            else
                            {
                                IsValid = false;
                                WarningMessages.Add(
                                    string.Format(
                                        "El valor {0} del campo NoInheritWorkflow, no tiene un formato Booleano.",
                                        documentTypeSerialized.IsNoInheritWorkflow));
                            }
                        }
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(documentTypeSerialized.IsNoInheritTemplate))
            {
                try
                {
                    if (!IsTest)
                        documentType.NoInheritTemplate = Boolean.Parse(documentTypeSerialized.IsNoInheritTemplate);
                }
                catch (Exception)
                {
                    if (documentTypeSerialized.IsNoInheritTemplate.Trim().Equals("1"))
                    {
                        if (!IsTest)
                            documentType.NoInheritTemplate = true;
                    }
                    else
                    {
                        if (documentTypeSerialized.IsNoInheritTemplate.Trim().Equals("0"))
                        {
                            if (!IsTest)
                                documentType.NoInheritTemplate = false;
                            else
                            {
                                IsValid = false;
                                WarningMessages.Add(
                                    string.Format(
                                        "El valor {0} del campo NoInheritTemplate, no tiene un formato Booleano.",
                                        documentTypeSerialized.IsNoInheritTemplate));
                            }
                        }
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(documentTypeSerialized.IsLocked))
            {
                try
                {
                    if (!IsTest)
                        documentType.IsLocked = Boolean.Parse(documentTypeSerialized.IsLocked);
                }
                catch (Exception)
                {
                    if (documentTypeSerialized.IsLocked.Trim().Equals("1"))
                    {
                        if (!IsTest)
                            documentType.IsLocked = true;
                    }
                    else
                    {
                        if (documentTypeSerialized.IsLocked.Trim().Equals("0"))
                        {
                            if (!IsTest)
                                documentType.IsLocked = false;
                            else
                            {
                                IsValid = false;
                                WarningMessages.Add(
                                    string.Format("El valor {0} del campo IsLocked, no tiene un formato Booleano.",
                                                  documentTypeSerialized.IsLocked));
                            }
                        }
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(documentTypeSerialized.IsProtected))
            {
                try
                {
                    if (!IsTest)
                        documentType.IsProtected = Boolean.Parse(documentTypeSerialized.IsProtected);
                }
                catch (Exception)
                {
                    if (documentTypeSerialized.IsProtected.Trim().Equals("1"))
                    {
                        if (!IsTest)
                            documentType.IsProtected = true;
                    }
                    else
                    {
                        if (documentTypeSerialized.IsProtected.Trim().Equals("0"))
                        {
                            if (!IsTest)
                                documentType.IsProtected = false;
                            else
                            {
                                IsValid = false;
                                WarningMessages.Add(
                                    string.Format("El valor {0} del campo IsProtected, no tiene un formato Booleano.",
                                                  documentTypeSerialized.IsProtected));
                            }
                        }
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(documentTypeSerialized.Workflow))
            {
                var workflow = WorkflowService.GetWorkflow(documentTypeSerialized.Workflow);
                if (workflow == null)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("No existe el workflow {0}.", documentTypeSerialized.Workflow));
                }
                else
                {
                    if(!IsTest)
                        documentType.Workflow = workflow;
                }
            }
            else
            {
                if (!IsTest)
                    documentType.Workflow = null;  
            }

            if (string.IsNullOrEmpty(documentTypeSerialized.Folder))
            {
                if (!IsTest && documentType.DefaultFolder == null)
                    documentType.DefaultFolder = this.GetFolder(Folder.RootCode);
            }
            else
            {
                var folder = this.GetFolder(documentTypeSerialized.Folder);

                if (folder == null)
                {
                    IsValid = false;
                    WarningMessages.Add(
                        string.Format("No existe ninguna carpeta con código {0}.", documentTypeSerialized.Folder));
                }
                else
                {
                    if (!IsTest)
                        documentType.DefaultFolder = folder;
                }                
            }

            if (!string.IsNullOrEmpty(documentTypeSerialized.Schemas))
            {
               
                if (documentTypeSerialized.Schemas.Split(',').Any())
                {
                    if (!IsTest)
                        documentType.Schemas.Clear();
                    foreach (var schemaCode in documentTypeSerialized.Schemas.Split(','))
                    {
                        if (!string.IsNullOrWhiteSpace(schemaCode))
                        {
                            
                            if (schemaCode.ToString() == "[null]")
                            {
                                var consulta = documentService.GetDocumentType(documentType.Code);
                                var lista = consulta.Schemas;
                                lista.Clear();
                            }
                            else
                            {
                                var schema = GetSchema(schemaCode);
                                if (schema == null)
                                {
                                    IsValid = false;
                                    WarningMessages.Add(
                                        string.Format("No existe ningún esquema con código {0}.", schemaCode));
                                }
                                else if (!schema.Entity.ToLower().Equals("document"))
                                {
                                    IsValid = false;
                                    WarningMessages.Add(
                                        string.Format("El esquema con código {0} no es de documentos.", schemaCode));
                                }
                                else
                                {
                                    var a = documentType.Schemas.FirstOrDefault(x => x.Code == schemaCode);
                                    if (a == null && !IsTest)
                                        documentType.AddSchema(schema);
                                }
                            }
                        }
                    }

                }
            }
            //Class
            if (!string.IsNullOrWhiteSpace(documentTypeSerialized.Class))
            {
                Class clase;
                try
                {
                    clase = documentService.GetClass(Guid.Parse(documentTypeSerialized.Class));
                }
                catch (Exception)
                {

                    clase = documentService.GetClass(documentTypeSerialized.Class);
                }
             
                if (clase == null)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("No existe la clase {0}.", documentTypeSerialized.Class));
                }
                else
                {
                    if (!IsTest)
                        documentType.Class = clase;
                }
            }
            else
            {
                if (!IsTest)
                    documentType.Class = null;
            }
            //----------------------------------
            if (!string.IsNullOrEmpty(documentTypeSerialized.FormTemplates))
            {
                if (documentTypeSerialized.FormTemplates.Split(',').Any())
                {
                    if (!IsTest)
                        documentType.FormTemplates.Clear();
                    foreach (var templateCode in documentTypeSerialized.FormTemplates.Split(','))
                    {
                        if (string.IsNullOrWhiteSpace(templateCode)) continue;
                        var template = GetTemplate(templateCode);
                        if (template == null)
                        {
                            IsValid = false;
                            WarningMessages.Add(
                                string.Format("No existe ningún formulario con código {0}.", templateCode));
                        }
                        else if (!template.Entity.Equals(TemplateEntity.Form))
                        {
                            IsValid = false;
                            WarningMessages.Add(
                                string.Format("La plantilla con código {0} no es de fomulario.", templateCode));
                        }
                        else
                        {
                            var a = documentType.FormTemplates.FirstOrDefault(x => x.Code == templateCode);
                            if (a == null && !IsTest)
                                documentType.FormTemplates.Add(template);
                        }
                    }

                }
            }

            if (!string.IsNullOrWhiteSpace(documentTypeSerialized.Image))
            {
                try
                {
                    var image = Guid.Parse(documentTypeSerialized.Image);
                    if (ExistFiles(image))
                    {
                        if (!IsTest)
                            documentType.Image = image;
                    }
                    else
                    {
                        IsValid = false;
                        WarningMessages.Add(
                            string.Format("No existe ninguna imagen con código {0}.", documentTypeSerialized.Image));
                    }
                }
                catch (Exception)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("El valor {0} del campo Image, debe ser un GUID.", documentTypeSerialized.Image));
                }
            }

            if (!string.IsNullOrWhiteSpace(documentTypeSerialized.OnlyForms))
            {
                try
                {
                    if (!IsTest)
                        documentType.OnlyForms = Boolean.Parse(documentTypeSerialized.OnlyForms);
                }
                catch (Exception)
                {
                    if (documentTypeSerialized.OnlyForms.Trim().Equals("1"))
                    {
                        if (!IsTest)
                            documentType.OnlyForms = true;
                    }
                    else
                    {
                        if (documentTypeSerialized.OnlyForms.Trim().Equals("0"))
                        {
                            if (!IsTest)
                                documentType.OnlyForms = false;
                            else
                            {
                                IsValid = false;
                                WarningMessages.Add(
                                    string.Format("El valor {0} del campo OnlyForms, no tiene un formato Booleano.",
                                                  documentTypeSerialized.OnlyForms));
                            }
                        }
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(documentType.Code) ||
                string.IsNullOrWhiteSpace(documentType.Name.ToString(Thread.CurrentThread.CurrentUICulture.Name)))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("Es obligatorio el nombre del tipo documental y su código"));
            }
        }

        /// <summary>
        /// Valida que exista la carpeta padre, o en su defecto asigna la carpeta padre que corresponda
        /// Si se ha cambiado la carpeta padre, se indica que se ha de reconstruir la caché
        /// </summary>
        /// <returns>
        /// The validate and set parent.
        /// </returns>
        private bool ValidateAndSetParent(XmlDocumentTypeSerializer documentTypeSerialized, DocumentType documentType, bool isNew, List<XmlDocumentTypeSerializer> listDocumentType)
        {
            bool isValid = false;

            if (string.IsNullOrEmpty(documentTypeSerialized.ParentDocumentType))
            {
                if (isNew && !IsTest)
                {
                    documentType.Parent = this.GetDocumentType(DocumentType.RootCode);
                    return true;
                }
            }
            else
            {
                var parent = this.GetDocumentType(documentTypeSerialized.ParentDocumentType);

                if (parent == null)
                {
                    if (!string.IsNullOrEmpty(documentTypeSerialized.ParentDocumentType))
                    {
                        if (listDocumentType.Where(x => x.Code.ToLower() == documentTypeSerialized.ParentDocumentType.ToLower()).Any())
                        {
                            isValid = true;
                        }
                    }

                    if (!isValid)
                    {
                        IsValid = false;
                        WarningMessages.Add(
                            string.Format("No existe ningún tipo documental con código {0}.", documentTypeSerialized.ParentDocumentType));
                    }
                    
                }
                else
                {
                    if (!IsTest && IsValid)
                    {
                        if (documentType.Parent == null || documentType.Parent.Code != parent.Code)
                        {
                            parent.Children.Add(documentType);
                            documentType.Parent = parent;
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Busca el tipo de documento en la caché, si no está la busca en BD
        /// </summary>
        private DocumentType GetDocumentType(string code)
        {
            if (DocumentTypesCache == null)
            {
                DocumentTypesCache = new Dictionary<string, DocumentType>();
            }

            if (DocumentTypesCache.ContainsKey(code))
            {
                return DocumentTypesCache[code];
            }

            var documentType = DocumentService.GetDocumentType(code);

            if (documentType != null)
            {
                DocumentTypesCache.Add(code, documentType);
            }

            return documentType;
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
        /// Busca el esquema en la caché, si no está la busca en BD
        /// </summary>
        private Schema GetSchema(string code)
        {
            if (SchemasCache == null)
            {
                SchemasCache = new Dictionary<string, Schema>();
            }

            if (SchemasCache.ContainsKey(code))
            {
                return SchemasCache[code];
            }

            var schema = CustomFieldService.GetSchema(code);

            if (schema != null)
            {
                SchemasCache.Add(code, schema);
            }

            return schema;
        }

        /// <summary>
        /// Busca los formularios en la caché, si no está la busca en BD
        /// </summary>
        private Template GetTemplate(string code)
        {
            if (TemplatesCache == null)
            {
                TemplatesCache = new Dictionary<string, Template>();
            }

            if (TemplatesCache.ContainsKey(code))
            {
                return TemplatesCache[code];
            }

            var template = TemplateService.GetTemplate(code);

            if (template != null)
            {
                TemplatesCache.Add(code, template);
            }

            return template;
        }

        /// <summary>
        /// Busca los archivos en la caché, si no está la busca en BD
        /// </summary>
        private bool ExistFiles(Guid code)
        {
            if (FilesCache == null)
            {
                FilesCache = new Dictionary<Guid, bool>();
            }

            if (FilesCache.ContainsKey(code))
            {
                return FilesCache[code];
            }

            var file = ContentService.GetFile(code);

            if (file != null)
            {
                FilesCache.Add(code, true);
                return true;
            }
            FilesCache.Add(code, false);
            return false;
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
