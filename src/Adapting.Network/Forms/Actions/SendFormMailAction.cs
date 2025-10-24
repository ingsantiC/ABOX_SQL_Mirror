namespace Adapting.Network.Forms.Actions
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Text;
    using System.Web;
    using Common.BaseResults;
    using Core.Contents;
    using Core.Forms;
    using Core.Forms.Actions;
    using Common.Messaging;
    using Core.Template;
    using Core.Web.Helpers;
    using Core.Web.Messaging;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Network;
    using Domain.Messaging;
    using Properties;


    /// <summary>
    /// Muestra un mensaje de texto al ejecutar la acción del workflow
    /// </summary>
    [Export(typeof(IFormAction))]   
    public class SendFormMailAction : IFormAction
    {
        public BaseResult Execute(FormActionContextBase context, IList<FormActionParam> actionParams)
        {
            var fromEmail = string.Empty;
            var toEmail = string.Empty;
            var subject = string.Empty;
            var body = new StringBuilder();
            
            foreach (var formActionParam in actionParams)
            {
                switch (formActionParam.Name)
                {
                    case "from":
                        fromEmail = formActionParam.Value;
                        break;
                    case "to":
                        toEmail = formActionParam.Value;
                        break;
                    case "subject":
                        subject = formActionParam.Value;
                        break;
                }
            }

            foreach (var formFieldValue in context.FormFieldValues)
            {
                body.AppendFormat("<b>{0}</b>: {1}", formFieldValue.Key.Name.SingleString, formFieldValue.Value);
                body.Append("</br>");
            }
            
            if (!string.IsNullOrEmpty(fromEmail) && !string.IsNullOrEmpty(toEmail))
            {
                var url = HttpContext.Current != null ? string.Format("{0}://{1}{2}", HttpContext.Current.Request.Url.Scheme, HttpContext.Current.Request.Url.Authority, HttpContext.Current.Request.ApplicationPath) : string.Empty;

                var messagingService = ServiceLocator.Current.GetInstance<IMessagingService>();

                var values = new List<TemplateFieldValue>
                                 {
                                     new TemplateFieldValue(TemplateFieldType.Text, "Body", body.ToString()),
                                     new TemplateFieldValue(TemplateFieldType.Text, "ClientName", GlobalSettings.Current.Client),
                                     new TemplateFieldValue(TemplateFieldType.Text, "ClientMail", MailSettings.Current.ContactMail),
                                     new TemplateFieldValue(TemplateFieldType.Date, "SendDate", DateTime.Now.ToLocalTime().ToString()),
                                     new TemplateFieldValue(TemplateFieldType.Text, "Url", url)
                                 };

                var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

                var repository = repositoryService.GetRepository(NetworkModule.TemplateRepository);

                var templateService = ServiceLocator.Current.GetInstance<ITemplateService>();

                var notifyTemplate = templateService.GetDefaultTemplateByEntity(TemplateEntity.Notify);

                var siteView = context.HttpContext != null ? SiteViewHelpers.GetSiteViewFromUrl(context.HttpContext) : SiteViewHelpers.GetDefaultSiteView();

                var htmlBody = MailNotificationFactory.GetMailBody(values, repository, notifyTemplate, siteView.DefaultLanguage);

                
                var message = new MailMessageData(subject, htmlBody);

                var mailRecipient = new MailAddress(string.Empty, toEmail);
                var mailSender = new MailAddress(string.Empty, fromEmail);

                bool sent =false;

                messagingService.Send(mailSender,mailRecipient,message, out sent);

                if (sent)
                {
                    return new BaseResult(true, "El mail se ha enviado con éxito", context.HttpContext.Request.UrlReferrer.ToString());
                }
            }

            return new BaseResult(false, Resources.NotSendMail);
        }

        public BaseResult Validate(FormAction formAction)
        {
            throw new System.NotImplementedException();
        }

        public string GetDescription()
        {
            return "Envia un mail con los campos del formulario";
        }
    }
}
