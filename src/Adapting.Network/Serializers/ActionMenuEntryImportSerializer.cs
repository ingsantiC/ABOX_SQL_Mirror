namespace Adapting.Network.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Xml;
    using System.Xml.Serialization;
    using System.Diagnostics;
    using System.Text;
    using System.Globalization;
    using System.Threading;
    using Common.Culture;
    using Common.Logging;
    using Common.Serializers;
    using Common.Attributes;
    using Common.Interfaces;
    using Common.Validation;
    using Core.Membership;
    using Core.Contents;
    using Core.Portal;
    using Core.Serializers;
    using Core.Web.Providers;
    using Microsoft.Practices.ServiceLocation;

    [Importable(typeof(ActionMenuEntry))]
    public class ActionMenuEntryImportSerializer : HubImportSerializer, IImportSerializer
    {
        private IModuleProvider moduleProvider;

        private IModuleProvider ModuleProvider
        {
            get
            {
                if (this.moduleProvider == null)
                {
                    this.moduleProvider = ServiceLocator.Current.GetInstance<IModuleProvider>();
                }

                return this.moduleProvider;
            }
        }

        private ISiteService siteService;

        private ISiteService SiteService
        {
            get
            {
                if (this.siteService == null)
                {
                    this.siteService = ServiceLocator.Current.GetInstance<ISiteService>();
                }

                return this.siteService;
            }
        }

        private IUserService userService;

        private IUserService Userservice
        {
            get
            {
                return userService ?? (userService = ServiceLocator.Current.GetInstance<IUserService>());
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


        public ActionMenuEntryImportSerializer()
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();
            this.logger = LogService.GetLogger(typeof(ActionMenuEntryImportSerializer));
        }

        public ImportResult ValidateDeserialization(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            WarningMessages = new List<string>();
            Summary = new List<string>();
            ImportMessages = new List<string>();
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;
            return ImportActionMenuEntry(stream, overwrite, true, string.Empty);
        }

        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int range, bool updateClosed = false)
        {
            _init = init;
            _fin = init + range - 1;
            _batchSize = range;

            return ImportActionMenuEntry(stream, overwrite, false, string.Empty);
        }

        private ImportResult ImportActionMenuEntry(Stream stream, bool overwrite, bool isTest, string importCode)
        {
            this.IsTest = isTest;

            importCount = 0;

            var timer = Stopwatch.StartNew();

            WarningMessages.Clear();
            Summary.Clear();
            ImportMessages.Clear();

            Summary = new List<string>();

            var serializer = new XmlSerializer(typeof(XmlActionMenuEntriesSerializer));

            var reader = XmlReader.Create(stream);

            XmlActionMenuEntriesSerializer ActionMenuEntrysSerialized = null;
            try
            {
                ActionMenuEntrysSerialized = serializer.Deserialize(reader) as XmlActionMenuEntriesSerializer;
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

            int actionMenuEntriesCount = 0;

            if (ActionMenuEntrysSerialized != null)
            {
                importTotal = ActionMenuEntrysSerialized.ActionMenuEntries.Count;
                this.SetMessage("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...", true);
                this.logger.Info("(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal + ") Iniciando...");
                foreach (var serialized in ActionMenuEntrysSerialized.ActionMenuEntries)
                {
                    importCount++;
                    if (_fin != 0 && (_init > importCount || importCount > _fin)) continue;
                    if (_fin != 0 && importCount > _fin) break;
                    var totalWarningMessages = WarningMessages.Count;

                    IsValid = true;
                    MenuEntry entry = null;
                    var isNew = true;

                    if (!string.IsNullOrEmpty(serialized.Code))
                    {
                        entry = SiteService.GetMenuEntry(serialized.Code);
                        if (entry != null)
                        {
                            isNew = false;
                        }
                    }

                    if (entry == null && !Guid.Empty.Equals(serialized.Id))
                    {
                        entry = SiteService.GetMenuEntry(serialized.Id);
                        if (entry == null)
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("No existe una entrada de menú con id {0} en abox.", serialized.Id));
                        }
                        else
                            isNew = false;
                    }
                    

                    if (IsValid)
                    {
                        if (isNew)
                        {
                            // La entrada no existe, se trata de un alta
                            entry = GetNewActionMenuEntryValidated(serialized);
                        }
                        else
                        {
                            // La entrada ya existe, comprobamos si se ha indicado actualizar sus datos
                            if (overwrite)
                            {
                                // Actualización de la entrada
                                entry = GetUpdatedActionMenuEntryValidated(serialized, (ActionMenuEntry) entry);
                            }
                            else
                            {
                                IsValid = false;
                                if (string.IsNullOrEmpty(serialized.Code))
                                {
                                    WarningMessages.Add(
                                        string.Format("Ya existe una entrada de menu con id {0} en abox.", serialized.Id));
                                }
                                else
                                {
                                    WarningMessages.Add(string.Format("Ya existe una entrada de menu con codigo {0} en abox.", serialized.Code));
                                }
                            }
                        }
                    }

                    //Antes de guardar, comprobamos si se va a cambiar el código
                    if (IsValid && !isNew && !IsTest && overwrite && !string.IsNullOrEmpty(serialized.NewCode))
                    {
                        var entyWithCode = SiteService.GetMenuEntry(serialized.NewCode);
                        if (entyWithCode == null)
                        {
                            entry.Code = serialized.NewCode;
                        }
                        else
                        {
                            WarningMessages.Add(string.Format("Ya existe una entrada de menu con codigo {0} en abox.", serialized.Code));
                            IsValid = false;
                        }
                    }


                    if (IsValid && !IsTest)
                    {
                        if (isNew)
                            SiteService.SaveMenuEntry(entry);
                        else
                            SiteService.UpdateMenuEntry(entry);

                        //Después de guardado se actualiza el padre y las url amigable, si las usa
                        if(!string.IsNullOrEmpty(serialized.FriendlyUrl))
                            SiteService.SaveFriendlyUrls(entry);

                        if (entry.Parent != null)
                        {
                            entry.Parent.ChildEntries.Add((ActionMenuEntry) entry);
                            SiteService.SaveMenuEntry(entry.Parent);
                        }
                    }

                    actionMenuEntriesCount++;

                    if (totalWarningMessages != WarningMessages.Count)
                    {
                        this.SetMessage("Error = Acción " + serialized.ActionName + " en módulo " + serialized.Module + ": " + WarningMessages.LastOrDefault());
                        this.logger.Error("(" + importCount + "/" + importTotal + ") Acción " + serialized.ActionName + ", en módulo " + serialized.Module + ". " + WarningMessages.LastOrDefault());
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
                    WarningMessages.Add(string.Format("Se han {0} {1} de {2} permisos", overwrite ? "importado/actualizado" : "importado", actionMenuEntriesCount, ActionMenuEntrysSerialized != null ? ActionMenuEntrysSerialized.ActionMenuEntries.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Se han {0} {1} de {2} permisos", overwrite ? "importado/actualizado" : "importado", actionMenuEntriesCount, ActionMenuEntrysSerialized != null ? ActionMenuEntrysSerialized.ActionMenuEntries.Count.ToString() : "?"));
                }
                else
                {
                    WarningMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} permisos", overwrite ? "importado/actualizado" : "importado", actionMenuEntriesCount, ActionMenuEntrysSerialized != null ? ActionMenuEntrysSerialized.ActionMenuEntries.Count.ToString() : "?"));
                    ImportMessages.Add(string.Format("Fin de la prueba. Se habrían {0} {1} de {2} permisos", overwrite ? "importado/actualizado" : "importado", actionMenuEntriesCount, ActionMenuEntrysSerialized != null ? ActionMenuEntrysSerialized.ActionMenuEntries.Count.ToString() : "?"));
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
        private ActionMenuEntry GetNewActionMenuEntryValidated(XmlActionMenuEntrySerializer actionMenuEntrySerialized)
        {
            var entry = actionMenuEntrySerialized.GetActionMenuEntry();

            CommonOperations(actionMenuEntrySerialized, entry, true);

            if (actionMenuEntrySerialized.Position == 0 && entry.Parent != null)
                // Le asigno el orden máximo+1 a la nueva entrada de menú
                entry.Position = siteService.GetMaxMenuEntryPosition(entry.Parent) + 1;

            return entry;
        }

        private ActionMenuEntry GetUpdatedActionMenuEntryValidated(XmlActionMenuEntrySerializer actionMenuEntrySerializer, ActionMenuEntry entry)
        {
            if (!string.IsNullOrEmpty(actionMenuEntrySerializer.Code))
            {
                if (SiteService.GetMenuEntryDuplicate(actionMenuEntrySerializer.Code))
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("Codigo de entrada de menú duplicado, Codigo: {0}.", actionMenuEntrySerializer.Code));
                }
            }
            

            CommonOperations(actionMenuEntrySerializer, entry, false);

            return entry;
        }

        private void CommonOperations(XmlActionMenuEntrySerializer actionMenuEntrySerialized, ActionMenuEntry entry, bool IsNew)
        {
            if (string.IsNullOrEmpty(actionMenuEntrySerialized.Name))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("Es obligatorio indicar el nombre de la entrada"));
            }
            else
            {
                if (!IsTest)
                    entry.Name = new CultureString(Thread.CurrentThread.CurrentCulture.Name, actionMenuEntrySerialized.Name);
            }

            if (string.IsNullOrEmpty(actionMenuEntrySerialized.LinkType))
            {
                IsValid = false;
                WarningMessages.Add(string.Format("Es obligatorio indicar el tipo de enlace de la entrada"));
            }
            else
            {
                MenuLinkType mlt;
                if (!Enum.TryParse(actionMenuEntrySerialized.LinkType, out mlt))
                {
                     IsValid = false;
                    WarningMessages.Add(string.Format("El tipo de enlace de la entrada {0} no existe.", actionMenuEntrySerialized.LinkType ));
                }
                else
                {
                    if (!IsTest)
                        entry.LinkType = mlt;

                    if (actionMenuEntrySerialized.LinkType.Equals(MenuLinkType.Internal.ToString()) && !string.IsNullOrEmpty(actionMenuEntrySerialized.ControllerName))
                    {
                        if (string.IsNullOrEmpty(actionMenuEntrySerialized.Module))
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Es obligatorio indicar el módulo de la entrada"));
                        }

                        if (string.IsNullOrEmpty(actionMenuEntrySerialized.ControllerName))
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Es obligatorio indicar el controlador de la entrada"));
                        }

                        if (string.IsNullOrEmpty(actionMenuEntrySerialized.ActionName))
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Es obligatorio indicar la acción de la entrada"));
                        }

                        if (!string.IsNullOrEmpty(actionMenuEntrySerialized.FriendlyUrl))
                        {
                            bool isvalidFriendlyUrl;

                            var invalidLanguages = this.SiteService.ValidateFriendlyUrls(entry, entry.FriendlyUrl,out isvalidFriendlyUrl);

                            if (!isvalidFriendlyUrl)
                            {
                                var sbLanguages = new StringBuilder();


                                foreach (var language in invalidLanguages)
                                {
                                    var cInfo = new CultureInfo(language);

                                    sbLanguages.AppendFormat("{0}, ", cInfo.DisplayName);
                                }

                                IsValid = false;
                                WarningMessages.Add(string.Format("La url en el idioma {0} ya existe en el sistema",sbLanguages));
                            }

                        }

                        if (IsValid && !IsTest)
                        {
                            entry.ControllerName = actionMenuEntrySerialized.ControllerName;

                            entry.Module = ModuleProvider.GetControllerFromAllModules(entry.ControllerName).Module;

                            if (!string.IsNullOrEmpty(actionMenuEntrySerialized.ActionName))
                            {
                                entry.ActionName = actionMenuEntrySerialized.ActionName;
                                entry.Parameters = actionMenuEntrySerialized.Parameters;
                            }
                            else
                            {
                                entry.ActionName = string.Empty;
                            }

                            entry.Url = string.Empty;
                            entry.Target = !string.IsNullOrEmpty(actionMenuEntrySerialized.Target)
                                ? actionMenuEntrySerialized.Target.Split(',')[0] == "true" ? "_blank" : ""
                                : "";

                        }
                    }
                    else if (actionMenuEntrySerialized.LinkType.Equals(MenuLinkType.WebPage.ToString()))
                    {
                        if (string.IsNullOrEmpty(actionMenuEntrySerialized.StaticContent))
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Es obligatorio indicar el código del contenido correspondiente al webPage"));
                        }
                        else
                        {
                            if (!IsTest)
                                entry.StaticContent = ContentService.GetContentByCode(actionMenuEntrySerialized.StaticContent);
                        }
                    }
                    else
                    {
                        var message = string.Empty;

                        if (actionMenuEntrySerialized.LinkType.Equals(MenuLinkType.External.ToString()) &&
                            !ValidationHelpers.IsValidUrl(entry.Url, out message))
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("La dirección web no es correcta: {0}", message));
                        }

                        if (IsValid && !IsTest)
                        {
                            if (!string.IsNullOrEmpty(actionMenuEntrySerialized.Target))
                            {
                                if (actionMenuEntrySerialized.Target.Split(',').First() == "true")
                                {
                                    entry.Target = "_blank";
                                }

                            }

                            if (!string.IsNullOrEmpty(actionMenuEntrySerialized.ActionName))
                            {
                                entry.ActionName = actionMenuEntrySerialized.ActionName;

                            }

                            if (!string.IsNullOrEmpty(actionMenuEntrySerialized.ControllerName))
                            {
                                entry.ControllerName = actionMenuEntrySerialized.ControllerName;

                            }

                            if (!string.IsNullOrEmpty(actionMenuEntrySerialized.Parameters))
                            {
                                entry.Parameters = actionMenuEntrySerialized.Parameters;

                            }

                            if (!string.IsNullOrEmpty(actionMenuEntrySerialized.Url))
                            {
                                
                                if (actionMenuEntrySerialized.Url.Contains("://"))
                                {
                                    entry.Url = actionMenuEntrySerialized.Url;
                                }
                                else
                                {
                                    entry.Url = string.Format("http://{0}", actionMenuEntrySerialized.Url);
                                }
                            }
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(actionMenuEntrySerialized.Parent))
            {
                Guid idParent;
                if (Guid.TryParse(actionMenuEntrySerialized.Parent, out idParent))
                {
                    entry.Parent = SiteService.GetMenuEntry(new Guid(actionMenuEntrySerialized.Parent));
                }
                else
                {
                    if (siteService.GetMenuEntryDuplicate(actionMenuEntrySerialized.Parent))
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("El Codigo de padre \"{0}\" esta duplicado en el sistema", actionMenuEntrySerialized.Parent));
                    }
                    else
                    {
                        var menu = SiteService.GetMenuEntry(actionMenuEntrySerialized.Parent);
                        if (menu != null)
                            entry.Parent = menu;
                    }
                }
            }

            //Roles
            if (!string.IsNullOrEmpty(actionMenuEntrySerialized.ViewRoles))
            {
                entry.ViewRoles = new List<Role>();
                var codeRoles = actionMenuEntrySerialized.ViewRoles.Split(',');
                
                foreach (var code in codeRoles)
                {
                    Role rol = null;
                    if(code.StartsWith("r_"))
                        rol = Userservice.GetRole(code.Substring(2));
                    else 
                    {
                        if (code.StartsWith("u_"))
                        {
                            rol = Userservice.GetRoleEntity("user", code.Substring(2), false);
                        }
                        else
                        {
                            if (code.StartsWith("o_"))
                            {
                                rol = Userservice.GetRoleEntity("organization", code.Substring(2), false);
                            }  
                        }
                    }

                    if (rol != null)
                    {
                        if (!entry.ViewRoles.Contains(rol) && !IsTest)
                            entry.ViewRoles.Add(rol);
                    }
                    else
                    {
                        WarningMessages.Add(string.Format("No se asoció el rol con código {0} porque no existe", code));
                    }
                }
            }

            if (!IsTest)
            {
                if (actionMenuEntrySerialized.Position != 0)
                      entry.Position = actionMenuEntrySerialized.Position;

                entry.Active = actionMenuEntrySerialized.Active;
                entry.ShowInSiteMap = actionMenuEntrySerialized.ShowInSiteMap;
                entry.HasFriendlyUrl = actionMenuEntrySerialized.HasFriendlyUrl;

                if (!string.IsNullOrEmpty(actionMenuEntrySerialized.Code))
                     entry.Code = actionMenuEntrySerialized.Code;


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
