namespace Adapting.Network.WebServices.Impl
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Security.Authentication;
    using System.ServiceModel;
    using System.ServiceModel.Activation;
    using System.Xml;
    using System.Xml.Serialization;
    using Common.Interfaces;
    using Common.NH;
    using Core.Workflow;
    using Core.Workflow.Actions;
    using Core.Workflow.Guards;
    using Common.XmlRpc;
    using Common.XmlRpc.Tools;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Microsoft.Practices.ServiceLocation;
    using Services;
    using File = System.IO.File;
    using System.Web;
    using Newtonsoft.Json;
    using System.Drawing;
    using System.Drawing.Imaging;

    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class LegacyNetworkApi : ILegacyNetworkApi, IDisposable
    {
        private ICommonWebServices _commonWebServices;
        
        private IAuthorizationService authorizationService;
        private IUserService userService;
        private ICustomFieldService customFieldService;
        private IWorkflowService workflowService;
        private IContentService contentService;
        private IRepositoryService repositoryService;


        private IUserService UserService
        {
            get { return this.userService ?? (this.userService = ServiceLocator.Current.GetInstance<IUserService>()); }
        }

        private ICustomFieldService CustomFieldService
        {
            get { return this.customFieldService ?? (this.customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>()); }
        }

        private IAuthorizationService AuthorizationService
        {
            get { return this.authorizationService ?? (this.authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>()); }
        }

        private IWorkflowService WorkflowService
        {
            get { return this.workflowService ?? (this.workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>()); }
        }

        private IContentService ContentService
        {
            get { return this.contentService ?? (this.contentService = ServiceLocator.Current.GetInstance<IContentService>()); }
        }

        private IRepositoryService RepositoryService
        {
            get { return this.repositoryService ?? (this.repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>()); }
        }

        private IDbSession dbSession;
        public IDbSession DbSession
        {
            get { return dbSession ?? (dbSession = new BurrowDbSession()); }
            set { this.dbSession = value; }
        }

        public void Dispose()
        {
            DbSession.CloseDbSession();
        }

        private ICommonWebServices CommonWebServices
        {
            get {
                return this._commonWebServices ??
                       (this._commonWebServices = ServiceLocator.Current.GetInstance<ICommonWebServices>());
            }
        }

        public XmlRpcResult<string> IdentServidor()
        {
            return CommonApi.IdentServidor();
        }

        public XmlRpcResult<string> GetServerInfo()
        {
            return CommonApi.GetServerInfo();
        }

        public XmlRpcResult<string> IniciaSesion(string usuario, string clave, string acceso, bool rememberMe)
        {
            return CommonWebServices.IniciaSesion(usuario, clave, acceso, rememberMe);
        }

        public XmlRpcResult<int> IsValidSession(string token)
        {
            return CommonWebServices.IsValidSession(token);
        }

        public XmlRpcResult<string> AutoLogIn(string token, string userToLogIn)
        {
            return CommonWebServices.AutoLogIn(token, userToLogIn);
        }

        public XmlRpcResult<string> ChangeSessionMode(string token, string access)
        {
            return CommonWebServices.ChangeSessionMode(token, access);
        }

        public XmlRpcResult<string> StartSesionByMail(string adminUsername, string adminPassword, string acceso, string email)
        {
            return CommonWebServices.StartSesionByMail(adminUsername, adminPassword, acceso, email);
        }

        public XmlRpcResult<int> UpdateField(string token, string fieldCode, string value)
        {
            return CommonWebServices.UpdateField(token, fieldCode, value);
        }

        public XmlRpcResult<int> CierraSesion(string token)
        {
            return CommonWebServices.CierraSesion(token);
        }

        public XmlRpcResult<int> SendMail(string token, string recipient, string subject, string body)
        {
            return CommonWebServices.SendMail(token, recipient, subject, body);
        }

        public XmlRpcResult<string> GetUserLanguage(string token)
        {
            return CommonWebServices.GetUserLanguage(token);
        }

        public XmlRpcResult<string> GetConfigurationValue(string token, string section, string key)
        {
            return CommonWebServices.GetConfigurationValue(token, section, key);
        }

        public XmlRpcResult<string> FindAllUsers(string token)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidSession).ToString(), ApiCommonErrors.InvalidSession);
            }

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "User_View" }))
                {
                    return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar usuarios"));
                }


                var list = UserSerializerList.BuildFromUserList(this.UserService.GetUsers(false));

                return new XmlRpcResult<string>
                {
                    exitvalue = CommonApi.Serialize(list),
                    errormsg = string.Empty
                };
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        public XmlRpcResult<string> FindAllOrganizations(string token)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidSession).ToString(), ApiCommonErrors.InvalidSession);
            }

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Organization_View" }))
                {
                    return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar organizaciones"));
                }


                var list = OrganizationSerializerList.BuildFromOrganizationList(this.UserService.FindAllOrganizations().ToList());

                return new XmlRpcResult<string>
                {
                    exitvalue = CommonApi.Serialize(list),
                    errormsg = string.Empty
                };
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        public XmlRpcResult<string> FindAllRoles(string token)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidSession).ToString(), ApiCommonErrors.InvalidSession);
            }

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Role_View" }))
                {
                    return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar roles"));
                }


                var list = RoleSerializerList.BuildFromRoleList(this.UserService.FindAllRoles());

                return new XmlRpcResult<string>
                {
                    exitvalue = CommonApi.Serialize(list),
                    errormsg = string.Empty
                };
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        public XmlRpcResult<string> FindAllMetadata(string token)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidSession).ToString(), ApiCommonErrors.InvalidSession);
            }

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Metadata_View" }))
                {
                    return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar roles"));
                }

                var list = FieldSerializerList.BuildFromFieldList(this.CustomFieldService.FindAllFields().OrderBy(x => x.Schema.Entity).ThenBy(x => x.Schema.Position).ThenBy(x => x.Position));

                return new XmlRpcResult<string>
                {
                    exitvalue = CommonApi.Serialize(list),
                    errormsg = string.Empty
                };
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        public XmlRpcResult<string> FindAllWorkflowActions(string token)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidSession).ToString(), ApiCommonErrors.InvalidSession);
            }

            try
            {
                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Workflow_View" }))
                {
                    return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar roles"));
                }

                var workflowActions = ServiceLocator.Current.GetAllInstances<IWorkflowAction>();

                var list = WorkflowActionSerializerList.BuildFromWorkflowActionList(workflowActions);           

                return new XmlRpcResult<string>
                {
                    exitvalue = CommonApi.Serialize(list),
                    errormsg = string.Empty
                };
            }
            catch(Exception ex)
            {
                return new XmlRpcResult<string>
                           {
                               exitvalue = "-1",
                               errormsg = ex.Message
                           };
            }
        }

        public XmlRpcResult<string> FindAllWorkflowGuards(string token)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidSession).ToString(), ApiCommonErrors.InvalidSession);
            }

            try
            {
                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Workflow_View" }))
                {
                    return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar roles"));
                }

                var workflowActions = ServiceLocator.Current.GetAllInstances<IWorkflowGuard>();

                var list = WorkflowGuardSerializerList.BuildFromWorkflowGuardList(workflowActions);

                return new XmlRpcResult<string>
                {
                    exitvalue = CommonApi.Serialize(list),
                    errormsg = string.Empty
                };
            }
            catch (Exception ex)
            {
                return new XmlRpcResult<string>
                {
                    exitvalue = "-1",
                    errormsg = ex.Message
                };
            }
        }

        public XmlRpcResult<int> IsValidWorkflow(string token, string xml)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return CommonApi.XmlRpcResult((int)ErrorCodes.InvalidSession, ApiCommonErrors.InvalidSession);
            }

            var tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".xml");

            using (var tempXml = new StreamWriter(tempPath))
            {
                tempXml.Write(xml);
            }

            var resultValidation = WorkflowService.ValidateXml(tempPath);
            
            // Borramos el fichero temporal
            try
            {
                File.Delete(tempPath);
            }
            catch(IOException)
            {
                //Código para capturar excepción de tipo IOException
            }

            return new XmlRpcResult<int>
            {
                exitvalue = resultValidation.IsSuccess ? 0 : -1,
                errormsg = resultValidation.Message
            };
        }

        public XmlRpcResult<int> IsValidGuard(string token, string xmlGuard)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return CommonApi.XmlRpcResult((int)ErrorCodes.InvalidSession, ApiCommonErrors.InvalidSession);
            }

            var tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".xml");

            using (var tempXml = new StreamWriter(tempPath))
            {
                tempXml.Write(xmlGuard);
            }

            var resultValidation = new WorkflowResult();

            using (var stream = new FileStream(tempPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                var serializer = new XmlSerializer(typeof(WorkflowGuard));
                var reader = XmlReader.Create(stream);

                try
                {
                    var workflowGuard = serializer.Deserialize(reader) as WorkflowGuard;

                    if (workflowGuard != null)
                    {
                        var guard = ServiceLocator.Current.GetInstance<IWorkflowGuard>(workflowGuard.Name + "Guard");

                        var validateMethod = guard.GetType().GetMethod("Validate");

                        var parameter = new object[] { workflowGuard };

                        resultValidation = validateMethod.Invoke(guard, parameter) as WorkflowResult;
                    }
                }
                catch (InvalidOperationException ex)
                {                    
                    if (resultValidation != null)
                    {
                        resultValidation.IsSuccess = false;
                        resultValidation.IsExceptionThrown = true;
                        resultValidation.Exception = ex;
                        resultValidation.Message = ex.Message;
                    }
                }
            }

            // Borramos el fichero temporal
            try
            {
                File.Delete(tempPath);
            }
            catch (IOException)
            {
                //Código para capturar excepción de tipo IOException
            }

            return new XmlRpcResult<int>
            {
                exitvalue = resultValidation != null && resultValidation.IsSuccess ? 0 : -1,
                errormsg = resultValidation != null ? resultValidation.Message : string.Empty
            };
        }

        public XmlRpcResult<int> IsValidAction(string token, string xmlAction)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return CommonApi.XmlRpcResult((int)ErrorCodes.InvalidSession, ApiCommonErrors.InvalidSession);
            }

            var tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".xml");

            using (var tempXml = new StreamWriter(tempPath))
            {
                tempXml.Write(xmlAction);
            }

            var resultValidation = new WorkflowResult();

            using (var stream = new FileStream(tempPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                var serializer = new XmlSerializer(typeof(WorkflowAction));
                var reader = XmlReader.Create(stream);

                try
                {
                    var workflowAction = serializer.Deserialize(reader) as WorkflowAction;

                    if (workflowAction != null)
                    {
                        var guard = ServiceLocator.Current.GetInstance<IWorkflowAction>(workflowAction.Name + "Action");

                        var validateMethod = guard.GetType().GetMethod("Validate");

                        var parameter = new object[] { workflowAction };

                        resultValidation = validateMethod.Invoke(guard, parameter) as WorkflowResult;
                    }
                }
                catch (InvalidOperationException ex)
                {
                    if (resultValidation != null)
                    {
                        resultValidation.IsSuccess = false;
                        resultValidation.IsExceptionThrown = true;
                        resultValidation.Exception = ex;
                        resultValidation.Message = ex.Message;
                    }
                }
            }

            // Borramos el fichero temporal
            try
            {
                File.Delete(tempPath);
            }
            catch (IOException)
            {
                //Código para capturar excepción de tipo IOException
            }

            var exitValue = resultValidation != null && resultValidation.IsSuccess ? 0 : -1;
            var resultMessage = resultValidation != null ? resultValidation.Message : string.Empty;

            return CommonApi.XmlRpcResult(exitValue, resultMessage);
        }

        public XmlRpcResult<string> GetWorkflow(string token, string code)
        {
            return CommonApi.XmlRpcResult("-1", "Método no implementado");
        }

        public XmlRpcResult<string> GetWorkflowFile(string token, string code)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidSession).ToString(), ApiCommonErrors.InvalidSession);
            }

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Workflow_View" }))
                {
                    return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar roles"));
                }

                var workflow = WorkflowService.GetWorkflow(code);

                if (workflow == null)
                {
                    return CommonApi.XmlRpcResult(((int)ErrorCodes.WorkflowNotFound).ToString(), string.Format(ApiCommonErrors.WorkflowNotFound, code));
                }

                if (workflow.WorkflowFile == null || !RepositoryService.ExistFile(NetworkModule.WorkflowRepository, workflow.WorkflowFile.Id))
                {
                    return CommonApi.XmlRpcResult(((int)ErrorCodes.WorkflowFileNotFound).ToString(), string.Format(ApiCommonErrors.WorkflowFileNotFound, code));
                }

                var workflowRepository = RepositoryService.GetRepository(NetworkModule.WorkflowRepository);

                var xmlPath = Path.Combine(workflowRepository.RootPath, workflow.WorkflowFile.Path);                               

                return CommonApi.XmlRpcResult(File.ReadAllText(xmlPath));
            }
            catch (Exception ex)
            {
                return CommonApi.XmlRpcResult(CommonApi.DefaultErrorCode, ex.Message);
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        public XmlRpcResult<int> DeleteWorkflow(string token, string code)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return CommonApi.XmlRpcResult((int)ErrorCodes.InvalidSession, ApiCommonErrors.InvalidSession);
            }

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] {"Workflow_View"}))
                {
                    return CommonApi.XmlRpcResult((int)ErrorCodes.InvalidPermissions, string.Format(ApiCommonErrors.InvalidPermissions, "consultar roles"));
                }

                var workflow = WorkflowService.GetWorkflow(code);
                
                if (workflow == null)
                {
                    return CommonApi.XmlRpcResult((int)ErrorCodes.WorkflowNotFound, string.Format(ApiCommonErrors.WorkflowNotFound, code));
                }                

                if (workflow.IsProtected)
                {
                    return CommonApi.XmlRpcResult((int)ErrorCodes.WorkflowProtected, ApiCommonErrors.WorkflowProtected);
                }
                
                if (workflow.WorkflowFile != null)
                {
                    var fileId = workflow.WorkflowFile.Id;
                  
                    ContentService.DeleteFile(fileId);
                }

                if (WorkflowService.DeleteWorkflow(code))
                {
                    return CommonApi.XmlRpcResult(0, string.Empty);
                }

                return CommonApi.XmlRpcResult(CommonApi.DefaultIntErrorCode, "No se ha podido borrar el workflow");                
            }                             
            catch (Exception ex)
            {
                return CommonApi.XmlRpcResult(CommonApi.DefaultIntErrorCode, ex.Message);
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        public XmlRpcResult<string> FindAllWorkflows(string token)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidSession).ToString(), ApiCommonErrors.InvalidSession);
            }

            try
            {
                DbSession.OpenDbSession();

                var list = WorkflowSerializerList.BuildFromWorkflowList(this.WorkflowService.FindAllWorkflows().Where( x => x.IsAvailable).ToList());

                return new XmlRpcResult<string>
                {
                    exitvalue = CommonApi.Serialize(list),
                    errormsg = string.Empty
                };
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        /// <summary>
        /// Da de alta o actualiza un workflow.
        /// Creará un nuevo workflow cuando se haya abierto la sesión con la función IniciaSesion() y el valor “{Create}” en el parámetro de acceso. 
        /// Si se ha abierto la sesión con el valor de un código de worklfow, esta función modificará dicho workflow.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="name">Nombre del workflow</param>
        /// <param name="code">Código del workflow</param>                
        /// <param name="isAvailable"> Indica si el workflow esta disponible o no para enlazarlo a un tipo</param>
        /// <param name="isFrozen">Indica si un workflow esta congelado (los elementos de un workflow congelado no se pueden cambiar de estado)</param>
        /// <param name="isProtected"> Indica si el workflow esta protegido(no podra ser borrada o editada, tan solo por roles especiales)</param>
        /// <param name="xmlOrBpmn">xml del flujo</param>
        /// <param name="fileName">Nombre del documento(debe incluir extención)</param>
        /// <param name="mimeType">Tipo de documento</param>
        /// <param name="entityName"> Indica si el workflow esta disponible o no para enlazarlo a un tipo</param>
        /// <param name="isDmn"> Indica si el workflow es DMN</param>
        /// <returns></returns>
        public XmlRpcResult<string> SaveOrUpdateWorkflowFile(string token, string name, string code, 
            bool isAvailable, bool isFrozen, bool isProtected,
            string xmlOrBpmn, string fileName, string mimeType, string entityName, bool isDmn= false)
        {
            var xmlResult = new XmlRpcResult<string>();
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidSession).ToString(), ApiCommonErrors.InvalidSession);
            }

            try
            {
                DbSession.OpenDbSession();

                var workflowRepository = RepositoryService.GetRepository(NetworkModule.WorkflowRepository);

                var bpmnPath = "";

                Image bpmnImage = null;

                var tempXmlPath = "";

                var oldWorkflow = WorkflowService.GetWorkflow(code);

                if (string.IsNullOrEmpty(xmlOrBpmn) && oldWorkflow == null)
                {
                    xmlResult.errormsg = "El parametro xmlBpmn esta vacio";
                    return xmlResult;
                }

                Workflow workflow = null;

                workflow = new Workflow
                {
                    Name = new Common.Culture.CultureString("es-ES", name),
                    IsAvailable = isAvailable,
                    IsFrozen = isFrozen,
                    IsProtected = isProtected,
                    Code = code,
                    EntityName = entityName
                };


                if (!string.IsNullOrEmpty(xmlOrBpmn))
                {
                    var byteArray = System.Text.Encoding.UTF8.GetBytes(xmlOrBpmn);

                    workflow.WorkflowFile = new Core.Contents.File
                    {
                        Code = "workflow_" + DateTime.Now.Ticks +(isDmn ? "_DMN" : ""),
                        Size = byteArray.Length,
                        MimeType = mimeType,
                        Name = Path.GetFileName(fileName),
                        Path = Guid.NewGuid() + "_" + Path.GetFileName(fileName)
                    };
                }

                // Validate
                if (workflow.WorkflowFile != null && Path.GetExtension(workflow.WorkflowFile.Path) != ".xml")
                {
                    if (Path.GetExtension(workflow.WorkflowFile.Path) == ".bpmn")
                    {
                        bpmnPath = WorkflowService.BpmnToXml(xmlOrBpmn, fileName, out bpmnImage, workflow);
                    }
                    else if (Path.GetExtension(workflow.WorkflowFile.Path) != ".dmn")
                    {
                        workflow.WorkflowFile = null;
                    }
                }

                if (string.IsNullOrEmpty(workflow.Code) && workflow.WorkflowFile == null)
                {
                    xmlResult.errormsg = "El campo code no puede ir vacio";
                    return xmlResult;
                }
                else
                {
                    // Siempre validamos el xml antes de guardarlo
                    tempXmlPath = Path.GetTempFileName() +  (isDmn ? ".dmn" : ".xml");

                    if (!string.IsNullOrEmpty(xmlOrBpmn) || !string.IsNullOrWhiteSpace(bpmnPath))
                    {
                        if (!string.IsNullOrWhiteSpace(bpmnPath))
                        {
                            // Obtenemos datos del fichero xml nuevo
                            tempXmlPath = bpmnPath;
                        }
                        else
                        {
                            var buffer = System.Text.Encoding.UTF8.GetBytes(xmlOrBpmn);

                            File.WriteAllBytes(tempXmlPath, buffer);
                        }
                    }
                    else
                    {
                        var stream = workflowRepository.GetContent(oldWorkflow.WorkflowFile.Path);
                        var reader = new StreamReader(stream);
                        var content = reader.ReadToEnd();
                        var buffer = System.Text.Encoding.UTF8.GetBytes(content);

                        File.WriteAllBytes(tempXmlPath, buffer);
                    }

                    if (!isDmn)
                    {
                        var xmlValidation = WorkflowService.ValidateXml(tempXmlPath);

                        if (!xmlValidation.IsSuccess)
                        {
                            xmlResult.errormsg = xmlValidation.Message;
                            return xmlResult;
                        }
                    }

                    if (oldWorkflow != null)
                    {
                        var workflowFile = workflow.WorkflowFile;

                        workflow = oldWorkflow;

                        workflow.Name = new Common.Culture.CultureString("es-ES", name);
                        workflow.IsAvailable = isAvailable;
                        workflow.IsFrozen = isFrozen;
                        workflow.IsProtected = isProtected;
                        workflow.Code = code;
                        workflow.EntityName = entityName;
                        workflow.WorkflowFile = string.IsNullOrEmpty(xmlOrBpmn) ? oldWorkflow.WorkflowFile : workflowFile;
                    }
                }

                // Controller workflowController
                if (!string.IsNullOrEmpty(xmlOrBpmn))
                {
                    // Obtenemos el fichero temporal que se creó para la validación. No utilizamos el PostedFile xq al abrirlo para validarlo ahora no se almacena correctamente
                    var stream = new FileStream(tempXmlPath, FileMode.Open);

                    workflowRepository.SaveContent(stream, workflow.WorkflowFile);

                    Core.Contents.File fileBpmn = null;
                    var pathBpmn = Path.ChangeExtension(tempXmlPath, "bpmn");
                    if (!string.IsNullOrEmpty(pathBpmn) && System.IO.File.Exists(pathBpmn))
                    {
                        using (var bpmnStream = new FileStream(pathBpmn, FileMode.Open))
                        {
                            fileBpmn = new Core.Contents.File
                            {
                                Code = workflow.WorkflowFile.Code + "_BPMN",
                                Size = bpmnStream.Length,
                                MimeType = "text/xml",
                                Name = Path.ChangeExtension(workflow.WorkflowFile.Name, "bpmn"),
                                Path = Path.ChangeExtension(workflow.WorkflowFile.Path, "bpmn")
                            };
                            workflowRepository.SaveContent(bpmnStream, fileBpmn);
                        }
                    }

                    if (workflow.WorkflowFile != null)
                    {
                        if (isDmn)
                        {
                            workflow.WorkflowFile.Code = workflow.WorkflowFile.Code + "_DMN";
                        }

                        ContentService.SaveFile(workflow.WorkflowFile);
                        if (fileBpmn != null)
                        {
                            ContentService.SaveFile(fileBpmn);
                        }
                    }
                }

             
                WorkflowService.SaveWorkflow(workflow);

                if (bpmnImage != null)
                {
                    var workFlowController = new Controllers.WorkflowController();
                    workFlowController.CreateImage(workflow, bpmnImage);
                }
                else
                {
                    WorkflowService.SaveImage(workflow, null, Workflow.ImageSuffix);
                }

                // Borramos si existe el fichero temporal creado para la validación
                if (System.IO.File.Exists(tempXmlPath))
                {
                    try
                    {
                        System.IO.File.Delete(tempXmlPath);
                    }
                    catch (IOException)
                    {
                        //Código para capturar excepción de tipo IOException
                    }
                }

                xmlResult.exitvalue = "true";
            }
            finally
            {
                DbSession.CloseDbSession();
            }

            return xmlResult;
        }

        public XmlRpcResult<string> SaveOrUpdateWorkflow(string token, string name, string code, bool isAvailable, bool isFrozen, byte[] xml)
        {
            return CommonApi.XmlRpcResult("-1", "Método no implementado");
        }

        public XmlRpcResult<string> SaveOrUpdateOrganization(string token, string name, string code, string description, bool isEnabled, string parentOrganization, string organizationType, string usersToAdd, string usersToRemove)
        {
            var result = new XmlRpcResult<string>();

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "Organization_Edit" }))
                {
                    return ErrorMessage(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "modificar organizaciones"));
                }

                Organization organization;

                //*** ALTA Organización ***//)
                if (ClientCache.Instance.GetSessionLevel(token) == ClientCache.AccessLevel.Create)
                {
                    if (string.IsNullOrEmpty(name))
                    {
                        return ErrorMessage(((int)ErrorCodes.MissingName).ToString(), ApiCommonErrors.MissingName);
                    }

                    var orgType = this.UserService.GetOrganizationType(!string.IsNullOrEmpty(organizationType) ? organizationType : OrganizationType.RootCode);

                    if (orgType == null)
                    {
                        return ErrorMessage(((int)ErrorCodes.MissingOrganizationType).ToString(), ApiCommonErrors.MissingOrganizationType);
                    }

                    Organization parent;
                    if (!string.IsNullOrEmpty(parentOrganization))
                    {
                        parent = this.UserService.GetOrganization(parentOrganization);

                        if (parent == null)
                        {
                            return ErrorMessage(((int)ErrorCodes.MissingOrganization).ToString(), string.Format(ApiCommonErrors.MissingOrganization, parentOrganization));
                        }                        
                    }
                    else
                    {
                        parent = UserService.GetOrganization(Organization.RootCode);
                    }

                    if (!string.IsNullOrEmpty(code))
                    {
                        if (UserService.GetOrganization(code) != null)
                        {
                            return ErrorMessage(((int)ErrorCodes.DuplicateCode).ToString(), string.Format(ApiCommonErrors.DuplicateCode, code));
                        }
                    }
                    else
                    {
                        code = UserService.GenerateOrganizationCode(orgType);
                    }

                    organization = new Organization
                                       {
                                           Name = name,
                                           Code = code,
                                           Description = description,
                                           Parent = parent,
                                           OrganizationType = orgType,
                                           Enabled = isEnabled,
                                           Users = new List<User>(),
                                           OrganizationGroups = new List<OrganizationGroup>(),
                                           Content = new OrganizationContent{ Code = code + "_content"},
                                           Roles = new List<Role>(),
                                           //Children = new List<Organization>()
                                       };

                    AddOrRemoveUsersFromOrganization(organization, usersToAdd, usersToRemove);

                    // Comprobamos si habían metadatos para actualizar
                    GetMetadata(token, organization.Content);

                    //Actualizamos jerarquía de organizaciones
                    if (organization.Parent != null)
                    {
                        organization.Parent.AddChildren(organization);
                    }

                    organization = this.UserService.SaveOrganization(organization);

                    if (organization != null)
                    {
                        code = organization.Code;
                    }
                }

                //** MODIFICACIÓN DE ORGANIZACIÓN **//
                if (ClientCache.Instance.GetSessionLevel(token) == ClientCache.AccessLevel.Update)
                {
                    code = ClientCache.Instance.GetSessionEntityCode(token);

                    organization = this.UserService.GetOrganization(code);

                    if (organization == null)
                    {
                        return ErrorMessage(((int)ErrorCodes.MissingOrganization).ToString(), string.Format(ApiCommonErrors.MissingOrganization, organization));
                    }

                    if (!string.IsNullOrEmpty(name))
                    {
                        organization.Name = name;                        
                    }

                    if (!string.IsNullOrEmpty(description))
                    {
                        organization.Description = description;
                    }

                    // parentCode                   
                    if (!string.IsNullOrEmpty(parentOrganization))
                    {
                        var parentOrg = this.UserService.GetOrganization(parentOrganization);

                        if (parentOrg == null)
                        {
                            return ErrorMessage(((int)ErrorCodes.MissingOrganization).ToString(), string.Format(ApiCommonErrors.MissingOrganization, parentOrganization));
                        }

                        if (organization.Code == parentOrg.Code)
                        {
                            // Protección contra bucles infinitos
                            return ErrorMessage(((int)ErrorCodes.InvalidParentOrganization).ToString(), string.Format(ApiCommonErrors.InvalidParentOrganization, parentOrganization));
                        }

                        organization.Parent = parentOrg;
                    }

                    organization.Enabled = isEnabled;

                    AddOrRemoveUsersFromOrganization(organization, usersToAdd, usersToRemove);

                    // Comprobamos si habían metadatos para actualizar
                    GetMetadata(token, organization.Content);

                    organization = this.UserService.SaveOrganization(organization);

                    if (organization != null)
                    {
                        code = organization.Code;
                    }
                }                

                result.exitvalue = code;
                result.errormsg = string.Empty;

                return result;
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        private void AddOrRemoveUsersFromOrganization(Organization organization, string usersToAdd, string usersToRemove)
        {
            if (!string.IsNullOrEmpty(usersToAdd))
            {
                var userCodes = usersToAdd.Split(',');
                foreach (var userCode in userCodes)
                {
                    var user = UserService.GetUser(userCode);
                    if (user != null && !user.Organizations.Contains(organization))
                    {
                        user.Organizations.Add(organization);
                        UserService.UpdateUser(user);
                    }
                }
            }

            if (!string.IsNullOrEmpty(usersToRemove))
            {
                var userRemoveCodes = usersToRemove.Split(',');
                foreach (var userRemoveCode in userRemoveCodes)
                {
                    var user = UserService.GetUser(userRemoveCode);
                    if (user != null && user.Organizations.Contains(organization))
                    {
                        user.Organizations.Remove(organization);
                        UserService.UpdateUser(user);
                    }
                }
            }
        }

        /// <summary>
        /// Añade al contenido metadatos que se actualizarán al guardarlo
        /// </summary>
        /// <param name="token"></param>
        /// <param name="content"></param>
        internal void GetMetadata(string token, StaticContent content)
        {
            var fieldValues = ClientCache.Instance.GetFieldValues(token);

            if (fieldValues != null)
            {
                foreach (var cacheFieldValue in fieldValues)
                {
                    var field = CustomFieldService.GetField(cacheFieldValue.Key);

                    if (field != null)
                    {
                        content.SetFieldValue(field, cacheFieldValue.Value);                        
                    }
                }
            }
        }
        /// <summary>
        /// Actualizar etiquetas del Workflow.
        /// Se quiere actualizar las etiquetas del Workflow. Se valida el token y se actualizan las etiquetas que tiene comentarios, las nuevas estiquetas serán añadidas el final. 
        /// Se devolverá Json con las etiquetas actualizadas.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="comment">Comentario que se desea añadir en la etiqueta.</param>
        /// <param name="dataJSON">Objecto json con las nuevas etiquetas a actualizar.  Ej: [{code:"ToStarted",value:"Para iniciar"},{...},...]</param> 
        /// <param name="replace">Condición que permite o no reemplazar la etiquetas existentes.</param>
        /// <returns></returns>
        public XmlRpcResult<string> UpdateWorkflowResource(string token, string comment, string dataJSON, string replace)
        {
            return UpdateResource(token, "Workflow", comment, dataJSON, replace, "true");
        }

        /// <summary>
        /// Actualizar etiquetas.
        /// Se quiere actualizar la etiquetas desde quien consulte. Se valida el token y se actualizan las etiquetas ya existentes, las nuevas estiquetas serán añadidas el final. 
        /// Se devolverá Json con las etiquetas actualizadas.
        /// </summary>
        /// <param name="token">Un token válido para la sesión autenticada.</param>
        /// <param name="nameResource">Nombre del recurso a actualizar.</param>
        /// <param name="comment">Comentario que se desea añadir en la etiqueta.</param>
        /// <param name="dataJSON">Objecto json con las nuevas etiquetas a actualizar. Ej: [{code:"ToStarted",value:"Para iniciar"},{...},...]</param> 
        /// <param name="replace">Condición que permite o no reemplazar la etiquetas existentes.</param>
        /// <param name="replaceOnlyComment">Condición que permite reemplazar solo las etiquetas que tengan comentarios.</param> 
        /// <returns></returns>
        public XmlRpcResult<string> UpdateResource(string token, string nameResource, string comment, string dataJSON, string replace, string replaceOnlyComment)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException)
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidSession).ToString(), ApiCommonErrors.InvalidSession);
            }

            try
            {
                DbSession.OpenDbSession();
                //Solo está provado con nameResource = "Workflow".
                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { nameResource + "_Edit" }))
                {
                    return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar " + nameResource));
                }

                var objXml = GetGlobalResource(nameResource);

                if (objXml == null){ return CommonApi.XmlRpcResult("-1", nameResource + " Resources not found."); }
                objXml.XmlResolver = null;
                dynamic resources = JsonConvert.DeserializeObject(dataJSON);
                List<string> added = new List<string>();
                List<string> modified = new List<string>();
                List<string> noModified = new List<string>();
                foreach (var obj in resources)
                {
                    var code = obj.code.ToString();
                    var resourceComment = obj.comment.ToString();
                    XmlNode select = objXml.DocumentElement.SelectSingleNode("descendant::data[@name='"+code+"']");
                    if(select != null)
                    {
                        if(replace.ToLower() == "true")
                        {
                            if(replaceOnlyComment.ToLower() == "true")
                            {
                                if (select.SelectSingleNode("descendant::comment") != null)
                                {
                                    select.SelectSingleNode("descendant::value").InnerText = obj.value.ToString();
                                    select.SelectSingleNode("descendant::comment").InnerText = (!string.IsNullOrEmpty(comment) ? comment + " " : "") + (!string.IsNullOrEmpty(resourceComment) ? resourceComment + " " : "") + "date:" + DateTime.Now.ToUniversalTime().ToString();
                                }
                                else
                                {
                                    noModified.Add(code);
                                    continue;
                                }
                            }
                            else
                            {
                                if(select.SelectSingleNode("descendant::comment") == null)
                                {
                                    XmlElement newComment = objXml.CreateElement("comment");
                                    newComment.InnerText = (!string.IsNullOrEmpty(comment) ? comment + " " : "") + (!string.IsNullOrEmpty(resourceComment) ? resourceComment + " " : "") + "date:" + DateTime.Now.ToUniversalTime().ToString();
                                    select.AppendChild(newComment);
                                }
                                else
                                {
                                    select.SelectSingleNode("descendant::comment").InnerText = (!string.IsNullOrEmpty(comment) ? comment + " " : "") + (!string.IsNullOrEmpty(resourceComment) ? resourceComment + " " : "") + "date:" + DateTime.Now.ToUniversalTime().ToString();
                                }
                                select.SelectSingleNode("descendant::value").InnerText = obj.value.ToString();
                            }
                            modified.Add(code);
                            continue;
                        }
                        noModified.Add(code);
                    }
                    else
                    {                        
                        XmlElement data = objXml.CreateElement("data");
                        data.SetAttribute("name", code);
                        data.SetAttribute("xml:space", "preserve");
                        XmlElement value = objXml.CreateElement("value");
                        value.InnerText = obj.value.ToString();
                        XmlElement tcomment = objXml.CreateElement("comment");
                        tcomment.InnerText = (!string.IsNullOrEmpty(comment) ? comment + " " : "") + (!string.IsNullOrEmpty(resourceComment) ? resourceComment + " " : "") + "date:" + DateTime.Now.ToUniversalTime().ToString();
                        data.AppendChild(value);
                        data.AppendChild(tcomment);
                        objXml.DocumentElement.AppendChild(data);
                        added.Add(code);
                    }
                };

                var serverUrl = HttpContext.Current.Request.PhysicalApplicationPath;
                var path = Path.Combine(serverUrl + "/App_GlobalResources/" + nameResource + ".resx");
                objXml.Save(path);

                return new XmlRpcResult<string>
                {
                    exitvalue = "{\"added\" : " + JsonConvert.SerializeObject(added)+ ", \"modified\" : " + JsonConvert.SerializeObject(modified) + ", \"noModified\" : " + JsonConvert.SerializeObject(noModified) + "}",
                    errormsg = string.Empty
                };
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        internal XmlDocument GetGlobalResource(string name)
        {
            var serverUrl = HttpContext.Current.Request.PhysicalApplicationPath;
            var path = Path.Combine(serverUrl + "/App_GlobalResources/"+name+".resx");
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.XmlResolver = null;

            try
            {
                xmlDoc.Load(path);
                return xmlDoc;
            }
            catch (Exception)
            {
                return null;
            }            

        }

        private static XmlRpcResult<T> ErrorMessage<T>(T exitValue, string message)
        {
            return CommonApi.XmlRpcResult(exitValue, message);
        }
    }
}
