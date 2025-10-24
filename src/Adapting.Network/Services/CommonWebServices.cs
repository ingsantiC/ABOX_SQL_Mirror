namespace Adapting.Network
{
    using System;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Security.Authentication;
    using System.Text;
    using Common.Interfaces;
    using Common.Licensing;
    using Common.Messaging;
    using Common.NH;
    using Common.Providers;
    using Common.Validation;
    using Common.XmlRpc;
    using Common.XmlRpc.Tools;
    using Core.Application;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.Settings;
    using Domain.Messaging;
    using Microsoft.Practices.ServiceLocation;
    using Services;

    /// <summary>
    /// Contienen funciones genéricas llamadas desde webservices en distintos proyectos de abox
    /// </summary>
    public class CommonWebServices : ICommonWebServices
    {        
        private IContentService contentService;        
        private IUserService userService;
        private ICustomFieldService customFieldService;
        private IMessagingService messagingService;
        private IConfigurationService configurationService;
        private IAuthorizationService authorizationService;
        private IAuthenticationService authenticationService;

        private IDbSession dbSession;
        public IDbSession DbSession
        {
            get { return dbSession ?? (dbSession = new BurrowDbSession()); }
            set { this.dbSession = value; }
        }

        private IUserService UserService
        {
            get { return this.userService ?? (this.userService = ServiceLocator.Current.GetInstance<IUserService>()); }
        }

        private IMessagingService MessagingService
        {
            get {
                return this.messagingService ??
                       (this.messagingService = ServiceLocator.Current.GetInstance<IMessagingService>());
            }
        }

        private IConfigurationService ConfigurationService
        {
            get {
                return this.configurationService ??
                       (this.configurationService = ServiceLocator.Current.GetInstance<IConfigurationService>());
            }
        }

        private IAuthorizationService AuthorizationService
        {
            get {
                return this.authorizationService ??
                       (this.authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>());
            }
        }

        private IAuthenticationService AuthenticationService
        {
            get
            {
                return this.authenticationService ??
                       (this.authenticationService = ServiceLocator.Current.GetInstance<IAuthenticationService>());
            }
        }

        private ICustomFieldService CustomFieldService
        {
            get {
                return this.customFieldService ??
                       (this.customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>());
            }
        }

        private IContentService ContentService
        {
            get {
                return this.contentService ??
                       (this.contentService = ServiceLocator.Current.GetInstance<IContentService>());
            }
        }

        /// <summary>
        /// Valida que la licencia de abox sea válida para utilizar los webservices
        /// </summary>
        /// <returns></returns>
        private XmlRpcResult<string> CheckLicense()
        {
            // LICENSE::API_WS_Capture
            var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);
            License license;

            try
            {
                license = License.Load(dataPath);
            }
            catch (LicenseException ex)
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidLicense).ToString(), string.Format(ApiCommonErrors.InvalidLicense, ex.Message));
            }

            if (license == null)
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidLicense).ToString(), string.Format(ApiCommonErrors.InvalidLicense, "No se puede cargar la licencia de abox."));
            }

            license.HostAssembly = Assembly.GetExecutingAssembly();

            if (!license.IsValid)
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidLicense).ToString(), string.Format(ApiCommonErrors.InvalidLicense, license.Status));
            }

            if (!license.IsFeatureEnabled(LicenseFeatures.ApiWsCapture))
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidLicense).ToString(), string.Format(ApiCommonErrors.InvalidLicense, "La licencia actual de abox no tiene habilitada la Api de Webservices."));
            }

            return new XmlRpcResult<string>();
        }


        public XmlRpcResult<string> IniciaSesion(string usuario, string clave, string acceso, bool rememberMe)
        {
            return IniciaSesion(usuario, clave, acceso, rememberMe, string.Empty);
        }

        public XmlRpcResult<string> IniciaSesion(string usuario, string clave, string acceso, bool rememberMe, string deviceToLogin)
        {
#if !DEBUG
            var licenseError = CheckLicense();

            int intLicenseError;

            if (int.TryParse(licenseError.exitvalue, out intLicenseError) && intLicenseError < 0)
            {
                return licenseError;
            }           
#endif

            try
            {
                DbSession.OpenDbSession();

                var result = BasicAuthentication(usuario, clave, acceso);

                if (!string.IsNullOrEmpty(result.errormsg))
                {
                    return result;
                }

                // Comprueba el nivel de acceso
                var entity = "document";
                var entityCode = string.Empty;
                ClientCache.AccessLevel level = GetAccessLevel(acceso, ref entityCode);

                if (!string.IsNullOrEmpty(entityCode))
                {
                    if (entityCode.Contains("#"))
                    {
                        var codeValues = entityCode.Split('#');

                        entity = codeValues[0];
                        entityCode = codeValues[1];
                    }

                    switch (entity)
                    {
                        case "user":
                            if (UserService.GetUser(entityCode) == null)
                            {
                                return CommonApi.XmlRpcResult(((int)ErrorCodes.AccessLevelError).ToString(CultureInfo.InvariantCulture), ApiCommonErrors.AccessLevelError);
                            }
                            break;
                        case "organization":
                            if (UserService.GetOrganization(entityCode) == null)
                            {
                                return CommonApi.XmlRpcResult(((int)ErrorCodes.AccessLevelError).ToString(CultureInfo.InvariantCulture), ApiCommonErrors.AccessLevelError);
                            }
                            break;
                        default:
                            if (ContentService.GetContentByCode(entityCode) == null)
                            {
                                return CommonApi.XmlRpcResult(((int)ErrorCodes.AccessLevelError).ToString(CultureInfo.InvariantCulture), ApiCommonErrors.AccessLevelError);
                            }
                            break;
                    }
                }

                var token = CommonApi.CreateToken();

                ClientCache.Instance.AddSession(token, usuario, level, entityCode, rememberMe, deviceToLogin);

                result.exitvalue = token;
                result.errormsg = string.Empty;

                return result;
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        public XmlRpcResult<string> StartSesionByMail(string adminUsername, string adminPassword, string acceso, string email)
        {
            try
            {
                DbSession.OpenDbSession();

                var result = BasicAuthentication(adminUsername, adminPassword, acceso);

                if (!string.IsNullOrEmpty(result.errormsg))
                {
                    return result;
                }

                // Compruebo que el usuario autenticado sea partner, super o admin
                var adminUser = UserService.GetUser(adminUsername);

                var roleNames = from r in adminUser.Roles select r.Code;

                if (!roleNames.Contains(Role.SuperUser) && !roleNames.Contains(Role.Partner) && !roleNames.Contains(Role.Admin))
                {
                    return CommonApi.XmlRpcResult(((int)ErrorCodes.NotAdminAuthentication).ToString(), ApiCommonErrors.NotAdminAuthentication);
                }

                // Comprueba el nivel de acceso
                var documentCode = string.Empty;
                ClientCache.AccessLevel level = GetAccessLevel(acceso, ref documentCode);

                if (!string.IsNullOrEmpty(documentCode))
                {
                    if (ContentService.GetContentByCode(documentCode) == null)
                    {
                        return CommonApi.XmlRpcResult(((int)ErrorCodes.AccessLevelError).ToString(), ApiCommonErrors.AccessLevelError);
                    }
                }

                var token = CommonApi.CreateToken();

                if (!ValidationHelpers.IsEmail(email))
                {
                    return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidEmail).ToString(), string.Format(ApiCommonErrors.InvalidEmail, email));
                }

                var user = UserService.GetUserByMail(email);

                if (user == null)
                {
                    return CommonApi.XmlRpcResult(((int)ErrorCodes.EmailNotRegistered).ToString(), string.Format(ApiCommonErrors.EmailNotRegistered, email));
                }

                ClientCache.Instance.AddSession(token, user.UserName, level, documentCode);

                result.exitvalue = token;
                result.errormsg = string.Empty;

                return result;
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        public XmlRpcResult<string> AutoLogIn(string token, string userToLogIn)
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

                if (UserService.GetUser(userToLogIn) == null)
                {
                    return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidUsernameOrPassword).ToString(), ApiCommonErrors.InvalidUsernameOrPassword);
                }

                // Creamos token para el usuario a logearse
                var userToken = CommonApi.CreateToken();

                AutoLoginClientCache.Instance.AddSession(userToken, userToLogIn);

                return new XmlRpcResult<string>()
                {
                    exitvalue = userToken,
                    errormsg = string.Empty
                };
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        private XmlRpcResult<string> BasicAuthentication(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.MissingUsernameOrPassword).ToString(), ApiCommonErrors.MissingUsernameOrPassword);
            }

            var isValidUser = UserService.ValidateCredentials(username, password);

            if (!isValidUser)
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidUsernameOrPassword).ToString(), ApiCommonErrors.InvalidUsernameOrPassword);
            }

            return new XmlRpcResult<string>();
        }

        private XmlRpcResult<string> BasicAuthentication(string username, string password, string access)
        {
            var resultAuthentication = BasicAuthentication(username, password);

            int resultCode;
            if (int.TryParse(resultAuthentication.exitvalue, out resultCode) && resultCode < 0)
            {
                return resultAuthentication;
            }

            if (string.IsNullOrEmpty(access))
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.MissingLevelAccess).ToString(), ApiCommonErrors.MissingLevelAccess);
            }

            var user = UserService.GetUser(username);
            if(user != null)
            {
                if (user.Enabled && user.DeactivationDate != null && user.DeactivationDate < DateTime.Now)
                {
                    user.Enabled = false;
                    UserService.SaveUser(user);
                }

                if (!user.Enabled)
                {
                    return CommonApi.XmlRpcResult(((int)ErrorCodes.AccessLevelError).ToString(CultureInfo.InvariantCulture), ApiCommonErrors.UserDisabled);
                }

                if (user.LogOnExpirationDate != null && user.LogOnExpirationDate < DateTime.Now)
                {
                    return CommonApi.XmlRpcResult(((int)ErrorCodes.AccessLevelError).ToString(CultureInfo.InvariantCulture), ApiCommonErrors.PasswordExpired);
                }
            }            

            return new XmlRpcResult<string>();
        }

        public XmlRpcResult<string> ChangeSessionMode(string token, string access)
        {
            try
            {
                DbSession.OpenDbSession();

                var result = new XmlRpcResult<string>();

                var documentCode = string.Empty;

                ClientCache.AccessLevel level = GetAccessLevel(access, ref documentCode);

                if (!string.IsNullOrEmpty(documentCode))
                {
                    if (ContentService.GetContentByCode(documentCode) == null)
                    {
                        Guid documentId;
                        if (Guid.TryParse(documentCode, out documentId))
                        {
                            var content = ContentService.GetContent(documentId);
                            if ( content == null)
                            {
                                return CommonApi.XmlRpcResult(((int)ErrorCodes.DocumentNotFound).ToString(), ApiCommonErrors.DocumentNotFound);
                            }
                            else
                            {
                                documentCode = content.Code;
                            }
                        }
                        else
                        {
                            return CommonApi.XmlRpcResult(((int)ErrorCodes.DocumentNotFound).ToString(), ApiCommonErrors.DocumentNotFound);   
                        }
                    }
                }
                var user = ClientCache.Instance.GetSessionUser(token);

                var newToken = CommonApi.CreateToken();

                ClientCache.Instance.AddSession(newToken, user, level, documentCode);

                result.exitvalue = newToken;
                result.errormsg = string.Empty;

                return result;
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        /// <summary>
        /// Obtiene el nivel de acceso
        /// </summary>
        /// <param name="acceso"></param>
        /// <param name="documentCode">Parámetro de salida en caso de acceso a un documento concreto</param>
        /// <returns></returns>
        private static ClientCache.AccessLevel GetAccessLevel(string acceso, ref string documentCode)
        {
            ClientCache.AccessLevel level;
            if (acceso == CommonApi.CreateDocument || acceso == CommonApi.Create)
            {
                level = ClientCache.AccessLevel.Create;
            }
            else if(acceso == CommonApi.ViewDocument || acceso == CommonApi.Query)
            {
                level = ClientCache.AccessLevel.Query;
            }
            else
            {
                level = ClientCache.AccessLevel.Update;
                documentCode = acceso;
            }

            return level;
        }

        public XmlRpcResult<int> UpdateField(string token, string fieldCode, string value)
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

                var username = ClientCache.Instance.GetSessionUser(token);

                // Comprobamos que existe el campo
                var field = CustomFieldService.GetField(fieldCode);

                if (field == null)
                {
                    return CommonApi.XmlRpcResult((int)ErrorCodes.FieldNotFound, string.Format(ApiCommonErrors.FieldNotFound, fieldCode));
                }

                bool hasEditPermissions = false;
                if (field.Schema != null && (field.Schema.Code == Schema.CaptureData || field.Schema.Code == Schema.MailData))
                {
                    // Si el metadato es del esquema de captura permitimos modificar, porque es la capturadora la que los tiene que establecer
                    hasEditPermissions = true;
                }
                else
                {
                    // Comprobamos que tiene permisos para editar el campo de metadatos
                    var user = UserService.GetUser(username);

                    foreach (var role in field.EditRoles)
                    {
                        var r = role as Role;
                        if (r != null &&
                            (r.Code == Role.All || r.Code == Role.Registered || user.Roles.Any(x => x.Code == r.Code)))
                        {
                            hasEditPermissions = true;
                            break;
                        }
                    }
                }

                if (!hasEditPermissions)
                {
                    return CommonApi.XmlRpcResult((int)ErrorCodes.InvalidPermissions, string.Format(ApiCommonErrors.InvalidPermissions, "editar el campo de metadatos " + field.Code));
                }

                ClientCache.Instance.AddFieldValue(token, fieldCode, value);

                return new XmlRpcResult<int>
                {
                    exitvalue = 0,
                    errormsg = string.Empty
                };
            }
            finally
            {
                DbSession.CloseDbSession();
            }
        }

        public XmlRpcResult<int> CierraSesion(string token)
        {
            ClientCache.Instance.RemoveSession(token);

            return new XmlRpcResult<int> { exitvalue = 0, errormsg = string.Empty };
        }


        public XmlRpcResult<int> IsValidSession(string token)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return CommonApi.XmlRpcResult((int) ErrorCodes.InvalidSession, ApiCommonErrors.InvalidSession + ex.ToString());
            }

            return new XmlRpcResult<int> { exitvalue = 1, errormsg = string.Empty };
        }

        public XmlRpcResult<string> GetUserLanguage(string token)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidSession).ToString(), ApiCommonErrors.InvalidSession + ex.ToString());
            }

            try
            {
                DbSession.OpenDbSession();

                if (!AuthorizationService.CheckAccess(ClientCache.Instance.GetSessionUser(token), new[] { "User_View" }))
                {
                    return CommonApi.XmlRpcResult(((int)ErrorCodes.InvalidPermissions).ToString(), string.Format(ApiCommonErrors.InvalidPermissions, "consultar usuarios"));
                }

                var user = UserService.GetUser(ClientCache.Instance.GetSessionUser(token));

                return new XmlRpcResult<string> { exitvalue = user.DefaultLanguage, errormsg = string.Empty };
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

        public XmlRpcResult<string> GetConfigurationValue(string token, string section, string key)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return CommonApi.XmlRpcResult(CommonApi.DefaultErrorCode, ex.Message);
            }

            try
            {
                DbSession.OpenDbSession();

                if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(section))
                {
                    var entry = ConfigurationService.GetConfigurationEntry(section, key);

                    if (entry != null)
                    {
                        return new XmlRpcResult<string> { exitvalue = entry.Value, errormsg = string.Empty };
                    }
                }
            }
            finally
            {
                DbSession.CloseDbSession();
            }

            return CommonApi.XmlRpcResult(((int)ErrorCodes.MissingConfigurationInput).ToString(), ApiCommonErrors.MissingConfigurationInput);
        }


        public XmlRpcResult<int> SendMail(string token, string recipient, string subject, string body)
        {
            try
            {
                ClientCache.Instance.ValidateSession(token);
            }
            catch (InvalidCredentialException ex)
            {
                return CommonApi.XmlRpcResult(CommonApi.DefaultIntErrorCode, ex.Message);
            }

            // Compruebo que el usuario autenticado sea partner, super o admin
            var username = ClientCache.Instance.GetSessionUser(token);

            var user = UserService.GetUser(username);

            var userPrincipal = new UserPrincipal(user);

            if (!userPrincipal.IsInRole(Role.SuperUser) && !userPrincipal.IsInRole(Role.Partner) && !userPrincipal.IsInRole(Role.Admin))
            {
                return CommonApi.XmlRpcResult(CommonApi.DefaultIntErrorCode, "No se ha autenticado como un usuario administrador");
            }

            if (string.IsNullOrEmpty(MailSettings.Current.MailingMail))
            {
                return CommonApi.XmlRpcResult(CommonApi.DefaultIntErrorCode, "No se ha indicado el emisor del correo en la configuración de abox");
            }

            var senderAddress = new MailAddress(GlobalSettings.Current.Client, MailSettings.Current.MailingMail);

            var message = new MailMessageData(subject, body, null);

            var recipientName = string.Empty;
            var recipientMail = string.Empty;

            // Comprobamos validez del receptor
            if (ValidationHelpers.IsEmail(recipient))
            {
                recipientMail = recipient;
            }
            else
            {
                // Puede ser un código de usuario
                var userRecipient = UserService.GetUser(recipient);

                if (userRecipient == null)
                {
                    return CommonApi.XmlRpcResult(CommonApi.DefaultIntErrorCode, "Email de destinatario no válido o código de usuario incorrecto.");
                }

                // Enviamos email al usuario registrado
                recipientMail = user.Email;
                recipientName = user.FullName;
            }

            var recipientAddress = new MailAddress(recipientName, recipientMail);

            var isSuccess = this.MessagingService.Send(senderAddress, recipientAddress, message);

            if (isSuccess)
            {
                return new XmlRpcResult<int> { exitvalue = 0, errormsg = string.Empty };
            }

            return CommonApi.XmlRpcResult(CommonApi.DefaultIntErrorCode, "No se ha podido enviar el correo ");
        }

        public void SetCurrentUserNameLog(string token, string code)
        {
            var username = ClientCache.Instance.GetSessionUser(token);            

            var fileName = string.Format("ws-{0}.txt", code);

            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

            var tempRepository = repositoryService.GetRepository(FileRepository.TempRepository);

            var filePath = Path.Combine(tempRepository.RootPath, fileName);

            if (System.IO.File.Exists(filePath))
            {
                return;
            }

            try
            {
                var file = new Core.Contents.File
                {
                    Name = fileName,
                    MimeType = "text/plain",
                    Path = fileName,
                    RepositoryName = FileRepository.TempRepository
                };

                var stream = new MemoryStream(Encoding.Default.GetBytes(username));

                tempRepository.SaveContent(stream, file);

                stream.Close();
            }
            catch (IOException)
            {
                return;
            }                        
        }

        public void Initialize()
        {
            
        }
    }
}
