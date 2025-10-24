using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Adapting.Common.Attributes;
using Adapting.Common.Interfaces;
using Adapting.Common.Logging;
using Adapting.Common.Serializers;
using Adapting.Core.Membership;
using Adapting.Core.Search;
using Adapting.Network.Services;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Core.Serializers
{
    [Importable(typeof(SavedSearch))]
    public class SavedSearchImportSerializer : HubImportSerializer, IImportSerializer
    {

        private ISearchService searchService;

        private ISearchService SearchService
        {
            get { if (this.searchService == null) { this.searchService = ServiceLocator.Current.GetInstance<ISearchService>(); } return this.searchService; }
        }

        private IUserService userService;

        private IUserService Userservice
        {
            get{return userService ?? (userService = ServiceLocator.Current.GetInstance<IUserService>());}
        }

        private IList<string> WarningMessages { get; set; }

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

        //Variables para importador masivo
        private int _init = 0;
        private int _fin = 0;
        private int _batchSize = 0;
        private int importCount = 0;
        private int importTotal = 1;
        private bool final;
        private readonly ILogger logger;
        public SavedSearchImportSerializer()
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();
            this.logger = LogService.GetLogger(typeof(SavedSearchImportSerializer));
        }

        public ImportResult ValidateDeserialization(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;
            return ImportSavedSearch(stream, overwrite, true, string.Empty);
        }

        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;

            return ImportSavedSearch(stream, overwrite, false, string.Empty);
        }

        private ImportResult ImportSavedSearch(Stream stream, bool overwrite, bool isTest, string importCode)
        {
            this.IsTest = isTest;

            importCount = 0;

            var timer = Stopwatch.StartNew();

            WarningMessages.Clear();

            Summary.Clear();

            ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlSavedSearchsSerializer));

            var reader = XmlReader.Create(stream);

            XmlSavedSearchsSerializer savedSearchSerialized = null;
            try
            {
                savedSearchSerialized = serializer.Deserialize(reader) as XmlSavedSearchsSerializer;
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

             int savedSearchCount = 0;

             if (savedSearchSerialized != null)
             {
                 importTotal = savedSearchSerialized.SavedSearchs.Count;
                 this.SetMessage(
                     "(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal +
                     ") Iniciando...", true);
                 this.logger.Info("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal +
                                  ") Iniciando...");

                 foreach (var serialized in savedSearchSerialized.SavedSearchs)
                 {
                     importCount++;
                     if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;
                     if (_fin != 0 && importCount > _fin) break;
                     var totalWarningMessages = WarningMessages.Count;

                     IsValid = true;

                     SavedSearch savedSearch = null;

                     if (!string.IsNullOrEmpty(serialized.Code))
                     {
                         savedSearch = SearchService.GetSavedSearch(serialized.Code);
                     }

                     if (!string.IsNullOrEmpty(serialized.Id))
                     {
                         Guid id;
                         if (Guid.TryParse(serialized.Id, out id))
                         {
                             savedSearch = SearchService.GetSavedSearch(id);
                         }
                         else
                         {
                             IsValid = false;
                             WarningMessages.Add(string.Format("El id indicado no corresponde a un GUID: {0}",serialized.Id));
                         }
                     }

                     bool isNew = savedSearch == null;

                     if (!isTest && IsValid)
                     {
                         if (isNew)
                         {
                             savedSearch = GetNewSavedSearchValidated(serialized);
                         }
                         else
                         {
                             if (overwrite)
                             {
                                 savedSearch = GetNewSavedSearchValidated(serialized, savedSearch);
                             }
                             else
                             {
                                 IsValid = false;
                                 if (string.IsNullOrEmpty(serialized.Code))
                                 {
                                     WarningMessages.Add(
                                        string.Format("Ya existe una busqueda con id {0} en abox.", serialized.Id));
                                 }
                                 else
                                 {
                                     WarningMessages.Add(string.Format("Ya existe una busqueda con codigo {0} en abox.", serialized.Code));
                                 }
                             }
                         }
                     }

                     if (!isTest && IsValid)
                     {
                         SearchService.SaveSavedSearch(savedSearch);
                     }

                     //end
                     savedSearchCount++;

                     if (totalWarningMessages != WarningMessages.Count)
                     {
                         this.SetMessage("Error = Reporte " + serialized.Code + ": " + WarningMessages.LastOrDefault());
                         this.logger.Error("(" + importCount + "/" + importTotal + ") Reporte " + serialized.Code + ". " +
                                           WarningMessages.LastOrDefault());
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
            var totalTime = GetTotalTime(timer.ElapsedMilliseconds);

            this.SetMessage("Tiempo total: (" + totalTime + ")", true);
            this.logger.Info("Tiempo total: (" + totalTime + ")", true);
            if (importTotal == _init)
            {
                if (!isTest)
                {
                    WarningMessages.Add(string.Format("Se han {0} {1} de {2} reportes", overwrite ? "importado/actualizado" : "importado", savedSearchCount, savedSearchSerialized != null ? savedSearchSerialized.SavedSearchs.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Se han {0} {1} de {2} reportes", overwrite ? "importado/actualizado" : "importado", savedSearchCount, savedSearchSerialized != null ? savedSearchSerialized.SavedSearchs.Count.ToString() : "?"));
                }
                else
                {
                    WarningMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} reportes", overwrite ? "importado/actualizado" : "importado", savedSearchCount, savedSearchSerialized != null ? savedSearchSerialized.SavedSearchs.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} reportes", overwrite ? "importado/actualizado" : "importado", savedSearchCount, savedSearchSerialized != null ? savedSearchSerialized.SavedSearchs.Count.ToString() : "?"));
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
            return result;

        }

        private SavedSearch GetNewSavedSearchValidated(XmlSavedSearchSerializer savedSearchSerializer)
        {
            var savedSearch = savedSearchSerializer.GetNewSavedSearch();

            CommonOperations(savedSearchSerializer, savedSearch, true);

            return savedSearch;
        }

        private SavedSearch GetNewSavedSearchValidated(XmlSavedSearchSerializer savedSearchSerializer,SavedSearch savedSearch)
        {
            CommonOperations(savedSearchSerializer, savedSearch, false);
            return savedSearch;
        }

        private void CommonOperations(XmlSavedSearchSerializer savedSearchSerializer, SavedSearch savedSearch,bool isNew)
        {
            if (string.IsNullOrEmpty(savedSearchSerializer.Name))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("Es obligatorio indicar el nombre de la busqueda"));
            }

            if (string.IsNullOrEmpty(savedSearchSerializer.ModuleName))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("Es obligatorio indicar el modulo de la busqueda"));
            }

            if (string.IsNullOrEmpty(savedSearchSerializer.EntityName))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("Es obligatorio indicar la entidad de la busqueda"));
            }
            else
            {
                var validEntity = new List<string> {"folder", "document", "casefolder"};
                if (!validEntity.Contains(savedSearchSerializer.EntityName.ToLower()))
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("El valor {0} no corresponde a una entidad valida",savedSearchSerializer.EntityName));
                }
            }

            User user = null;
            if (string.IsNullOrEmpty(savedSearchSerializer.UserId))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("Es obligatorio indicar el usuario/author de la busqueda"));
            }
            else
            {
                Guid userId;
                if (Guid.TryParse(savedSearchSerializer.UserId, out userId))
                {
                    user = Userservice.GetUser(userId);
                }
                if (user == null)
                {
                    user = Userservice.GetUser(savedSearchSerializer.UserId);
                }
                if (user == null)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("El valor {0} del parametro \"UserId\" no corresponde a un usuario del sistema",savedSearchSerializer.UserId));
                }
            }

            if (string.IsNullOrEmpty(savedSearchSerializer.Operator))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("Es obligatorio indicar el operador de busqueda (Or o And) de la busqueda"));
            }
            else
            {
                var validOperator = new List<string> { "and", "or"};
                if (!validOperator.Contains(savedSearchSerializer.Operator.ToLower()))
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("El valor {0} no corresponde a un operador valido", savedSearchSerializer.Operator));
                }
            }

            if (string.IsNullOrEmpty(savedSearchSerializer.SearchUrl))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("Es obligatorio indicar la url de busqueda de la busqueda"));
            }

            SavedSearchCategory savedSearchCategory = null;
            if (!string.IsNullOrEmpty(savedSearchSerializer.SavedSearchCategoryId))
            {
                Guid userCategoryId;
                if (Guid.TryParse(savedSearchSerializer.SavedSearchCategoryId, out userCategoryId))
                {
                    savedSearchCategory = SearchService.GetSavedSearchCategory(userCategoryId);
                }else
                {
                    savedSearchCategory = SearchService.GetSavedSearchCategory(savedSearchSerializer.SavedSearchCategoryId);
                }
               
                if (savedSearchCategory == null)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("El valor {0} del parametro \"SavedSearchCategoryId\" no corresponde a una categoria del sistema", savedSearchSerializer.SavedSearchCategoryId));
                }
            }
            var rolesView = new List<Role>();
            //validacion de RolesView
            if (!string.IsNullOrEmpty(savedSearchSerializer.ViewRoles))
            {
                if (savedSearchSerializer.ViewRoles.Contains(","))
                {
                    rolesView.AddRange(savedSearchSerializer.ViewRoles.Split(',').Select(roleCode => userService.GetRole(roleCode)).Where(rol => rol != null));
                }
                else
                {
                    var rol = userService.GetRole(savedSearchSerializer.ViewRoles);
                    if(rol != null)
                    {
                        rolesView.Add(rol);
                    }
                }
            }

            var rolesEdit = new List<Role>();
            //validacion de RolesEdit
            if (!string.IsNullOrEmpty(savedSearchSerializer.EditRoles))
            {
                if (savedSearchSerializer.EditRoles.Contains(","))
                {
                    rolesEdit.AddRange(savedSearchSerializer.EditRoles.Split(',').Select(roleCode => userService.GetRole(roleCode)).Where(rol => rol != null));
                }
                else
                {
                    var rol = userService.GetRole(savedSearchSerializer.EditRoles);
                    if (rol != null)
                    {
                        rolesEdit.Add(rol);
                    }
                }
            }
            if (!IsTest && IsValid)
            {
                savedSearch.ViewRoles.Clear();
                if (rolesView.Any())
                {
                    foreach (var role in rolesView)
                    {
                     savedSearch.ViewRoles.Add(role);   
                    }
                }

                savedSearch.EditRoles.Clear();
                if (rolesEdit.Any())
                {
                    foreach (var role in rolesEdit)
                    {
                        savedSearch.EditRoles.Add(role);
                    }
                }

                savedSearch.SavedSearchCategory = savedSearchCategory;
                savedSearch.User = user;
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
    }
}
