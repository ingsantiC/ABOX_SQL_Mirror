using System.Linq;
using Adapting.Common.Serializers;

namespace Adapting.Document.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Threading;
    using System.Web;
    using System.Xml;
    using System.Xml.Serialization;
    using Common.Attributes;
    using Common.Culture;
    using Common.Interfaces;
    using Core.Contents;
    using Core.Metadata;
    using Core.Portal;
    using Core.Membership;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Services;
    using System.Configuration;
    using Adapting.Common.NH;
    using Adapting.Core.Application;
    using Adapting.Core.Web.Settings;

    [Importable(typeof(Folder))]
    public class FolderImportSerializer : HubImportSerializer, IImportSerializer
    {
        private IDocumentService documentService;

        private IDocumentService DocumentService
        {
            get
            {
                return this.documentService
                       ?? (this.documentService = ServiceLocator.Current.GetInstance<IDocumentService>());
            }
        }

        private IAuditService auditService;

        private IAuditService AuditService
        {
            get
            {
                return this.auditService
                       ?? (this.auditService = ServiceLocator.Current.GetInstance<IAuditService>());
            }
        }

        private ICustomFieldService customFieldService;

        private ICustomFieldService CustomFieldService
        {
            get
            {
                return this.customFieldService
                       ?? (this.customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>());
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

        private IAuthorizationService authorizationService;

        private IAuthorizationService AuthorizationService
        {
            get
            {
                return this.authorizationService
                       ?? (this.authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>());
            }
        }

        private IFolderService folderService;

        private IFolderService FolderService
        {
            get
            {
                return this.folderService
                       ?? (this.folderService = ServiceLocator.Current.GetInstance<IFolderService>());
            }
        }

        private ITrdVersionService trdVersionService;
        private ITrdVersionService TrdVersionService
        {
            get
            {
                return this.trdVersionService ??
                    (this.trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>());
            }
        }

        private IList<string> WarningMessages { get; set; }

        private IList<string> Summary { get; set; }

        private IList<string> ImportMessages { get; set; }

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

        private int importCount = 0;

        private int importTotal = 1;

        private int _init = 0;

        private int _fin = 0;

        private int _batchSize = 0;

        private bool final;

        /// <summary>
        /// Cache para las carpetas, de modo que si hay varios documentos a importar a la misma carpeta solo hacemos 1 consulta a bd
        /// Key = Código de carpeta, Value = Carpeta
        /// </summary>
        private IDictionary<string, Folder> FoldersCache { get; set; }

        public FolderImportSerializer()
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();
        }

        public ImportResult ValidateDeserialization(Stream stream, bool overwrite, string importCode, int init, int batchSize, bool updateClosed = false)
        {
            _init = init;
            _fin = init + batchSize - 1;
            _batchSize = batchSize;
            IsTest = true;
            return ImportFolders(stream, overwrite);
        }

        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int batchSize, bool updateClosed = false)
        {
            _init = init;
            _fin = init + batchSize - 1;
            _batchSize = batchSize; 
            IsTest = updateClosed;
            ImportCode = importCode;

            return ImportFolders(stream, overwrite);
        }

        /// <summary>
        /// Ejecuta la lógica de la importación de carpetas
        /// </summary>
        /// <returns>
        /// Resultado de la importación
        /// </returns>
        private ImportResult ImportFolders(Stream stream, bool overwrite)
        {
            if (this.FoldersCache != null)
            {
                this.FoldersCache.Clear();
            }

            importCount = 0;

            var timer = Stopwatch.StartNew();

            this.WarningMessages.Clear();
            this.Summary.Clear();
            this.ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlFoldersSerializer));

            var reader = XmlReader.Create(stream);

            XmlFoldersSerializer foldersSerialized = null;
            try
            {
                foldersSerialized = serializer.Deserialize(reader) as XmlFoldersSerializer;                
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

            int count = 0;

            if (foldersSerialized != null)
            {
                bool importItem = false;
                importTotal = foldersSerialized.Folders.Count;
                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal +") Iniciando...", true);
                foreach (var folderSerialized in foldersSerialized.Folders)
                {
                    importCount++;
                    //if (importItem)
                    //    break;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;
                    if (_fin != 0 && importCount > _fin) break;

                    importItem = true;
                    var totalWarningMessages = WarningMessages.Count;
                    bool isChageParent = false;
                    IsValid = true;

                    if (string.IsNullOrEmpty(folderSerialized.Code))
                    {
                        IsValid = false;
                        this.SetMessage(string.Format("Es obligatorio indicar el código."));
                        WarningMessages.Add(string.Format("Es obligatorio indicar el código."));
                        continue;
                    }

                    string dateMessageImport = "(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ")";
                    this.SetMessage(string.Format("<p><strong>{0} - Entidad con codigo : {1}</strong></p>", dateMessageImport, folderSerialized.Code), true);

                    var folder = GetFolder(folderSerialized.Code);

                    bool rebuildPermissions = false;

                    bool isNew = folder == null;

                    if (isNew)
                    {
                        // La carpeta no existe, se trata de un alta
                        folder = GetNewFolderValidated(folderSerialized, ref isChageParent, foldersSerialized.Folders);
                        rebuildPermissions = true;
                    }
                    else
                    {
                        // La carpeta ya existe, comprobamos si se ha indicado actualizar sus datos
                        if (overwrite)
                        {
                            // Actualización de la carpeta
                            rebuildPermissions = GetUpdatedFolderValidated(folderSerialized, folder, ref isChageParent, foldersSerialized.Folders);
                        }
                        else
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Ya existe una carpeta con código {0} en abox.", folderSerialized.Code));
                        }
                    }

                    // Validamos y actualizamos Roles, Organizaciones y Metadatos
                    if (IsValid && (isNew || overwrite) && folder.EntityType != null)
                    {
                        // Metadatos
                        var resultMetadata = CustomFieldService.SetSerializedMetadata(folderSerialized.Metadata, folder, folder.EntityType, IsTest);

                        if (!resultMetadata.IsValid)
                        {
                            IsValid = false;
                        }
                        else
                        {
                            AuditForMetadata(folder, folderSerialized.Metadata);
                        }

                        foreach (var message in resultMetadata.WarningMessages)
                        {
                            WarningMessages.Add(message);
                        }
                    }

                    //Antes de guardar, comprobamos si se va a cambiar el código
                    if (IsValid && !isNew && !IsTest && overwrite && !folder.Code.Equals(folderSerialized.NewCode) && !string.IsNullOrEmpty(folderSerialized.NewCode))
                    {
                        var folderWithCode = DocumentService.GetFolder(folderSerialized.NewCode);
                        if (folderWithCode == null)
                        {
                            folder.Code = folderSerialized.NewCode;
                        }
                        else
                        {
                            WarningMessages.Add(string.Format("{0}: Ya existe una carpeta con código {1}", folderSerialized.Code, folderSerialized.NewCode));
                            IsValid = false;
                        }
                    }

       

                    // Finalmente actualizamos la carpeta en BD
                    if (IsValid)
                    {
                        count++;
                        if (!IsTest)
                        {
                            var appSettings = ConfigurationManager.AppSettings.Get("LimitFormActionsMultiples");
                            if(!string.IsNullOrEmpty(appSettings) && int.TryParse(appSettings, out int rI))
                            {
                                rebuildPermissions = (folder.GetContents()?.Count <= rI);
                            }



                            //Después de guardada se actualizan sus permisos
                            if (isChageParent)
                            {
                                if (!string.IsNullOrEmpty(folderSerialized.InheritPermissions))
                                {
                                    if (folderSerialized.InheritPermissions.Equals("1") || folderSerialized.InheritPermissions.ToLower() == "true")
                                    {
                                        if (GlobalSettings.Current.DoNotRecalculatePermissions)
                                        {
                                            if (rebuildPermissions)
                                            {
                                                DocumentService.SaveFolder(folder, true);

                                            }
                                            else
                                            {
                                                DocumentService.SaveFolder(folder, false);
                                            }
                                        }
                                        else
                                        {
                                            DocumentService.SaveFolder(folder, true);
                                        }
                                   
                                    }
                                    else
                                    {
                                        DocumentService.SaveFolder(folder, false);
                                    }
                                   
                                }
                                else
                                {
                                    DocumentService.SaveFolder(folder, false);
                                }
                               
                            }
                            else
                            {
                                DocumentService.SaveFolder(folder, false);
                            }

          
                            if (!rebuildPermissions)
                            {
                                if (HttpContext.Current != null)
                                {
                                    AuditService.RegisterEntityAction(EventAction.NotRecalculatePermissions, HttpContext.Current.User, folder, folder.Id, $"No se recalculo permisos de: {folder.Name} [{folder.Code}]");
                                }
                            }


                            //Archivar o no
                            if (!string.IsNullOrEmpty(folderSerialized.IsArchived))
                            {
                                if ((folderSerialized.IsArchived.Equals("1") || folderSerialized.IsArchived.Equals("true")) && !folder.IsArchived)
                                {
                                    FolderService.ArchiveWithOutFolders(folder);
                                }
                                else
                                {
                                    if ((folderSerialized.IsArchived.Equals("0") || folderSerialized.IsArchived.Equals("false")) && folder.IsArchived)
                                    {
                                        FolderService.UnArchiveWithOutFolders(folder);
                                    }
                                }
                            }
                            
                        }
                    }
                    if (totalWarningMessages != WarningMessages.Count)
                    {
                        this.SetMessage("Error = Carpetas " + folder.Code + ". " + WarningMessages.LastOrDefault());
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

            var totalTime = GetTotalTime(timer.ElapsedMilliseconds);
            this.SetMessage("Tiempo total: (" + totalTime + ")", true);
            if (importTotal == _init)
            {
                if (!IsTest)
                {
                    WarningMessages.Add(string.Format("Se han {0} un total de {1} carpetas.", overwrite ? "importado/actualizado" : "importado", count));
                    ImportMessages.Add(string.Format("Se han {0} un total de {1} carpetas.", overwrite ? "importado/actualizado" : "importado", count));
                }
                else
                {
                    WarningMessages.Add(string.Format("Fin de la validación. Se habrían {0} un total de {1} carpetas", overwrite ? "importado/actualizado" : "importado", count));
                    ImportMessages.Add(string.Format("Fin de la validación. Se habrían {0} un total de {1} carpetas", overwrite ? "importado/actualizado" : "importado", count));
                }
            }


            bool succesImport = false;
            if (IsValid)
            {
                succesImport = true;
            }


            var result = new ImportResult { Summary = Summary, WarningMessages = WarningMessages, IsValid = true, final = final, ImportMessages = ImportMessages };
            if (succesImport)
            {
                result.IsSuccess = true;
            }

            return result;
        }

        private Folder GetNewFolderValidated(XmlFolderSerializer folderSerialized, ref bool isChageParent, List<XmlFolderSerializer> listFolders)
        {
            var folder = folderSerialized.GetFolder();

            folder.EntityType = DocumentService.GetFolderType(folderSerialized.FolderType);

            if (folder.EntityType == null)
            {
                IsValid = false;
                WarningMessages.Add(string.Format("No existe el tipo de carpeta {0}.", folderSerialized.FolderType));
            }
            else
            {
                if (folder.EntityType.IsLocked)
                {
                    IsValid = false;
                    WarningMessages.Add(
                        string.Format(
                            "No se puede dar de alta documentos en el tipo bloqueado {0}.", folder.EntityType.Name));
                }
            }

            if (HttpContext.Current != null)
            {
                folder.Author = HttpContext.Current.User.Identity.Name;
            }
           
            if (!IsTest)
            {
                if (!string.IsNullOrEmpty(folderSerialized.TrdVersion))
                {
                    var versionTrd = TrdVersionService.GetTrdVersion(folderSerialized.TrdVersion);
                    if (versionTrd != null)
                    {
                        folder.TrdVersionId = versionTrd.Id;
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(folderSerialized.TrdVersion))
                {
                    var versionTrd = TrdVersionService.GetTrdVersion(folderSerialized.TrdVersion);
                    if (versionTrd == null)
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("No existe una trd con version: {0}.", folderSerialized.TrdVersion));
                    }
                }

            }

            CommonOperations(folderSerialized, folder);

            // Parent
            ValidateAndSetParent(folderSerialized, folder, true, ref isChageParent, listFolders);

            // Si el tipo y la carpeta son válidos, obtenemos el código
            if (IsValid)
            {
                if(string.IsNullOrEmpty(folderSerialized.Code))
                {
                    folder.Code = documentService.GenerateFolderCode(folder.Parent);
                }
                else
                {
                    var f = ContentService.GetContentByCode(folderSerialized.Code);
                    if(f is Folder)
                    {
                        folder.Code = documentService.GenerateFolderCode(folder.Parent);
                    }
                }
               
            }

            return folder;
        }

        /// <summary>
        /// Validaciones comunes al alta y a la edición
        /// </summary>        
        private void CommonOperations(XmlFolderSerializer folderSerialized, Folder folder)
        {
            // Título
            if (string.IsNullOrEmpty(folderSerialized.Name))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("Es obligatorio indicar el nombre de la carpeta."));
            }
            else
            {
                if (!IsTest)
                {
                    if (folder.Title == null)
                    {
                        folder.Title = new CultureString(Thread.CurrentThread.CurrentUICulture.Name, folderSerialized.Name);
                    }
                    else
                    {
                        folder.Title.AddValue(Thread.CurrentThread.CurrentUICulture.Name, folderSerialized.Name);
                    }
                }
            }

            if (!IsTest)
            {
                // Descripción
                folder.Description = new CultureString(
                    Thread.CurrentThread.CurrentUICulture.Name, folderSerialized.Description);

                folder.DateModified = DateTime.Now.ToUniversalTime();

                if (folder.MetaTitle == null)
                {
                    folder.MetaTitle = new CultureString(
                        Thread.CurrentThread.CurrentUICulture.Name, folderSerialized.MetaTitle);
                }
                else
                {
                    folder.MetaTitle.AddValue(Thread.CurrentThread.CurrentUICulture.Name, folderSerialized.MetaTitle);
                }

                if (folder.MetaDescription == null)
                {
                    folder.MetaDescription = new CultureString(
                        Thread.CurrentThread.CurrentUICulture.Name, folderSerialized.MetaDescription);
                }
                else
                {
                    folder.MetaDescription.AddValue(
                        Thread.CurrentThread.CurrentUICulture.Name, folderSerialized.MetaDescription);
                }

                if (folder.MetaKeyWords == null)
                {
                    folder.MetaKeyWords = new List<MetaTagListElement>();
                }
                else
                {
                    // TODO :: actualizar las metakeywords actuales
                }
            }

            // Keywords
            SetFolderKeywords(folderSerialized, folder);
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
        /// Obtiene toda la información de la carpeta actualizada, ya validada
        /// </summary>
        /// <returns>True si es una carpeta valida</returns>
        private bool GetUpdatedFolderValidated(XmlFolderSerializer folderSerialized, Folder folder, ref bool isChageParent, List<XmlFolderSerializer> listFolders)
        {
            // FolderType
            if (folder.EntityType != null && folder.EntityType.Code != folderSerialized.FolderType)
            {
                var newFolderType = DocumentService.GetFolderType(folderSerialized.FolderType);

                if (newFolderType == null)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("No existe el tipo de carpeta {0}.", folderSerialized.FolderType));
                }
                else
                {                    
                    if (!newFolderType.IsLocked)
                    {
                        if (!IsTest)
                        {
                            folder.EntityType = newFolderType;
                            WarningMessages.Add(string.Format("Al cambiar el tipo de carpeta se pueden perder metadatos si el nuevo tipo tiene otros esquemas asociados. {0}", folderSerialized.FolderType));
                        }
                    }
                    else
                    {
                        IsValid = false;
                        WarningMessages.Add(
                            string.Format(
                                "No se puede asignar un tipo de  carpeta bloquedo. ({0})", folderSerialized.FolderType));
                    }
                }
            }

            if (!IsTest)
            {
                if (!string.IsNullOrEmpty(folderSerialized.TrdVersion))
                {
                    var versionTrd = TrdVersionService.GetTrdVersion(folderSerialized.TrdVersion);
                    if (versionTrd != null)
                    {
                        folder.TrdVersionId = versionTrd.Id;
                    }
                }

            }
            else
            {
                if (!string.IsNullOrEmpty(folderSerialized.TrdVersion))
                {
                    var versionTrd = TrdVersionService.GetTrdVersion(folderSerialized.TrdVersion);
                    if (versionTrd == null)
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("No existe una trd con version: {0}.", folderSerialized.TrdVersion));
                    }
                }
            }

            CommonOperations(folderSerialized, folder);

            return ValidateAndSetParent(folderSerialized, folder, false, ref isChageParent, listFolders);
        }

        /// <summary>
        /// Establece las palabras clave si existen en el sistema
        /// </summary>
        private void SetFolderKeywords(XmlFolderSerializer documentSerialized, Folder document)
        {
            if (!IsTest)
            {
                document.Keywords.Clear();
            }

            if (string.IsNullOrEmpty(documentSerialized.KeyWords))
            {
                return;
            }

            foreach (var keywordName in documentSerialized.KeyWords.TrimEnd(',').Trim().Split(','))
            {
                if (string.IsNullOrEmpty(keywordName))
                {
                    continue;
                }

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
                    IsValid = false;
                    WarningMessages.Add(
                        string.Format(
                            "No existe la palabra clave {0} ({1})",
                            keywordName,
                            Thread.CurrentThread.CurrentUICulture.DisplayName));
                }
            }
        }

        /// <summary>
        /// Valida que exista la carpeta padre, o en su defecto asigna la carpeta padre que corresponda
        /// Si se ha cambiado la carpeta padre, se indica que se ha de reconstruir la caché
        /// </summary>
        /// <returns>
        /// The validate and set parent.
        /// </returns>
        private bool ValidateAndSetParent(XmlFolderSerializer folderSerialized, Folder folder, bool isNew, ref bool isChageParent, List<XmlFolderSerializer> listFolders)
        {
            bool isValid = false;
            var rebuildPermissions = false;

            Folder newParentFolder = null;

            if (string.IsNullOrEmpty(folderSerialized.ParentFolder))
            {
                if (isNew)
                    newParentFolder = this.GetFolder(Folder.RootCode);
            }
            else
            {
                newParentFolder = GetFolder(folderSerialized.ParentFolder);

                if (newParentFolder != folder.Parent)
                {
                    rebuildPermissions = true;
                }

                if (newParentFolder == null)
                {
                    if (!string.IsNullOrEmpty(folderSerialized.ParentFolder))
                    {
                        if (listFolders.Where(x => x.Code.ToLower() == folderSerialized.ParentFolder.ToLower()).Any())
                        {
                            isValid = true;
                        }
                    }

                    if (!isValid)
                    {
                        IsValid = false;
                        WarningMessages.Add(
                            string.Format("No existe ninguna carpeta con código {0}.", folderSerialized.ParentFolder));
                    }
                        
                }
                else
                {
                    if (newParentFolder.Code == folderSerialized.Code)
                    {
                        IsValid = false;
                        WarningMessages.Add(
                            string.Format("El código de la carpeta no puede ser igual al código del padre. Código carpeta: {0} - Código del padre: {1}.",
                                folder.Code, newParentFolder.Code));
                    }
                }                
            }

            bool validateParent = true;
            if (!string.IsNullOrEmpty(folderSerialized.IsArchived) && (folderSerialized.IsArchived.ToLower() == "false" || folderSerialized.IsArchived.ToLower() == "0"))
                validateParent = false;

            if (folder.Parent != null && folder.Parent.IsClosed)
            {
                if (validateParent)
                {
                    IsValid = false;
                    WarningMessages.Add(
                        string.Format("No se puede dar de alta carpetas en la carpeta cerrada {0}.", folder.Parent.Name));
                }
                
            }

            if (IsValid && !IsTest && newParentFolder != null)
            {
                if (folder.Parent != newParentFolder)
                     isChageParent = true;
                folder.Parent = newParentFolder;
            }

            return rebuildPermissions;
        }

        private void HasChildEqualToParent(Folder folder, string parentCode, ref bool isChildEqualToParent)
        {
            foreach (var child in folder.Children)
            {
                if (isChildEqualToParent)
                {
                    return;
                }

                if (child.Code == parentCode)
                {
                    isChildEqualToParent = true;
                    return;
                }

                if (child.Children.Any())
                {
                    HasChildEqualToParent(child, parentCode, ref isChildEqualToParent);
                }
            }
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

        private string GetTotalTime(long miliseconds)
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

        public AdvancedImportResult ValidateDeserializationAdvancedImport(Stream stream, bool overwrite, string body, string idTempTemplate, string lastId = "", string LastImportId = "")
        {
            throw new NotImplementedException();
        }

        public AdvancedImportResult AdvancedImportDeserialize(Stream stream, bool overwrite, string importCode, int init, int range, string body, string idTempTemplate, string lastId = "", string LastImportId = "")
        {
            throw new NotImplementedException();
        }

        public void AuditForMetadata(StaticContent content, XmlMetadataSerializer metadata)
        {
            if (content.FieldValues == null || !content.FieldValues.Any())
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