namespace Adapting.Network.Services
{
    using System;
    using System.ComponentModel;
    using System.Linq;
    using System.Security.Principal;
    using System.Web;
    using System.Web.Security;
    using Common.Util;
    using Core.Web.Settings;
    using Common.Attributes;
    using Common.Data;
    using Core.Membership;
    using Core.Portal;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Microsoft.Practices.ServiceLocation;
    using Providers;
    using Common.Messaging;
    using System.Globalization;
    using System.Collections.Generic;
    using Core.Contents;
    using Core.Template;
    using Core.Web.Messaging;
    using Network.Domain.Messaging;

    [Service]
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IRepository<User> userRepository;

        public IMessagingService MessagingService { get; set; }

        private static IUserService _userService;
        private static IUserService UserService
        {
            get
            {
                if (_userService == null)
                {
                    _userService = ServiceLocator.Current.GetInstance<IUserService>();
                }

                return _userService;
            }
        }
        public AuthenticationService(IRepository<User> userRepository)
        {
            this.userRepository = userRepository;            
        }

        public AuthenticationResponse AuthenticateUser(string userName, string password)
        {
            return AuthenticateUser(userName, password, true);
        }

        public AuthenticationResponse AuthenticateUser(string userName, string password, bool countAttempts)
        {
            var response = new AuthenticationResponse();

            response.ClientIP = GetClientIp();
            
            var subjectMessageUserDisabled = HttpContext.GetGlobalResourceObject("Messages", "SubjectMessageUserDisabled")?.ToString();

            // Pasword vacia
            if (string.IsNullOrEmpty(password))
            {
                response.IsValid = false;
                response.Message = "Messages, EmptyPassword"; // TODO :: Falta texto reintentar
                response.ErrorCode = AuthenticationResponse.AuthErrorCode.EmptyPassword;

                return response;
            }

            var user = UserService.GetUser(userName);

            // usuario nulo
            if(user == null)
            {
                response.IsValid = false;
                response.Message = "Messages, WrongUserOrPassword"; // TODO :: Falta texto reintentar
                response.ErrorCode = AuthenticationResponse.AuthErrorCode.UserOrPasswordInvalid;

                return response;
            }
            response.User = user;
            //Se verifica que el usuario este activo.
            if (!user.Enabled && user.LastLoginAttempt == null)
            {
                response.IsValid = false;
                response.Message = "Messages, UserDisabled";
                response.ErrorCode = AuthenticationResponse.AuthErrorCode.UserDisabled;

                return response;
            }
            //Se verifica que el usuario este aun con fecha de desactivacion vigente.
            if (user.DeactivationDate != null && user.DeactivationDate < DateTime.Now)
            {
                response.IsValid = false;
                response.Message = "Messages, UserDisabled";
                response.ErrorCode = AuthenticationResponse.AuthErrorCode.UserDisabled;

                return response;
            }
            try
            {
                // Validamos nombre de usuario y password))
                var validateUserInAllProviders = ValidateUserInAllProviders(userName, password, user);

                if (!validateUserInAllProviders.IsValid)
                {
                    if (user.FailedLoginAttempt == null)
                    {
                        user.FailedLoginAttempt = 0;
                    }

                    if (countAttempts)
                    {
                        user.FailedLoginAttempt = user.FailedLoginAttempt + 1;
                    }

                    user.LastLoginAttempt = DateTime.Now;
                    UserService.SaveUser(user);

                    response.Message = validateUserInAllProviders.Message; // TODO :: Falta texto reintentar
                    response.ErrorCode =validateUserInAllProviders.ErrorCode;

                    if (response.ErrorCode == AuthenticationResponse.AuthErrorCode.UserLocked && user.Enabled)
                    {
                        user.Enabled = false;
                        UserService.SaveUser(user);

                        var bodyMessageUserDisabled = HttpContext.GetGlobalResourceObject("Messages", "BodyMessageUserDisabled_ExcessiveWrongLogin")?.ToString();
                        SendUserNotificationDisabled(!bodyMessageUserDisabled.IsNullOrEmpty() ? string.Format(bodyMessageUserDisabled, user.UserName) : string.Empty, subjectMessageUserDisabled, user.UserName);
                    }

                    return response;
                }

                user.FailedLoginAttempt = 0;
                UserService.SaveUser(user);
            }
            catch(Exception)
            {
                response.IsValid = false;
                response.Message = "Messages, WrongUserOrPassword"; // TODO :: Falta texto reintentar
                response.ErrorCode = AuthenticationResponse.AuthErrorCode.UserOrPasswordInvalid;

                return response;
            }
            

            if (user.Enabled && user.DeactivationDate != null && user.DeactivationDate < DateTime.Now)
            {
                user.Enabled = false;
                UserService.SaveUser(user);

                var bodyMessageUserDisabled = HttpContext.GetGlobalResourceObject("Messages", "BodyMessageUserDisabled_DeactivationDate")?.ToString();
                SendUserNotificationDisabled(!bodyMessageUserDisabled.IsNullOrEmpty() ? string.Format(bodyMessageUserDisabled, user.UserName) : string.Empty, subjectMessageUserDisabled, user.UserName);
            }

            if (!user.Enabled)
            {
                response.IsValid = false;
                response.Message = "Messages, UserDisabled";
                response.ErrorCode = AuthenticationResponse.AuthErrorCode.UserDisabled;

                return response;
            }

            if (user.LogOnExpirationDate != null && user.LogOnExpirationDate < DateTime.Now)
            {
                response.IsValid = true;
                response.Message = "Messages, PasswordExpired";
                response.ErrorCode = AuthenticationResponse.AuthErrorCode.UserExpired;

                return response;
            }            

            // Comprobar si el usuario pertence a algún rol válido para el siteView actual
            var siteView = HttpContext.Current.Items[HttpContextKeys.SiteView] as SiteView ?? SiteViewHelpers.GetSiteViewFromUrl(new HttpContextWrapper(HttpContext.Current));

            var principal = new UserPrincipal(user);

            bool hasSiteViewPermission = HasSiteViewPermission(principal, siteView);

            if(!hasSiteViewPermission)
            {                
                response.IsValid = false;
                response.Message = "Messages, HasNotSiteViewPermission";
                response.ErrorCode = AuthenticationResponse.AuthErrorCode.HasNotSiteViewPermission;

                return response;             
            }

            // Evento tras el login
            var e = new CancelEventArgs();

            OnAfterLogin(response, e);

            if (e.Cancel)
            {
                response.IsValid = false;

                return response;
            }

            response.IsValid = true;
            response.ErrorCode = AuthenticationResponse.AuthErrorCode.Ok;

            return response;
        }

        /// <summary>
        /// Determina si el usuario tiene acceso para accedar al sito web indicado
        /// </summary>
        public bool HasSiteViewPermission(IPrincipal user, SiteView siteView)
        {
            if (siteView == null)
            {
                return false;
            }

            // Si el siteView es visible por Todos...
            if (siteView.Roles.Any(x => x.Code == Role.All) )
            {
                return true;
            }
            
            if (user.Identity.IsAuthenticated)
            {
                if (siteView.Roles.Any(x => x.Code == Role.Registered))
                {
                    return true;
                }
                    
                // Si el usuario actual es super o partner...
                if(user.IsInRole(Role.SuperUser) || user.IsInRole(Role.Partner))
                {
                    return true;
                }

                // Si algún rol del usuario tiene permisos...
                if (siteView.Roles.Any(role => user.IsInRole(role.Code)))
                {
                    return true;
                }
            }
                        
            return false;
        }

        /// <summary>
        /// Validates the user in all providers. Primero comprueba el provider por defecto y
        /// si no puede validar contra ese, lo intenta con el resto.
        /// </summary>
        /// <param name="userName">Nombre del usuario.</param>
        /// <param name="password">Contraseña.</param>
        /// <returns></returns>
        private static AuthenticationResponse ValidateUserInAllProviders(string userName, string password, User user)
        {
            var checkUser = false;

            var response = ValidateUser(user);

            if (!response.IsValid) return response;

            MembershipProvider defaultProvider = null;
            bool IsBassicProvider = false;

            try
            {
                defaultProvider = Membership.Provider;
            }
            catch (Exception)
            {
                defaultProvider = new BasicMembershipProvider();
                IsBassicProvider = true;
            }

            if (defaultProvider != null && ValidateMembersipProvider(user.MembershipProviders, defaultProvider.Name))
            {
                response = UserBlockingForFailedAttempts(defaultProvider, user);

                if (response.IsValid)
                {
                    checkUser = true;

                    if (defaultProvider.ValidateUser(userName, password))
                    {
                        response.IsValid = true;
                        response.Message = string.Empty;
                        response.ErrorCode = AuthenticationResponse.AuthErrorCode.Ok;
                        return response;
                    }
                }
            }
            if (!IsBassicProvider)
            {
                foreach (MembershipProvider provider in Membership.Providers)
                {
                    if (provider != null && provider != defaultProvider && ValidateMembersipProvider(user.MembershipProviders, provider.Name))
                    {
                        response = UserBlockingForFailedAttempts(provider, user);

                        if (response.IsValid)
                        {
                            checkUser = true;

                            if (provider.ValidateUser(userName, password))
                            {
                                response.IsValid = true;
                                response.Message = string.Empty;
                                response.ErrorCode = AuthenticationResponse.AuthErrorCode.Ok;
                                return response;
                            }
                        }
                    }
                }
            }

            if (checkUser)
            {
                response.IsValid = false;
                response.Message = "Messages, WrongUserOrPassword"; // TODO :: Falta texto reintentar
                response.ErrorCode = AuthenticationResponse.AuthErrorCode.UserOrPasswordInvalid;
            }
            
            return response;
        }

        private static bool ValidateMembersipProvider(string providers, string provider)
        {
            if (string.IsNullOrEmpty(providers)) return true;

            var arrayProviders = providers.Split(',');

            return Array.IndexOf(arrayProviders, provider) >= 0;
        }

        private static AuthenticationResponse ValidateUser(User user)
        {
            var response = new AuthenticationResponse();

            if (user != null)
            {
                if (!user.Enabled && user.LastLoginAttempt == null)
                {
                    response.IsValid = false;
                    response.Message = "Messages, UserDisabled";
                    response.ErrorCode = AuthenticationResponse.AuthErrorCode.UserDisabled;
                    return response;
                }
                // Desbloqueo de usuario al siguiente dia
                if (user.DeactivationDate != null)
                {
                    if (user.LastLoginAttempt != null && DateTime.Today > user.LastLoginAttempt.Value && user.DeactivationDate > DateTime.Today)
                    {
                        user.Enabled = true;
                        user.FailedLoginAttempt = 0;
                        user.LastLoginAttempt = null;
                        UserService.SaveUser(user);
                    }
                }
                else
                {
                    if (user.LastLoginAttempt != null && DateTime.Today > user.LastLoginAttempt.Value)
                    {
                        user.Enabled = true;
                        user.FailedLoginAttempt = 0;
                        user.LastLoginAttempt = null;
                        UserService.SaveUser(user);
                    }
                }
            }
            else
            {
                response.IsValid = false;
                response.Message = "Messages, WrongUserOrPassword"; // TODO :: Falta texto reintentar
                response.ErrorCode = AuthenticationResponse.AuthErrorCode.UserOrPasswordInvalid;
            }

            response.IsValid = true;
            return response;
        }

        private static AuthenticationResponse UserBlockingForFailedAttempts(MembershipProvider provider, User user)
        {
            var response = new AuthenticationResponse();

            int maxInvalidPasswordAttempts;

            // Se valida que la propiedad MaxInvalidPasswordAttempts, se encuentre implementada
            try
            {
                maxInvalidPasswordAttempts = provider.MaxInvalidPasswordAttempts;
            }
            catch(Exception)
            {
                maxInvalidPasswordAttempts = 0;
            }

            // Error de usuario bloquedo por intentos fallidos de login
            if (maxInvalidPasswordAttempts != 0 &&
                user.FailedLoginAttempt != null &&
                (user.FailedLoginAttempt >= maxInvalidPasswordAttempts))
            {
                response.IsValid = false;
                response.Message = "Messages, UserLocked"; // TODO :: Falta texto reintentar
                response.ErrorCode = AuthenticationResponse.AuthErrorCode.UserLocked;

                return response;
            }

            response.IsValid = true;
            response.Message = string.Empty;
            response.ErrorCode = AuthenticationResponse.AuthErrorCode.Ok;
            return response;
        }
        ///Envia un mensaje al Email del webmaster
        /// </summary>
        public string SendUserNotificationDisabled(string body, string subject, string userName)
        {
            if (HttpContext.Current == null) return "HTTP context not found";

            var url = BaseUrlHelper.GetBaseUrl(HttpContext.Current);            

            // Campos a sustituir en la plantilla
            var values = new List<TemplateFieldValue>
                                 {
                                     new TemplateFieldValue(TemplateFieldType.Text, "Body", body), new TemplateFieldValue(TemplateFieldType.Text, "ClientName", GlobalSettings.Current.Client),
                                     new TemplateFieldValue(TemplateFieldType.Text, "ClientMail", MailSettings.Current.ContactMail),
                                     new TemplateFieldValue(TemplateFieldType.Date, "SendDate", DateTime.Now.ToLocalTime().ToString(CultureInfo.InvariantCulture)),
                                     new TemplateFieldValue(TemplateFieldType.Text, "Url", url)
                                 };

            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

            var repository = repositoryService.GetRepository(NetworkModule.TemplateRepository);

            var templateService = ServiceLocator.Current.GetInstance<ITemplateService>();

            var notifyTemplate = templateService.GetDefaultTemplateByEntity(TemplateEntity.Notify);

            var htmlBody = MailNotificationFactory.GetMailBody(values, repository, notifyTemplate, CultureInfo.InvariantCulture.Name);

            var message = new MailMessageData(subject, htmlBody);

            var mailRecipient = new MailAddress("Webmaster", MailSettings.Current.WebmasterMail);
            var mailSender = new MailAddress(string.Empty, MailSettings.Current.MailingMail);

            //#if !DEBUG
            bool result;
            var send = MessagingService.Send(mailSender, mailRecipient, message, out result);

            return send.Error ?? string.Empty;
        }

        private static string GetClientIp()
        {
            if (System.Web.Hosting.HostingEnvironment.IsHosted)
            {
                return System.Web.HttpContext.Current.Request.RealUserHostAddress();
            }

            return "127.0.0.1";
        }

        public void Initialize()
        {
        }

        #region "Events"

        /// <summary>
        /// Este evento ocurre tras el login. Al evento de le pasa la respuesta de autenticación
        /// por si se quiere poner un código de error y un mensaje personalizado.
        /// Poner a true el flag de Cancel del evento o a false el IsValid de la respuesta.
        /// </summary>
        public static event EventHandler<CancelEventArgs> AfterLogin;

        private void OnAfterLogin(AuthenticationResponse authenticationResponse, CancelEventArgs e)
        {
            if (AfterLogin != null)
            {
                AfterLogin(authenticationResponse, e);
            }
        }

        #endregion
    }
}
