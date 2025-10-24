namespace Adapting.Network.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Web.Mvc;
    using System.Web.Security;
    using Core.Contents;
    using Core.Template;
    using Core.Web.Messaging;
    using Common.Messaging;
    using Common.Util;
    using Core.Application;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.Extensions;
    using Core.Web.Controllers;
    using Core.Web.Helpers;
    using Core.Web.Settings;
    using Common.Attributes;
    using Common.Data;
    using Common.Interfaces;
    using Common.NH;
    using Core.Web.Providers;
    using Domain.Messaging;
    using Microsoft.Practices.ServiceLocation;
    using Models.Membership;    
    using Providers;
    using Services;
    using MailAddress = Domain.Messaging.MailAddress;
    using ValidationHelpers = Common.Validation.ValidationHelpers;
    using Adapting.Network.Utils;
    using System.Web;
    using Adapting.Core.Events;
    using System.Configuration;
    using Adapting.Network.TOTP;
    using System.Net;
    using System.IO;
    using Newtonsoft.Json.Linq;
    using System.Text;
    using System.Text.RegularExpressions;
    using Adapting.Common.Configuration;
    using System.Linq;
    using Adapting.Common.Exceptions;

    [IsProtected]
    public class LoginController : BaseController<LoginViewModel>
    {
        private readonly IUserService userService;
        private readonly IAuditService auditService;
        private readonly ISessionContainer sessionContainer;
        private readonly IAuthenticationService authService;
        public IModuleProvider ModuleProvider { get; set; }
        public IRepository<IModule> ModuleRepository { get; set; }
        public IMessagingService MessagingService { get; set; }
        public IConfigurationService ConfigurationService { get; set; }

        public LoginController(IUserService userService, IAuditService auditService, ISessionContainer sessionContainer, IAuthenticationService authService, IMessagingService messagingService, IConfigurationService ConfigurationService)
        {
            this.userService = userService;
            this.auditService = auditService;
            this.sessionContainer = sessionContainer;
            this.authService = authService;
            this.MessagingService = messagingService;
            this.ConfigurationService = ConfigurationService;

            Model = new LoginViewModel();
        }

        public string IsReCaptchValid(string token)
        {
            var result = "false;0";
            var requestUri = string.Format("https://www.google.com/recaptcha/api/siteverify?" + "secret={0}&response={1}", ConfigurationManager.AppSettings["SecretKey"], token);
            var request = (HttpWebRequest)WebRequest.Create(requestUri);
            using (WebResponse response = request.GetResponse())
            {
                using (StreamReader stream = new StreamReader(response.GetResponseStream()))
                {
                    JObject jResponse = JObject.Parse(stream.ReadToEnd());
                    var score = jResponse.Value<double>("score");
                    result = score > 0.5 ? "true;" + score +"" : "false;" + score +"";
                }
            }
            return result; 
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("")]
        public ActionResult ResultAuth(LoginViewModel model)
        {

             return View("RequestVerificationCode", model);

        }


        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("")]
        public ActionResult CheckEulaJson(LoginViewModel model)
        {
            string actvRecaptcha = ConfigurationManager.AppSettings["activRecaptcha"];
            if (!string.IsNullOrWhiteSpace(GlobalSettings.Current.EulaWebPage) && !string.IsNullOrWhiteSpace(model.UserName) && !string.IsNullOrWhiteSpace(model.Password))
            {
                var response = authService.AuthenticateUser(model.UserName, model.Password, false);
                if (response == null || response.User == null )
                {
                    return Json(
                        new
                        {
                            webpagecode = "",
                            eulaconfirmed = true
                        });
                }
                var user = response.User;
                return Json(
                    new
                    {
                        webpagecode = GlobalSettings.Current.EulaWebPage,
                        eulaconfirmed = user.IsEulaConfirmed
                    });
            }

           
            if (bool.TryParse(actvRecaptcha, out bool actv )) 
            {
                if (actv)
                {
                    var result = IsReCaptchValid(model.token);
                    var bolean = result.Split(';');
                    if (bolean[0]=="true")
                    {
                        return Json(
                        new
                        {
                            webpagecode = "",
                            eulaconfirmed = true,
                            
                        });
                        
                    }
                    else
                    {
                        var twoFactorAuthentication = ConfigurationManager.AppSettings["twofactorAuthentication"];

                        if (twoFactorAuthentication != null)
                        {
                            var array = twoFactorAuthentication.Split(',');
                            foreach (var item in array)
                            {
                                if (!Model.TotpIsValid && !item.IsNullOrEmpty() && item.ToLower() == "emailr")
                                {
                                    var user1 = userService.GetUser(model.UserName);

                                    if (!user1.IsProtected)
                                    {
                                        if (userService.ValidateCredentials(model.UserName, model.Password))
                                        {
                                            var totp = new TOTP_SHA1();
                                            var token1 = totp.HOTP(totp.CounterNow(user1));

                                            const string fmt = "000000.##";

                                            user1.Totp = token1.ToString(fmt);

                                            userService.SaveUser(user1);

                                            SendVerificationCode(user1, user1.Totp);

                                            return Json(
                                                 new
                                                 {
                                                     webpagecode = "",
                                                     eulaconfirmed = false,
                                                 });
                                        }
                                    }

                                }
                            }

                        }
                        

                    }

                }
            }
                    return Json(
                        new
                     {
                        webpagecode = "",
                        eulaconfirmed = true,
                         
                      });
        }

        private bool IsCodeInjection()
        {
            string query = HttpUtility.UrlDecode(this.Request.Url.Query);

            int containsScript = Regex.Matches(query, @"script", RegexOptions.IgnoreCase).Count;

            if (containsScript >= 2)
            {
                return true;
            }

            if(Regex.IsMatch(query, @"[<>]\s*"))
            {
                return true;
            }

            return false;
        }

        [RequiresPermission("")]
        public ActionResult Index()
        {
            var valueKey = HttpContext.Request.RawUrl;
            if (!string.IsNullOrEmpty(valueKey) && (valueKey.ToLower().Contains("when") || valueKey.ToLower().Contains("host_name") || valueKey.ToLower().Contains("random") || valueKey.ToLower().Contains("select+")))
            {
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
            }

            if (IsCodeInjection())
            {
                return this.Redirect("/");
            }

            var model = new LoginViewModel
            {
                UserName = string.Empty,
                Password = string.Empty,
                RememberMe = false,
            };

            return View("Login", model);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("")]
        public ActionResult Index(LoginViewModel model)
        {
            return this.LogIn(model);
        }

       
        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("")]
        public ActionResult LogIn(LoginViewModel model)
        {
            var allKeys = HttpContext.Request.Params.AllKeys.Where(x => !x.Contains("_"));
            foreach (var key in allKeys)
            {
                var valueKey = HttpContext.Request.Params[key];
                if (!string.IsNullOrEmpty(valueKey) && (valueKey.ToLower().Contains("when") || valueKey.ToLower().Contains("host_name") || valueKey.ToLower().Contains("random") || valueKey.ToLower().Contains("select+")))
                {
                    throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
                }
            }

            this.Model = model;

            this.Model.Validate(this);
            

            if (!this.ModelState.IsValid)
            {
                return View("Login", this.Model);
            }

            var twoFactorAuthentication = ConfigurationManager.AppSettings["twofactorAuthentication"];

            if (twoFactorAuthentication != null)
            {
                var array = twoFactorAuthentication.Split(',');
                foreach (var item in array)
                {

                    if (!Model.TotpIsValid && !twoFactorAuthentication.IsNullOrEmpty() && item.ToLower() == "email")
                    {
                        var user1 = userService.GetUser(Model.UserName);

                        if (!user1.IsProtected)
                        {
                            if (userService.ValidateCredentials(Model.UserName, Model.Password))
                            {
                                var totp = new TOTP_SHA1();
                                var token1 = totp.HOTP(totp.CounterNow(user1));

                                const string fmt = "000000.##";

                                user1.Totp = token1.ToString(fmt);

                                userService.SaveUser(user1);

                                SendVerificationCode(user1, user1.Totp);


                                return View("RequestVerificationCode", this.Model);

                            }
                        }
                    }
                }

            }
            

            var response = authService.AuthenticateUser(Model.UserName, Model.Password);

            var user = response.User;

            Model.IsValid = response.IsValid;

            
            switch (response.ErrorCode)
            {
                case AuthenticationResponse.AuthErrorCode.UserOrPasswordInvalid:
                case AuthenticationResponse.AuthErrorCode.UserNotFound:
                    Model.IsValid = false;
                    var failedAttempt = ConfigurationService.GetConfigurationEntry("Network", "FailedAttemptNumber").Value;
                    if (string.IsNullOrEmpty(failedAttempt) || user == null)
                    {
                        Model.Reason = this.Resource("Messages, WrongUserOrPassword") + " " +
                                           this.Resource("Messages, TryAgain");
                    }
                    else
                    {
                        int value;
                        int.TryParse(failedAttempt, out value);
                        var message = string.Format("le quedan {0} intentos antes de ser deshabilitado",
                                                    value - user.FailedLoginAttempt);
                        var operation = value - user.FailedLoginAttempt;
                        if (operation <= 0)
                        {
                            user.Enabled = false;
                            userService.SaveUser(user);
                            Model.Reason = this.Resource("Messages, UserLocked") + " " +
                                   this.Resource("Messages, ContactAdmin", MailSettings.Current.WebmasterMail);
                        }
                        else
                        {
                            Model.Reason = value - user.FailedLoginAttempt <= 2 ?
                                string.Format("{0} {1} ({2})", this.Resource("Messages, WrongUserOrPassword"), this.Resource("Messages, TryAgain"), message) :
                                string.Format("{0} {1}", this.Resource("Messages, WrongUserOrPassword"), this.Resource("Messages, TryAgain"));
                        }
                    }
                    

                    break;
                case AuthenticationResponse.AuthErrorCode.UserExpired:
                    Model.Reason = this.Resource("Messages, PasswordExpired") + " " +
                                   this.Resource("Messages, ContactAdmin", MailSettings.Current.WebmasterMail);
                    
                    break;
                case AuthenticationResponse.AuthErrorCode.UserDisabled:
                    Model.Reason = this.Resource("Messages, UserDisabled") + " " +
                                   this.Resource("Messages, ContactAdmin", MailSettings.Current.WebmasterMail);
                    break;
                case AuthenticationResponse.AuthErrorCode.Ok:
                    break;
                case AuthenticationResponse.AuthErrorCode.HasNotSiteViewPermission:
                    Model.Reason = this.Resource("Messages, HasNotSiteViewPermission") + " " +
                                   this.Resource("Messages, ContactAdmin", MailSettings.Current.WebmasterMail);
                    break;
                case AuthenticationResponse.AuthErrorCode.EmptyPassword:
                    Model.Reason = response.Message;
                    break;

                case AuthenticationResponse.AuthErrorCode.UserLocked:
                    Model.Reason = this.Resource("Messages, UserLocked") + " " +
                                   this.Resource("Messages, ContactAdmin", MailSettings.Current.WebmasterMail);
                    break;

                case AuthenticationResponse.AuthErrorCode.Other:
                    Model.Reason = response.Message;
                    break;
                case AuthenticationResponse.AuthErrorCode.ContactAdmin:
                    Model.Reason = this.Resource(response.Message) + " " +
                                   this.Resource("Messages, ContactAdmin", MailSettings.Current.WebmasterMail);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            if (Model.IsValid)
            {
                var log = this.auditService.RegisterAndGetAccess(user, AccessAction.LogOn, Model.IsValid, response.ClientIP,
                                                 Model.Reason);

                if (!string.IsNullOrWhiteSpace(GlobalSettings.Current.EulaWebPage) && !user.IsEulaConfirmed)
                {
                    user.IsEulaConfirmed = true;
                    user.EulaConfirmedIdLog = log.Id;
                }

                // Establecemos el idioma del usuario registrado
                if (!string.IsNullOrEmpty(user.DefaultLanguage))
                {
                    var userCulture = new CultureInfo(user.DefaultLanguage);

                    LocalizationHelpers.SetCulture(userCulture);

                    var container = ServiceLocator.Current.GetInstance<ICookieContainer>();

                    container.SetValue(SettingKeys.Culture, userCulture.Name, DateTime.Now.AddDays(10));
                }

                //Limpiamos los módulos que tiene permiso de acceso para que se recalculen #2076
                if (sessionContainer.HasValue(SettingKeys.AvailableModules))
                {
                    sessionContainer.SetValue(SettingKeys.AvailableModules, null);
                }

                OnAfterLogin(user, new EventArgs());

                // Si tiene que renovar la contraseña
                if (response.ErrorCode == AuthenticationResponse.AuthErrorCode.UserExpired)
                {
                    TempData[MessageType.Info] = "Su contraseña ha caducado. Debe establecer una nueva contraseña.";

                    return View("RenewPassword", Model);
                }

                // Dado que FormsAuthentication no es de MVC, no se puede usar el HttpContext del controller
                if (System.Web.HttpContext.Current != null)
                {
                    FormsAuthentication.RedirectFromLoginPage(Model.UserName, Model.RememberMe);
                }
            }
            else
            {
                TempData[MessageType.Error] = Model.Reason;
            }                 

            return View("Login", Model);
        }

        [RequiresPermission("")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ValidateTOTP(string username, string passwordStep1, string verificationCode)
        {
            var model = new LoginViewModel
                           {
                               UserName = username,
                               Password = passwordStep1
                           };

            var user =  userService.GetUser(username);

            if(user.Totp != verificationCode)
            {
                TempData[MessageType.Error] = this.Resource("Messages, WrongVerificationCode");
                return View("RequestVerificationCode", Model);
            }

            DateTime timeStamp = user.TotpTimeStamp ?? new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);          
            var diffInSeconds = (DateTime.UtcNow - timeStamp).TotalSeconds;

            if (diffInSeconds > 300)
            {
                TempData[MessageType.Error] = this.Resource("Messages, ExpiredVerificationCode");
                return View("RequestVerificationCode", Model);
            }

            model.TotpIsValid = true;

            return this.LogIn(model);
            
        }
        

        [RequiresPermission("")]
        [AcceptVerbs(HttpVerbs.Post)]
        public void SendVerificationCode(User user, string code)
        {

            if (user != null)
            {

                var url = HttpContext != null ? BaseUrlHelper.GetBaseUrl(HttpContext) : string.Empty;

                // Construimos y enviamos el recordatorio
                var body = this.Resource("Core, VerificationCodeReminderText", code);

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

                var htmlBody = MailNotificationFactory.GetMailBody(values, repository, notifyTemplate, user.DefaultLanguage);

                var subject = this.Resource("Core, VerificationCodeMailSubject");

                var message = new MailMessageData(subject, htmlBody);

                var mailRecipient = new MailAddress(user.FullName, user.Email);
                var mailSender = new MailAddress(string.Empty, MailSettings.Current.MailingMail);

                //#if !DEBUG
                bool result;

                try
                {
                    var send = MessagingService.Send(mailSender, mailRecipient, message, out result);

                    if (!result)
                    {
                        TempData[MessageType.Error] = string.Format("{0} {1}", this.Resource("Messages, SendErrorMessage"), send.Error);
                    }
                    else
                    {
                        StringBuilder succes = new StringBuilder();
                        succes.AppendLine("Se ha enviado un email con el código de verificación a su dirección de correo.");
                       
                        TempData[MessageType.Success] = succes.ToString();
                    }
                }
                catch (Exception)
                {                             
                    TempData[MessageType.Error] = this.Resource("Messages, SendErrorMessage");
                }                

            }

        }



        [RequiresPermission("")]
        public ActionResult Logout()
        {
            MembershipUser user;
            try
            {
                user = Membership.GetUser();
            }
            catch (Exception)
            {
                user = null;
            }

            // Get IP
            var currentIP = "127.0.0.1"; // Localhost, if not hosted

            if (System.Web.Hosting.HostingEnvironment.IsHosted)
            {
                currentIP = this.HttpContext.Request.RealUserHostAddress();
            }

            if (user != null)
            {
                var userDB = userService.GetUser(user.UserName);

                // Log access
                this.auditService.RegisterAccess(userDB, AccessAction.LogOff, true, currentIP, string.Empty);
            }

            if (System.Web.Hosting.HostingEnvironment.IsHosted)
            {
                // Se borra el usuario de la caché
                if (user != null)
                {
                    this.HttpContext.Application.Remove("ecm_" + user.UserName);
                }


                #if !DEBUG
                     this.HttpContext.Application.Remove("ecm_" + HttpContext.User.Identity.Name);
                #endif

                this.sessionContainer.Clear();
                FormsAuthentication.SignOut();  
            }

            return RedirectToAction("Index");
        }

        [RequiresPermission("")]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult RenewPassword(string username)
        {            
            return View("RenewPassword");
        }

        [RequiresPermission("")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult UpdatePassword(string username, string newPassword, string newPasswordConfirmation)
        {
            var loginModel = new LoginViewModel { UserName = username };
            var user = userService.GetUser(username);
            if (string.IsNullOrEmpty(newPassword))
            {
                TempData[MessageType.Error] = this.Resource("Core, WritePassword");

                return View("RenewPassword", loginModel);
            }

            if (newPassword != newPasswordConfirmation)
            {
                TempData[MessageType.Error] = this.Resource("Core, WrongPassword");

                return View("RenewPassword", loginModel);
            }

            if (newPassword.Length < GlobalSettings.Current.PasswordMinLength || newPassword.Length > GlobalSettings.Current.PasswordMaxLength)
            {
                 TempData[MessageType.Error] = this.Resource("Core, PasswordLength", GlobalSettings.Current.PasswordMinLength, GlobalSettings.Current.PasswordMaxLength);

                 return View("RenewPassword", loginModel);
            }
            if (userService.ExistPasswordInTheHistory(user, newPassword))
            {
                TempData[MessageType.Error] = this.Resource("Core, AlreadyExistPassword");

                return View("RenewPassword", loginModel);
            }


            user.Password = newPassword;
            var validateE = new ValidateEventArgs(this);
            userService.OnValidateUser(user, validateE);
            if (validateE.Cancel)
            {
                TempData[MessageType.Error] = validateE.Message;

                return View("RenewPassword", loginModel);
            }

            user.Salt = PasswordHelper.CreateSalt(8);
            user.Password = PasswordHelper.CreatePasswordHash(newPassword, user.Salt);

            //Limpiar el hash para restablecer contraseña
            TemporalDatasUtils.Sessions.ServerVariables.Delete(user.UserName + "_hashNewPassword");

            // Establecemos nueva fecha de caducidad
            var isNullNumber = string.IsNullOrEmpty(user.ExpirationIntervalNumber) || user.ExpirationIntervalNumber == "0";
            user.LogOnExpirationDate = UsersController.GetRecalculatePasswordInterval(user.ExpirationOption, isNullNumber, user.ExpirationIntervalNumber, user.LogOnExpirationDate, true, GlobalSettings.Current.PasswordExpirationDays);
            
            userService.SaveUser(user);

            loginModel.Password = newPassword;

            FormsAuthentication.RedirectFromLoginPage(username, false);

            return View("RenewPassword", loginModel);
        }
        

        [RequiresPermission("")]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult Reminder()
        {
            TempData[MessageType.Info] = this.Resource("Messages, RequestNewPass");

            return View("RequestPassword");
        }

        /// <summary>
        /// Envia la contraseña por email para el recordatorio de contraseña
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        [RequiresPermission("")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult SendPassword(string username)
        {
            var allKeys = HttpContext.Request.Params.AllKeys.Where(x => !x.Contains("_"));
            foreach (var key in allKeys)
            {
                var valueKey = HttpContext.Request.Params[key];
                if (!string.IsNullOrEmpty(valueKey) && (valueKey.ToLower().Contains("when") || valueKey.ToLower().Contains("host_name")  || valueKey.ToLower().Contains("random") || valueKey.ToLower().Contains("select+")))
                {
                    throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
                }
            }

            if (string.IsNullOrEmpty(username))
            {
                TempData[MessageType.Error] = "Debe indicar el nombre de usuario o dirección de correo";

                return View("RequestPassword");
            }

            var user = userService.GetUser(username);

            if (user == null)
            {
                if (ValidationHelpers.IsEmail(username))
                {
                    user = userService.GetUserByMail(username);

                    if (user == null)
                    {
                        TempData[MessageType.Error] = "Su email ingresado no pertenece a la corporacion, por favor comuníquese con el administrador: " + ConfigurationService.GetConfigurationEntry("MailService", "MailWebMaster").Value;
                        return View("RequestPassword");
                    }
                }
                else
                {
                    TempData[MessageType.Error] = "Su usuario ingresado no pertenece a la corporacion, por favor comuníquese con el administrador: " + ConfigurationService.GetConfigurationEntry("MailService", "MailWebMaster").Value;
                    return View("RequestPassword");
                }

            }

            if (user != null)
            {
                if (!user.Enabled)
                {
                    TempData[MessageType.Error] = this.Resource("Messages, UserDisabled") + " " +
                                   this.Resource("Messages, ContactAdmin", MailSettings.Current.WebmasterMail);

                    return View("RequestPassword");
                }
                var isChangeORFortgetPassword = true;

                var configMembershipProviderForChangeOrForgetPassword = ConfigurationService.GetConfigurationEntry("Network", "MembershipProvidersForChangeOrForgetPassword");

                if (configMembershipProviderForChangeOrForgetPassword != null && !string.IsNullOrEmpty(configMembershipProviderForChangeOrForgetPassword.Value) &&
                    !string.IsNullOrEmpty(user.MembershipProviders))
                {
                    var providers = user.MembershipProviders.ToLower().Split(',');

                    var provider = Array.IndexOf(providers, configMembershipProviderForChangeOrForgetPassword.Value.ToLower());

                    isChangeORFortgetPassword = provider >= 0;
                }

                if (isChangeORFortgetPassword)
                {
                    var salt = PasswordHelper.CreateSalt(8);
                    var dateToExpire = DateTime.Now.ToUniversalTime().AddHours(3);
                    TemporalDatasUtils.Sessions.ServerVariables.Set(user.UserName + "_hashNewPassword", salt, user.UserName, dateToExpire);

                    var url = HttpContext != null ? BaseUrlHelper.GetBaseUrl(HttpContext) : string.Empty;

                    // Construimos y enviamos el recordatorio
                    var body = this.Resource("Core, PasswordReminderMailText", string.Format("{0}Login/ResetPassword?userName={1}&hash={2}", url, user.Name, HttpUtility.UrlEncode(salt)));                    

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

                    var htmlBody = MailNotificationFactory.GetMailBody(values, repository, notifyTemplate, user.DefaultLanguage);

                    var subject = this.Resource("Core, PasswordReminderMailSubject");

                    var message = new MailMessageData(subject, htmlBody);

                    var mailRecipient = new MailAddress(user.FullName, user.Email);
                    var mailSender = new MailAddress(string.Empty, MailSettings.Current.MailingMail);

                    //#if !DEBUG
                    bool result;
                    var send = MessagingService.Send(mailSender, mailRecipient, message, out result);

                    if (!result)
                    {
                        TempData[MessageType.Error] = send.Error;
                        return View("RequestPassword");
                    }
                    //#endif
                }
                else
                {
                    TempData[MessageType.Error] = "Su modo de inicio de sesión no tiene permitida esta opción, por favor comuníquese con el administrador " + ConfigurationService.GetConfigurationEntry("MailService", "MailWebMaster").Value;
                    return View("RequestPassword");
                }
            }

            TempData[MessageType.Success] = "Se ha enviado un email con la contraseña a su dirección de correo.";

            return RedirectToAction("Index");
        }
        

        [RequiresPermission("")]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ResetPassword(string username, string hash)
        {
            var loginModel = new LoginViewModel { UserName = username };
            var user = userService.GetUser(username);

            if (user == null)
            {
                TempData[MessageType.Error] = "El usuario no encontrado.";
                return View("Login", loginModel);
            }

            var hashNewPassword = TemporalDatasUtils.Sessions.ServerVariables.Get(user.UserName + "_hashNewPassword", user.UserName);

            if (hashNewPassword.IsNullOrEmpty() || hashNewPassword != hash)
            {
                TempData[MessageType.Error] = "Hash no válido, intente de nuevo recuperar la contraseña.";
                return View("Login", loginModel);
            }

            return View("RenewPassword", loginModel);
        }

        public static bool IsExistReference()
        {
           
             bool exist = false;

             var configurator = ServiceLocator.Current.GetInstance<IConfigurator>();
             var existModuleNotificacion = configurator.RegisterModules().Where(x=>x.AssemblyName.ToLower() == "adapting.notifications").FirstOrDefault();
             if (existModuleNotificacion != null)
             {
                exist = true;

             }

            return exist;
        }

        #region Events

        public static event EventHandler<EventArgs> AfterLogin;

        private void OnAfterLogin(User user, EventArgs e)
        {
            if (AfterLogin != null)
            {
                AfterLogin(user, e);
            }
        }

        #endregion
    }
}
