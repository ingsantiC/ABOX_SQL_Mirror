namespace Adapting.Network.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Xml;
    using System.Xml.Serialization;
    using System.Diagnostics;
    using Common.Logging;
    using Common.Serializers;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Membership;
    using Core.Contents;
    using Core.Serializers;
    using Microsoft.Practices.ServiceLocation;
    using Adapting.Common.Util;

    [Importable(typeof(AclCacheEntry))]
    public class AclCacheEntryImportSerializer : HubImportSerializer, IImportSerializer
    {
        private IUserService userService;

        private IUserService UserService
        {
            get
            {
                if (this.userService == null)
                {
                    this.userService = ServiceLocator.Current.GetInstance<IUserService>();
                }

                return this.userService;
            }
        }

        private IContentService contentService;

        private IContentService ContentService
        {
            get
            {
                if (this.contentService == null)
                {
                    this.contentService = ServiceLocator.Current.GetInstance<IContentService>();
                }

                return this.contentService;
            }
        }

        private IAuthorizationService authorizationService;

        private IAuthorizationService AuthorizationService
        {
            get
            {
                if (this.authorizationService == null)
                {
                    this.authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
                }

                return this.authorizationService;
            }
        }

        private IList<string> WarningMessages { get; set; }
        private IList<string> ErrorMessages { get; set; }

        private IList<string> Summary { get; set; }

        private IList<string> ImportMessages { get; set; }

        /// <summary>
        /// Indica si el usuario actual que se esta importando es válido
        /// </summary>
        private bool IsValid { get; set; }

        /// <summary>
        /// Indica si la importación actual es solo una prueba. No ha de persistir en bd.
        /// </summary>
        private bool IsTest { get; set; }

        private bool HasError { get; set; }

        //Variables para importador masivo
        private int _init = 0;
        private int _fin = 0;
        private int _batchSize = 0;
        private int importCount = 0;
        private int importTotal = 1;
        private bool final;
        private readonly ILogger logger;



        public AclCacheEntryImportSerializer()
        {
            WarningMessages = new List<string>();
            ErrorMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();
            this.logger = LogService.GetLogger(typeof(AclCacheEntryImportSerializer));
        }

        public ImportResult ValidateDeserialization(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            WarningMessages = new List<string>();
            ErrorMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;
            return ImportAclCacheEntry(stream, overwrite, true, string.Empty);
        }

        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;
            
            return ImportAclCacheEntry(stream, overwrite, updateClosed, string.Empty);
        }

        private ImportResult ImportAclCacheEntry(Stream stream, bool overwrite, bool isTest, string importCode)
        {
            this.IsTest = isTest;
            
            importCount = 0;
            
            var timer = Stopwatch.StartNew();

            ErrorMessages.Clear();

            WarningMessages.Clear();

            Summary.Clear();

            ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlAclCacheEntriesSerializer));

            var reader = XmlReader.Create(stream);

            XmlAclCacheEntriesSerializer AclCacheEntrysSerialized = null;
            try
            {
                AclCacheEntrysSerialized = serializer.Deserialize(reader) as XmlAclCacheEntriesSerializer;                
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

            int aclCacheEntriesCount = 0;

            if (AclCacheEntrysSerialized != null)
            {
                importTotal = AclCacheEntrysSerialized.AclCacheEntries.Count;

                IList<XmlAclCacheEntrySerializer> entities = AclCacheEntrysSerialized.AclCacheEntries.ToList();

                if (IsTest)
                {
                    this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Validando...", true);
                    this.logger.Info("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Validando...");
                    HasError = Validate(entities);
                }

                if (!HasError && !IsTest)
                {
                    this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true);
                    this.logger.Info("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...");
                    foreach (var serialized in AclCacheEntrysSerialized.AclCacheEntries)
                    {
                        importCount++;
                        if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;
                        if (_fin != 0 && importCount > _fin) break;
                        var totalWarningMessages = WarningMessages.Count;
                        IsValid = true;

                        if (string.IsNullOrEmpty(serialized.Code))
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Es obligatorio indicar el código del contenido"));
                            continue;
                        }

                        var content = ContentService.GetContentByCode(serialized.Code);
                        if (content == null)
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("El contenido con código {0} no existe.", serialized.Code));
                        }

                        if (serialized.Inherit)
                        {
                            if (content != null && content.Parent == null)
                            {
                                IsValid = false;
                                WarningMessages.Add(string.Format("El contenido con código {0} no tiene padre para heredar permisos.", serialized.Code));
                            }
                        }
                        if (IsValid)
                        {
                            if (!string.IsNullOrEmpty(serialized.ApplyRiskLevel))
                            {
                                if (serialized.ApplyRiskLevel.Equals("0"))
                                {
                                    try
                                    {
                                        content.ExpiryDateRiskInformation = DateTime.Parse(serialized.ExpiryDate).ToString("yyyy-MM-dd");
                                    }
                                    catch (Exception)
                                    {
                                        content.ExpiryDateRiskInformation = "";
                                    }
                                    content.RiskLevelInformation = serialized.RiskLevel;
                                    content.MotiveRiskInformation = (serialized.DateReserved ?? "") + "ß" + serialized.Motive;
                                    content.IsAssingPermission = true;
                                    content = ContentService.SaveContent(content);
                                    Role role = null;
                                    if (serialized.Role != null)
                                    {
                                        switch (serialized.Role.Substring(0, 1))
                                        {
                                            case "u":
                                                var u = UserService.GetUser(serialized.Role.Substring(2));
                                                role = UserService.GetOrCreateHiddenRoleForUser(u);
                                                break;
                                            case "r":
                                                role = UserService.GetRole(serialized.Role.Substring(2));
                                                break;
                                            case "o":

                                                var o = UserService.GetOrganization(serialized.Role.Substring(2));
                                                role = UserService.GetOrCreateHiddenRoleForOrganization(o);
                                                break;
                                        }
                                    }
                                    if (role == null)
                                    {
                                        if (!serialized.NoInheritPermissions && !serialized.Inherit)
                                        {
                                            IsValid = false;
                                            ErrorMessages.Add(string.Format("El usuario/rol/organización {0} no existe.", serialized.Role));
                                        }
                                    }
                                    if (!isTest && IsValid && serialized.Inherit)
                                    {
                                        AuthorizationService.DeleteLocalStaticPermissions(content, role);
                                        StaticPermissionCollection inheritPermissions = null;
                                        if (role != null)
                                        {
                                            inheritPermissions = AuthorizationService.GetInheritedStaticPermissions(content, new[] { role.Code });

                                            if (inheritPermissions.Count() == 0)
                                            {
                                                AuthorizationService.DeletePermissionCache(content, role);
                                            }
                                            else
                                            {
                                                var inheritPermission = inheritPermissions.ToList()[0];

                                                ContentPermission contentPermission = new ContentPermission
                                                {
                                                    StaticContent = content,
                                                    Role = role,
                                                    EditPermission = inheritPermission.Edit,
                                                    ViewPermission = inheritPermission.View,
                                                    DeletePermission = inheritPermission.Delete
                                                };

                                                //Actualiza la cache del Content que estamos cambiando los permisos, para el rol que la estamos cambiando, y para sus hijos.
                                                AuthorizationService.RebuildPermissionCacheNode(contentPermission);
                                            }
                                        }
                                        else
                                        {
                                            ContentService.InheritPermissionsStaticContent(content);
                                            AuthorizationService.DeleteInheritPermissionCache(content);

                                            AuthorizationService.RebuildPermissionCache(content);

                                            ContentService.SaveContent(content, true);
                                        }
                                    }
                                    else
                                    {
                                        if (!isTest && IsValid)
                                        {
                                            if (role != null)
                                            {
                                                AuthorizationService.SetStaticPermission(serialized.View, serialized.Edit, serialized.Delete, content, role);
                                                var contentPermission = new ContentPermission
                                                {
                                                    StaticContent = content,
                                                    Role = role,
                                                    EditPermission = serialized.Edit,
                                                    ViewPermission = serialized.View,
                                                    DeletePermission = serialized.Delete
                                                };
                                                AuthorizationService.SaveAclEntry(contentPermission);
                                            }
                                            if (serialized.NoInheritPermissions)
                                            {
                                                contentService.NotInheritPermissionsStaticContent(content);

                                                AuthorizationService.DeleteInheritPermissionCache(content);

                                                AuthorizationService.RebuildPermissionCache(content);

                                                contentService.SaveContent(content, true);
                                            }
                                        }
                                    }

                                }
                                else if (serialized.ApplyRiskLevel.Equals("1"))
                                {
                                    if (content.IsAssingPermission)
                                    {
                                        var ResultAssign = AuthorizationService.AssignRiskPermission(content, serialized.Inherit);
                                    }
                                    else
                                    {
                                        WarningMessages.Add(string.Format("No se ha asignado un nivel de riesgo {0} no existe.", serialized.Code));
                                    }

                                }
                                else if (serialized.ApplyRiskLevel.Equals("2"))
                                {
                                    if (content.IsExecutePermission)
                                    {
                                        var x = AuthorizationService.QuitRisKPermission(content).Split(',');
                                        content.IsExecutePermission = false;
                                    }
                                    if (content.IsAssingPermission)
                                    {
                                        content.IsAssingPermission = false;
                                        content.RiskLevelInformation = "0";
                                        content.MotiveRiskInformation = "";
                                        content.ExpiryDateRiskInformation = "";
                                    }
                                    ContentService.SaveContent(content);
                                }
                            }
                            else
                            {
                                Role role = null;
                                if (serialized.Role != null)
                                {
                                    switch (serialized.Role.Substring(0, 1))
                                    {
                                        case "u":
                                            var u = UserService.GetUser(serialized.Role.Substring(2));
                                            role = UserService.GetOrCreateHiddenRoleForUser(u);
                                            break;
                                        case "r":
                                            role = UserService.GetRole(serialized.Role.Substring(2));
                                            break;
                                        case "o":
                                            var o = UserService.GetOrganization(serialized.Role.Substring(2));
                                            role = UserService.GetOrCreateHiddenRoleForOrganization(o);
                                            break;
                                    }
                                }
                                if (role == null)
                                {
                                    if (!serialized.NoInheritPermissions && !serialized.Inherit)
                                    {
                                        IsValid = false;
                                        ErrorMessages.Add(string.Format("El usuario/rol/organización {0} no existe.", serialized.Role));
                                    }
                                }
                                if (!isTest && IsValid && serialized.Inherit)
                                {
                                    AuthorizationService.DeleteLocalStaticPermissions(content, role);
                                    StaticPermissionCollection inheritPermissions = null;
                                    if (role != null)
                                    {
                                        inheritPermissions = AuthorizationService.GetInheritedStaticPermissions(content, new[] { role.Code });

                                        if (inheritPermissions.Count() == 0)
                                        {
                                            AuthorizationService.DeletePermissionCache(content, role);
                                        }
                                        else
                                        {
                                            var inheritPermission = inheritPermissions.ToList()[0];

                                            ContentPermission contentPermission = new ContentPermission
                                            {
                                                StaticContent = content,
                                                Role = role,
                                                EditPermission = inheritPermission.Edit,
                                                ViewPermission = inheritPermission.View,
                                                DeletePermission = inheritPermission.Delete
                                            };

                                            //Actualiza la cache del Content que estamos cambiando los permisos, para el rol que la estamos cambiando, y para sus hijos.
                                            AuthorizationService.RebuildPermissionCacheNode(contentPermission);
                                        }
                                    }
                                    else
                                    {
                                        ContentService.InheritPermissionsStaticContent(content);
                                        AuthorizationService.DeleteInheritPermissionCache(content);

                                        AuthorizationService.RebuildPermissionCache(content);

                                        ContentService.SaveContent(content, true);
                                    }
                                }
                                else
                                {
                                    if (!isTest && IsValid)
                                    {
                                        if (role != null)
                                        {
                                            AuthorizationService.SetStaticPermission(serialized.View, serialized.Edit, serialized.Delete, content, role);
                                            var contentPermission = new ContentPermission
                                            {
                                                StaticContent = content,
                                                Role = role,
                                                EditPermission = serialized.Edit,
                                                ViewPermission = serialized.View,
                                                DeletePermission = serialized.Delete
                                            };
                                            AuthorizationService.SaveAclEntry(contentPermission);
                                        }
                                        if (serialized.NoInheritPermissions)
                                        {
                                            contentService.NotInheritPermissionsStaticContent(content);

                                            AuthorizationService.DeleteInheritPermissionCache(content);

                                            AuthorizationService.RebuildPermissionCache(content);

                                            contentService.SaveContent(content, true);
                                        }
                                    }
                                }
                            }

                        }
                        aclCacheEntriesCount++;
                        if (ErrorMessages.Count > 0)
                        {
                            this.SetMessage("Advertencia = Contenido " + serialized.Code + ", Usuario/Rol/Organización " + serialized.Code + ": " + ErrorMessages.LastOrDefault());
                            this.logger.Error("(" + importCount + "/" + importTotal + ") Contenido " + serialized.Code + ", Usuario/Rol/Organización " + serialized.Code + ". " + ErrorMessages.LastOrDefault());
                        }
                        if (totalWarningMessages != WarningMessages.Count)
                        {
                            this.SetMessage("Error = Contenido " + serialized.Code + ", Usuario/Rol/Organización " + serialized.Code + ": " + WarningMessages.LastOrDefault());
                            this.logger.Error("(" + importCount + "/" + importTotal + ") Contenido " + serialized.Code + ", Usuario/Rol/Organización " + serialized.Code + ". " + WarningMessages.LastOrDefault());
                        }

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

            if (HasError)
            {
                final = true;
            }

            timer.Stop();
            var totalTime = GetTotalTime(timer.ElapsedMilliseconds);
            this.SetMessage("Tiempo total: (" + totalTime + ")", true);
            this.logger.Info("Tiempo total: (" + totalTime + ")", true);
            if (importTotal == _init)
            {
                if (!isTest)
                {
                    WarningMessages.Add(string.Format("Se han {0} {1} de {2} permisos", overwrite ? "importado/actualizado" : "importado", aclCacheEntriesCount, AclCacheEntrysSerialized != null ? AclCacheEntrysSerialized.AclCacheEntries.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Se han {0} {1} de {2} permisos", overwrite ? "importado/actualizado" : "importado", aclCacheEntriesCount, AclCacheEntrysSerialized != null ? AclCacheEntrysSerialized.AclCacheEntries.Count.ToString() : "?"));
                }
                else
                {
                    WarningMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} permisos", overwrite ? "importado/actualizado" : "importado", aclCacheEntriesCount, AclCacheEntrysSerialized != null ? AclCacheEntrysSerialized.AclCacheEntries.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} permisos", overwrite ? "importado/actualizado" : "importado", aclCacheEntriesCount, AclCacheEntrysSerialized != null ? AclCacheEntrysSerialized.AclCacheEntries.Count.ToString() : "?"));
                }
            }
            var result = new ImportResult()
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


            if (HasError)
            {
                result.IsSuccess = false;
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


        public bool Validate(IList<XmlAclCacheEntrySerializer> entities)
        {
            HasError = false;
            foreach (var item in entities)
            {

                importCount++;
                if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;

                if (_fin != 0 && importCount > _fin) break;


                IsValid = true;

                var totalWarningMessages = WarningMessages.Count;

                if (string.IsNullOrEmpty(item.Code))
                {
                    HasError = true;
                    WarningMessages.Add(string.Format("Es obligatorio indicar el código del contenido"));

                }

                var content = ContentService.GetContentByCode(item.Code);
                if (content == null)
                {
                    HasError = true;
                    WarningMessages.Add(string.Format("El contenido con código {0} no existe.", item.Code));
                }

                if (item.Inherit)
                {
                    if (content != null && content.Parent == null)
                    {
                        HasError = true;
                        WarningMessages.Add(string.Format("El contenido con código {0} no tiene padre para heredar permisos.", item.Code));
                    }
                }

                if (totalWarningMessages != WarningMessages.Count)
                {
                    this.SetMessage("Error = Entidad <strong>" + item.Code + "</strong>. " + WarningMessages.LastOrDefault());
                    this.logger.Error("(" + importCount + "/" + importTotal + ") Entidad " + item.Code + ". " + WarningMessages.LastOrDefault());
                }
            }

            return HasError;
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
