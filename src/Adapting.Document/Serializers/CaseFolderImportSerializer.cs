namespace Adapting.Document.Serializers
{
    using System.Linq;
    using System.Text.RegularExpressions;
    using Common.Serializers;
    using Common.Util;
    using Core.Application;
    using Core.Membership;
    using Core.Workflow;
    using Controllers;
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
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Services;
    using System.Security.Principal;
    using Adapting.Network.Services;
    using System.Configuration;
    using System.Text;
    using System.Globalization;
    using Adapting.Common.NH;
    using Adapting.Common.Data;

    [Importable(typeof(CaseFolder))]
    public class CaseFolderImportSerializer : HubImportSerializer, IImportSerializer
    {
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
                return _customFieldService
                       ?? (_customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>());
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


        private IAuthorizationService authorizationService;
        private IAuthorizationService AuthorizationService
        {
            get
            {
                return this.authorizationService
                       ?? (this.authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>());
            }
        }

        private IWorkflowService _workflowService;

        private IWorkflowService WorkflowService
        {
            get
            {
                return _workflowService ??
                       (_workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>());
            }
        }
        private IUserService _userService;
        private IUserService userService
        {
            get
            {
                return _userService ??
                       (_userService = ServiceLocator.Current.GetInstance<IUserService>());
            }
        }

        private IFolderService _folderService;
        private IFolderService FolderService
        {
            get
            {
                return _folderService ??
                       (_folderService = ServiceLocator.Current.GetInstance<IFolderService>());
            }
        }

        private IAuditService _auditService;
        private IAuditService AuditService
        {
            get
            {
                return _auditService ??
                       (_auditService = ServiceLocator.Current.GetInstance<IAuditService>());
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
        

        /// <summary>
        /// Cache para los expediente
        /// Key = Código de expediente, Value = Expediente
        /// </summary>
        private IDictionary<string, CaseFolder> CaseFoldersCache { get; set; }

        /// <summary>
        /// Cache para las carpetas, de modo que si hay varios expedientes a importar a la misma carpeta solo hacemos 1 consulta a bd
        /// Key = Código de carpeta, Value = Carpeta
        /// </summary>
        private IDictionary<string, Folder> FoldersCache { get; set; }

        private int importCount = 0;

        private int importTotal = 1;

        private string _htmlMessage = "";

        private int _init = 0;

        private int _fin = 0;

        private int _batchSize = 0;

        private bool final;

        public CaseFolderImportSerializer()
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
            return ImportCaseFolders(stream, overwrite, updateClosed);
        }

        public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int batchSize, bool updateClosed = false)
        {
            _init = init;
            _fin = init + batchSize - 1;
            _batchSize = batchSize; 
            IsTest = false;
            ImportCode = importCode;

            return ImportCaseFolders(stream, overwrite, updateClosed);
        }

        /// <summary>
        /// Ejecuta la lógica de la importación de carpetas
        /// </summary>
        /// <returns>
        /// Resultado de la importación
        /// </returns>
        private ImportResult ImportCaseFolders(Stream stream, bool overwrite, bool updateClosed)
        {
            if (this.CaseFoldersCache != null)
            {
                this.CaseFoldersCache.Clear();
            }

            if (this.FoldersCache != null)
            {
                this.FoldersCache.Clear();
            }

            importCount = 0;

            _htmlMessage = "";

            var timer = Stopwatch.StartNew();

            this.WarningMessages.Clear();
            this.Summary.Clear();
            this.ImportMessages.Clear();

            var serializer = new XmlSerializer(typeof(XmlCaseFoldersSerializer));

            var reader = XmlReader.Create(stream);

            XmlCaseFoldersSerializer casefoldersSerialized = null;
            try
            {
                casefoldersSerialized = serializer.Deserialize(reader) as XmlCaseFoldersSerializer;                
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

            if (casefoldersSerialized != null)
            {
                importTotal = casefoldersSerialized.CaseFolders.Count;
                this.SetMessage(
                    "(" + _init + "-" + (_fin <= importTotal ? _fin : importTotal) + " / " + importTotal +
                    ") Iniciando...", true);

                foreach (var casefolderSerialized in casefoldersSerialized.CaseFolders)
                {
                    importCount++;
                    if (_fin != 0 && (_init > importCount)) continue;
                    if (_fin != 0 && importCount > _fin) break;

                    var totalWarningMessages = WarningMessages.Count;

                    IsValid = true;
                    if (casefolderSerialized.Code.IsNullOrEmpty())
                    {
                        casefolderSerialized.Code = " ";
                    }
                    //Por prevensión, se quitan los espacios
                    casefolderSerialized.Code = casefolderSerialized.Code.Replace(" ", "");

                    var casefolder = GetCaseFolder(casefolderSerialized.Code);

                    bool rebuildPermissions = false;

                    bool isNew = casefolder == null;

                    if (isNew)
                    {
                        // El expediente no existe, se trata de un alta
                        casefolder = GetNewCaseFolderValidated(casefolderSerialized);
                        
                    }
                    else
                    {
                        // El expediente ya existe, comprobamos si se ha indicado actualizar sus datos
                        if (overwrite)
                        {
                            if (casefolder.IsClosed && !updateClosed)
                            {
                                IsValid = false;
                                WarningMessages.Add(string.Format("No se puede editar el expediente porque está cerrado. Código expediente: {0}", casefolder.Code));
                            }
                            else
                            {
                                // Actualización de expediente
                                GetUpdatedCaseFolderValidated(casefolderSerialized, casefolder);
                            }                                                                         
                        }
                        else
                        {
                            IsValid = false;
                            WarningMessages.Add(string.Format("Ya existe un expediente con código {0} en abox.", casefolderSerialized.Code));
                        }
                    }

                    // Validamos y actualizamos Roles, Organizaciones y Metadatos
                    if (IsValid && (isNew || overwrite) && casefolder.EntityType != null)
                    {
                        // Metadatos
                        var resultMetadata = CustomFieldService.SetSerializedMetadata(casefolderSerialized.Metadata, casefolder, casefolder.EntityType, IsTest);

                        if (!resultMetadata.IsValid)
                        {
                            IsValid = false;
                        }
                        else
                        {
                            AuditForMetadata(casefolder, casefolderSerialized.Metadata);
                        }

                        foreach (var message in resultMetadata.WarningMessages)
                        {
                            WarningMessages.Add(message);
                        }
                    }


                   
                    //Antes de guardar, comprobamos si se va a cambiar el código
                    if (IsValid && !isNew && !IsTest && overwrite && !casefolder.Code.Equals(casefolderSerialized.NewCode) && !string.IsNullOrEmpty(casefolderSerialized.NewCode))
                    {
                        var casefolderWithCode = DocumentService.GetCaseFolder(casefolderSerialized.NewCode);
                        if (casefolderWithCode == null)
                        {
                            casefolder.Code = casefolderSerialized.NewCode;
                        }
                        else
                        {
                            WarningMessages.Add(string.Format("{0}: Ya existe un casefolder con código {1}.", casefolder.Code, casefolderSerialized.NewCode));
                            IsValid = false;
                        }
                    }

                    if (IsValid)
                    {
                        //Actualización del workflow state
                        if(!isNew) UpdateWorkflowState(casefolderSerialized, casefolder);

                        // Finalmente actualizamos la carpeta en BD
                        count++;
                        if (!IsTest)
                        {
                            var cfUpdate = false;

                            var appSettings = ConfigurationManager.AppSettings.Get("LimitFormActionsMultiples");
                            if (!string.IsNullOrEmpty(appSettings) && int.TryParse(appSettings, out int rI))
                            {
                                rebuildPermissions = (casefolder.GetContents()?.Count <= rI);
                            }

                            DocumentService.SaveCaseFolder(casefolder, rebuildPermissions);

                            if (!rebuildPermissions)
                            {
                                if (HttpContext.Current != null)
                                {
                                    AuditService.RegisterEntityAction(EventAction.NotRecalculatePermissions, HttpContext.Current.User, casefolder, casefolder.Id, $"No se recalculo permisos de: {casefolder.Name} [{casefolder.Code}]");
                                }
                            }


                            //Después de guardada se actualizan sus permisos
                            if (!string.IsNullOrEmpty(casefolderSerialized.NoInheritPermissions))
                            {
                                if (casefolder.NoInheritPermissions)
                                {
                                    if (casefolderSerialized.NoInheritPermissions.Equals("0") || casefolderSerialized.NoInheritPermissions.Equals("false"))
                                    {
                                        ContentService.InheritPermissionsStaticContent(casefolder);

                                        AuthorizationService.DeleteInheritPermissionCache(casefolder);

                                        AuthorizationService.RebuildPermissionCache(casefolder);
                                    }
                                }
                                else {

                                    if (casefolderSerialized.NoInheritPermissions.Equals("1") || casefolderSerialized.NoInheritPermissions.Equals("true"))
                                    {
                                        ContentService.NotInheritPermissionsStaticContent(casefolder);

                                        AuthorizationService.DeleteInheritPermissionCache(casefolder);

                                        AuthorizationService.RebuildPermissionCache(casefolder);
                                    }

                                }
                            }
                           

                            //CaseFolder a relacionar
                            if (!string.IsNullOrEmpty(casefolderSerialized.RelationsCode))
                            {
                                casefolder = RelateCaseFolderToCaseFolders(casefolder, casefolderSerialized.RelationsCode);
                                cfUpdate = true;
                            }
                            //validamos la fecha de alta que se envia por el xml
                            if (!string.IsNullOrEmpty(casefolderSerialized.DateCreated))
                            {
                                DateTime valDate;
                                if (DateTime.TryParse(casefolderSerialized.DateCreated, out valDate))
                                    casefolder.DateCreated = !string.IsNullOrEmpty(casefolderSerialized.DateCreated)
                                                               ? valDate.ToUniversalTime()
                                                               : DateTime.Now.ToUniversalTime();
                                cfUpdate = true;
                            }

                            //--- Cerrar espediente o anular cierre



                            if (!string.IsNullOrEmpty(casefolderSerialized.IsClosed))
                            {
                                if (casefolderSerialized.IsClosed.ToLower() == "true" || casefolderSerialized.IsClosed.ToLower() == "1")
                                {
                                    if (!casefolder.IsClosed)
                                    {
                                        var validationMessage = FolderService.CloseFolderValidation(casefolder);

                                        if (string.IsNullOrEmpty(validationMessage))
                                        {
                                            FolderService.CloseFolder(casefolder);
                                            cfUpdate = true;
                                        }
                                        else
                                        {
                                            WarningMessages.Add(string.Format("No se puede cerrar el expediente {0} debido a: {1}", casefolder.Code, validationMessage));
                                            cfUpdate = false;
                                        }
                                    }
                                    else
                                    {
                                        WarningMessages.Add(string.Format("No se puede cerrar un expediente que esta cerrado."));
                                        cfUpdate = false;
                                    }
                             
                                }
                                else if ((casefolderSerialized.IsClosed.ToLower() == "false" || casefolderSerialized.IsClosed.ToLower() == "0") && updateClosed)
                                {
                                    if (casefolder.IsClosed)
                                    {
                                        FolderService.OpenFolder(casefolder);
                                        cfUpdate = true;
                                    }
                                    else
                                    {
                                        WarningMessages.Add(string.Format("No se puede anular el cierre un expediente si el expediente no se encuentra cerrado"));
                                        cfUpdate = false;
                                    }

                                    if (!string.IsNullOrEmpty(casefolderSerialized.CommentsIsClosed))
                                    {
                                        if (cfUpdate)
                                        {
                                            AuditService.RegisterAccionWithMotive(HttpContext.Current.User, casefolder, EventAction.AvoidClousure, string.Format("Acción: Anular cierre . Motivo: {0}.", casefolderSerialized.CommentsIsClosed));
                                            cfUpdate = true;
                                        }
                                    }
                                    else
                                    {
                                        WarningMessages.Add(string.Format("No se puede anular el cierre un expediente  sin añadir un comentario en la etiqueta CommentsIsClosed."));
                                        cfUpdate = false;
                                    }
                                }

                            }





                             if (cfUpdate) DocumentService.SaveCaseFolder(casefolder, rebuildPermissions);


                            //ejecutar transicion del documento creado
                            
                            var resultTransDirect = ApplyTransitionDirect(casefolder, casefolderSerialized);
                            if (!string.IsNullOrEmpty(resultTransDirect))
                            {
                                WarningMessages.Add(resultTransDirect);
                            }
                            var resultTrans = ApplyTransition(casefolder, casefolderSerialized);
                            if (!string.IsNullOrEmpty(resultTrans))
                            {
                                WarningMessages.Add(resultTrans);
                            }   
                        }
                    }

                    if (totalWarningMessages != WarningMessages.Count)
                    {
                        this.SetMessage("Error = Expediente " + casefolder.Code + ". " + WarningMessages.LastOrDefault());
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

        private string ApplyTransition(CaseFolder caseFolder, XmlCaseFolderSerializer caseFolderSer)
        {
            if (!string.IsNullOrEmpty(caseFolderSer.ApplyTransitions))
            {
                var transiciones = WorkflowService.GetWorkflowTransitions(HttpContext.Current.User, caseFolder, null);
                foreach (var transitionInfo in transiciones)
                {
                    var exprRegular = new Regex(@"^" + caseFolderSer.ApplyTransitions + "$").IsMatch(transitionInfo.TransitionName);
                    if (exprRegular && !transitionInfo.GuardFails)
                    {
                        var contextWf = new WorkflowContextBase(caseFolder.WorkflowState, transitionInfo.TransitionName, HttpContext.Current.User);
                        try
                        {
                            WorkflowResult executeWorkflow = WorkflowService.ExecuteWorkflow(caseFolder, contextWf);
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
        private string ApplyTransitionDirect(CaseFolder caseFolder, XmlCaseFolderSerializer docSer)
        {
            IPrincipal user = new UserPrincipal(userService.GetUser("partner"));
            if (!string.IsNullOrEmpty(docSer.ApplyTransitionsDirect))
            {
                try
                {
                    var result = WorkflowService.ExecuteGoForwardOrBacKToState(caseFolder, docSer.ApplyTransitionsDirect, user);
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

        private CaseFolder GetNewCaseFolderValidated(XmlCaseFolderSerializer casefolderSerialized)
        {
            var casefolder = casefolderSerialized.GetCaseFolder();

            casefolder.EntityType = DocumentService.GetCaseFolderType(casefolderSerialized.CaseFolderType);

            if (casefolder.EntityType == null)
            {
                IsValid = false;
                WarningMessages.Add(string.Format("No existe la serie documental {0}.", casefolderSerialized.CaseFolderType));
            }
            else
            {
                if (casefolder.EntityType.IsLocked)
                {
                    IsValid = false;
                    WarningMessages.Add(
                        string.Format(
                            "La serie documental {0} esta bloqueado.", casefolder.EntityType.Name.SingleString));
                }
            }

            if (HttpContext.Current != null)
            {
                casefolder.Author = HttpContext.Current.User.Identity.Name;
            }


            var trdEntityType = DocumentService.GetCaseFolderType(casefolderSerialized.TrdEntityType);

            if (trdEntityType == null)
            {
                IsValid = false;
                WarningMessages.Add(string.Format("No existe la trdEntityType: {0}.", casefolderSerialized.TrdEntityType));
            }
            else
            {
                if (trdEntityType.IsLocked)
                {
                    IsValid = false;
                    WarningMessages.Add(
                        string.Format(
                            "La trdEntityType {0} esta bloqueado.", trdEntityType.Name.SingleString));
                }
            }

            if (!IsTest)
            {
                if (!string.IsNullOrEmpty(casefolderSerialized.TrdVersion))
                {
                    var versionTrd = TrdVersionService.GetTrdVersion(casefolderSerialized.TrdVersion);
                    if (versionTrd != null)
                    {
                        casefolder.TrdVersionId = Guid.Parse(casefolderSerialized.TrdVersion);
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(casefolderSerialized.TrdVersion))
                {
                    var versionTrd = TrdVersionService.GetTrdVersion(casefolderSerialized.TrdVersion);
                    if (versionTrd == null)
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("No existe una trd con version: {0}.", casefolderSerialized.TrdVersion));
                    }
                }
            }

            CommonOperations(casefolderSerialized, casefolder, true);
            // Parent
            ValidateAndSetParent(casefolderSerialized, casefolder);

            // Si el tipo y la carpeta son válidos, obtenemos el código
            if (IsValid && !IsTest)
            {
                if (ContentService.GetContentByCode(casefolderSerialized.Code) != null || string.IsNullOrEmpty(casefolderSerialized.Code))
                {
                    bool allowedCreateCaseFolder = true;
                    var rootNotCreateCaseFolderEquals = ConfigurationManager.AppSettings["NotCreateCaseFolderEquals"];
                    if (rootNotCreateCaseFolderEquals != null)
                    {
                        if (rootNotCreateCaseFolderEquals == "1" || rootNotCreateCaseFolderEquals.ToLower() == "true")
                        {
                            var caseFolderDuplicate = NotCreateCaseFolderEquals(casefolder);

                            if (caseFolderDuplicate != null)
                            {
                                var resultMessage = "No se puede crear el expediente porque es similar a "+ caseFolderDuplicate.Name;
                                allowedCreateCaseFolder = false;
                                IsValid = false;
                                WarningMessages.Add(string.Format("{0}", resultMessage));
                            }

                        }

                    }
                    if (allowedCreateCaseFolder) casefolder.Code = _documentService.GenerateCaseFolderCode(casefolder.EntityType, casefolder.Parent,!IsTest);
                    
                }
            }

            // State: se asigna automáticamente un estado inicial
            if (IsValid)
            {
                if (string.IsNullOrEmpty(casefolderSerialized.WorkflowState) || casefolderSerialized.WorkflowState.Equals("[ResetWorkflow]"))
                {
                    var initialStates = WorkflowService.GetAllPossibleInitialStates(casefolder);
                    if (initialStates != null && initialStates.Any())
                    {
                        casefolder.WorkflowState = initialStates[0].StateName;
                    }
                }
                else
                {
                    //workflowstate TODO::validar que pueda cambiar de estado, y que el estado sea uno de los permitidos
                    if (!string.IsNullOrEmpty(casefolderSerialized.WorkflowState))
                    {
                        var workflow = WorkflowService.GetWorkflow(casefolder.WorkflowId) ?? casefolder.EntityType.AssociatedWorkflow;
                        if (workflow != null)
                        {
                            var states = WorkflowService.GetAllStates(workflow);
                            var exist = states.Any(x => x.StateName == casefolderSerialized.WorkflowState);
                            if (!exist)
                            {
                                IsValid = false;
                                WarningMessages.Add(string.Format("No existe el estado ({0}) en el workflow ({1}).", casefolderSerialized.WorkflowState, workflow.Name.ToString()));
                            }
                        }
                        else
                        {
                            IsValid = false;
                            WarningMessages.Add("El expediente no tiene workflow.");
                        }
                    }
                }
                casefolder.WorkflowStateDate = DateTime.Now;
                if (!IsTest)
                {
                    var userService = ServiceLocator.Current.GetInstance<IUserService>();
                    try
                    {
                        var context = new WorkflowContextBase()
                        {
                            Content = casefolder,
                            User = new UserPrincipal(userService.GetUser(casefolder.Author)),
                            Comments = new CultureString("es-ES", "Nuevo expediente desde importador")
                        };

                        WorkflowService.OnCreateItemWithWorkflow(casefolder, context);
                    }
                    catch (Exception)
                    {
                        //Código para capturar excepción
                    }
                }
            }

            return casefolder;
        }

        /// <summary>
        /// Validaciones comunes al alta y a la edición
        /// </summary>        
        private void CommonOperations(XmlCaseFolderSerializer casefolderSerialized, CaseFolder casefolder, bool IsNew)
        {
            // Título
            if (string.IsNullOrEmpty(casefolderSerialized.Name))
            {
                if (IsNew)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("Es obligatorio indicar el nombre de la carpeta."));
                }
            }
            else
            {
                if (!IsTest)
                {
                    if (casefolder.Title == null)
                    {
                        casefolder.Title = new CultureString(Thread.CurrentThread.CurrentUICulture.Name, casefolderSerialized.Name);
                    }
                    else
                    {
                        casefolder.Title.AddValue(Thread.CurrentThread.CurrentUICulture.Name, casefolderSerialized.Name);
                    }
                }
            }

            // Idioma
            if (string.IsNullOrEmpty(casefolderSerialized.Language))
            {
                if (IsNew)
                {
                    IsValid = false;
                    WarningMessages.Add("Es obligatorio indicar el idioma de los expedientes");
                }
            }
            else
            {
                if (casefolderSerialized.Language.IsValidCultureName())
                {
                    if (!IsTest)
                    {
                        casefolder.Language = casefolderSerialized.Language;
                    }
                }
                else
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("La cultura {0} no es una cultura reconocida", casefolderSerialized.Language));
                }
            }

            if (!IsTest)
            {
                // Descripción
                casefolder.Description = new CultureString(
                    Thread.CurrentThread.CurrentUICulture.Name, casefolderSerialized.Description);

                casefolder.DateModified = DateTime.Now.ToUniversalTime();

                if (casefolder.MetaTitle == null)
                {
                    casefolder.MetaTitle = new CultureString(
                        Thread.CurrentThread.CurrentUICulture.Name, casefolderSerialized.MetaTitle);
                }
                else
                {
                    casefolder.MetaTitle.AddValue(Thread.CurrentThread.CurrentUICulture.Name, casefolderSerialized.MetaTitle);
                }

                if (casefolder.MetaDescription == null)
                {
                    casefolder.MetaDescription = new CultureString(
                        Thread.CurrentThread.CurrentUICulture.Name, casefolderSerialized.MetaDescription);
                }
                else
                {
                    casefolder.MetaDescription.AddValue(
                        Thread.CurrentThread.CurrentUICulture.Name, casefolderSerialized.MetaDescription);
                }

                if (casefolder.MetaKeyWords == null)
                {
                    casefolder.MetaKeyWords = new List<MetaTagListElement>();
                }
                else
                {
                    // TODO :: actualizar las metakeywords actuales
                }
            }

            // Keywords
            SetFolderKeywords(casefolderSerialized, casefolder);
        }

        /// <summary>
        /// Busca el expediente en la caché, si no está la busca en BD
        /// </summary>
        private CaseFolder GetCaseFolder(string code)
        {
            if (CaseFoldersCache == null)
            {
                CaseFoldersCache = new Dictionary<string, CaseFolder>();
            }

            if (CaseFoldersCache.ContainsKey(code))
            {
                return CaseFoldersCache[code];
            }

            var casefolder = DocumentService.GetCaseFolder(code);

            if (casefolder != null)
            {
                CaseFoldersCache.Add(code, casefolder);
            }

            return casefolder;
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
        private bool GetUpdatedCaseFolderValidated(XmlCaseFolderSerializer casefolderSerialized, CaseFolder casefolder)
        {
            // CaseFolderType
            if (casefolder.EntityType != null && casefolder.EntityType.Code != casefolderSerialized.CaseFolderType)
            {
                var newCaseFolderType = DocumentService.GetCaseFolderType(casefolderSerialized.CaseFolderType);
                if (newCaseFolderType == null)
                {
                    IsValid = false;
                    WarningMessages.Add(string.Format("No existe la serie documental {0}.", casefolderSerialized.CaseFolderType));
                }
                else
                {
                    if (!newCaseFolderType.IsLocked)
                    {
                        if (!IsTest)
                        {
                            var result = DocumentService.ChangeCaseFolderType(casefolder, newCaseFolderType, new CaseFoldersController());
                            if (result.IsSuccess)
                            {
                                if (!string.IsNullOrEmpty(result.Message))
                                {
                                    WarningMessages.Add(result.Message);
                                }
                                else
                                {
                                    WarningMessages.Add(string.Format("Al cambiar la serie documental se pueden perder metadatos si la nueva serie tiene otros esquemas asociados. {0}", casefolderSerialized.CaseFolderType));
                                }
                            }
                            else
                            {
                                IsValid = false;
                                WarningMessages.Add(result.Message);
                            }
                        }
                    }
                    else
                    {
                        IsValid = false;
                        WarningMessages.Add(
                            string.Format(
                                "No se puede asignar a una serie documental bloqueada ({0})", casefolderSerialized.CaseFolderType));
                    }
                }
            }
            else if (casefolder.Folder != null && casefolderSerialized.ParentFolder == null)
            {
                IsValid = false;
                WarningMessages.Add(string.Format("Se debe agregar el padre de la entidad en el importador{0}.", casefolderSerialized.ParentFolder));
            }
            if (!IsTest)
            {
                if (!string.IsNullOrEmpty(casefolderSerialized.TrdVersion))
                {
                    var versionTrd = TrdVersionService.GetTrdVersion(casefolderSerialized.TrdVersion);
                    if (versionTrd != null)
                    {
                        casefolder.TrdVersionId = versionTrd.Id;
                    }
                }

                if (!string.IsNullOrEmpty(casefolderSerialized.TrdEntityType))
                {

                    var trdEntity = CustomFieldService.GetEntityType(casefolderSerialized.TrdEntityType);
                    if (trdEntity != null)
                    {
                        casefolder.TrdEntityType = trdEntity.Id;

                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(casefolderSerialized.TrdVersion))
                {
                    var versionTrd = TrdVersionService.GetTrdVersion(casefolderSerialized.TrdVersion);
                    if (versionTrd == null)
                    {

                        IsValid = false;
                        WarningMessages.Add(string.Format("No existe una trd con version: {0}.", casefolderSerialized.TrdVersion));
                    }
                }
                if (!string.IsNullOrEmpty(casefolderSerialized.TrdEntityType))
                {

                    var trdEntity = CustomFieldService.GetEntityType(casefolderSerialized.TrdEntityType);
                    if (trdEntity == null)
                    {
                        IsValid = false;
                        WarningMessages.Add(string.Format("No se existe trdEntityType con CODE: {0}.", casefolderSerialized.TrdEntityType));

                    }
                }
            }
            CommonOperations(casefolderSerialized, casefolder, false);

            return ValidateAndSetParent(casefolderSerialized, casefolder);
        }

        /// <summary>
        /// Establece las palabras clave si existen en el sistema
        /// </summary>
        private void SetFolderKeywords(XmlCaseFolderSerializer caseFolderSerialized, CaseFolder caseFolder)
        {
            if (!IsTest)
            {
                caseFolder.Keywords.Clear();
            }

            if (string.IsNullOrEmpty(caseFolderSerialized.KeyWords))
            {
                return;
            }

            foreach (var keywordName in caseFolderSerialized.KeyWords.TrimEnd(',').Trim().Split(','))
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
                        caseFolder.Keywords.Add(keyword);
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
        private bool ValidateAndSetParent(XmlCaseFolderSerializer casefolderSerialized, CaseFolder casefolder)
        {
            var rebuildPermissions = false;

            Folder newParentFolder = null;

            if (string.IsNullOrEmpty(casefolderSerialized.ParentFolder))
            {
                var folder = casefolder.EntityType != null ? ((CaseFolderType)casefolder.EntityType).DefaultFolder : this.GetFolder(Folder.InboxCode);
                if (!IsTest)
                    newParentFolder = folder;
            }
            else
            {
                newParentFolder = this.GetFolder(casefolderSerialized.ParentFolder);

                if (newParentFolder != casefolder.Parent)
                {
                    rebuildPermissions = true;
                }

                if (newParentFolder == null)
                {
                    IsValid = false;
                    WarningMessages.Add(
                        string.Format("No existe ninguna carpeta con código {0}.", casefolderSerialized.ParentFolder));
                }
                else
                {
                    if (newParentFolder.Code == casefolderSerialized.Code)
                    {
                        IsValid = false;
                        WarningMessages.Add(
                            string.Format("El código del expediente no puede ser igual al código del padre. Código expediente: {0} - Código del padre: {1}.",
                                casefolder.Code, newParentFolder.Code));
                    }
                    else
                    {
                        //Comprobar si el expediente actual tiene algun hijo igual al nuevo padre
                        var ChildIsEqualToParent = false;
                        HasChildEqualToParent(casefolder, newParentFolder.Code, ref ChildIsEqualToParent);

                        if (ChildIsEqualToParent)
                        {
                            IsValid = false;
                            WarningMessages.Add(
                                string.Format("El código del padre no puede ser igual al de los hijos del expediente actual. Código expediente: {0} - Código del padre: {1}",
                                    casefolder.Code, newParentFolder.Code));
                        }
                    }
                }
            }

            if (casefolder.Parent != null && casefolder.Parent.IsClosed)
            {
                IsValid = false;
                WarningMessages.Add(
                    string.Format("No se puede dar de alta carpetas en la carpeta cerrada {0}.", casefolder.Parent.Name));
            }

            if (IsValid && !IsTest && newParentFolder != null)
            {
                casefolder.Parent = newParentFolder;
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

        private void UpdateWorkflowState(XmlCaseFolderSerializer casefolderSerialized, CaseFolder casefolder)
        {
            //workflowstate TODO::validar que pueda cambiar de estado, y que el estado sea uno de los permitidos
            if (casefolder.EntityType!= null && !string.IsNullOrEmpty(casefolderSerialized.WorkflowState))
            {
                if (casefolderSerialized.WorkflowState.Equals("[ResetWorkflow]"))
                {
                    DocumentService.ResetWorkflowCasefolder(casefolder, casefolder.Id);
                }
                else
                {
                    if (!casefolderSerialized.WorkflowState.Equals(casefolder.WorkflowState))
                    {
                        var workflow = WorkflowService.GetWorkflow(casefolder.WorkflowId) ?? casefolder.EntityType.AssociatedWorkflow;
                        if (workflow != null)
                        {
                            var states = WorkflowService.GetAllStates(workflow);
                            var exist = states.Any(x => x.StateName == casefolderSerialized.WorkflowState);
                            if (exist)
                            {
                                if (!IsTest)
                                {
                                    casefolder.WorkflowState = casefolderSerialized.WorkflowState;
                                    casefolder.WorkflowStateDate = DateTime.Now.ToUniversalTime();
                                    // Guardamos log del cambio del nuevo estado
                                    var workflowLog = new WorkflowLog
                                    {
                                        DateState = DateTime.Now.ToUniversalTime(),
                                        PreviousState = null,
                                        CurrentState = casefolder.WorkflowState,
                                        TargetId = casefolder.Id,
                                        TransitionName = string.Empty,
                                        UserName = HttpContext.Current.User.Identity.Name,
                                        Comments = new CultureString("es-ES", "Estado importado")
                                    };

                                    WorkflowService.SaveWorkflowLog(workflowLog);
                                }
                            }
                            else
                            {
                                IsValid = false;
                                WarningMessages.Add(string.Format("No existe el estado ({0}) en el workflow ({1}).", casefolderSerialized.WorkflowState, workflow.Name.ToString()));
                            }
                        }
                        else
                        {
                            IsValid = false;
                            WarningMessages.Add("El expediente no tiene workflow.");
                        }
                    }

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
        private CaseFolder RelateCaseFolderToCaseFolders(CaseFolder caseFolder, string CaseFolderCodes)
        {
            //validando parametro
            var listCode = new List<string>();

            if (CaseFolderCodes.IsNullOrEmpty()) return caseFolder;//error

            if (CaseFolderCodes.Contains(','))
            {
                listCode.AddRange(CaseFolderCodes.Split(','));
            }
            else
            {
                listCode.Add(CaseFolderCodes);
            }

            var casefolders = new List<CaseFolder>();

            foreach (var code in listCode)
            {
                var casefolder = _documentService.GetCaseFolder(code);
                if (casefolder != null) casefolders.Add(casefolder);
            }

            if (casefolders.Count > 0)
            {
                foreach (var caseFolderRel in casefolders)
                {
                    var unidir = ContentService.FindAllRelationsTypes().FirstOrDefault(x => x.Code == "uniDirRel");
                    // Si la relación caseFolder-caseFolderRel ya existía no la duplico
                    if (ContentService.FindAllContentRelations(caseFolder).Count(x => Equals(x.Target, caseFolderRel)) == 0)
                    {            
                        var relation = new ContentRelation { Target = caseFolderRel, Source = caseFolder, RelationType = unidir };
                        ContentService.SaveContentRelation(relation);
                    }                   
                }
                //Se actualiza el CaseFolder indicando que tiene relaciones
                if (!caseFolder.HasRelations)
                {
                    caseFolder.HasRelations = true;
                }
                return caseFolder;// ok
            }
            else
            {
                return caseFolder;
            }
        }

        public CaseFolder NotCreateCaseFolderEquals(CaseFolder item)
        {
            var CaseFolder = item;
            const bool isNew = true;

            if (CaseFolder != null) // Se verifica si es un expediente
            {
                var seriedocumentalcode = CaseFolder.EntityType.Code; // Se obtiene el código de la serie Documental
                var newcasefoldertitle = CaseFolder.Title.SingleString;
                DateTime todaydate = DateTime.Now; // Se obtiene la fecha del día
                if (isNew)
                {
                    var casesfoldersexists = DocumentService.FindAllCaseFolders().Where(x => x.EntityType.Code == seriedocumentalcode && x.DateCreated > todaydate.AddDays(-30)); // Query que busca la serie Documental con respecto al código expediente además muestra los expedientes de dicha serie Documental durante los últimos 30 días

                    newcasefoldertitle = new string(newcasefoldertitle.Select(x => char.IsLetterOrDigit(x) ? x : ' ').ToArray()); // Convierte los caracteres especiales en espacios
                    string casefoldername = string.Concat(newcasefoldertitle.Where(c => !Char.IsWhiteSpace(c))); // Reduce los espacios de una cadena de texto
                    string newcasefoldername = string.Concat(Regex.Replace(casefoldername, @"(?i)[\p{L}-[ña-z]]+", m => m.Value.Normalize(NormalizationForm.FormD)).Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)); //Deja que los textos solo tengan letras y numero A-Z, 0-9, elimina las tildes 
                    string definitivecasefoldername = (newcasefoldername.ToLower()); // Convierte el texto a letra minuscula

                    foreach (CaseFolder casefolder in casesfoldersexists) // se consulta si el expediente creado es igual al uno existente
                    {

                        var namecasefolder = casefolder.Title.SingleString;
                        var casefoldertitleexistreplace = casefolder.Title.SingleString;
                        casefoldertitleexistreplace = new string(casefoldertitleexistreplace.Select(x => char.IsLetterOrDigit(x) ? x : ' ').ToArray());
                        string casefoldertitleexistreplacenew = string.Concat(casefoldertitleexistreplace.Where(c => !Char.IsWhiteSpace(c)));
                        string newcasefoldertitleexistreplace = string.Concat(Regex.Replace(casefoldertitleexistreplacenew, @"(?i)[\p{L}-[ña-z]]+", m => m.Value.Normalize(NormalizationForm.FormD)).Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark));
                        string definitivecasefoldertitleexistreplace = (newcasefoldertitleexistreplace.ToLower());


                        if (definitivecasefoldername.Equals(definitivecasefoldertitleexistreplace))
                        {
                            return casefolder;
                        }
                    }
                }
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