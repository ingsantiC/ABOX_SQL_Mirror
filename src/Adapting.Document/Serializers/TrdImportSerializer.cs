using Adapting.Common.Attributes;
using Adapting.Common.Culture;
using Adapting.Common.Data;
using Adapting.Common.Interfaces;
using Adapting.Common.Logging;
using Adapting.Common.NH;
using Adapting.Common.Serializers;
using Adapting.Common.Util;
using Adapting.Core.Application;
using Adapting.Core.Contents;
using Adapting.Core.Data;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Web.Controllers;
using Adapting.Document.Controllers;
using Adapting.Document.Domain;
using Adapting.Document.Services;
using Adapting.Document.Utils;
using Adapting.Network.Web.Helpers;
using Microsoft.Practices.ServiceLocation;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using System.Xml;
using System.Xml.Serialization;
using EventLog = Adapting.Core.Application.EventLog;

namespace Adapting.Document.Serializers
{
    [Importable(typeof(Trd))]
    public class TrdImportSerializer : HubImportSerializer, IImportSerializer
    {
        private int _init = 0;
        private int _fin = 0;
        private int _batchSize = 0;
        private int importCount = 0;
        private int importTotal = 0;
        private bool final;

        private readonly ILogger logger;

        private IDocumentService _documentService;
        private IDocumentService DocumentService
        {
            get
            {
                return _documentService ??
                    (_documentService = ServiceLocator.Current.GetInstance<IDocumentService>());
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

        private ITrdService _trdService;

        private ITrdService TrdService
        {
            get
            {
                return _trdService ??
                    (_trdService = ServiceLocator.Current.GetInstance<ITrdService>());
            }
        }

        private IEntityTypeRefService _entityTypeRefService;

        private IEntityTypeRefService EntityTypeRefService
        {
            get
            {
                return _entityTypeRefService ??
                    (_entityTypeRefService = ServiceLocator.Current.GetInstance<IEntityTypeRefService>());
            }
        }

        private IAuditService auditService;

        private IAuditService AuditService
        {
            get
            {
                return auditService ??
                    (auditService = ServiceLocator.Current.GetInstance<IAuditService>());
            }
        }

        private ICustomFieldService customFieldService;

        private ICustomFieldService CustomFieldService
        {
            get
            {
                return customFieldService ??
                    (customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>());
            }
        }

        private IContentService contentService;

        private IContentService ContentService
        {
            get
            {
                return contentService ??
                    (contentService = ServiceLocator.Current.GetInstance<IContentService>());
            }
        }


        private IRepositoryService repositoryService;
        private IRepositoryService RepositoryService { 

            get
            { 
                return this.repositoryService ?? (this.repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>()); 
            } 
        }


        private IRepository<EventLog> _EventLogRepository;
        private IRepository<EventLog> EventLogRepository
        {
            get { return this._EventLogRepository ?? (this._EventLogRepository = ServiceLocator.Current.GetInstance<IRepository<EventLog>>()); }
        }


        public FieldProvider FieldProvider = ServiceLocator.Current.GetInstance<FieldProvider>();

        private bool IsTest { get; set; }
        private IList<string> WarningMessages { get; set; }
        private IList<string> Summary { get; set; }
        private IList<string> ImportMessages { get; set; }
        private bool IsValid { get; set; }
        private bool HasError { get; set; }
        private bool HadAnError { get; set; }
        private bool IsOrdered { get; set; }
        private bool Validation { get; set; }
        private List<XmlTRDEntitySerializer> OrderEntities { get; set; }

        private IDictionary<string, Trd> TrdCache { get; set; }
        private TrdVersion TrdVersion { get; set; }

        public TrdImportSerializer()
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();
            this.logger = LogService.GetLogger(typeof(TrdImportSerializer));
        }

        public ImportResult ValidateDeserialization(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            IsTest = updateClosed;
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;
            return ImportTrd(stream, overwrite);
        }

        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            IsTest = updateClosed;
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;

            if (Guid.TryParse(importCode, out Guid idVersion))
            {
                TrdVersion = TrdVersionService.GetTrdVersion(idVersion);
            }
            else
            {
                TrdVersion = TrdVersionService.TrdVersions.FirstOrDefault(x => x.VersionLabel == importCode);
            }

            return ImportTrd(stream, overwrite);
        }

        private ImportResult ImportTrd(Stream stream, bool overwrite)
        {

            if (this.TrdCache != null)
            {
                this.TrdCache.Clear();
            }

            var timer = Stopwatch.StartNew();

            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlTRDRootSerializer));

            var reader = XmlReader.Create(stream);

            XmlTRDRootSerializer trdSerialized = null;

            try
            {
                trdSerialized = serializer.Deserialize(reader) as XmlTRDRootSerializer;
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

            int trdCount = 0;
            importCount = 0;

            if (trdSerialized != null)
            {
                importTotal = trdSerialized.Entities.Value.Count;

                IList<XmlTRDEntitySerializer> entities = trdSerialized.Entities.Value.ToList();

                if (IsTest)
                {
                    Validation = true;
                    this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Validando...", true);
                    this.logger.Info("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Validando...");
                    HasError = Validate(entities);
                }

                if (!HasError && !IsTest)
                {
                    this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true);
                    this.logger.Info("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...");

                    foreach (var item in entities)
                    {
                        importCount++;
                        if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;

                        if (_fin != 0 && importCount > _fin) break;

                        var totalWarningMessages = WarningMessages.Count;

                        IsValid = true;

                        var trd = GetTrd(item.Code.ToLower(), TrdVersion == null ? Guid.Empty : TrdVersion.Id);

                        bool isNew = trd == null;

                        if (isNew)
                        {
                            trd = GetNewTrdValidated(item);
                        }
                        else
                        {
                            WarningMessages.Add(string.Format("Ya existe una entidad con código {0} en la version {1}.", trd.Code, TrdVersion?.VersionLabel));
                            IsValid = false;
                        }

                        trd.ParentCode = item.Parent;

                        bool modify = ValidateAndSetParent(item, trd, isNew);

                        // Finalmente actualizamos el documento en BD
                        if (IsValid)
                        {
                            trdCount++;

                            if (!IsTest)
                            {
                                TrdService.SaveOrUpdateTrd(trd);

                                if (trd.Parent != null && modify)
                                {
                                    TrdService.SaveOrUpdateTrd(trd.Parent);
                                }
                            }
                        }

                        if (totalWarningMessages != WarningMessages.Count)
                        {
                            this.SetMessage("Error = Entidad <strong>" + item.Code + "</strong>. " + WarningMessages.LastOrDefault());
                            this.logger.Error("(" + importCount + "/" + importTotal + ") Entidad " + item.Code + ". " + WarningMessages.LastOrDefault());
                        }
                    }
                }

                final = (importTotal <= _fin || _fin == 0);

                if (final && !IsTest)
                {
                    ToolsTrdVersion.SaveFileTrd(trdSerialized, TrdVersion.Id);
                    AuditService.RegisterEntityAction(EventAction.Update, HttpContext.Current.User, TrdVersion, TrdVersion.Id, "Importación de fichero de versión");
                }

                if (HasError)
                {
                    final = true;
                }
            }
            else
            {
                final = true;
                this.SetMessage("Error = " + WarningMessages.LastOrDefault());
                this.logger.Error(WarningMessages.LastOrDefault());
            }

            timer.Stop();

            if (final)
            {
                Validation = false;
                IsOrdered = false;
                OrderEntities = new List<XmlTRDEntitySerializer>();
            }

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
            if (!IsTest)
            {
                WarningMessages.Add(string.Format("Se han {0} un total de {1} enitity ({2}).", overwrite ? "importado/actualizado" : "importado", trdCount, totalTime));
                ImportMessages.Add(string.Format("Se han {0} un total de {1} enitity ({2}).", overwrite ? "importado/actualizado" : "importado", trdCount, totalTime));
            }
            else
            {
                WarningMessages.Add(string.Format("Fin de la validación ({2}). Se habrían {0} un total de {1} entity", overwrite ? "importado/actualizado" : "importado", trdCount, totalTime));
                ImportMessages.Add(string.Format("Fin de la validación ({2}). Se habrían {0} un total de {1} entity", overwrite ? "importado/actualizado" : "importado", trdCount, totalTime));
            }

            var result = new ImportResult
            {
                Summary = Summary,
                WarningMessages = WarningMessages,
                ImportMessages = ImportMessages,
                IsValid = true,
                final = final
            };

            if (HasError)
            {
                result.IsValid = false;
            }

            if (!Validation)
            {
                WarningMessages.Clear();
                Summary.Clear();
            }

            return result;
        }

        private bool ValidateAndSetParent(XmlTRDEntitySerializer trdSerialized, Trd trd, bool isNew)
        {
            if (string.IsNullOrEmpty(trdSerialized.Parent))
            {
                if (isNew && !IsTest)
                {
                    trd.Parent = null;
                    return true;
                }
            }
            else
            {
                var parent = this.GetTrd(trdSerialized.Parent, TrdVersion.Id);

                if (parent == null)
                {
                    IsValid = false;
                    WarningMessages.Add(
                        string.Format("No existe ninguna entidad con código {0}.", trdSerialized.Parent));
                }
                else
                {
                    if (!IsTest && IsValid)
                    {
                        if (trd.Parent == null || trd.Parent.Parent.Code != parent.Code)
                        {
                            parent.Children.Add(trd);
                            trd.Parent = parent;
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private void SetMessage(string message, bool total = false, bool isTrdModule = false)
        {
            SendMessageWithMoreInfo(message, _batchSize, _init, importTotal, importCount, IsTest, total ? SerializerFormatMessage.MessageByBatch : SerializerFormatMessage.MessageByElement, isTrdModule);
        }

        private void SendMessageWithMoreInfo(string message, int batchSize, int initialElement, int elementsSize, int elementIndex, bool isTest, SerializerFormatMessage formatMessage, bool isTrdModule =false)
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
                    htmlMessage = string.Format("{0:s} - Lote #{1}: {2}", date, isTrdModule ? initialElement : batchNumber, message);
                    break;
            }

            htmlMessage = "<p>" + htmlMessage + "</p>";

            ImportMessages.Add(htmlMessage);

        }
        private Trd GetNewTrdValidated(XmlTRDEntitySerializer trdSerialized)
        {
            var trd = new Trd();
            CommonOperation(trdSerialized, trd);

            trd.DateCreated = DateTime.Now;
            trd.DateModified = DateTime.Now;

            return trd;
        }

        private void CommonOperation(XmlTRDEntitySerializer trdSerialized, Trd trd)
        {
            trd.AG = trdSerialized.AG;
            trd.AC = trdSerialized.AC;
            trd.F = trdSerialized.F;
            trd.EL = trdSerialized.EL;
            trd.CT = trdSerialized.CT;
            trd.E = trdSerialized.E;
            trd.S = trdSerialized.S;
            trd.MD = trdSerialized.MD;
            trd.Proced = trdSerialized.Proced;

            if (string.IsNullOrWhiteSpace(trdSerialized.Code) || string.IsNullOrWhiteSpace(trdSerialized.Name))
            {
                IsValid = false;
                HasError = true;
                WarningMessages.Add(string.Format("Es obligatorio el nombre de la entidad y su código"));
            }

            if (!string.IsNullOrEmpty(trdSerialized.Code))
            {
                trd.Code = trdSerialized.Code;

                if (TrdVersion != null)
                {
                    var typeTrd = trdSerialized.Type.ToLower();
                    Guid? resultId = null;
                    Guid? resultCompressId = null;
                    var formatCode = typeTrd != "dependency" && typeTrd != "subdependency" && typeTrd != "sede" ? trd.Code + "_v" + TrdVersion?.VersionLabel : trd.Code;

                    var entityTypeRef = EntityTypeRefService.GetEntityTypeRef(trdSerialized.Type);

                    if (TrdVersion.IsValid && !TrdVersion.IsTVD)
                    {
                        var id = ToolsTrdVersion.GetEntityRefId(trd.Code, trdSerialized.Type);

                        if (id != null && id != Guid.Empty)
                        {
                            resultId = id;
                        }
                    }

                    if (TrdVersion.IsValid && TrdVersion.IsTVD)
                    {
                        var id = ToolsTrdVersion.GetEntityRefId(formatCode, trdSerialized.Type);
                        var idCompress = ToolsTrdVersion.GetEntityRefId(formatCode, entityTypeRef?.EntityCompressed);

                        if (id != null && id != Guid.Empty)
                        {
                            resultId = id;
                        }

                        if (idCompress != null && idCompress != Guid.Empty)
                        {
                            resultCompressId = idCompress;
                        }
                    }

                    if (!TrdVersion.IsValid && TrdVersion.IsTVD)
                    {
                        var idCompress = ToolsTrdVersion.GetEntityRefId(formatCode, entityTypeRef?.EntityCompressed);

                        if (idCompress != null && idCompress != Guid.Empty)
                        {
                            resultCompressId = idCompress;
                        }
                    }

                    trd.EntityRefId = resultId ?? Guid.Empty;
                    trd.EntityCompressRefId = resultCompressId ?? Guid.Empty;
                }
            }

            if (!string.IsNullOrEmpty(trdSerialized.Name))
            {
                trd.Name = trdSerialized.Name;
            }

            if (!string.IsNullOrEmpty(trdSerialized.Type))
            {
                var entityTypeRef = EntityTypeRefService.GetEntityTypeRef(trdSerialized.Type);

                if (entityTypeRef == null)
                {
                    IsValid = false;
                    HasError = true;
                    WarningMessages.Add(
                        string.Format("No existe ningun tipo  con código {0}.", trdSerialized.Type));
                }
                else
                {
                    trd.EntityTypeRefId = entityTypeRef.Id;
                }
            }

            if (TrdVersion == null)
            {
                IsValid = false;
                HasError = true;
                WarningMessages.Add("No se puede crear un entidad sin version.");
            }
            else
            {
                trd.TrdVersionId = TrdVersion.Id;
            }
        }

        private Trd GetTrd(string code, Guid idVersion)
        {
            if (TrdCache == null)
            {
                TrdCache = new Dictionary<string, Trd>();
            }

            if (TrdCache.ContainsKey(code))
            {
                return TrdCache[code];
            }

            var trd = TrdService.Trds.FirstOrDefault(x => x.Code.ToLower() == code && x.TrdVersionId == idVersion);

            if (trd != null)
            {
                TrdCache.Add(code, trd);
            }

            return trd;
        }
        private TrdVersion GetTrd(Guid idVersion)
        {
            var trd = TrdVersionService.GetTrdVersion(idVersion);
            return trd;
        }

        public bool Validate(IList<XmlTRDEntitySerializer> entities)
        {
            HasError = false;

            foreach (var item in entities)
            {

                importCount++;
                if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;

                if (_fin != 0 && importCount > _fin) break;


                IsValid = true;

                var totalWarningMessages = WarningMessages.Count;

                var trd = GetTrd(item.Code.ToLower(), TrdVersion == null ? Guid.Empty : TrdVersion.Id);

                if (trd == null)
                {
                    GetNewTrdValidated(item);

                    if (!string.IsNullOrEmpty(item.Parent))
                    {
                        var parent = entities.FirstOrDefault(x => x.Code == item.Parent);

                        if (parent == null)
                        {
                            HasError = true;
                            WarningMessages.Add(
                                string.Format("No se ha encontrado el parent con código {0}.", item.Parent));
                        }
                    }
                }
                else
                {
                    WarningMessages.Add(string.Format("Ya existe una entidad con código {0} en la version {1}.", trd.Code, TrdVersion?.VersionLabel));
                    HasError = true;
                }

                if (totalWarningMessages != WarningMessages.Count)
                {
                    this.SetMessage("Error = Entidad <strong>" + item.Code + "</strong>. " + WarningMessages.LastOrDefault());
                    this.logger.Error("(" + importCount + "/" + importTotal + ") Entidad " + item.Code + ". " + WarningMessages.LastOrDefault());
                }

                if (HasError)
                    break;
            }

            return HasError;
        }

        public AdvancedImportResult ValidateDeserializationAdvancedImport(Stream stream, bool overwrite, string body, string idTempTemplate, string lastId = "", string LastImportId = "")
        {
            throw new NotImplementedException();
        }

        // importador trd modulo permisos
        public AdvancedImportResult AdvancedImportDeserialize(Stream stream, bool overwrite, string importCode, int init, int range, string body, string idTempTemplate, string lastId = "", string LastImportId = "")
        {
            IsTest = false;
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;

            switch (importCode.ToLower())
            {
                case "folder":
                    if (overwrite)
                    {
                        return ImportFolderTrd(stream);
                    }
                    else
                    {
                        return ValidateImportFolderTrd(stream);
                    }
               
                case "casefolder":
                    if (overwrite)
                    {
                        return ImportCaseFolderTrd(stream);
                    }
                    else
                    {
                        return ValidateImportCaseFolderTrd(stream);
                    }
           
                case "document":

                    if (overwrite)
                    {
                        return ImportDocumentTrd(stream, body);
                    }
                    else
                    {
                        return ValidateImportDocumentTrd(stream);
                    }

                
                default:
                    return null;
            }
        }


        #region Metodos de validacion
        private AdvancedImportResult ValidateImportFolderTrd(Stream stream)
        {

            if (this.TrdCache != null)
            {
                this.TrdCache.Clear();
            }

            var timer = Stopwatch.StartNew();
            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlFoldersTrdSerializer));

            var reader = XmlReader.Create(stream);

            XmlFoldersTrdSerializer trdSerialized = null;


            try
            {
                trdSerialized = serializer.Deserialize(reader) as XmlFoldersTrdSerializer;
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

            TrdVersion trdVersionActive = null;
            importCount = 0;

            if (trdSerialized != null && trdSerialized.Folders.Count > 0)
            {
                importTotal = trdSerialized.Folders.Count;

                IList<XmlFolderTrdAttributeSerializer> entities = trdSerialized.Folders;

                if (!Validation)
                {
                    Validation = true;
                    this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Validando...", true, true);

                }


                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true, true);

                foreach (var item in entities)
                {
                    importCount++;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;
                    if (_fin != 0 && importCount > _fin) break;

                    var totalWarningMessages = WarningMessages.Count;
                    IsValid = true;

                    HasError = ValidateImportTrdFolder(item, ref trdVersionActive);

                    if (!HasError)
                    {
                        var scFolder = DocumentService.GetFolder(item.Code);
                        if (scFolder == null)
                        {
                            WarningMessages.Add(string.Format("El codigo proporcionado {0} no corresponde a un staticContent de tipo Folder.", item.Code));
                            HasError = true;
                        }


                        var scParent = DocumentService.GetFolder(item.Parent);
                        if (scParent == null)
                        {
                            WarningMessages.Add(string.Format("El codigo {0} en el parametro Parent proporcionado no corresponde a un Folder.", item.Parent));
                            HasError = true;

                        }
                        else
                        {
                            if (scParent.TrdVersionId != trdVersionActive.Id)
                            {
                                WarningMessages.Add(string.Format("La carpeta hacia donde va dirigida no corresponde a la version activa de TRD <strong> {0} - {1} - {2}. </strong>", scParent.Code, scParent.Name, GetTrd(scParent.TrdVersionId)?.VersionLabel));
                                HasError = true;
                            }
                        }

                        if (!HasError)
                        {
                            var entityType = DocumentService.GetFolderType(item.EntityType);

                            if (item.ValueInitial.ToLower() == "true" || item.ValueInitial.ToLower() == "1")
                            {
                                foreach (var field in item.Metadatas)
                                {
                                    Field metadata = CustomFieldService.GetField(field);
                                    if (metadata != null)
                                    {
                                        if (entityType == null)
                                        {
                                            WarningMessages.Add(string.Format("El parent con codigo {0} no tiene EntityType asociado.", scParent.Code));
                                            HasError = true;
                                        }

                                        var entitySchemas = GetAllSchemasType(entityType);
                                        bool containsSchema = entitySchemas.Contains(metadata.Schema);
                                        if (containsSchema) continue;

                                        WarningMessages.Add(string.Format("El  EntityType {0} de destino no contiene el schema al que va asociado el metadato con codigo {1}.", entityType.Code, metadata.Code));
                                        HasError = true;
                                    }
                                    else
                                    {
                                        WarningMessages.Add(string.Format("No existe el metadato con codigo {0}.", field));
                                        HasError = true;
                                    }
                                }
                            }
                        }
                            

                        if (totalWarningMessages != WarningMessages.Count)
                        {
                            this.SetMessage("(" + (_fin <= importTotal ? _fin : importTotal) + "/" + importTotal + ") Error entidad Folder <strong>" + item?.Code + "</strong>. " + WarningMessages.LastOrDefault());
                        }
                    }
                }
                

                final = (importTotal <= _fin || _fin == 0);
            }
            else
            {
                final = true;

                if (trdSerialized == null)
                {
                    WarningMessages.Add(string.Format("Error en la deserializacion del xml para la entidad Folder"));
                    this.SetMessage("Error = " + WarningMessages.LastOrDefault(), false, true);
                    this.logger.Error(WarningMessages.LastOrDefault());
                    HasError = true;
                }

                if (trdSerialized != null && trdSerialized.Folders.Count <= 0)
                {
                    WarningMessages.Add(string.Format("Error en la entidad Folder no se encontraron elementos a validar"));
                    this.SetMessage("Error = " + WarningMessages.LastOrDefault(), false, true);
                    this.logger.Error(WarningMessages.LastOrDefault());
                    HasError = true;
                }
            }

            timer.Stop();

            if (HasError)
            {
                HadAnError = true;
            }
            else
            {
                WarningMessages.Add("Entidad validada exitosamente");
                this.SetMessage("(" + (_fin <= importTotal ? _fin : importTotal) + "/" + importTotal + ") Entidad Folder: " + WarningMessages.LastOrDefault());
            }

            

            if (final)
            {
                Validation = false;
            }

            var seconds = TimeSpan.FromMilliseconds(timer.ElapsedMilliseconds).TotalSeconds;
            var totalTime = string.Format("00:{0}", seconds.ToString("00"));
            if (seconds > 60)
            {
                var minutes = seconds / 60;

                seconds = seconds % 60;

                totalTime = string.Format("{0}:{1}", minutes.ToString("00"), seconds.ToString("00"));
            }

            this.SetMessage("Tiempo total: (" + totalTime + ")", true, true);

            var result = new AdvancedImportResult
            {
                Summary = Summary,
                WarningMessages = WarningMessages,
                ImportMessages = ImportMessages,
                IsValid = trdSerialized != null ? true : false,
                final = final,
                LastId = "folder"

            };


            if (final && HadAnError)
            {
                HadAnError = false;
                result.IsValid = false;
            }

            if (!Validation)
            {
                WarningMessages.Clear();
                Summary.Clear();
            }

            return result;
        }

        public bool ValidateImportTrdFolder(XmlFolderTrdAttributeSerializer item, ref TrdVersion trdVersionActive)
        {
            HasError = false;

            var totalWarningMessages = WarningMessages.Count;

            trdVersionActive = TrdVersionService.TrdVersions.Where(x => x.IsActive).FirstOrDefault();

            if (trdVersionActive == null)
            {
                WarningMessages.Add(string.Format("No existe version activa de TRD actualmente"));
                HasError = true;
            }

            if (string.IsNullOrEmpty(item.Code))
            {
                WarningMessages.Add(string.Format("Por favor validar el parametro Code en la entidad Folder."));
                HasError = true;
            }


            if (string.IsNullOrEmpty(item.ValueInitial))
            {
                WarningMessages.Add(string.Format("Por favor validar el parametro ValueInitial en la entidad Folder."));
                HasError = true;
            }
            else
            {
                if (item.ValueInitial.ToLower() == "true" || item.ValueInitial.ToLower() == "1" || item.ValueInitial.ToLower() == "false" || item.ValueInitial.ToLower() == "0")
                {
                    // Caso que sea correcto
                }
                else
                {
                    WarningMessages.Add(string.Format("Error en el parametro  ValueInitial el valor proporcionado '{0}' no se puede tomar como un booleano.", item.ValueInitial));
                    HasError = true;

                }
            }

            


            if (string.IsNullOrEmpty(item.Parent))
            {
                WarningMessages.Add(string.Format("Por favor validar el parametro Parent en la entidad Folder."));
                HasError = true;
            }


            if (!string.IsNullOrEmpty(item.EntityType))
            {
                var fEntityType = DocumentService.GetFolderType(item.EntityType);
                if (fEntityType == null)
                {
                    WarningMessages.Add(string.Format("El valor proporcionado en el parametro Entitytype no corresponde a un FolderType."));
                    HasError = true;
                }
            
            }

            if (!string.IsNullOrEmpty(item.ValueInitial))
            {
                if (item.ValueInitial.ToLower() == "true" || item.ValueInitial.ToLower() == "1")
                {

                    if (!item.Metadatas.Any())
                    {
                        WarningMessages.Add(string.Format("Si se requiere recalcular metadatos de valores iniciales es necesario indicar metadatos"));
                        HasError = true;
                    }

                    foreach (var field in item.Metadatas)
                    {
                        if (string.IsNullOrEmpty(field))
                        {
                            WarningMessages.Add(string.Format("No se pueden enviar parametros de metadatos vacios"));
                            HasError = true;
                        }
                    }
                }
            }


            if (!string.IsNullOrEmpty(item.ValueInitial))
            {
                if (item.ValueInitial.ToLower() == "true" || item.ValueInitial.ToLower() == "1")
                {

                    var fEntityType = DocumentService.GetFolderType(item.EntityType);
                    if (fEntityType == null)
                    {
                        WarningMessages.Add(string.Format("Si se requiere recalcular metadatos de valores iniciales es necesario indicar un entityType valido"));
                        HasError = true;
                    }
                }
            }

            if (!string.IsNullOrEmpty(item.RecalculatePermission))
            {
                if (item.RecalculatePermission.ToLower() == "true" || item.RecalculatePermission.ToLower() == "1" || item.RecalculatePermission.ToLower() == "false" || item.RecalculatePermission.ToLower() == "0")
                {
                    // Caso que sea correcto
                }
                else
                {
                    WarningMessages.Add(string.Format("Error en el parametro  RecalculatePermission el valor proporcionado '{0}' no se puede tomar como un booleano.", item.RecalculatePermission));
                    HasError = true;

                }
            }

            if (totalWarningMessages != WarningMessages.Count)
                this.SetMessage("(" + (_fin <= importTotal ? _fin : importTotal) + "/" + importTotal + ") Entidad Folder: " + item?.Code + ". " + WarningMessages.LastOrDefault());
            

            return HasError;
        }

        private AdvancedImportResult ValidateImportCaseFolderTrd(Stream stream)
        {

            if (this.TrdCache != null)
            {
                this.TrdCache.Clear();
            }

            var timer = Stopwatch.StartNew();
            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlCaseFoldersTrdSerializer));

            var reader = XmlReader.Create(stream);

            XmlCaseFoldersTrdSerializer trdSerialized = null;



            try
            {
                trdSerialized = serializer.Deserialize(reader) as XmlCaseFoldersTrdSerializer;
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

            TrdVersion trdVersionActive = null;
            importCount = 0;

            if (trdSerialized != null && trdSerialized.CaseFolders.Count > 0)
            {
                importTotal = trdSerialized.CaseFolders.Count;

                IList<XmlCaseFolderTrdAttributeSerializer> entities = trdSerialized.CaseFolders;

                if (!Validation)
                {
                    Validation = true;
                    this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Validando...", true, true);

                }


                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true, true);

                foreach (var item in entities)
                {
                    importCount++;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;
                    if (_fin != 0 && importCount > _fin) break;

                    var totalWarningMessages = WarningMessages.Count;
                    IsValid = true;
                    HasError = ValidateImportTrdCaseFolder(item, ref trdVersionActive);

                    if (!HasError)
                    {
                        var scCaseFolder = DocumentService.GetCaseFolder(item.Code);
                        if (scCaseFolder == null)
                        {
                            WarningMessages.Add(string.Format("El codigo proporcionado {0} no corresponde a un staticContent de tipo Casefolder.", item.Code));
                            HasError = true;
                        }


                        var scParent = ContentService.GetContentByCode(item.Parent);
                        if (scParent == null)
                        {
                            WarningMessages.Add(string.Format("El codigo {0} en el parametro Parent proporcionado no corresponde a un staticContent.", item.Parent));
                            HasError = true;

                        }
                        else
                        {
                            if (scParent.TrdVersionId != trdVersionActive.Id)
                            {
                                WarningMessages.Add(string.Format("La carpeta hacia donde va dirigida no corresponde a la version activa de TRD <strong> {0} - {1} - {2}. </strong>", scParent.Code, scParent.Name, GetTrd(scParent.TrdVersionId)?.VersionLabel));
                                HasError = true;
                            }
                        }

                        if (!HasError)
                        {

                            var properties = scParent.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                            var entityNameSc = GetPropertyValue(properties, scParent, "EntityDiscriminator");
                            if (entityNameSc.ToString().ToLower() == "folder" || entityNameSc.ToString().ToLower() == "casefolder")
                            {

                            }
                            else
                            {
                                WarningMessages.Add(string.Format("El codigo {0} no corresponde a un folder o casefolder.", scParent.Code));
                                HasError = true;
                            }


                            CaseFolderType entityType = null;

                            validateEntityType(item, entityNameSc.ToString(), ref entityType);


                            if (item.ValueInitial.ToLower() == "true" || item.ValueInitial.ToLower() == "1")
                            {
                                var parent = entityNameSc.ToString().ToLower() == "folder" ? DocumentService.GetFolder(scParent.Id) : DocumentService.GetCaseFolder(scParent.Id);

                                if (!HasError)
                                {
                                    foreach (var field in item.Metadatas)
                                    {
                                        Field metadata = CustomFieldService.GetField(field);
                                        if (metadata != null)
                                        {
                                            var entitySchemas = GetAllSchemasType(entityType);
                                            bool containsSchema = entitySchemas.Contains(metadata.Schema);
                                            if (containsSchema) continue;

                                            WarningMessages.Add(string.Format("El  EntityType {0} de destino no contiene el schema al que va asociado el metadato con codigo {1}.", entityType.Code, metadata.Code));
                                            HasError = true;
                                        }
                                        else
                                        {
                                            WarningMessages.Add(string.Format("No existe el metadato con codigo {0}.", field));
                                            HasError = true;
                                        }
                                    }
                                }

                            }
                        }
                    }

                    if (totalWarningMessages != WarningMessages.Count)
                    {
                        this.SetMessage("(" + (_fin <= importTotal ? _fin : importTotal) + "/" + importTotal + ") Error = Entidad CaseFolder: <strong> " + item?.Code + "</strong>. " + WarningMessages.LastOrDefault());
                    }
                }


                final = (importTotal <= _fin || _fin == 0);
            }
            else
            {
                final = true;

                if (trdSerialized == null)
                {
                    WarningMessages.Add(string.Format("Error en la deserializacion del xml para la entidad CaseFolder"));
                    this.SetMessage("(" + (_fin <= importTotal ? _fin : importTotal) + "/" + importTotal + ") Error = Entidad CaseFolder: " + WarningMessages.LastOrDefault());
                    HasError = true;
                }

                if (trdSerialized != null && trdSerialized.CaseFolders.Count <= 0)
                {
                    WarningMessages.Add(string.Format("Error en la entidad CaseFolder no se encontraron elementos a validar"));
                    this.SetMessage("(" + (_fin <= importTotal ? _fin : importTotal) + "/" + importTotal + ") Error = Entidad CaseFolder: " + WarningMessages.LastOrDefault());
                    HasError = true;
                }
             
            }

            timer.Stop();

            if (HasError)
            {
                HadAnError = true;
            }
            else
            {
                WarningMessages.Add("Entidad validada exitosamente");
                this.SetMessage("(" + (_fin <= importTotal ? _fin : importTotal) + "/" + importTotal + ") Entidad CaseFolder: " + WarningMessages.LastOrDefault());
            }

            if (final)
            {
                Validation = false;
            }

            var seconds = TimeSpan.FromMilliseconds(timer.ElapsedMilliseconds).TotalSeconds;
            var totalTime = string.Format("00:{0}", seconds.ToString("00"));
            if (seconds > 60)
            {
                var minutes = seconds / 60;

                seconds = seconds % 60;

                totalTime = string.Format("{0}:{1}", minutes.ToString("00"), seconds.ToString("00"));
            }

            this.SetMessage("Tiempo total: (" + totalTime + ")", true, true);

            var result = new AdvancedImportResult
            {
                Summary = Summary,
                WarningMessages = WarningMessages,
                ImportMessages = ImportMessages,
                IsValid = trdSerialized != null ? true : false,
                final = final,
                LastId = "casefolder"
            };

            if (final && HadAnError)
            {
                HadAnError = false;
                result.IsValid = false;
            }

            if (!Validation)
            {
                WarningMessages.Clear();
                Summary.Clear();
            }

            return result;
        }


        public void validateEntityType(XmlCaseFolderTrdAttributeSerializer item, string entityNameSc, ref CaseFolderType entityType, bool import = false)
        {

            if (!string.IsNullOrEmpty(item.ValueInitial))
            {
                if (item.ValueInitial.ToLower() == "false" || item.ValueInitial.ToLower() == "0")
                {
                    if (string.IsNullOrEmpty(item.EntityType))
                    {
                        if (!import)
                        {
                            WarningMessages.Add(string.Format("Es necesario indicar la serie documental"));
                            HasError = true;
                        }
                 
                    }
                    else
                    {
                        entityType = DocumentService.GetCaseFolderType(item.EntityType);
                        if (entityType == null)
                        {
                            if (!import)
                            {
                                WarningMessages.Add(string.Format($"El codigo proporcionado {item.EntityType} no corresponde a una serie documental"));
                                HasError = true;
                            }
                        }

                    }
                }
                else
                {
                    if (entityNameSc.ToLower() == "folder")
                    {
                        entityType = DocumentService.GetCaseFolderType(item.Parent);
                        if (entityType == null)
                        {
                            if (!import)
                            {
                                WarningMessages.Add(string.Format($"El codigo proporcionado {item.Parent} no corresponde a una serie documental"));
                                HasError = true;
                            }
                        }
                        else
                        {
                            if (entityType == null)
                            {
                                if (string.IsNullOrEmpty(item.EntityType))
                                {
                                    if (!import)
                                    {
                                        WarningMessages.Add(string.Format("Es necesario indicar la serie documental"));
                                        HasError = true;
                                    }
                                }
                                else
                                {
                                    entityType = DocumentService.GetCaseFolderType(item.EntityType);
                                    if (entityType == null)
                                    {
                                        if (!import)
                                        {
                                            WarningMessages.Add(string.Format($"El codigo proporcionado {item.EntityType} no corresponde a una serie documental"));
                                            HasError = true;
                                        }
                                    }
                                }
                            }


                        }
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(item.EntityType))
                        {
                            if (!import)
                            {
                                WarningMessages.Add(string.Format("Es necesario indicar la serie documental"));
                                HasError = true;
                            }
                        }
                        else
                        {
                            entityType = DocumentService.GetCaseFolderType(item.EntityType);
                            if (entityType == null)
                            {
                                if (!import)
                                {
                                    WarningMessages.Add(string.Format($"El codigo proporcionado {item.EntityType} no corresponde a una serie documental"));
                                    HasError = true;
                                }
                            }
                        }

                    }
                }
            }
        }

        public bool ValidateImportTrdCaseFolder(XmlCaseFolderTrdAttributeSerializer item , ref TrdVersion trdVersionActive)
        {
            HasError = false;

            var totalWarningMessages = WarningMessages.Count;

            trdVersionActive = TrdVersionService.TrdVersions.Where(x => x.IsActive).FirstOrDefault();

            if (trdVersionActive == null)
            {
                WarningMessages.Add(string.Format("No existe version activa de TRD actualmente"));
                HasError = true;
            }

            if (string.IsNullOrEmpty(item.Code))
            {
                WarningMessages.Add(string.Format("Por favor validar el parametro Code en la entidad Casefolder."));
                HasError = true;
            }


            if (string.IsNullOrEmpty(item.ValueInitial))
            {
                WarningMessages.Add(string.Format("Por favor validar el parametro ValueInitial en la entidad Casefolder."));
                HasError = true;
            }
            else
            {
                if (item.ValueInitial.ToLower() == "true" || item.ValueInitial.ToLower() == "1" || item.ValueInitial.ToLower() == "false" || item.ValueInitial.ToLower() == "0")
                {
                    // Caso que sea correcto
                }
                else
                {
                    WarningMessages.Add(string.Format("El valor proporcionado {0} no se puede tomar como un booleano.", item.ValueInitial));
                    HasError = true;

                }
            }



            if (!string.IsNullOrEmpty(item.ValueInitial))
            {
                if (item.ValueInitial.ToLower() == "true" || item.ValueInitial.ToLower() == "1")
                {

                    if (!item.Metadatas.Any())
                    {
                        WarningMessages.Add(string.Format("Si se requiere recalcular metadatos de valores iniciales es necesario indicar metadatos"));
                        HasError = true;
                    }

                    foreach (var field in item.Metadatas)
                    {
                        if (string.IsNullOrEmpty(field))
                        {
                            WarningMessages.Add(string.Format("No se pueden enviar parametros de metadatos vacios"));
                            HasError = true;
                        }
                    }
                }
            }

            //if (!string.IsNullOrEmpty(item.ValueInitial))
            //{
            //    if (item.ValueInitial.ToLower() == "true" || item.ValueInitial.ToLower() == "1")
            //    {

            //        var cfEntityType = DocumentService.GetCaseFolderType(item.EntityType);
            //        if (cfEntityType == null)
            //        {
            //            WarningMessages.Add(string.Format("Si se requiere recalcular metadatos de valores iniciales es necesario indicar un entityType valido"));
            //            HasError = true;
            //        }
            //    }
            //}

            if (!string.IsNullOrEmpty(item.RecalculatePermission))
            {
                if (item.RecalculatePermission.ToLower() == "true" || item.RecalculatePermission.ToLower() == "1" || item.RecalculatePermission.ToLower() == "false" || item.RecalculatePermission.ToLower() == "0")
                {
                    // Caso que sea correcto
                }
                else
                {
                    WarningMessages.Add(string.Format("Error en el parametro  RecalculatePermission el valor proporcionado '{0}' no se puede tomar como un booleano.", item.RecalculatePermission));
                    HasError = true;

                }
            }


            if (totalWarningMessages != WarningMessages.Count)
                this.SetMessage("(" + (_fin <= importTotal ? _fin : importTotal) + "/" + importTotal + ") Entidad CaseFolder: " + item?.Code + ". " + WarningMessages.LastOrDefault());


            return HasError;

            
        }

        private AdvancedImportResult ValidateImportDocumentTrd(Stream stream)
        {

            if (this.TrdCache != null)
            {
                this.TrdCache.Clear();
            }

            var timer = Stopwatch.StartNew();
            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlDocumentsTrdSerializer));

            var reader = XmlReader.Create(stream);

            XmlDocumentsTrdSerializer trdSerialized = null;


            try
            {
                trdSerialized = serializer.Deserialize(reader) as XmlDocumentsTrdSerializer;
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

            TrdVersion trdVersionActive = null;
            importCount = 0;

            if (trdSerialized != null && trdSerialized.Documents.Count > 0)
            {
                importTotal = trdSerialized.Documents.Count;

                IList<XmlDocumentTrdAttributeSerializer> entities = trdSerialized.Documents;

                if (!Validation)
                {
                    Validation = true;
                    this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Validando...", true, true);
                }


                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true, true);

                foreach (var item in entities)
                {
                    importCount++;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;
                    if (_fin != 0 && importCount > _fin) break;

                    var totalWarningMessages = WarningMessages.Count;
                    IsValid = true;


                    HasError = ValidateImportTrdDocument(item, ref trdVersionActive);

                    if (!HasError)
                    {
                        var scDocument = DocumentService.GetDocument(item.Code);
                        if (scDocument == null)
                        {
                            WarningMessages.Add(string.Format("El codigo proporcionado {0} no corresponde a un staticContent de tipo Document.", item.Code));
                            HasError = true;
                        }

   
                        var scParent = ContentService.GetContentByCode(item.Parent);
                        if (scParent == null)
                        {
                            WarningMessages.Add(string.Format("El codigo {0} en el parametro Parent proporcionado no corresponde a un staticContent.", item.Parent));
                            HasError = true;
                        }
                        else
                        {
                            if (scParent.TrdVersionId != trdVersionActive.Id)
                            {
                                WarningMessages.Add(string.Format("La carpeta hacia donde va dirigida no corresponde a la version activa de TRD <strong> {0} - {1} - {2}. </strong>", scParent.Code, scParent.Name, GetTrd(scParent.TrdVersionId)?.VersionLabel));
                                HasError = true;
                            }
                            
                        }
                        

                        if (!HasError)
                        {
                            var properties = scParent.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                            var entityNameSc = GetPropertyValue(properties, scParent, "EntityDiscriminator");
                            if (entityNameSc.ToString().ToLower() == "folder" || entityNameSc.ToString().ToLower() == "casefolder")
                            {

                            }
                            else
                            {
                                WarningMessages.Add(string.Format("El codigo {0} no corresponde a un folder o casefolder.", scParent.Code));
                                HasError = true;
                            }


                            if (item.ValueInitial.ToLower() == "true" || item.ValueInitial.ToLower() == "1")
                            {

                                var parent = entityNameSc.ToString().ToLower() == "folder" ? DocumentService.GetFolder(scParent.Id) : DocumentService.GetCaseFolder(scParent.Id);

                                var entityType = DocumentService.GetDocumentType(item.EntityType);

                                if (!HasError)
                                {
                                    foreach (var field in item.Metadatas)
                                    {
                                        Field metadata = CustomFieldService.GetField(field);
                                        if (metadata != null)
                                        {
                                            var entitySchemas = GetAllSchemasType(entityType);
                                            bool containsSchema = entitySchemas.Contains(metadata.Schema);
                                            if (containsSchema) continue;

                                            WarningMessages.Add(string.Format("El EntityType {0} de destino no contiene el schema al que va asociado el metadato con codigo {1}.", entityType.Code, metadata.Code));
                                            HasError = true;
                                            break;
                                        }
                                        else
                                        {
                                            WarningMessages.Add(string.Format("No existe el metadato con codigo {0}.", field));
                                            HasError = true;
                                            break;
                                        }
                                    }
                                }

                            }
                        }

                        if (totalWarningMessages != WarningMessages.Count)
                            this.SetMessage("(" + (_fin <= importTotal ? _fin : importTotal) + "/" + importTotal + ") Error entidad Document: <strong>" + item?.Code + "</strong>. " + WarningMessages.LastOrDefault());
                    }
                }
                

                final = (importTotal <= _fin || _fin == 0);
            }
            else
            {

                final = true;

                if (trdSerialized == null)
                {
                    WarningMessages.Add(string.Format("Error en la deserializacion del xml para la entidad Document"));
                    this.SetMessage("(" + (_fin <= importTotal ? _fin : importTotal) + "/" + importTotal + ") Error entidad Document: " + WarningMessages.LastOrDefault());
                    HasError = true;
                }

                if (trdSerialized != null && trdSerialized.Documents.Count <= 0)
                {
                    WarningMessages.Add(string.Format("Error en la entidad Document no se encontraron elementos a validar"));

                    this.SetMessage("Error = " + WarningMessages.LastOrDefault(), false, true);
                    this.SetMessage("(" + (_fin <= importTotal ? _fin : importTotal) + "/" + importTotal + ") Error entidad Document: " + WarningMessages.LastOrDefault());
                    HasError = true;
                }
            }

            timer.Stop();

            if (HasError)
            {
                HadAnError = true;
            }
            else
            {
                WarningMessages.Add("Entidad validada exitosamente");
                this.SetMessage("(" + (_fin <= importTotal ? _fin : importTotal) + "/" + importTotal + ") Entidad Document: " + WarningMessages.LastOrDefault());
            }

            if (final)
            {
                Validation = false;
            }

            var seconds = TimeSpan.FromMilliseconds(timer.ElapsedMilliseconds).TotalSeconds;
            var totalTime = string.Format("00:{0}", seconds.ToString("00"));
            if (seconds > 60)
            {
                var minutes = seconds / 60;

                seconds = seconds % 60;

                totalTime = string.Format("{0}:{1}", minutes.ToString("00"), seconds.ToString("00"));
            }

            this.SetMessage("Tiempo total: (" + totalTime + ")", true, true);

            var result = new AdvancedImportResult
            {
                Summary = Summary,
                WarningMessages = WarningMessages,
                ImportMessages = ImportMessages,
                IsValid = trdSerialized != null ? true : false,
                final = final,
                LastId = "document"
            };

            if (final && HadAnError)
            {
                HadAnError = false;
                result.IsValid = false;
            }

            if (!Validation)
            {
                WarningMessages.Clear();
                Summary.Clear();
            }

            return result;
        }

        public bool ValidateImportTrdDocument(XmlDocumentTrdAttributeSerializer item, ref TrdVersion trdVersionActive)
        {
            HasError = false;

            var totalWarningMessages = WarningMessages.Count;

            trdVersionActive = TrdVersionService.TrdVersions.Where(x => x.IsActive).FirstOrDefault();

            if (trdVersionActive == null)
            {
                WarningMessages.Add(string.Format("No existe version activa de TRD actualmente"));
                HasError = true;
            }


            if (string.IsNullOrEmpty(item.Code))
            {
                WarningMessages.Add(string.Format("Por favor validar el parametro Code en la entidad Document."));
                HasError = true;
            }

            if (string.IsNullOrEmpty(item.ValueInitial))
            {
                WarningMessages.Add(string.Format("Por favor validar el parametro ValueInitial en la entidad Document."));
                HasError = true;
            }
            else
            {
                if (item.ValueInitial.ToLower() == "true" || item.ValueInitial.ToLower() == "1" || item.ValueInitial.ToLower() == "false" || item.ValueInitial.ToLower() == "0")
                {
                    // Caso que sea correcto
                }
                else
                {
                    WarningMessages.Add(string.Format("Error en el parametro  ValueInitial el valor proporcionado '{0}' no se puede tomar como un booleano.", item.ValueInitial));
                    HasError = true;

                }
            }

            if (string.IsNullOrEmpty(item.Parent))
            {
                WarningMessages.Add(string.Format("Por favor validar el parametro Parent en la entidad Document."));
                HasError = true;
            }

            if (!string.IsNullOrEmpty(item.EntityType))
            {
                var docEntityType = DocumentService.GetDocumentType(item.EntityType);
                if (docEntityType == null)
                {
                    WarningMessages.Add(string.Format("El valor proporcionado en el parametro Entitytype no corresponde a un tipo documental."));
                    HasError = true;
                }

            }

            if (!string.IsNullOrEmpty(item.ValueInitial))
            {
                if (item.ValueInitial.ToLower() == "true" || item.ValueInitial.ToLower() == "1")
                {

                    if (!item.Metadatas.Any())
                    {
                        WarningMessages.Add(string.Format("Si se requiere recalcular metadatos de valores iniciales es necesario indicar metadatos"));
                        HasError = true;
                    }

                    foreach (var field in item.Metadatas)
                    {
                        if (string.IsNullOrEmpty(field))
                        {
                            WarningMessages.Add(string.Format("No se pueden enviar parametros de metadatos vacios"));
                            HasError = true;
                        }
                    }
                }
            }


            if (!string.IsNullOrEmpty(item.ValueInitial))
            {
                if (item.ValueInitial.ToLower() == "true" || item.ValueInitial.ToLower() == "1")
                {

                    var docEntityType = DocumentService.GetDocumentType(item.EntityType);
                    if (docEntityType == null)
                    {
                        WarningMessages.Add(string.Format("Si se requiere recalcular metadatos de valores iniciales es necesario indicar un entityType valido"));
                        HasError = true;
                    }
                }
            }


            if (!string.IsNullOrEmpty(item.RecalculatePermission))
            {
                if (item.RecalculatePermission.ToLower() == "true" || item.RecalculatePermission.ToLower() == "1" || item.RecalculatePermission.ToLower() == "false" || item.RecalculatePermission.ToLower() == "0")
                {
                    // Caso que sea correcto
                }
                else
                {
                    WarningMessages.Add(string.Format("Error en el parametro  RecalculatePermission el valor proporcionado '{0}' no se puede tomar como un booleano.", item.RecalculatePermission));
                    HasError = true;

                }
            }


            if (totalWarningMessages != WarningMessages.Count)
                this.SetMessage("(" + (_fin <= importTotal ? _fin : importTotal) + "/" + importTotal + ") Entidad " + item?.Code + ". " + WarningMessages.LastOrDefault());
           

            return HasError;
        }

        #endregion

        private object GetPropertyValue(PropertyInfo[] properties, object item, string propertyName)
        {
            var property = properties.FirstOrDefault(x => x.Name == propertyName);

            if (property != null)
            {
                return property.GetValue(item, null);
            }

            return null;
        }

        #region Metodos de importacion

        private AdvancedImportResult ImportFolderTrd(Stream stream)
        {

            if (this.TrdCache != null)
            {
                this.TrdCache.Clear();
            }

            var timer = Stopwatch.StartNew();
            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlFoldersTrdSerializer));

            var reader = XmlReader.Create(stream);

            XmlFoldersTrdSerializer trdSerialized = null;

            try
            {
                trdSerialized = serializer.Deserialize(reader) as XmlFoldersTrdSerializer;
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

            importCount = 0;
            TrdVersion trdVersionActive = null;
            if (trdSerialized != null && trdSerialized.Folders.Count > 0)
            {
                importTotal = trdSerialized.Folders.Count;

                IList<XmlFolderTrdAttributeSerializer> entities = trdSerialized.Folders;

                if (!Validation)
                {
                    Validation = true;
                    this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Importando...", true, true);
                }

   
                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true, true);

                foreach (var item in entities)
                {
                    importCount++;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;

                    if (_fin != 0 && importCount > _fin) break;

                    var totalWarningMessages = WarningMessages.Count;
                    IsValid = true;

                    List<Field> listMetadata = new List<Field>();
                    if (string.IsNullOrEmpty(item.ValueInitial))
                        item.ValueInitial = "0";

                    if (item.ValueInitial.ToLower() == "true" || item.ValueInitial.ToLower() == "1")
                    {
                        foreach (var field in item.Metadatas)
                        {
                            Field metadata = CustomFieldService.GetField(field);
                            listMetadata.Add(metadata);
                        }
                    }

                    var scFolder = DocumentService.GetFolder(item.Code);
                    var scParent = DocumentService.GetFolder(item.Parent);
                      

                    bool recalculate = false;
                    if (string.IsNullOrEmpty(item.RecalculatePermission))
                        item.RecalculatePermission = "0";

                    if (item.RecalculatePermission.ToLower() == "true" || item.RecalculatePermission.ToLower() == "1")
                    {
                        recalculate = true;
                    }



             

                    HasError = ValidateFolder(scFolder, scParent, ref trdVersionActive);

                    if(!HasError)
                    {
                        var idParent = scFolder.Parent.Id;
                        var propertiesOldParent = scFolder.Parent.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                        var entityNameOldParent = GetPropertyValue(propertiesOldParent, scFolder.Parent, "EntityDiscriminator");
                        var oldParent = entityNameOldParent.ToString().ToLower() == "casefolder" ? DocumentService.GetCaseFolder(idParent) :  DocumentService.GetFolder(idParent);

                        bool changeParent = oldParent != scParent;

                        if (changeParent)
                        {
                            this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Moviendo folder: " + scFolder.Code + " hacia nueva entidad: " + scParent.Code, true, true);

                            scFolder.Parent = scParent;
                            scFolder.TrdVersionId = scParent.TrdVersionId;
                        }

                        if (!string.IsNullOrEmpty(item.EntityType))
                        {
                            FolderType folderType = DocumentService.GetFolderType(item.EntityType);
                            if (folderType != null)
                            {
                                if (folderType != scFolder.EntityType)
                                {
                                    var oldSchemas = GetAllSchemasType(scFolder.EntityType);
                                    folderType.RecalculeTrd = true;
                                    Thread.Sleep(3000);
                                    DocumentService.ChangeFolderType(scFolder, folderType, null);

                                    this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Entidad reclasificada a la serie documental: " + scFolder.EntityType.Code, true, true);


                                    var newSchemas = GetAllSchemasType(scFolder.EntityType);
                                    AssingSchemas(scFolder, oldSchemas, newSchemas, trdVersionActive, oldParent, entityNameOldParent.ToString());
                                }

                            }
                        }

                        if (listMetadata.Any())
                        {
                            this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Procedemos al recaculo de metadatos", true, true);

                            foreach (var field in listMetadata)
                            {
                                scFolder.SetFieldValue(field, string.Empty);
                            }

                            DocumentService.SaveFolder(scFolder, false);

                            if (changeParent)
                            {
                                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Entidad movida exitosamente", true, true);
                            }
                                

                            this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Recalculo de permisos realizado exitosamente", true, true);
                        }
                        else
                        {

                            if (changeParent)
                            {
                                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Entidad movida exitosamente", true, true);
                            }
                       
                        }

                       

                        if (!HasError)
                        {
                            this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Entidad procesada correctamente", true, true);

                            if (recalculate)
                            {
                                TrdPermission trdPermission = new TrdPermission()
                                {
                                    Code = scFolder.Code,
                                    State = "Pending",
                                    DateCreated = DateTime.Now.ToUniversalTime(),
                                    Entity = "Folder",
                                    ContentId = scFolder.Id,
                                    RecalculatePermission = recalculate,
                                    Trd = trdVersionActive.Id
                                };

                                TrdVersionService.SaveOrUpdateTrdPermission(trdPermission);
                            }
                           
                        }

                    }
                      
                }
                

                final = (importTotal <= _fin || _fin == 0);

                if (HasError)
                {
                    final = true;
                }
            }
            else
            {
                final = true;

                if (trdSerialized != null && trdSerialized.Folders.Count <= 0)
                {
                    WarningMessages.Add(string.Format("Error en la entidad Folder no se encontraron elementos a validar"));
                    this.SetMessage("Error = " + WarningMessages.LastOrDefault(), false, true);
                    HasError = true;
                }
                else
                {
                    this.SetMessage("Error = " + WarningMessages.LastOrDefault(), false, true);
                    this.logger.Error(WarningMessages.LastOrDefault());
                    HasError = true;
                }
            }

            timer.Stop();

            if (final)
            {
                Validation = false;
            }

            var seconds = TimeSpan.FromMilliseconds(timer.ElapsedMilliseconds).TotalSeconds;
            var totalTime = string.Format("00:{0}", seconds.ToString("00"));
            if (seconds > 60)
            {
                var minutes = seconds / 60;

                seconds = seconds % 60;

                totalTime = string.Format("{0}:{1}", minutes.ToString("00"), seconds.ToString("00"));
            }

            this.SetMessage("Se ha impotado un total de (" + importCount + "/" + importTotal + ") entidad Folder ");

            this.SetMessage("Tiempo total: (" + totalTime + ")", true, true);

            if (final && !HasError)
            {
                // Asegúrate de que el stream esté posicionado al principio
                if (stream.CanSeek)
                {
                    stream.Position = 0;
                }

                string nameFile = $"ImportFileAutomatic.xml";

                Core.Application.EventLog eventLog = CreateEventLogAndSaveFile(stream, nameFile, trdVersionActive);
                if (eventLog != null)
                {
                    const string moduleName = "TRD";
                    ImportMessages.Add(string.Format("Importación de entidad ({0}) - Nombre del fichero: {1} - Tamaño del fichero:  {2} - Autor: {3} -  <a href='{4}'>Ir a la Auditoria</a>", moduleName, nameFile, stream.Length, HttpContext.Current.User.Identity.Name, Geturl() + eventLog.Id));
                }
            }


            var result = new AdvancedImportResult
            {
                Summary = Summary,
                WarningMessages = WarningMessages,
                ImportMessages = ImportMessages,
                IsValid = trdSerialized != null ? true : false,
                final = final,
                LastImportId = final ? "casefolder" : "folder",
                LastId = "folder"

            };

            if (HasError)
            {
                result.IsValid = false;
            }

            if (!Validation)
            {
                WarningMessages.Clear();
                Summary.Clear();
            }



            return result;
        }


        public bool ValidateFolder(Folder scFolder, Folder scParent, ref TrdVersion trdVersionActive)
        {
            HasError = false;
            var totalWarningMessages = WarningMessages.Count;

            trdVersionActive = TrdVersionService.TrdVersions.Where(x => x.IsActive).FirstOrDefault();

            if (trdVersionActive == null)
            {
                WarningMessages.Add(string.Format("No existe version activa de TRD actualmente"));
                HasError = true;
            }


            if (scFolder.IsClosed)
            {
                WarningMessages.Add(string.Format("No se puede mover una carpeta cerrada {0} - {1}.", scFolder.Code, scFolder.Name));
                HasError = true;
            }

            if (scFolder.IsArchived)
            {
                WarningMessages.Add(string.Format("No se puede mover una carpeta archivada {0} - {1}.", scFolder.Code, scFolder.Name));
                HasError = true;
            }

            if (scParent.IsClosed)
            {
                WarningMessages.Add(string.Format("La entidad no se puede mover a una carpeta cerrada {0} - {1}.", scParent.Code, scParent.Name));
                HasError = true;
            }

            if (scParent.TrdVersionId != (trdVersionActive != null ? trdVersionActive.Id : Guid.Empty))
            {
                WarningMessages.Add(string.Format("La carpeta hacia donde va dirigida no corresponde a la version activa de TRD <strong> {0} - {1} - {2}. </strong>", scParent.Code, scParent.Name, GetTrd(scParent.TrdVersionId)?.VersionLabel));
                HasError = true;
            }


            if (totalWarningMessages != WarningMessages.Count)
                this.SetMessage("(" + importCount + "/" + importTotal + ") Error en la entidad Folder <strong>" + scFolder.Code + "</strong>. " + WarningMessages.LastOrDefault());



            return HasError;
        }

        private AdvancedImportResult ImportCaseFolderTrd(Stream stream)
        {

            if (this.TrdCache != null)
            {
                this.TrdCache.Clear();
            }

            var timer = Stopwatch.StartNew();
            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlCaseFoldersTrdSerializer));

            var reader = XmlReader.Create(stream);

            XmlCaseFoldersTrdSerializer trdSerialized = null;



            try
            {
                trdSerialized = serializer.Deserialize(reader) as XmlCaseFoldersTrdSerializer;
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


            importCount = 0;
            TrdVersion trdVersionActive = null;

            if (trdSerialized != null && trdSerialized.CaseFolders.Count > 0)
            {
                importTotal = trdSerialized.CaseFolders.Count;
   
                IList<XmlCaseFolderTrdAttributeSerializer> entities = trdSerialized.CaseFolders;

                if (!Validation)
                {
                    Validation = true;
                    this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Importando...", true, true);
                }

 
                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true, true);

                foreach (var item in entities)
                {
                    importCount++;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;

                    if (_fin != 0 && importCount > _fin) break;

                    var totalWarningMessages = WarningMessages.Count;
                    IsValid = true;

                    List<Field> listMetadata = new List<Field>();
                    if (string.IsNullOrEmpty(item.ValueInitial))
                        item.ValueInitial = "0";

                    if (item.ValueInitial.ToLower() == "true" || item.ValueInitial.ToLower() == "1")
                    {
                        foreach (var field in item.Metadatas)
                        {
                            Field metadata = CustomFieldService.GetField(field);
                            listMetadata.Add(metadata);
                        }
                    }

                    var scCaseFolder = DocumentService.GetCaseFolder(item.Code);
                    var scParent = ContentService.GetContentByCode(item.Parent);

                    bool recalculate = false;
                    if (string.IsNullOrEmpty(item.RecalculatePermission))
                        item.RecalculatePermission = "0";

                    if (item.RecalculatePermission.ToLower() == "true" || item.RecalculatePermission.ToLower() == "1")
                    {
                        recalculate = true;
                    }

                    
                       
                    HasError = ValidateCaseFolder(scCaseFolder, scParent, item, ref trdVersionActive);

                    if (!HasError)
                    {

                        var idParent = scCaseFolder.Parent.Id;
                        var propertiesOldParent = scCaseFolder.Parent.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                        var entityNameOldParent = GetPropertyValue(propertiesOldParent, scCaseFolder.Parent, "EntityDiscriminator");
                        var oldParent = entityNameOldParent.ToString().ToLower() == "casefolder" ? DocumentService.GetCaseFolder(idParent) : DocumentService.GetFolder(idParent);
                        scCaseFolder.TrdEntityType = scCaseFolder.EntityType.Id;
                        var properties = scParent.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                        var entityNameSc = GetPropertyValue(properties, scParent, "EntityDiscriminator");

                        var parent = entityNameSc.ToString().ToLower() == "folder" ? DocumentService.GetFolder(scParent.Id) : DocumentService.GetCaseFolder(scParent.Id);

                        bool changeParent = oldParent != parent;

                        if (changeParent)
                        {
                            this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Moviendo casefolder: " + scCaseFolder.Code + " hacia nueva entidad: " + scParent.Code, true, true);

                            scCaseFolder.Parent = parent;
                            scCaseFolder.TrdVersionId = parent.TrdVersionId;
                        }

                        CaseFolderType casefolderType = null;
                        validateEntityType(item, entityNameSc.ToString(), ref casefolderType, true);

  
                        //CaseFolderType casefolderType = DocumentService.GetCaseFolderType(item.EntityType);
                        if (casefolderType != null)
                        {
                            if (casefolderType != scCaseFolder.EntityType)
                            {

                                var oldSchemas = GetAllSchemasType(scCaseFolder.EntityType);

                                casefolderType.RecalculeTrd = true;
                                Thread.Sleep(3000);
                                DocumentService.ChangeCaseFolderType(scCaseFolder, casefolderType, null);

                                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Entidad reclasificada a la serie documental: " + scCaseFolder.EntityType.Code, true, true);


                                var newSchemas = GetAllSchemasType(scCaseFolder.EntityType);
                                AssingSchemas(scCaseFolder, oldSchemas, newSchemas, trdVersionActive, oldParent, entityNameOldParent.ToString());
                            }

                        }
                        


                        if (listMetadata.Any())
                        {
                            this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Procedemos al recaculo de metadatos", true, true);

                            foreach (var field in listMetadata)
                            {
                                scCaseFolder.SetFieldValue(field, string.Empty);
                            }

                            DocumentService.SaveCaseFolder(scCaseFolder, false);

                            if (changeParent)
                            {
                                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Entidad movida exitosamente", true, true);

                            }

                            this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Recalculo de permisos realizado exitosamente", true, true);
                        }
                        else
                        {
                            if (changeParent)
                            {
                                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Entidad movida exitosamente", true, true);
                            }
                               
                        }

                        
                    }

                    if (!HasError)
                    {
                        this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Entidad procesada correctamente", true, true);

                        if (recalculate)
                        {
                            TrdPermission trdPermission = new TrdPermission()
                            {
                                Code = scCaseFolder.Code,
                                State = "Pending",
                                DateCreated = DateTime.Now.ToUniversalTime(),
                                Entity = "CaseFolder",
                                ContentId = scCaseFolder.Id,
                                RecalculatePermission = recalculate,
                                Trd = trdVersionActive.Id

                            };

                            TrdVersionService.SaveOrUpdateTrdPermission(trdPermission);
                        }
                        
                    }
                }
                

                final = (importTotal <= _fin || _fin == 0);

                if (HasError)
                {
                    final = true;
                }
            }
            else
            {
                final = true;

                if (trdSerialized != null && trdSerialized.CaseFolders.Count <= 0)
                {
                    WarningMessages.Add(string.Format("Error en la entidad CaseFolder no se encontraron elementos a importar"));
                    HasError = true;
                }
                else
                {
                    this.SetMessage("Error = " + WarningMessages.LastOrDefault(), false, true);
                    HasError = true;
                }
            }

            timer.Stop();

            if (final)
            {
                Validation = false;
            }

            var seconds = TimeSpan.FromMilliseconds(timer.ElapsedMilliseconds).TotalSeconds;
            var totalTime = string.Format("00:{0}", seconds.ToString("00"));
            if (seconds > 60)
            {
                var minutes = seconds / 60;

                seconds = seconds % 60;

                totalTime = string.Format("{0}:{1}", minutes.ToString("00"), seconds.ToString("00"));
            }

            this.SetMessage("Se ha impotado un total de (" + importCount + "/" + importTotal + ") entidad CaseFolder ");
            this.SetMessage("Tiempo total: (" + totalTime + ")", true, true);


            if (final && !HasError)
            {
                // Asegúrate de que el stream esté posicionado al principio
                if (stream.CanSeek)
                {
                    stream.Position = 0;
                }

                string nameFile = $"ImportFileAutomatic.xml";

                Core.Application.EventLog eventLog = CreateEventLogAndSaveFile(stream, nameFile, trdVersionActive);
                if (eventLog != null)
                {
                    const string moduleName = "TRD";
                    ImportMessages.Add(string.Format("Importación de entidad ({0}) - Nombre del fichero: {1} - Tamaño del fichero:  {2} - Autor: {3} -  <a href='{4}'>Ir a la Auditoria</a>", moduleName, nameFile, stream.Length, HttpContext.Current.User.Identity.Name, Geturl() + eventLog.Id));
                }
            }

            var result = new AdvancedImportResult
            {
                Summary = Summary,
                WarningMessages = WarningMessages,
                ImportMessages = ImportMessages,
                IsValid = trdSerialized != null ? true : false,
                final = final,
                LastImportId = final ? "document" : "casefolder",
                LastId = "casefolder"
            };

            if (HasError)
            {
                result.IsValid = false;
            }

            if (!Validation)
            {
                WarningMessages.Clear();
                Summary.Clear();
            }

            return result;
        }

        public bool ValidateCaseFolder(CaseFolder scFolder, StaticContent scParent, XmlCaseFolderTrdAttributeSerializer item, ref TrdVersion trdVersionActive)
        {
            HasError = false;
            var totalWarningMessages = WarningMessages.Count;

            trdVersionActive = TrdVersionService.TrdVersions.Where(x => x.IsActive).FirstOrDefault();

            if (trdVersionActive == null)
            {
                WarningMessages.Add(string.Format("No existe version activa de TRD actualmente"));
                HasError = true;
            }


            if (scFolder.IsClosed)
            {
                WarningMessages.Add(string.Format("No se puede mover una carpeta cerrada {0} - {1}.", scFolder.Code, scFolder.Name));
                HasError = true;
            }

            if (scFolder.IsArchived)
            {
                WarningMessages.Add(string.Format("No se puede mover una carpeta archivada {0} - {1}.", scFolder.Code, scFolder.Name));
                HasError = true;
            }

            var properties = scParent.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var entityNameSc = GetPropertyValue(properties, scParent, "EntityDiscriminator");
            var parent = entityNameSc.ToString().ToLower() == "folder" ? DocumentService.GetFolder(scParent.Id) : DocumentService.GetCaseFolder(scParent.Id);

            if (parent != null)
            {
                if (parent.IsClosed)
                {
                    WarningMessages.Add(string.Format("La entidad no se puede mover a una carpeta cerrada {0} - {1}.", parent.Code, parent.Name));
                    HasError = true;
                }

                if (parent.IsArchived)
                {
                    WarningMessages.Add(string.Format("No se puede mover una carpeta archivada {0} - {1}.", parent.Code, parent.Name));
                    HasError = true;
                }

                if (parent.TrdVersionId != (trdVersionActive != null ? trdVersionActive.Id : Guid.Empty))
                {
                    WarningMessages.Add(string.Format("La carpeta hacia donde va dirigida no corresponde a la version activa de TRD <strong> {0} - {1} - {2}. </strong>", parent.Code, parent.Name, GetTrd(parent.TrdVersionId)?.VersionLabel));
                    HasError = true;
                }
            }

            if (!string.IsNullOrEmpty(item.EntityType))
            {
                var caseFolderType = DocumentService.GetCaseFolderType(item.EntityType);
                if (caseFolderType == null)
                {
                    WarningMessages.Add(string.Format("El codigo {0} en el parametro EntityType proporcionado no corresponde a una serie documental.", item.EntityType));
                    HasError = true;
                }
            }



            if (totalWarningMessages != WarningMessages.Count)
                this.SetMessage("(" + importCount + "/" + importTotal + ") Error en la entidad CaseFolder <strong>" + scFolder.Code + "</strong>. " + WarningMessages.LastOrDefault());


            return HasError;
        }

        private AdvancedImportResult ImportDocumentTrd(Stream stream, string nameFile = "")
        {

            if (this.TrdCache != null)
            {
                this.TrdCache.Clear();
            }

            var timer = Stopwatch.StartNew();
            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlDocumentsTrdSerializer));

            var reader = XmlReader.Create(stream);

            XmlDocumentsTrdSerializer trdSerialized = null;

            try
            {
                trdSerialized = serializer.Deserialize(reader) as XmlDocumentsTrdSerializer;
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

            importCount = 0;
            TrdVersion trdVersionActive = null;


            if (trdSerialized != null && trdSerialized.Documents.Count > 0)
            {
                importTotal = trdSerialized.Documents.Count;
                IList<XmlDocumentTrdAttributeSerializer> entities = trdSerialized.Documents;

                if (!Validation)
                {
                    Validation = true;
                    this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Importando...", true, true);
                }

                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true, true);

                foreach (var item in entities)
                {
                    importCount++;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;

                    if (_fin != 0 && importCount > _fin) break;

                    var totalWarningMessages = WarningMessages.Count;
                    IsValid = true;

                    List<Field> listMetadata = new List<Field>();
                    if (string.IsNullOrEmpty(item.ValueInitial))
                        item.ValueInitial = "0";

                    if (item.ValueInitial.ToLower() == "true" || item.ValueInitial.ToLower() == "1")
                    {
                        foreach (var field in item.Metadatas)
                        {
                            Field metadata = CustomFieldService.GetField(field);
                            listMetadata.Add(metadata);
                        }
                    }

                    var scDocument = DocumentService.GetDocument(item.Code);
                    var scParent = ContentService.GetContentByCode(item.Parent);

                    bool recalculate = false;
                    if (string.IsNullOrEmpty(item.RecalculatePermission))
                        item.RecalculatePermission = "0";

                    if (item.RecalculatePermission.ToLower() == "true" || item.RecalculatePermission.ToLower() == "1")
                    {
                        recalculate = true;
                    }



                    HasError = ValidateDocument(scDocument, scParent, item, ref trdVersionActive);

                    if (!HasError)
                    {
                        var idParent = scDocument.Parent.Id;
                        var propertiesOldParent = scDocument.Parent.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                        var entityNameOldParent = GetPropertyValue(propertiesOldParent, scDocument.Parent, "EntityDiscriminator");
                        var oldParent = entityNameOldParent.ToString().ToLower() == "casefolder" ? DocumentService.GetCaseFolder(idParent) : DocumentService.GetFolder(idParent);
                        scDocument.TrdEntityType = scDocument.EntityType.Id;
                        var properties = scParent.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                        var entityNameSc = GetPropertyValue(properties, scParent, "EntityDiscriminator");

                        bool changeParent = oldParent.Id != scParent.Id;

                        if (changeParent)
                        {
                            this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Moviendo documento: " + scDocument.Code + " hacia nueva entidad: " + scParent.Code, true, true);

                            scDocument.TrdVersionId = scParent.TrdVersionId;
                        }

                        List<Adapting.Document.Domain.Document> listDocument = new List<Adapting.Document.Domain.Document>();
                        listDocument.Add(scDocument);

                        // Ahora, listDocument es una colección que implementa IEnumerable<Document>
                        IEnumerable<Adapting.Document.Domain.Document> enumerableDocuments = listDocument;
                        scDocument.NotRecalculatePermission = true;

                        
                        switch (entityNameSc.ToString().ToLower())
                        {
                            case "folder":
                                Folder scParentFolder = DocumentService.GetFolder(scParent.Id);
                                if (changeParent)
                                {
                                    DocumentService.MoveDocumentToFolder(scParentFolder, enumerableDocuments, "[code]");
                                }
                             
                                break;
                            case "casefolder":
                                CaseFolder scParentCaseFolder = DocumentService.GetCaseFolder(scParent.Id);

                                bool existCaseFolderElement = false;
                                var caseFolderElement = DocumentService.GetCaseFolderElement(!string.IsNullOrEmpty(item.EntityType) ? item.EntityType : scDocument.EntityType.Code);
                                if (caseFolderElement != null) existCaseFolderElement = true;

                                if (existCaseFolderElement)
                                {
                                    var holder = scParentCaseFolder.CaseFolderHolders.Where(x => x.CaseFolderElement == caseFolderElement).FirstOrDefault();
                                    if (holder != null || scParentCaseFolder.EntityType.Id == caseFolderElement.CaseFolderType.Id)
                                    {
                                        var csHolder = new CaseFolderHolder
                                        {
                                            Document = null,
                                            CaseFolder = scParentCaseFolder,
                                            CaseFolderElement = caseFolderElement,
                                            IsReference = false,
                                            IsLabeled = false
                                        };

                                        DocumentService.MoveToCaseFolderHolder(scDocument, csHolder, csHolder.CaseFolder, false);
                                    }
                                    else
                                        existCaseFolderElement = false;

                                }

                                if (changeParent && !existCaseFolderElement)
                                {
                                    DocumentService.MoveDocumentToCaseFolder(scParentCaseFolder, enumerableDocuments, "[code]");
                                }

                                break;
                        }
                        

                        if (!string.IsNullOrEmpty(item.EntityType))
                        {
                            DocumentType documentType = DocumentService.GetDocumentType(item.EntityType);
                            if (documentType != null)
                            {
                                if (documentType != scDocument.EntityType)
                                {
                                    var oldSchemas = GetAllSchemasType(scDocument.EntityType);
                                    scDocument.EntityType = documentType;
                                    Thread.Sleep(3000);
                                    scDocument.DateModified = DateTime.Now.ToUniversalTime();
                                    DocumentService.SaveDocument(scDocument, false);

                                    this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Entidad reclasificada al tipo documental: " + scDocument.EntityType.Code, true, true);

                                    var newSchemas = GetAllSchemasType(scDocument.EntityType);
                                    AssingSchemas(scDocument, oldSchemas, newSchemas, trdVersionActive, oldParent, entityNameOldParent.ToString());
                                }
                            }
                        }


                        if (listMetadata.Any())
                        {
                            this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Procedemos al recaculo de metadatos", true, true);

                            foreach (var field in listMetadata)
                            {
                                scDocument.SetFieldValue(field, string.Empty);
                            }

                            DocumentService.SaveDocument(scDocument, false);

                            if (changeParent)
                            {
                                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Entidad movida exitosamente", true, true);
                            }
                               
                            this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Recalculo de metadatos realizado exitosamente", true, true);
                        }
                        else
                        {
                            if (changeParent)
                            {
                                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Entidad movida exitosamente", true, true);
                            }
                               
                        }

                    }

                    if (!HasError)
                    {
                        this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Entidad procesada correctamente", true, true);

                        if (recalculate)
                        {
                            TrdPermission trdPermission = new TrdPermission()
                            {
                                Code = scDocument.Code,
                                State = "Pending",
                                DateCreated = DateTime.Now.ToUniversalTime(),
                                Entity = "Document",
                                ContentId = scDocument.Id,
                                RecalculatePermission = recalculate,
                                Trd = trdVersionActive.Id
                            };

                            TrdVersionService.SaveOrUpdateTrdPermission(trdPermission);
                        }
                        
                    }

                }
                

                final = (importTotal <= _fin || _fin == 0);

                if (HasError)
                {
                    final = true;
                }
            }
            else
            {
                final = true;

                if (trdSerialized != null && trdSerialized.Documents.Count <= 0)
                {
                    WarningMessages.Add(string.Format("Error en la entidad Document no se encontraron elementos a importar"));
                    this.SetMessage("Error = " + WarningMessages.LastOrDefault(), false, true);
                    HasError = true;
                }
                else
                {
                    this.SetMessage("Error = " + WarningMessages.LastOrDefault(), false, true);
                    HasError = true;
                }
            }

            timer.Stop();

            if (final)
            {
                Validation = false;
            }

            var seconds = TimeSpan.FromMilliseconds(timer.ElapsedMilliseconds).TotalSeconds;
            var totalTime = string.Format("00:{0}", seconds.ToString("00"));
            if (seconds > 60)
            {
                var minutes = seconds / 60;

                seconds = seconds % 60;

                totalTime = string.Format("{0}:{1}", minutes.ToString("00"), seconds.ToString("00"));
            }

            this.SetMessage("Se ha impotado un total de (" + importCount + "/" + importTotal + ") entidad Document ");
            this.SetMessage("Tiempo total: (" + totalTime + ")", true, true);

            if (final && !HasError)
            {
                // Asegúrate de que el stream esté posicionado al principio
                if (stream.CanSeek)
                {
                    stream.Position = 0;
                }

                nameFile = $"ImportFileAutomatic.xml";

                Core.Application.EventLog eventLog = CreateEventLogAndSaveFile(stream, nameFile, trdVersionActive);
                if (eventLog != null)
                {
                    const string moduleName = "TRD";
                    ImportMessages.Add(string.Format("Importación de entidad ({0}) - Nombre del fichero: {1} - Tamaño del fichero:  {2} - Autor: {3} -  <a href='{4}'>Ir a la Auditoria</a>", moduleName, nameFile, stream.Length, HttpContext.Current.User.Identity.Name, Geturl() + eventLog.Id));
                }
            }


            var result = new AdvancedImportResult
            {
                Summary = Summary,
                WarningMessages = WarningMessages,
                ImportMessages = ImportMessages,
                IsValid = trdSerialized != null ? true : false,
                final = final,
                LastImportId = final ? "" : "document",
                LastId = "document"
            };

            if (HasError)
            {
                result.IsValid = false;
            }

            if (!Validation)
            {
                WarningMessages.Clear();
                Summary.Clear();
            }

            return result;
        }

        public bool ValidateDocument(Domain.Document scDocument, StaticContent scParent, XmlDocumentTrdAttributeSerializer item, ref TrdVersion trdVersionActive)
        {
            HasError = false;
            var totalWarningMessages = WarningMessages.Count;

            trdVersionActive = TrdVersionService.TrdVersions.Where(x => x.IsActive).FirstOrDefault();

            if (trdVersionActive == null)
            {
                WarningMessages.Add(string.Format("No existe version activa de TRD actualmente"));
                HasError = true;
            }

            if (scDocument.WorkflowState == "Published")
            {
                WarningMessages.Add(string.Format("No se puede mover un documento  publicado {0} - {1}.", scDocument.Code, scDocument.Name));
                HasError = true;
            }

            if (scDocument.WorkflowState == "Rejected")
            {
                WarningMessages.Add(string.Format("No se puede mover un documento  rechazado {0} - {1}.", scDocument.Code, scDocument.Name));
                HasError = true;
            }

            var properties = scParent.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var entityNameSc = GetPropertyValue(properties, scParent, "EntityDiscriminator");
            var parent = entityNameSc.ToString().ToLower() == "folder" ? DocumentService.GetFolder(scParent.Id) : DocumentService.GetCaseFolder(scParent.Id);

            if (parent != null)
            {
                if (parent.IsClosed)
                {
                    WarningMessages.Add(string.Format("La entidad no se puede mover a una carpeta cerrada {0} - {1}.", parent.Code, parent.Name));
                    HasError = true;
                }

                if (parent.IsArchived)
                {
                    WarningMessages.Add(string.Format("No se puede mover una carpeta archivada {0} - {1}.", parent.Code, parent.Name));
                    HasError = true;
                }

                if (parent.TrdVersionId != trdVersionActive.Id)
                {
                    WarningMessages.Add(string.Format("La carpeta hacia donde va dirigida no corresponde a la version activa de TRD <strong> {0} - {1} - {2}. </strong>", parent.Code, parent.Name, GetTrd(parent.TrdVersionId)?.VersionLabel));
                    HasError = true;
                }
            }

            if (!string.IsNullOrEmpty(item.EntityType))
            {
                var documentType = DocumentService.GetDocumentType(item.EntityType);
                if (documentType == null)
                {
                    WarningMessages.Add(string.Format("El codigo {0} en el parametro EntityType proporcionado no corresponde a un tipo documental.", item.EntityType));
                    HasError = true;
                }
            }



            if (totalWarningMessages != WarningMessages.Count)
            {
                this.SetMessage("(" + importCount + "/" + importTotal + ") Error entidad Document <strong> " + scDocument.Code + "</strong>. " + WarningMessages.LastOrDefault());
            }


            return HasError;
        }


        private Core.Application.EventLog CreateEventLogAndSaveFile(Stream stream, string nameFile, TrdVersion trdVersion)
        {
            EventLog eventLog = null;
            var moduleName = "TRD";
            // Guardamos log de la importación

            var fullName = trdVersion.GetType().FullName;
            if (trdVersion.ToString() == "Adapting.Document.Domain.TrdVersion")
            {
                fullName = "Versión de TRD/TVD";
            }

            if (!string.IsNullOrEmpty(nameFile))
            {
                var target = typeof(TrdVersion);
                eventLog = new EventLog
                {
                    UserName = HttpContext.Current.User.Identity.Name,
                    Action = EventAction.ImportTrdPermission,
                    Date = DateTime.Now.ToUniversalTime(),
                    Ip = "127.0.0.1",
                    Target = AuditListener.GetTargetByType(target),
                    TargetName = fullName,
                    TargetId = trdVersion.Id,
                    Description = string.Format("Importación de entidad ({0}) - Nombre del fichero: {1} - Tamaño del fichero:  {2} - Autor: {3}", moduleName, "ImportFileAutomatic.xml", FormatFileSize(stream.Length), HttpContext.Current.User.Identity.Name),
                    Module = "TRD",
                    Parameters = new EventData(new Dictionary<string, KeyValuePair<object, object>>())

            };

                EventLogRepository.SaveOrUpdate(eventLog);
            }

            //Guardar fichero Xml de importación en abox
            if (eventLog != null)
            {
                var file = new Adapting.Core.Contents.File
                {
                    Code = eventLog.Id.ToString(),
                    Size = stream.Length,
                    Name = "ImportFileAutomatic.xml",
                    MimeType = MimeHelper.MimeType(nameFile),
                    Path = eventLog.Id + "_ImportFileAutomatic.xml",
                    RepositoryName = FileRepository.ImportRepository
                };



                RepositoryService.GetRepository(FileRepository.ImportRepository).SaveContent(stream, file);

                // Guardamos en BD
                ContentService.SaveFile(file, true);

            }

            return eventLog;
        }


        private string FormatFileSize(long bytes)
        {
            const int unit = 1024;
            if (bytes < unit) { return $"{bytes} B"; }

            var exp = (int)(Math.Log(bytes) / Math.Log(unit));
            return $"{bytes / Math.Pow(unit, exp):F2} {("KMGTPE")[exp - 1]}B";
        }

        public string Geturl()
        {
            var url = HttpContext.Current.Request.Url.ToString();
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

        public void AssingSchemas(StaticContent item, IEnumerable<Schema> oldSchemas, IEnumerable<Schema> newSchemas, TrdVersion trdVersion, StaticContent oldParent, string entityNameDestiny)
        {
            var uniqueItems = new List<Schema>();
            var schemaRepository = ServiceLocator.Current.GetInstance<IRepository<Schema>>();
            TextWriter writer = new StringWriter();

            var trdVersionController = DependencyResolver.Current.GetService<TrdVersionsController>();
            var controllerContext = new ControllerContext(HttpContext.Current.Request.RequestContext, trdVersionController);
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                                    new WebFormView(controllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            foreach (var old in oldSchemas)
            {
                if (!newSchemas.Contains(old))
                {
                    uniqueItems.Add(old);
                }
            }

            var propertiesSource = item.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var entity = GetPropertyValue(propertiesSource, item, "EntityDiscriminator").ToString();
            string codeSchema = string.Format("{0}.Trd.Schema.{1}", entity.ToLower() == "document" ? "Doc" : entity.ToLower() == "casefolder" ? "Exp" : "Fol", trdVersion.VersionLabel);
            Schema schemaTrd = CustomFieldService.FindAllSchemas().Where(x => x.Code == codeSchema).FirstOrDefault();
            // Expresión regular para encontrar un GUID
            string pattern = @"\b([a-f0-9]{8}-[a-f0-9]{4}-[a-f0-9]{4}-[a-f0-9]{4}-[a-f0-9]{12})\b";

            if (schemaTrd == null)
            {
                if (uniqueItems.Any())
                {
                    var section = new Schema
                    {
                        Code = string.Format("{0}.Trd.Schema.{1}", entity.ToLower() == "document" ? "Doc" : entity.ToLower() == "casefolder" ? "Exp" : "Fol", trdVersion.VersionLabel),
                        Name = new CultureString("es", $"TRD Metadatos [{trdVersion.VersionLabel}]"),
                        Entity = entity,
                        Position = 100,
                        NumbersColumns = "1"
                    };

                    schemaRepository.SaveOrUpdate(section);

                    switch (entity.ToLower())
                    {
                        case "casefolder":
                            var cf = item as CaseFolder;
                            if (cf.Schemas.Where(x => x.Code == codeSchema).FirstOrDefault() == null)
                            {
                                cf.Schemas.Add(section);
                            }

                            foreach (var sc in uniqueItems)
                            {
                                foreach (var field in sc.Fields)
                                {
                                    string valueMetadataMirror = string.Empty;
                                    var fieldCopy = CustomFieldService.GetField($"{field.Code}.{trdVersion.VersionLabel}");
                                    if (fieldCopy == null)
                                    {
                                        if (field.Type.ToString().ToLower() == "mirrorfield")
                                        {
                                            fieldCopy = (Field)Activator.CreateInstance(FieldProvider.GetFieldType("String"));
                                            fieldCopy = CreateCloneMirrorField(fieldCopy, field, trdVersion);
                                        }
                                        else
                                        {
                                            fieldCopy = field.Clone() as Field;
                                            fieldCopy.Name = new CultureString(CultureInfo.CurrentUICulture.Name, $"[{fieldCopy.Schema.Name.SingleString}] -> {fieldCopy.Name.SingleString}");
                                            fieldCopy.Code = $"{fieldCopy.Code}.{trdVersion.VersionLabel}";

                                        }

                                        fieldCopy.Schema = section;
                                        fieldCopy.Featured = false;
                                        fieldCopy.Compulsory = false;
                                        fieldCopy.Compressible = false;


                                        foreach (var roles in field.ViewRoles)
                                        {
                                            if (roles == null) continue;
                                            fieldCopy.ViewRoles.Add(roles);

                                        }

                                        CustomFieldService.SaveField(fieldCopy);
                                    }

                                    FieldValue fv = cf.GetFieldValue(field.Code);
                                    if (field.Type.ToString().ToLower() == "mirrorfield")
                                    {
                                        var old = entityNameDestiny == "casefolder" ? oldParent as CaseFolder : oldParent as Folder;
                                        if (fv != null)
                                        {
                                            var value = fv.Field.ViewValue(helper, fv?.RawValue, cf);

                                            if (value == MvcHtmlString.Empty)
                                            {
                                                CaseFolder copyCf = cf.Clone() as CaseFolder;
                                                copyCf.Parent = old;
                                                value = fv.Field.ViewValue(helper, fv?.RawValue, copyCf);
                                            }

                                            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
                                            Match match = regex.Match(value != MvcHtmlString.Empty ? value.ToString() : string.Empty);

                                            // Verificar si se encontró un GUID
                                            if (match.Success)
                                            {
                                                valueMetadataMirror = match.Value;
                                            }
                                            else
                                            {
                                                valueMetadataMirror = value != MvcHtmlString.Empty ? Regex.Replace(value.ToString(), "<.*?>", string.Empty) : string.Empty;
                                            }
                                        }
                                    }
                                    cf.FieldValues.Add(new FieldValue { Field = fieldCopy, Value = !string.IsNullOrEmpty(valueMetadataMirror) ? valueMetadataMirror : fv?.RawValue });
                                }
                            }

                            break;

                        case "folder":
                            var fol = item as Folder;
                            if (fol.Schemas.Where(x => x.Code == codeSchema).FirstOrDefault() == null)
                            {
                                fol.Schemas.Add(section);
                            }

                            foreach (var sc in uniqueItems)
                            {
                                foreach (var field in sc.Fields)
                                {
                                    string valueMetadataMirror = string.Empty;
                                    var fieldCopy = CustomFieldService.GetField($"{field.Code}.{trdVersion.VersionLabel}");
                                    if (fieldCopy == null)
                                    {
                                        if (field.Type.ToString().ToLower() == "mirrorfield")
                                        {
                                            fieldCopy = (Field)Activator.CreateInstance(FieldProvider.GetFieldType("String"));
                                            fieldCopy = CreateCloneMirrorField(fieldCopy, field, trdVersion);
                                        }
                                        else
                                        {
                                            fieldCopy = field.Clone() as Field;
                                            fieldCopy.Name = new CultureString(CultureInfo.CurrentUICulture.Name, $"[{fieldCopy.Schema.Name.SingleString}] -> {fieldCopy.Name.SingleString}");
                                            fieldCopy.Code = $"{fieldCopy.Code}.{trdVersion.VersionLabel}";

                                        }

                                        fieldCopy.Schema = section;
                                        fieldCopy.Featured = false;
                                        fieldCopy.Compulsory = false;
                                        fieldCopy.Compressible = false;


                                        foreach (var roles in field.ViewRoles)
                                        {
                                            if (roles == null) continue;
                                            fieldCopy.ViewRoles.Add(roles);

                                        }

                                        CustomFieldService.SaveField(fieldCopy);
                                    }

                                    FieldValue fv = fol.GetFieldValue(field.Code);
                                    if (field.Type.ToString().ToLower() == "mirrorfield")
                                    {
                                        var old = entityNameDestiny == "casefolder" ? oldParent as CaseFolder : oldParent as Folder;
                                        if (fv != null)
                                        {
                                            var value = fv.Field.ViewValue(helper, fv?.RawValue, fol);

                                            if (value == MvcHtmlString.Empty)
                                            {
                                                Folder copyFol = fol.Clone() as Folder;
                                                copyFol.Parent = old;
                                                value = fv.Field.ViewValue(helper, fv?.RawValue, copyFol);
                                            }

                                            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
                                            Match match = regex.Match(value != MvcHtmlString.Empty ? value.ToString() : string.Empty);

                                            // Verificar si se encontró un GUID
                                            if (match.Success)
                                            {
                                                valueMetadataMirror = match.Value;
                                            }
                                            else
                                            {
                                                valueMetadataMirror = value != MvcHtmlString.Empty ? Regex.Replace(value.ToString(), "<.*?>", string.Empty) : string.Empty;
                                            }
                                        }
                                    }

                                    fol.FieldValues.Add(new FieldValue { Field = fieldCopy, Value = !string.IsNullOrEmpty(valueMetadataMirror) ? valueMetadataMirror : fv?.RawValue });
                                }
                            }
                            break;

                        case "document":
                            var doc = item as Domain.Document;
                            if (doc.Schemas.Where(x => x.Code == codeSchema).FirstOrDefault() == null)
                            {
                                doc.Schemas.Add(section);
                            }
                            foreach (var sc in uniqueItems)
                            {
                                foreach (var field in sc.Fields)
                                {
                                    string valueMetadataMirror = string.Empty;
                                    var fieldCopy = CustomFieldService.GetField($"{field.Code}.{trdVersion.VersionLabel}");
                                    if (fieldCopy == null)
                                    {
                                        if (field.Type.ToString().ToLower() == "mirrorfield")
                                        {
                                            fieldCopy = (Field)Activator.CreateInstance(FieldProvider.GetFieldType("String"));
                                            fieldCopy = CreateCloneMirrorField(fieldCopy, field, trdVersion);
                                        }
                                        else
                                        {
                                            fieldCopy = field.Clone() as Field;
                                            fieldCopy.Name = new CultureString(CultureInfo.CurrentUICulture.Name, $"[{fieldCopy.Schema.Name.SingleString}] -> {fieldCopy.Name.SingleString}");
                                            fieldCopy.Code = $"{fieldCopy.Code}.{trdVersion.VersionLabel}";

                                        }

                                        fieldCopy.Schema = section;
                                        fieldCopy.Featured = false;
                                        fieldCopy.Compulsory = false;
                                        fieldCopy.Compressible = false;


                                        foreach (var roles in field.ViewRoles)
                                        {
                                            if (roles == null) continue;
                                            fieldCopy.ViewRoles.Add(roles);

                                        }

                                        CustomFieldService.SaveField(fieldCopy);

                                    }

                                    FieldValue fv = doc.GetFieldValue(field.Code);
                                    if (field.Type.ToString().ToLower() == "mirrorfield")
                                    {
                                        var old = entityNameDestiny == "casefolder" ? oldParent as CaseFolder : oldParent as Folder;
                                        if (fv != null)
                                        {
                                            var value = fv.Field.ViewValue(helper, fv?.RawValue, doc);

                                            if (value == MvcHtmlString.Empty)
                                            {
                                                Domain.Document copyDoc = doc.Clone() as Domain.Document;
                                                copyDoc.Parent = old;
                                                value = fv.Field.ViewValue(helper, fv?.RawValue, copyDoc);
                                            }

                                            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
                                            Match match = regex.Match(value != null ? value.ToString() : string.Empty);

                                            // Verificar si se encontró un GUID
                                            if (match.Success)
                                            {
                                                valueMetadataMirror = match.Value;
                                            }
                                            else
                                            {
                                                valueMetadataMirror = value != MvcHtmlString.Empty ? Regex.Replace(value.ToString(), "<.*?>", string.Empty) : string.Empty;
                                            }
                                        }
                                    }

                                    doc.FieldValues.Add(new FieldValue { Field = fieldCopy, Value = !string.IsNullOrEmpty(valueMetadataMirror) ? valueMetadataMirror : fv?.RawValue });
                                }
                            }

                            break;
                    }
                }
            }
            else
            {
                if (uniqueItems.Any())
                {
                    switch (entity.ToLower())
                    {
                        case "casefolder":
                            var cf = item as CaseFolder;

                            if (cf.Schemas.Where(x => x.Code == codeSchema).FirstOrDefault() == null)
                            {
                                cf.Schemas.Add(schemaTrd);
                            }

                            foreach (var sc in uniqueItems)
                            {
                                foreach (var field in sc.Fields)
                                {
                                    string valueMetadataMirror = string.Empty;
                                    var fieldCopy = CustomFieldService.GetField($"{field.Code}.{trdVersion.VersionLabel}");
                                    if (fieldCopy == null)
                                    {
                                        if (field.Type.ToString().ToLower() == "mirrorfield")
                                        {
                                            fieldCopy = (Field)Activator.CreateInstance(FieldProvider.GetFieldType("String"));
                                            fieldCopy = CreateCloneMirrorField(fieldCopy, field, trdVersion);
                                        }
                                        else
                                        {
                                            fieldCopy = field.Clone() as Field;
                                            fieldCopy.Name = new CultureString(CultureInfo.CurrentUICulture.Name, $"[{fieldCopy.Schema.Name.SingleString}] -> {fieldCopy.Name.SingleString}");
                                            fieldCopy.Code = $"{fieldCopy.Code}.{trdVersion.VersionLabel}";

                                        }

                                        fieldCopy.Schema = schemaTrd;
                                        fieldCopy.Featured = false;
                                        fieldCopy.Compulsory = false;
                                        fieldCopy.Compressible = false;


                                        foreach (var roles in field.ViewRoles)
                                        {
                                            if (roles == null) continue;
                                            fieldCopy.ViewRoles.Add(roles);

                                        }

                                        CustomFieldService.SaveField(fieldCopy);
                                    }

                                    FieldValue fv = cf.GetFieldValue(field.Code);
                                    if (field.Type.ToString().ToLower() == "mirrorfield")
                                    {
                                        var old = entityNameDestiny == "casefolder" ? oldParent as CaseFolder : oldParent as Folder;
                                        if (fv != null)
                                        {
                                            var value = fv.Field.ViewValue(helper, fv?.RawValue, cf);

                                            if (value == MvcHtmlString.Empty)
                                            {
                                                CaseFolder copyCf = cf.Clone() as CaseFolder;
                                                copyCf.Parent = old;
                                                value = fv.Field.ViewValue(helper, fv?.RawValue, copyCf);
                                            }

                                            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
                                            Match match = regex.Match(value != MvcHtmlString.Empty ? value.ToString() : string.Empty);

                                            // Verificar si se encontró un GUID
                                            if (match.Success)
                                            {
                                                valueMetadataMirror = match.Value;
                                            }
                                            else
                                            {
                                                valueMetadataMirror = value != MvcHtmlString.Empty ? Regex.Replace(value.ToString(), "<.*?>", string.Empty) : string.Empty;
                                            }
                                        }
                                    }

                                    cf.FieldValues.Add(new FieldValue { Field = fieldCopy, Value = !string.IsNullOrEmpty(valueMetadataMirror) ? valueMetadataMirror : fv?.RawValue });
                                }
                            }

                            break;

                        case "folder":
                            var fol = item as Folder;

                            if (fol.Schemas.Where(x => x.Code == codeSchema).FirstOrDefault() == null)
                            {
                                fol.Schemas.Add(schemaTrd);
                            }

                            foreach (var sc in uniqueItems)
                            {
                                foreach (var field in sc.Fields)
                                {
                                    string valueMetadataMirror = string.Empty;
                                    var fieldCopy = CustomFieldService.GetField($"{field.Code}.{trdVersion.VersionLabel}");
                                    if (fieldCopy == null)
                                    {
                                        if (field.Type.ToString().ToLower() == "mirrorfield")
                                        {
                                            fieldCopy = (Field)Activator.CreateInstance(FieldProvider.GetFieldType("String"));
                                            fieldCopy = CreateCloneMirrorField(fieldCopy, field, trdVersion);
                                        }
                                        else
                                        {
                                            fieldCopy = field.Clone() as Field;
                                            fieldCopy.Name = new CultureString(CultureInfo.CurrentUICulture.Name, $"[{fieldCopy.Schema.Name.SingleString}] -> {fieldCopy.Name.SingleString}");
                                            fieldCopy.Code = $"{fieldCopy.Code}.{trdVersion.VersionLabel}";

                                        }

                                        fieldCopy.Schema = schemaTrd;
                                        fieldCopy.Featured = false;
                                        fieldCopy.Compulsory = false;
                                        fieldCopy.Compressible = false;


                                        foreach (var roles in field.ViewRoles)
                                        {
                                            if (roles == null) continue;
                                            fieldCopy.ViewRoles.Add(roles);

                                        }

                                        CustomFieldService.SaveField(fieldCopy);
                                    }

                                    FieldValue fv = fol.GetFieldValue(field.Code);
                                    if (field.Type.ToString().ToLower() == "mirrorfield")
                                    {
                                        var old = entityNameDestiny == "casefolder" ? oldParent as CaseFolder : oldParent as Folder;
                                        if (fv != null)
                                        {
                                            var value = fv.Field.ViewValue(helper, fv?.RawValue, fol);

                                            if (value == MvcHtmlString.Empty)
                                            {
                                                Folder copyFol = fol.Clone() as Folder;
                                                copyFol.Parent = old;
                                                value = fv.Field.ViewValue(helper, fv?.RawValue, copyFol);
                                            }

                                            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
                                            Match match = regex.Match(value != MvcHtmlString.Empty ? value.ToString() : string.Empty);

                                            // Verificar si se encontró un GUID
                                            if (match.Success)
                                            {
                                                valueMetadataMirror = match.Value;
                                            }
                                            else
                                            {
                                                valueMetadataMirror = value != MvcHtmlString.Empty ? Regex.Replace(value.ToString(), "<.*?>", string.Empty) : string.Empty;
                                            }
                                        }
                                    }
                                    fol.FieldValues.Add(new FieldValue { Field = fieldCopy, Value = !string.IsNullOrEmpty(valueMetadataMirror) ? valueMetadataMirror : fv?.RawValue });
                                }
                            }

                            break;

                        case "document":
                            var doc = item as Domain.Document;

                            if (doc.Schemas.Where(x => x.Code == codeSchema).FirstOrDefault() == null)
                            {
                                doc.Schemas.Add(schemaTrd);
                            }

                            foreach (var sc in uniqueItems)
                            {
                                foreach (var field in sc.Fields)
                                {
                                    string valueMetadataMirror = string.Empty;
                                    var fieldCopy = CustomFieldService.GetField($"{field.Code}.{trdVersion.VersionLabel}");
                                    if (fieldCopy == null)
                                    {
                                        if (field.Type.ToString().ToLower() == "mirrorfield")
                                        {
                                            fieldCopy = (Field)Activator.CreateInstance(FieldProvider.GetFieldType("String"));
                                            fieldCopy = CreateCloneMirrorField(fieldCopy, field, trdVersion);
                                        }
                                        else
                                        {
                                            fieldCopy = field.Clone() as Field;
                                            fieldCopy.Name = new CultureString(CultureInfo.CurrentUICulture.Name, $"[{fieldCopy.Schema.Name.SingleString}] -> {fieldCopy.Name.SingleString}");
                                            fieldCopy.Code = $"{fieldCopy.Code}.{trdVersion.VersionLabel}";

                                        }

                                        fieldCopy.Schema = schemaTrd;
                                        fieldCopy.Featured = false;
                                        fieldCopy.Compulsory = false;
                                        fieldCopy.Compressible = false;


                                        foreach (var roles in field.ViewRoles)
                                        {
                                            if (roles == null) continue;
                                            fieldCopy.ViewRoles.Add(roles);

                                        }

                                        CustomFieldService.SaveField(fieldCopy);
                                    }

                                    FieldValue fv = doc.GetFieldValue(field.Code);
                                    if (field.Type.ToString().ToLower() == "mirrorfield")
                                    {
                                        var old = entityNameDestiny == "casefolder" ? oldParent as CaseFolder : oldParent as Folder;
                                        if (fv != null)
                                        {
                                            var value = fv.Field.ViewValue(helper, fv?.RawValue, doc);

                                            if (value == MvcHtmlString.Empty)
                                            {
                                                Domain.Document copyDoc = doc.Clone() as Domain.Document;
                                                copyDoc.Parent = old;
                                                value = fv.Field.ViewValue(helper, fv?.RawValue, copyDoc);
                                            }

                                            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
                                            Match match = regex.Match(value != MvcHtmlString.Empty ? value.ToString() : string.Empty);

                                            // Verificar si se encontró un GUID
                                            if (match.Success)
                                            {
                                                valueMetadataMirror = match.Value;
                                            }
                                            else
                                            {
                                                valueMetadataMirror = value != MvcHtmlString.Empty ? Regex.Replace(value.ToString(), "<.*?>", string.Empty) : string.Empty;
                                            }
                                        }
                                    }
                                    doc.FieldValues.Add(new FieldValue { Field = fieldCopy, Value = !string.IsNullOrEmpty(valueMetadataMirror) ? valueMetadataMirror : fv?.RawValue });
                                }
                            }
                            break;
                    }
                }
            }

        }

        public Field CreateCloneMirrorField(Field copy, Field source, TrdVersion trdVersion)
        {
            copy.Name = new CultureString(CultureInfo.CurrentUICulture.Name, $"[{source.Schema.Name.SingleString}] -> {source.Name.SingleString}");
            copy.Code = $"{source.Code}.{trdVersion.VersionLabel}";
            copy.DefaultValue = source.DefaultValue;
            copy.Description = source.Description;
            copy.MasterList = source.MasterList;
            copy.MaxValue = source.MaxValue;
            copy.MinValue = source.MinValue;
            copy.ShowChildLists = source.ShowChildLists;

            return copy;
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

            return schemaList.OrderBy(x => x.Position);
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
        #endregion
    }
}
