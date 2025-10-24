using System.Configuration;
using System.Net.Security;
using System.Security.Authentication;
using Adapting.Core.Web.Helpers;

namespace Adapting.Network.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Mail;
    using System.Security.Cryptography.X509Certificates;
    using System.Web.Mvc;

    using Adapting.Common.Validation;

    using Core.Application;
    using Core.Portal;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Settings;
    using Web.Models.Portal;
    using Common.Attributes;
    using Common.Data;
    using Common.Interfaces;
    using Common.Util;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Core.Template;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Providers;
    using Models;

    [Area("Network")]
    [ManagesEntity("Configuration")]
    public class ConfigurationController : CommonController<ConfigurationViewModel, Guid>
    {
        private readonly string[] Keys = new[] { "network", "document", "workflow", "cms", "mailservice", "mailoutservice" };

        public IConfigurationService ConfigurationService { get; set; }
        public IUserService UserService { get; set; }
        public ISiteService SiteService { get; set; }
        public IRepositoryService RepositoryService { get; set; }
        public ITemplateService TemplateService { get; set; }

        public IModuleProvider ModuleProvider { get; set; }
        public IRepository<IModule> ModuleRepository { get; set; }

        [AcceptVerbs("GET")]
        [RequiresPermission("Edit")]
        [IsVisible]
        public ActionResult AdminPanel()
        {
            if (!HttpContext.User.IsInRole(Role.SuperUser) && !HttpContext.User.IsInRole(Role.Partner) && !HttpContext.User.IsInRole(Role.Admin))
            {
                TempData["error"] = this.Resource("Messages, DeniedPermission");

                return this.RedirectToAction("Authorization", "Errors");
            }

            IEnumerable<ConfigurationEntry> entries = null;
            if (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))
            {
                entries = ConfigurationService.GetAdminConfigurationEntries().OrderBy(e => e.Section).ThenBy(e => e.Keyword);
            }
            else
            {
                entries = ConfigurationService.GetAdminConfigurationEntries().OrderBy(e => e.Section).ThenBy(e => e.Keyword).Where(e => e.Admin);
            }

            LoadModel(entries);

            SetAdminPageInfo();

            return View("AdminPanel", Model);
        }

        [AcceptVerbs("GET")]
        [RequiresPermission("Edit")]
        public ActionResult PartnerPanel()
        {
            if (!HttpContext.User.IsInRole(Role.SuperUser) && !HttpContext.User.IsInRole(Role.Partner) && !HttpContext.User.IsInRole(Role.Admin))
            {
                TempData[MessageType.Error] = this.Resource("Messages, DeniedPermission");

                return this.RedirectToAction("Authorization", "Errors");
            }
            IEnumerable<ConfigurationEntry> entries = null;
            if (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))
            {
                entries = ConfigurationService.GetPartnerConfigurationEntries().OrderBy(e => e.Section).ThenBy(e => e.Keyword);
            }
            else
            {
                entries = ConfigurationService.GetPartnerConfigurationEntries().OrderBy(e => e.Section).ThenBy(e => e.Keyword).Where(e => e.Admin);
            }
            LoadModel(entries);
            SetPartnerPageInfo();

            return View("PartnerPanel", Model);
        }

        private void SetAdminPageInfo()
        {
            Model.PageInfo = new PageInfo
            {
                Title = this.Resource("Core, AdminConfigurationPanel")
            };
        }

        private void SetPartnerPageInfo()
        {
            Model.PageInfo = new PageInfo
            {
                Title = this.Resource("Core, PartnerConfigurationPanel")
            };
        }

        [ActionName("AdminPanel"), AcceptVerbs("POST")]
        [RequiresPermission("Edit")]
        public ActionResult UpdateAdminPanel(FormCollection form)
        {
            if (!HttpContext.User.IsInRole(Role.SuperUser) && !HttpContext.User.IsInRole(Role.Partner) && !HttpContext.User.IsInRole(Role.Admin))
            {
                TempData[MessageType.Error] = this.Resource("Messages, DeniedPermission");

                return this.RedirectToAction("Authorization", "Errors");
            }

            this.Form = form;

            var entries = ConfigurationService.GetAdminConfigurationEntries();

            LoadModel(entries);

            BindModel();

            foreach (var section in Model.ConfigurationSections)
            {
                foreach (var item in section.Value)
                {
                    ConfigurationService.UpdateConfigurationEntry(item);
                }
            }

            // Llama al evento
            OnAfterConfigurationUpdate(new EventArgs());

            SetAdminPageInfo();

            TempData[MessageType.Success] = "Configuración actualizada.";

            return View("AdminPanel", Model);
        }

        [ActionName("PartnerPanel"), AcceptVerbs("POST")]
        [RequiresPermission("Edit")]
        public ActionResult UpdatePartnerPanel(FormCollection form)
        {
            if (!HttpContext.User.IsInRole(Role.SuperUser) && !HttpContext.User.IsInRole(Role.Partner) && !HttpContext.User.IsInRole(Role.Admin))
            {
                TempData[MessageType.Error] = this.Resource("Messages, DeniedPermission");

                return this.RedirectToAction("Authorization", "Errors");
            }

            this.Form = form;

            var entries = ConfigurationService.GetPartnerConfigurationEntries();

            LoadModel(entries);

            BindModel();

            foreach (var section in Model.ConfigurationSections)
            {
                foreach (var item in section.Value)
                {
                    ConfigurationService.UpdateConfigurationEntry(item);
                }
            }

            // Llama al evento
            OnAfterConfigurationUpdate(new EventArgs());

            SetPartnerPageInfo();

            TempData["success"] = "Configuración actualizada.";

            return View("PartnerPanel", Model);
        }

        protected void LoadModel(IEnumerable<ConfigurationEntry> entries)
        {
            Model.ConfigurationSections = new Dictionary<string, IList<ConfigurationEntry>>();

            foreach (var key in Keys)
            {
                Model.ConfigurationSections.Add(key, entries.Where(x => x.Section.ToLower() == key).ToList());
            }

            Model.SiteViews = SiteService.FindAllSiteViews();
        }

        protected override void BindModel()
        {
            base.BindModel();

            Model.ConfigurationSections = new Dictionary<string, IList<ConfigurationEntry>>();

            foreach (var key in Keys)
            {
                Model.ConfigurationSections.Add(key, new List<ConfigurationEntry>());
            }

            foreach (var key in this.Form.AllKeys)
            {
                var pair = key.Split('.');

                if (pair.Length > 1)
                {
                    var entry = ConfigurationService.GetConfigurationEntry(pair[0], pair[1]);
                    if (entry.Format == FieldType.RoleLink)
                    {

                        entry.Value = this.Form[key].Trim(',').Split(',').Aggregate("", (current, users) => current + ("," + UserService.GetRole(Guid.TryParse(users, out var user) ? user : Guid.Empty)?.Code)).Trim(',');
                        entry.Value += ",";
                    }
                    else
                    {
                        entry.Value = entry.Format == FieldType.Boolean ? this.Form[key].Split(',')[0] : this.Form[key];
                    }


                    Model.ConfigurationSections[entry.Section.ToLower()].Add(entry);
                }
            }
        }

        /// <summary>
        /// Comprueba permisos de escritura en las principales rutas del ecm
        /// </summary>
        /// <returns></returns>
        [RequiresPermission("View")]
        [IsVisible]
        public ActionResult CheckBasics()
        {
            var model = new CheckBasicsModel();

            var pageInfo = new PageInfo
            {
                Title = "Comprobaciones de configuración básicas"
            };

            model.PageInfo = pageInfo;

            // Comprobación de repositorios
            var repositories = RepositoryService.FindAllRepositories();

            foreach (var repository in repositories)
            {
                var result = repository.Value.CheckRepositoryPermissions();

                model.RepositoryPermission.Add(new RepositoryPermission { RepositoryName = repository.Key, IsSuccess = result.Key, ErrorMessage = result.Value });
            }

            // Comprobación de plantillas
            var notifyTemplates = TemplateService.FindAllTemplatesByEntity(TemplateEntity.Notify);

            if (notifyTemplates.Any())
            {
                var templateDefault = notifyTemplates.FirstOrDefault(x => x.IsDefault);
                model.NotifyTemplateId = templateDefault != null ? templateDefault.Id.ToString() : notifyTemplates[0].Id.ToString();
            }

            // Revisión de filtros
            model.FilterInformation = CheckFilters();

            //Información del sistema
            model.SistemInformation = GetSistemInformation();

            //Chekeo básico de usuario
            webServiceUserTest(model.UserChecks);

            return View("Checks", model);
        }

        public SistemInformation GetSistemInformation()
        {
            var repository = RepositoryService.GetRepository(FileRepository.DataRepository);

            if (!repository.IsUnc)
            {
                var letter = repository.RootPath.Substring(0, 1);

                var freeSpace = (HardDiskHelper.GetDiskFreeSpace(letter) / 1024) / 1024;
                var totalSize = (HardDiskHelper.GetDiskSize(letter) / 1024) / 1024;
                var sistemInformation = new SistemInformation(totalSize, freeSpace);
                return sistemInformation;
            }
            return null;
        }

        /// <summary>
        /// Envia un correo de prueba para validar que funciona el servidor de correo
        /// </summary>
        /// <returns></returns>
        [RequiresPermission("View")]
        [IsVisible]
        public ActionResult SendMailTest(string mailServer, string mailUser, string mailPassword, string mailFrom, string mailTo, string isEnableSsl, string port)
        {
            var model = new SendMailTestModel { PageInfo = new PageInfo { Title = "Página para pruebas de envio de correos" } };

            if (string.IsNullOrEmpty(isEnableSsl))
            {
                model.EnableSslHasValue = MailSettings.Current.IsEnableSsl;
            }

            int numPort;
            model.Port = int.TryParse(port, out numPort) ? numPort : MailSettings.Current.Port;

            if (string.IsNullOrEmpty(mailServer))
            {
                return View("MailTest", model);
            }

            model.MailServer = mailServer;

            var smtpClient = new SmtpClient(mailServer, model.Port);
            var mailMessage = new MailMessage();

            if (string.IsNullOrEmpty(mailFrom) || !ValidationHelpers.IsEmail(mailFrom)
                || string.IsNullOrEmpty(mailTo) || !ValidationHelpers.IsEmail(mailTo))
            {
                TempData[MessageType.Error] = "Se deben indicar un emisor y un receptor válidos";

                return View("MailTest", model);
            }

            model.MailFrom = mailFrom;
            model.MailTo = mailTo;

            var fromAddress = new MailAddress(mailFrom);

            mailMessage.From = fromAddress;

            mailMessage.To.Add(mailTo);

            mailMessage.Subject = "Correo de prueba desde Abox";
            mailMessage.Body = "La configuración del servidor de correo es correcta!";

            if (!string.IsNullOrEmpty(mailUser) && !string.IsNullOrEmpty(mailPassword))
            {
                smtpClient.Credentials = new NetworkCredential(mailUser, mailPassword);

                model.MailUser = mailUser;
                model.MailPassword = mailPassword;
            }

            bool IsEnableSsl;

            bool.TryParse(isEnableSsl, out IsEnableSsl);


            if (IsEnableSsl)
            {
                smtpClient.EnableSsl = true;

                model.EnableSslHasValue = true;
            }
            var appSettings = ConfigurationManager.AppSettings;
            if (appSettings.HasKeys())
            {
                string[] smtpCertificateEmail = appSettings.GetValues("smtpCertificateEmail");

                if (smtpCertificateEmail != null)
                {
                    var config = smtpCertificateEmail[0];
                    if (!string.IsNullOrEmpty(config))
                    {
                        if (config.ToLower() == "true")
                        {
                            ServicePointManager.ServerCertificateValidationCallback = delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors errors) { return true; };
                        }
                    }

                }
            }


            bool isSuccess = true;

            try
            {
                smtpClient.Send(mailMessage);
            }
            catch (SmtpFailedRecipientsException ex)
            {
                isSuccess = false;
                TempData[MessageType.Error] = "Recipient Error: " + ex.StatusCode;
            }
            catch (SmtpException ex)
            {
                isSuccess = false;
                TempData[MessageType.Error] = "Error: " + ex.StatusCode;
            }
            catch (AuthenticationException ex)
            {
                isSuccess = false;
                TempData[MessageType.Error] = string.Format("Authentication Error : {0} ", ex.Message);
            }
            if (isSuccess)
            {
                TempData[MessageType.Success] = "Correo enviado con éxito.";
            }

            return View("MailTest", model);
        }

        /// <summary>
        /// Acción que provoca un error de programación para ver como salen los errores 500
        /// </summary>
        /// <returns></returns>
        [RequiresPermission("")]
        public ActionResult TestError500()
        {
            throw new DivideByZeroException();
        }

        [RequiresPermission("View")]
        public ActionResult ShowVersion()
        {
            var model = new VersionViewModel();

            var vars = HttpContext.Request.ServerVariables;

            model.MachineName = Environment.MachineName;
            model.OSVersion = Environment.OSVersion.ToString();
            model.Processors = Environment.ProcessorCount;
            model.NetVersion = Environment.Version.ToString();

            model.Variables = (from key in vars.AllKeys select new { Key = key, Value = vars[key] }).ToDictionary(x => x.Key, x => x.Value);

            model.Modules = (from m in ModuleRepository.FindAll() select new { Key = m.Name, Value = m.GetType().Assembly }).ToDictionary(x => x.Key, x => x.Value);

            return View("Version", model);
        }

        #region Events

        public static event EventHandler<EventArgs> AfterConfigurationUpdate;

        private void OnAfterConfigurationUpdate(EventArgs e)
        {
            if (AfterConfigurationUpdate != null)
            {
                AfterConfigurationUpdate(null, e);
            }
        }

        #endregion

        private IList<FilterInformation> CheckFilters()
        {
            var list = new List<FilterInformation>();

            var extensions = new[] { ".pdf", ".docx" };

            foreach (var extension in extensions)
            {
                list.Add(Core.Web.Search.IFilter.FilterLoader.IsFilterInstalled(extension)
                             ? new FilterInformation(extension, true)
                             : new FilterInformation(extension, false));
            }

            return list;
        }

        private void webServiceUserTest(IList<UserCheckBasic> userChecks)
        {
            //Prueba webservices
            WebClient client = new WebClient();
            var baseUrl = BaseUrlHelper.GetBaseUrl(HttpContext);
            try
            {
                var networkWebServiceTest = client.OpenRead(baseUrl + "network-api.svc?wsdl");
                userChecks.Add(new UserCheckBasic { CheckName = "Servicio Web para capturadoras (Base)", ErrorMessage = "", IsSuccess = networkWebServiceTest != null && networkWebServiceTest.CanRead });
            }
            catch (Exception)
            {
                userChecks.Add(new UserCheckBasic { CheckName = "Servicio Web para capturadoras (Base)", ErrorMessage = "", IsSuccess = false });
            }

            try
            {
                var documentWebServiceTest = client.OpenRead(baseUrl + "document-api.svc?wsdl");
                userChecks.Add(new UserCheckBasic { CheckName = "Servicio Web para capturadoras (Documentos)", ErrorMessage = "", IsSuccess = documentWebServiceTest != null && documentWebServiceTest.CanRead });
            }
            catch (Exception e)
            {
                userChecks.Add(new UserCheckBasic { CheckName = "Servicio Web para capturadoras (Documentos)", ErrorMessage = e.Message, IsSuccess = false });
            }

            try
            {
                userChecks.Add(new UserCheckBasic { CheckName = "Conexión a la base de datos", ErrorMessage = "Base de datos vacía.", IsSuccess = ConfigurationService.FindAllConfigurationEntries().Any() });
            }
            catch (Exception e)
            {
                userChecks.Add(new UserCheckBasic { CheckName = "Conexión a la base de datos", ErrorMessage = e.Message, IsSuccess = false });
            }

            client.Dispose();
        }

        [RequiresPermission("View")]
        public ActionResult CheckBasicUser()
        {
            var model = new CheckBasicsModel();

            var pageInfo = new PageInfo
            {
                Title = "Comprobaciones de configuración básicas"
            };

            model.PageInfo = pageInfo;

            webServiceUserTest(model.UserChecks);

            return View("UserChecks", model);
        }

        /// <summary>
        /// Envia un correo de prueba para validar que funciona el servidor de correo
        /// </summary>
        /// <returns></returns>
        [RequiresPermission("")]
        public JsonResult SendMailTestAjax(string mailTo)
        {
            var isEnableSsl = MailSettings.Current.IsEnableSsl;
            int numPort = MailSettings.Current.Port;
            var mailServer = MailSettings.Current.Server;
            var mailUser = MailSettings.Current.UserName;
            var mailPassword = MailSettings.Current.Password;
            var mailFrom = MailSettings.Current.MailingMail;

            if (numPort <= 0)
            {
                return Json(new { error = true, reason = "No se ha establecido el puerto." });
            }

            if (string.IsNullOrWhiteSpace(mailTo) || !ValidationHelpers.IsEmail(mailTo))
            {
                return Json(new { error = true, reason = "Se deben indicar un correo válido." });
            }

            if (string.IsNullOrWhiteSpace(mailFrom) || !ValidationHelpers.IsEmail(mailFrom))
            {
                return Json(new { error = true, reason = "No se ha establecido un correo emisor válido." });
            }

            if (string.IsNullOrWhiteSpace(mailServer))
            {
                return Json(new { error = true, reason = "No se ha establecido el servidor de correos." });
            }

            var smtpClient = new SmtpClient(mailServer, numPort);
            var mailMessage = new MailMessage();

            var fromAddress = new MailAddress(mailFrom);

            mailMessage.From = fromAddress;

            mailMessage.To.Add(mailTo);

            mailMessage.Subject = "Correo de prueba desde Abox";
            mailMessage.Body = "La configuración del servidor de correo es correcta!";

            if (!string.IsNullOrEmpty(mailUser) && !string.IsNullOrEmpty(mailPassword))
            {
                smtpClient.Credentials = new NetworkCredential(mailUser, mailPassword);
            }

            if (isEnableSsl)
            {
                smtpClient.EnableSsl = true;
            }

            var appSettings = ConfigurationManager.AppSettings;
            if (appSettings.HasKeys())
            {
                string[] smtpCertificateEmail = appSettings.GetValues("smtpCertificateEmail");

                if (smtpCertificateEmail != null)
                {
                    var config = smtpCertificateEmail[0];
                    if (!string.IsNullOrEmpty(config))
                    {
                        if (config.ToLower() == "true")
                        {
                            ServicePointManager.ServerCertificateValidationCallback = delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors errors) { return true; };
                        }
                    }

                }
            }

            bool isSuccess = true;
            var reason = "";
            try
            {
                smtpClient.Send(mailMessage);
            }
            catch (SmtpFailedRecipientsException ex)
            {
                isSuccess = false;
                reason = "Recipient Error: " + ex.StatusCode;
            }
            catch (SmtpException ex)
            {
                isSuccess = false;
                reason = "Error: " + ex.StatusCode;
            }
            catch (AuthenticationException ex)
            {
                isSuccess = false;
                reason = string.Format("Authentication Error : {0} ", ex.Message);
            }
            if (isSuccess)
            {
                reason = "Correo enviado con éxito.";
            }

            return Json(new { error = !isSuccess, reason });
        }

    }
}
