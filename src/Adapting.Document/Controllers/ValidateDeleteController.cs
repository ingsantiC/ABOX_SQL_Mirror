using System.Web;
using Adapting.Document.Utils;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Document.Controllers
{
    using System;
    using System.IO;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Culture;
    using Core.Contents;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Common.Util;
    using Core.Workflow;
    using Models;
    using Domain;
    using Services;
    using System.Globalization;
    using System.Net;
    using System.Configuration;
    using System.Security.Authentication;
    using Adapting.Common.Providers;
    using Adapting.Core.Membership;
    using Adapting.Common.Messaging;
    using Adapting.Network.Domain.Messaging;
    using Adapting.Network;
    using Adapting.Core.Template;
    using Adapting.Core.Web.Messaging;

    [ManagesEntity("Document")]
    [Area("Document")]
    public class ValidateDeleteController : CommonController
    {
        public IDocumentService DocumentService { get; set; }
        public IContentService ContentService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public IDocumentSettings DocumentSettings { get; set; }
        public IRepositoryService RepositoryService { get; set; }
        public IUserService UserService { get; set; }
      

        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult ValidateCod(string cod,string id)
        {
            string path = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Temp"), $@"Document\DeleteDocuments");
            string fileName = path + "/DeleteDocuments-" + DateTime.Now.ToString("yyyy-MM-dd") + ".txt";


            if (!System.IO.File.Exists(fileName))
            {
                return Content("El archivo no existe.");
            }

            var lines = System.IO.File.ReadAllLines(fileName).ToList();
            

            for (int i = 0; i < lines.Count; i++)
            {
                string[] parts = lines[i].Split(',');

                if (parts.Length != 4) continue; // Línea inválida
                
                string lineCode = parts[1];
                string lineDateStr = parts[2];
                string idstr = parts[3];
               lineCode= lineCode.Replace(" ", "");
                cod= cod.Replace(" ", "");
                idstr = idstr.Replace(" ", "");
                if ( lineCode == cod && idstr == id)
                {
                    if (DateTime.TryParseExact(lineDateStr, "yyyy-MM-dd HH:mm:ss",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime lineDate))
                    {
                        TimeSpan diff = DateTime.Now - lineDate;

                        if (diff.TotalMinutes <= 15)
                        {
                            // Eliminar la línea
                            lines.RemoveAt(i);
                            System.IO.File.WriteAllLines(fileName, lines);
                            return Content("True");                            
                           
                        }
                        else
                        {
                           return Content(this.Resource("Document, ExpiredCodeValidateDelete"));
                            
                        }
                    }
                  
                }
            };

           
            return Content("");
        }
        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult ValidateCodMultiple(string cod, List<string> codigos)
        {
            string path = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Temp"), $@"Document\DeleteDocuments");
            string fileName = path + "/DeleteDocuments-" + DateTime.Now.ToString("yyyy-MM-dd") + ".txt";


            if (!System.IO.File.Exists(fileName))
            {
                return Content("El archivo no existe.");
            }

            var lines = System.IO.File.ReadAllLines(fileName).ToList();


            for (int i = 0; i < lines.Count; i++)
            {
                string[] parts = lines[i].Split(',');

                if (parts.Length != 4) continue; // Línea inválida

                string lineCode = parts[1];
                string lineDateStr = parts[2];
                string codStr = parts[3];
                lineCode = lineCode.Replace(" ", "");
                cod = cod.Replace(" ", "");
                codStr = codStr.Replace(" ", "");

                if (lineCode == cod && codStr.Equals(string.Join("-", codigos)))
                {
                    if (DateTime.TryParseExact(lineDateStr, "yyyy-MM-dd HH:mm:ss",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime lineDate))
                    {
                        TimeSpan diff = DateTime.Now - lineDate;

                        if (diff.TotalMinutes <= 15)
                        {
                            // Eliminar la línea
                            lines.RemoveAt(i);
                            System.IO.File.WriteAllLines(fileName, lines);
                            return Content("True");

                        }
                        else
                        {
                            return Content(this.Resource("Document, ExpiredCodeValidateDelete"));

                        }
                    }

                }
            };


            return Content("");
        }
        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult SolCod(string id, string userid, List<string> codigos)
        {
            string msgError = string.Empty;
            //generamos y guardamos el codigo generado 
            string cod = SaveCode(id,userid,codigos);
            if (id != "Multiple")
            {
                Guid.TryParse(id, out Guid documentid);
                Document doc = DocumentService.GetDocument(documentid);
                //msgError = $"EL usuario '{userid}' esta solicitando codigo para eliminar el documento '{doc.Code}', Este es el codigo para la eliminacion: '{cod}'";
                msgError = string.Format(this.Resource("Document, BodyValidateDelete", userid, doc.Code, cod));
            }
            else
            {
                //msgError = $"EL usuario '{userid}' esta solicitando codigo para eliminar los siguientes documentos: '{string.Join("-", codigos)}', Este es el codigo para la eliminacion: '{cod}'";
                msgError = msgError = string.Format(this.Resource("Document, BodyValidateDeleteMultiple", userid, string.Join(" || ", codigos), cod));
            }
            var role = UserService.GetRole(Role.Admin);
            var user = UserService.FindUsersByRole(role).Where(x=> x.AllowMailing).ToList(); 
            ////Prueba de correo
            
            string mailUser = MailSettings.Current.UserName ?? string.Empty;
            string mailServer = MailSettings.Current.Server ?? string.Empty;
            string mailPassword = MailSettings.Current.Password ?? string.Empty;
            string mailFrom = MailSettings.Current.MailingMail ?? string.Empty;
            
            bool isEnableSsl = MailSettings.Current.IsEnableSsl;
            string port = MailSettings.Current.Port.ToString();

            var answer = SendMailTest(mailServer, mailUser, mailPassword, mailFrom, user, isEnableSsl.ToString(), port, msgError);
            

            return Content(answer.Item2.ToString());
        }
        private string SaveCode(string id,string userid, List<string> codigos)
        {
            
            string path = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Temp"), $@"Document\DeleteDocuments");
            string fileName =path+ "/DeleteDocuments-"+ DateTime.Now.ToString("yyyy-MM-dd") +".txt"; 
            string code =GenerateRandomCode(6);
            string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string line = $"{userid},{code},{date},{id}";
            
            if (!codigos.IsNullOrEmpty() && codigos.Count() != 0)
            {
                line = $"{userid},{code},{date},{string.Join("-", codigos)}";
            }
            
            // Obtener el directorio desde la ruta del archivo
            string directorio = Path.GetDirectoryName(fileName);
            if (!Directory.Exists(directorio))
            {
                Directory.CreateDirectory(directorio);
            }
            // Agrega la línea al archivo, sin borrar las anteriores
            System.IO.File.AppendAllText(fileName, line + Environment.NewLine);
            return code;
        }

        /// <summary>
        /// Obtiene el documento origen, a partir de este se obtendrán las versiones
        /// </summary>
        /// <returns></returns>
        public virtual (string, bool) SendMailTest(string mailServer, string mailUser, string mailPassword, string mailFrom, List<User> mailTo, string isEnableSsl, string port, string body)
        {
            bool isSuccess = true;
            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
            var repository = repositoryService.GetRepository(NetworkModule.TemplateRepository);
            var templateService = ServiceLocator.Current.GetInstance<ITemplateService>();


            var notifyTemplate = templateService.GetDefaultTemplateByEntity(TemplateEntity.Notify);
            var values = new List<TemplateFieldValue>
                                 {
                new TemplateFieldValue(TemplateFieldType.Text, "Body", body),
                 new TemplateFieldValue(TemplateFieldType.Text, "SendDate", DateTime.Now.ToString("yyyy-MM-dd"))

            };
            string subject = this.Resource("Document, SubjectValidateDelete");
            var language = GlobalSettings.Current.AvailableCultures.First();
            var htmlBody = MailNotificationFactory.GetMailBody(values, repository, notifyTemplate, language);
            var message = new MailMessageData(subject, htmlBody);
            List<IMultipleAddress> addres = new List<IMultipleAddress>();

            IMultipleAddress multipleAddress = new UserActrenListAddress(mailTo);
            try
            {
                var messagingService = ServiceLocator.Current.GetInstance<IMessagingService>();
                

                var mailSender = new MailAddress(GlobalSettings.Current.Client, MailSettings.Current.MailingMail);
                TransportSendResult transportSendResult = messagingService.Send(mailSender, multipleAddress, message,  out isSuccess);
                isSuccess = true;
            }           
            catch (Exception ex)
            {
                isSuccess = false;
                return (string.Format(this.Resource("Document, ErrorValidateDelete") + ": {0} ", ex.Message), isSuccess);

            }

            return (this.Resource("Document, OkValidateDelete"), isSuccess);
        }
        private string GenerateRandomCode(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            Random random = new Random();
            char[] code = new char[length];

            for (int i = 0; i < length; i++)
            {
                code[i] = chars[random.Next(chars.Length)];
            }

            return new string(code);
        }

    }  
}
