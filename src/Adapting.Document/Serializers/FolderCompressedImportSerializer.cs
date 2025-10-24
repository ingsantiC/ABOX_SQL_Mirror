using Adapting.Common.Attributes;
using Adapting.Common.Interfaces;
using Adapting.Common.Logging;
using Adapting.Common.Serializers;
using Adapting.Common.Util;
using Adapting.Core.Application;
using Adapting.Core.Contents;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Web.Extensions;
using Adapting.Document.Controllers;
using Adapting.Document.Domain.Compress;
using Adapting.Document.Services;
using Microsoft.Practices.ServiceLocation;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.Serialization;

namespace Adapting.Document.Serializers
{
    [Importable(typeof(FolderCompressed))]
    public class FolderCompressedImportSerializer : HubImportSerializer, IImportSerializer
    {
        private ICompressService _compressService;

        private ICompressService CompressService
        {
            get
            {
                return this._compressService ??
                    (this._compressService = ServiceLocator.Current.GetInstance <ICompressService>());
            }
        }

        private IAuditService _auditServices;
        private IAuditService AuditServices
        {
            get
            {
                return this._auditServices ??
                    (this._auditServices = ServiceLocator.Current.GetInstance<IAuditService>());
            }
        }

        private IContentService _contentService;
        private IContentService ContentService
        {
            get
            {
                return _contentService
                       ?? (_contentService = ServiceLocator.Current.GetInstance<IContentService>());
            }
        }

        private IDocumentService _documentService;
        private IDocumentService DocumentService
        {
            get
            {
                return _documentService
                       ?? (_documentService = ServiceLocator.Current.GetInstance<IDocumentService>());
            }
        }

        private ICustomFieldService _customFieldService;
        private ICustomFieldService CustomFieldService
        {
            get
            {
                return this._customFieldService ??
                       (this._customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>());
            }
        }

        private IUserService _userService;
        private IUserService UserService
        {
            get { return this._userService ?? (this._userService = ServiceLocator.Current.GetInstance<IUserService>()); }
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

        private ITrdVersionService _trdVersionService;

        private ITrdVersionService TrdVersionService
        {
            get
            {
                return _trdVersionService ??
                    (_trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>());
            }
        }

        private readonly ILogger logger;

        private int _init = 0;
        private int _fin = 0;
        private int _batchSize = 0;
        private int importCount = 0;
        private int importTotal = 0;
        private bool final;

        private bool IsTest { get; set; }
        private bool IsValid { get; set; }
        private IList<string>   WarningMessages { get; set; }
        private IList<string> ImportMessages { get; set; }
        private IList<string> Summary { get; set; }
        public string ImportCode { get; set; }

        private IDictionary<string, FolderCompressed> FoldersCompressedCache { get; set; }
        private IDictionary<string, FolderFieldCompressed> FieldCache { get; set; }

        public FolderCompressedImportSerializer()
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();
            this.logger = LogService.GetLogger(typeof(FolderCompressedImportSerializer));
        }

        public ImportResult ValidateDeserialization(Stream stream, bool overwrite, string importCode, int init, int batchSize, bool updateClosed = false)
        {
            IsTest = true;
            _init = init;
            _fin = init + batchSize - 1;
            _batchSize = batchSize;

            var importResult = ImportFoldersCompressed(stream, overwrite);

            return importResult;
        }

        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int batchSize, bool updateClosed = false)
        {
            IsTest = false;
            
            ImportCode = importCode;

            _init = init;
            _fin = init + batchSize - 1;
            _batchSize = batchSize;

            var importResult = ImportFoldersCompressed(stream, overwrite);

            return importResult;
        }

        private ImportResult ImportFoldersCompressed(Stream stream, bool overwrite)
        {
            if (this.FoldersCompressedCache != null)
            {
                this.FoldersCompressedCache.Clear();
            }

            if (this.FieldCache != null)
            {
                this.FieldCache.Clear();
            }

            importCount = 0;

            var timer = Stopwatch.StartNew();

            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlFoldersCompressedSerializer));

            var reader = XmlReader.Create(stream);

            XmlFoldersCompressedSerializer foldersSerialized = null;

            try
            {
                foldersSerialized = serializer.Deserialize(reader) as XmlFoldersCompressedSerializer;
            }
            catch (FormatException ex)
            {
                WarningMessages.Add(string.Format("Error en el formato de los datos: {0}", ex.Message));
            }
            catch(XmlException ex)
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

            int count = 0;

            if (foldersSerialized != null)
            {
                importTotal = foldersSerialized.Folders.Count;
                this.SetMessage(
                    "(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal +
                    ") Iniciando...", true);

                foreach (var folderSerialized in foldersSerialized.Folders)
                {
                    importCount++;
                    if (_fin != 0 && (_init > importCount)) continue;
                    if (_fin != 0 && importCount > _fin) break;

                    var totalWarningMessages = WarningMessages.Count;

                    IsValid = true;

                    if (folderSerialized.Code.IsNullOrEmpty())
                    {
                        folderSerialized.Code = " ";
                    }

                    folderSerialized.Code = folderSerialized.Code.Replace(" ", "");

                    var folderCompressed = GetFolderCompressed(folderSerialized.Code);

                    bool isNew = folderCompressed == null;

                    if (isNew)
                    {
                        folderCompressed = GetNewFolderCompressedValidated(folderSerialized);
                    }
                    else
                    {
                        if (overwrite)
                        {
                            GetUpdatedFolderCompressedValidated(folderSerialized, folderCompressed);
                        }
                        else
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Ya existe un expediente con código {0} en abox.", folderSerialized.Code));
                        }
                    }

                    if (IsValid && !isNew && !IsTest && overwrite && !folderCompressed.Code.Equals(folderSerialized.NewCode) && !string.IsNullOrEmpty(folderSerialized.NewCode))
                    {
                        var folderCompressedWithCode = CompressService.GetFolderCompressed(folderSerialized.NewCode);
                        if (folderCompressedWithCode == null)
                        {
                            folderCompressed.Code = folderSerialized.NewCode;
                        }
                        else
                        {
                            WarningMessages.Add(string.Format("{0}: Ya existe un casefolder con código {1}.", folderCompressed.Code, folderSerialized.NewCode));
                            IsValid = false;
                        }
                    }

                    if (IsValid)
                    {
                        count++;
                        if (isNew)
                        {
                            folderCompressed.DateCompressed = DateTime.Now.ToUniversalTime();
                            folderCompressed.OfficialDate = folderCompressed.DateCreated;
                        }

                        if (!string.IsNullOrEmpty(folderSerialized.OfficialDate))
                        {
                            DateTime valDate;
                            if (DateTime.TryParse(folderSerialized.OfficialDate, out valDate))
                                folderCompressed.OfficialDate = !string.IsNullOrEmpty(folderSerialized.OfficialDate)
                                                            ? valDate.ToUniversalTime()
                                                            : DateTime.Now.ToUniversalTime();
                        }

                        folderCompressed.DateModified = DateTime.Now.ToUniversalTime();


                        CompressService.SaveOrUpdateFolderCompressed(folderCompressed);

                        var resultMetadata = CompressService.SetSerializedMetadata(folderSerialized.Metadata, folderCompressed.Code, folderCompressed.Id, 
                            DocumentService.GetCaseFolderType(folderSerialized.FolderTypeCompressed), IsTest, false);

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
                    }

                    if (totalWarningMessages != WarningMessages.Count)
                    {
                        this.SetMessage("Error = Expediente " + folderCompressed.Code + ". " + WarningMessages.LastOrDefault());
                    }
                }
                final = (importTotal <= _fin || _fin == 0);
            }
            else
            {
                final = true;
                this.SetMessage("Error = " + WarningMessages.LastOrDefault());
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
            if (importTotal == _init)
            {
                if (!IsTest)
                {
                    WarningMessages.Add(
                        string.Format(
                            "Se han {0} un total de {1} expedientes.",
                            overwrite ? "importado/actualizado" : "importado",
                            count));
                    ImportMessages.Add(string.Format(
                            "Se han {0} un total de {1} expedientes.",
                            overwrite ? "importado/actualizado" : "importado",
                            count));
                }
                else
                {
                    WarningMessages.Add(
                     string.Format(
                         "Fin de la validación. Se habrían {0} un total de {1} expedientes",
                         overwrite ? "importado/actualizado" : "importado",
                         count));
                    ImportMessages.Add(string.Format(
                         "Fin de la validación. Se habrían {0} un total de {1} expedientes",
                         overwrite ? "importado/actualizado" : "importado",
                         count));
                }
            }
            var result = new ImportResult { Summary = Summary, WarningMessages = WarningMessages, IsValid = true, final = final, ImportMessages = ImportMessages };
            if (WarningMessages.Count == 1)
            {
                result.IsSuccess = true;
            }
            return result;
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

        private FolderCompressed GetFolderCompressed(string code)
        {
            if (FoldersCompressedCache == null)
            {
                FoldersCompressedCache = new Dictionary<string, FolderCompressed>();
            }

            if (FoldersCompressedCache.ContainsKey(code))
            {
                return FoldersCompressedCache[code];
            }

            var folderCompressed = CompressService.GetFolderCompressed(code);

            if (folderCompressed != null)
            {
                FoldersCompressedCache.Add(code, folderCompressed);
            }

            return folderCompressed;
        }

        private FolderCompressed GetNewFolderCompressedValidated(XmlFolderCompressedSerializer folderSerialized)
        {
            var folderCompressed = folderSerialized.GetFolderCompressed();

            if (!string.IsNullOrEmpty(folderSerialized.Author))
            {
                var author = UserService.GetUser(folderSerialized.Author);
                if (author != null)
                    folderCompressed.Author = author.Name;
                else if (HttpContext.Current != null)
                    folderCompressed.Author = HttpContext.Current.User.Identity.Name;
            }
            else if (HttpContext.Current != null)
            {
                folderCompressed.Author = HttpContext.Current.User.Identity.Name;
            }

            CommonOperations(folderSerialized, folderCompressed, true);

            ValidateAndSetParent(folderSerialized, folderCompressed);

            return folderCompressed;
        }

        private void CommonOperations(XmlFolderCompressedSerializer folderSerialized, FolderCompressed folderCompressed, bool isNew)
        {
            if (string.IsNullOrEmpty(folderSerialized.Code))
            {
                IsValid = false;
                WarningMessages.Add("Es obligatorio indicar el codigo de la carpeta.");
            }

            if (string.IsNullOrEmpty(folderSerialized.Name))
            {
                if (isNew)
                {
                    IsValid = false;
                    WarningMessages.Add("Es obligatorio indicar el nombre de la carpeta.");
                }
            }
            else
            {
                if (!IsTest)
                {
                    if (folderCompressed.Name != null)
                    {
                        folderCompressed.Name = folderSerialized.Name;
                    }
                }
            }

            SetType(folderSerialized, folderCompressed);
            SetAgnData(folderSerialized, folderCompressed);

            if (!string.IsNullOrEmpty(folderSerialized.AboxId))
            {
                if (Guid.TryParse(folderSerialized.AboxId, out Guid _aboxId))
                {
                    var caseFolder = DocumentService.GetCaseFolder(_aboxId);
                    if (caseFolder != null)
                        folderCompressed.AboxId = _aboxId;
                    else
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("El AboxId: {0} no corresponde a un expediente.", folderSerialized.AboxId));
                    }
                }
                else
                {
                    var caseFolder = DocumentService.GetCaseFolder(folderSerialized.AboxId);
                    if (caseFolder != null)
                        folderCompressed.AboxId = caseFolder.Id;
                    else
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("El AboxId: {0} no corresponde a un expediente.", folderSerialized.AboxId));
                    }
                }
            }

            if (!IsTest)
            {
                folderCompressed.Description = folderSerialized.Description;
            }
        }

        private bool ValidateAndSetParent(XmlFolderCompressedSerializer folderSerialized, FolderCompressed folderCompressed)
        {
            var rebuildPermissions = false;

            FolderCompressed newParentFolder = null;

            if (string.IsNullOrEmpty(folderSerialized.ParentFolder))
            {
                var folder = CompressService.GetFolderCompressed("rootDefault");
                if (!IsTest)
                    newParentFolder = folder;
            }
            else
            {
                newParentFolder = CompressService.GetFolderCompressed(folderSerialized.ParentFolder);

                if (newParentFolder != folderCompressed.ParentCompressed)
                {
                    rebuildPermissions = true;
                }

                if (newParentFolder == null)
                {
                    IsValid = false;
                    WarningMessages.Add(
                        string.Format("No existe ninguna carpeta con código {0}.", folderSerialized.ParentFolder));
                }
                else
                {
                    if (newParentFolder.Code == folderSerialized.Code)
                    {
                        IsValid = false;
                        WarningMessages.Add(
                            string.Format("El código del expediente no puede ser igual al código del padre. Código expediente: {0} - Código del padre: {1}.",
                                folderCompressed.Code, newParentFolder.Code));
                    }
                }
            }

            if (IsValid && !IsTest && newParentFolder != null)
            {
                folderCompressed.ParentCompressed = newParentFolder;
            }

            return rebuildPermissions;
        }

        private void SetAgnData(XmlFolderCompressedSerializer folderSerialized, FolderCompressed folderCompressed)
        {
            //ac ag int
            // ct e md s bool
            if (!string.IsNullOrEmpty(folderSerialized.AC))
            {
                if (int.TryParse(folderSerialized.AC, out int _ac))
                {
                    folderCompressed.AC = _ac;
                }
                else
                {
                    IsValid = false;
                    WarningMessages.Add("El campo AC debe ser un numero.");
                }
            }

            if (!string.IsNullOrEmpty(folderSerialized.AG))
            {
                if (int.TryParse(folderSerialized.AG, out int _ag))
                {
                    folderCompressed.AG = _ag;
                }
                else
                {
                    IsValid = false;
                    WarningMessages.Add("El campo AG debe ser un numero.");
                }
            }

            if (!string.IsNullOrEmpty(folderSerialized.CT))
            {
                var result = GetBoolValue(folderSerialized.CT);
                if (result != null)
                {
                    folderCompressed.CT = result;
                }
                else
                {
                    IsValid = false;
                    WarningMessages.Add("El campo CT debe ser 0 o 1.");
                }
            }

            if (!string.IsNullOrEmpty(folderSerialized.E))
            {
                var result = GetBoolValue(folderSerialized.E);
                if (result != null)
                {
                    folderCompressed.E = result;
                }
                else
                {
                    IsValid = false;
                    WarningMessages.Add("El campo E debe ser 0 o 1.");
                }
            }

            if (!string.IsNullOrEmpty(folderSerialized.S))
            {
                var result = GetBoolValue(folderSerialized.S);
                if (result != null)
                {
                    folderCompressed.S = result;
                }
                else
                {
                    IsValid = false;
                    WarningMessages.Add("El campo S debe ser 0 o 1.");
                }
            }

            if (!string.IsNullOrEmpty(folderSerialized.MD))
            {
                var result = GetBoolValue(folderSerialized.MD);
                if (result != null)
                {
                    folderCompressed.MD = result;
                }
                else
                {
                    IsValid = false;
                    WarningMessages.Add("El campo MD debe ser 0 o 1.");
                }
            }
        }

        private bool? GetBoolValue(string value)
        {
            bool? result;
            switch (value.ToLower())
            {
                case "1":
                case "si":
                case "sí":
                case "true":
                    result = true;
                    break;
                case "0":
                case "no":
                case "false":
                    result = false;
                    break;
                default:
                    result = null;
                    break;
            }

            return result;
        }

        private void SetType(XmlFolderCompressedSerializer folderSerialized, FolderCompressed folderCompressed)
        {
            var find = false;
            if (!string.IsNullOrEmpty(folderSerialized.FolderTypeCompressed))
            {
                if (!string.IsNullOrEmpty(folderSerialized.VersionCode))
                {
                    var version = TrdVersionService.GetTrdVersion(folderSerialized.VersionCode);

                    if (version != null)
                    {
                        var trd = TrdService.FindAllTrdByTrdVersion(version.Id).FirstOrDefault(x => x.Code == folderSerialized.FolderTypeCompressed);
                        if (trd != null)
                        {
                            if (folderCompressed.TrdId != trd.Id)
                            {
                                folderCompressed.TrdId = trd.Id;
                                folderCompressed.FolderTypeCompressed = null;
                            }

                            find = true;
                        }
                    }
                    else
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("No existe la version {0}", folderSerialized.VersionCode));
                    }
                }
                else
                {
                    var typeActive = DocumentService.GetCaseFolderType(folderSerialized.FolderTypeCompressed);

                    if (typeActive != null)
                    {
                        var currentTypeInactive = CompressService.GetOrCompressFolderType(typeActive);
                        if (currentTypeInactive != null)
                        {
                            folderCompressed.FolderTypeCompressed = currentTypeInactive;
                            folderCompressed.TrdId = Guid.Empty;
                        }
                        find = true;
                    }
                    else
                    {
                        var typeInactive = CompressService.GetFolderTypeCompressed(folderSerialized.FolderTypeCompressed);
                        if (typeInactive != null)
                        {
                            if (folderCompressed.FolderTypeCompressed != typeInactive)
                            {
                                folderCompressed.FolderTypeCompressed = typeInactive;
                                folderCompressed.TrdId = Guid.Empty;
                            }

                            find = true;
                        }
                    }
                }
            }

            if (!find)
            {
                IsValid = false;
                WarningMessages.Add(string.Format("No existe la serie documental {0}", folderCompressed.FolderTypeCompressed));
            }
        }

        private bool GetUpdatedFolderCompressedValidated(XmlFolderCompressedSerializer folderSerialized, FolderCompressed folderCompressed)
        {
            CommonOperations(folderSerialized, folderCompressed, false);

            return ValidateAndSetParent(folderSerialized, folderCompressed);
        }

        private void SetFolderMetadata(XmlFolderCompressedSerializer folderSerialized, FolderCompressed folderCompressed)
        {
            if (folderSerialized.Metadata != null)
            {
                foreach (var metadata in folderSerialized.Metadata)
                {
                    var fieldValueCompressed = CompressService.GetFolderFieldValueCompressed(metadata.Key, folderSerialized.Code);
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

                                CompressService.CompressAndAddFolderFieldValue(fieldValue, folderCompressed);
                                // TODO :: hacer un log con la información
                            }
                        }
                    }
                }
            }
        }

        private FolderFieldCompressed GetField(string code)
        {
            if (FieldCache == null)
            {
                FieldCache = new Dictionary<string, FolderFieldCompressed>();
            }

            if (FieldCache.ContainsKey(code))
            {
                return FieldCache[code];
            }

            var field = CustomFieldService.GetField(code);

            if (field != null)
            {
                var fieldCompressed = CompressService.GetOrCompressFolderField(field);
                FieldCache.Add(code, fieldCompressed);

                return fieldCompressed;
            }

            return null;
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
