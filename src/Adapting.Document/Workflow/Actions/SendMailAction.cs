namespace Adapting.Document.Workflow.Actions
{
    using System.Globalization;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Web;

    using Adapting.Core.Portal;

    using Core.Contents;
    using Core.Metadata;
    using Core.Template;
    using Core.Web.Helpers;
    using Core.Web.Messaging;
    using Network;
    using Common.Messaging;
    using Core.Web.Settings;
    using Core.Workflow;
    using Core.Workflow.Actions;
    using Microsoft.Practices.ServiceLocation;
    using Network.Domain.Messaging;
    using ValidationHelpers = Common.Validation.ValidationHelpers;

    [Export(typeof(IWorkflowAction))]
    public class SendMailAction : IWorkflowAction
    {
        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> methodParams)
        {
            var fromEmail = string.Empty;
            var toEmail = string.Empty;
            var subject = string.Empty;
            var body = string.Empty;
            var cetimail = string.Empty;
            var JSON = new Dictionary<string, List<string>>();
            var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();

            foreach (var workflowActionParam in methodParams)
            {
                WorkflowKeyword workflowKeyword = null;

                if (workflowService.IsWorkflowKeyword(workflowActionParam.Value))
                {
                    workflowKeyword = workflowService.GetWorkflowKeyword(context, workflowActionParam.Value);
                }

                switch (workflowActionParam.Name.ToLower())
                {
                    case SendMailActionArguments.From:
                        fromEmail = workflowKeyword != null ? workflowKeyword.Value : workflowActionParam.Value;
                        break;
                    case SendMailActionArguments.To:
                        toEmail = workflowKeyword != null ? workflowKeyword.Value : workflowActionParam.Value;
                        break;
                    case SendMailActionArguments.Subject:
                        subject = workflowKeyword != null ? workflowKeyword.Value : workflowActionParam.Value;
                        break;
                    case SendMailActionArguments.Body:
                        body = workflowKeyword != null ? workflowKeyword.Value : workflowActionParam.Value;
                        break;
                    case SendMailActionArguments.Certimail:
                        JSON.Add("CC", new List<string>() { workflowActionParam.Value });
                        break;
                }
            }
            
            if (!string.IsNullOrEmpty(fromEmail) && !string.IsNullOrEmpty(toEmail))
            {
                var url = HttpContext.Current != null ? BaseUrlHelper.GetBaseUrl(HttpContext.Current) : string.Empty;

                var messagingService = ServiceLocator.Current.GetInstance<IMessagingService>();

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

                var siteView = context.HttpContext != null
                        ? context.HttpContext.Items[HttpContextKeys.SiteView] as SiteView ?? SiteViewHelpers.GetSiteViewFromUrl(context.HttpContext)
                        : SiteViewHelpers.GetDefaultSiteView();

                var htmlBody = MailNotificationFactory.GetMailBody(values, repository, notifyTemplate, siteView.DefaultLanguage);                

                var message = new MailMessageData(subject, htmlBody);

                var mailRecipient = new MailAddress(string.Empty, toEmail);
                var mailSender = new MailAddress(string.Empty, fromEmail);
                List<Guid> content = new List<Guid>()
                {
                    (context.Content as StaticContent).Id
                };

                messagingService.Send(mailSender, mailRecipient, message,JSON,content,out bool sucess);                
            }

            return new WorkflowResult(true);
        }
       
        /// <summary>
        /// Valida que la acción del xml esta bien definida
        /// <code>
        ///     <action type="SendMail">
        ///		</action>
        /// </code>
        /// </summary>
        /// <returns></returns>
        public WorkflowResult Validate(WorkflowAction action)
        {
            var errorMessage = string.Empty;

            if (action.WorkflowParams == null || action.WorkflowParams.Count == 0)
            {
                errorMessage = "La acción \"SendMail\" requiere dos parámetros: \"from\" y \"to\".";
                
                return new WorkflowResult(false, errorMessage);      
            }

            var toParam = false;
            var fromParam = false;
            var subjectParam = false;
            var bodyParam = false;

            var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();

            foreach (var actionParam in action.WorkflowParams)
            {
                if (actionParam.Name == SendMailActionArguments.To)
                {
                    toParam = true;

                    if (workflowService.IsWorkflowKeyword(actionParam.Value)) continue;

                    if (!ValidationHelpers.IsEmail(actionParam.Value))
                    {
                        errorMessage = "Debe indicar un email válido en el parámetro \"to\" de la acción \"SendMail\"";
                        return new WorkflowResult(false, errorMessage);
                    }
                    continue;
                }

                if (actionParam.Name == SendMailActionArguments.From)
                {
                    fromParam = true;

                    if (workflowService.IsWorkflowKeyword(actionParam.Value)) continue;

                    if (!ValidationHelpers.IsEmail(actionParam.Value))
                    {
                        errorMessage = "Debe indicar un email válido en el parámetro \"from\" de la acción \"SendMail\"";
                        return new WorkflowResult(false, errorMessage);
                    }
                    continue;
                }

                if (actionParam.Name == SendMailActionArguments.Subject)
                {
                    subjectParam = true;
                    continue;
                }

                if (actionParam.Name == SendMailActionArguments.Body)
                {
                    bodyParam = true;
                }
            }

            if (!toParam)
            {
                errorMessage = "Debe indicar el parámetro \"to\" en la acción \"SendMail\"";
                return new WorkflowResult(false,
                                               errorMessage);
            }

            if (!fromParam)
            {
                errorMessage = "Debe indicar el parámetro \"from\" en la acción \"SendMail\"";
                return new WorkflowResult(false,
                                               errorMessage);
            }

            if (!subjectParam)
            {
                errorMessage = "Debe indicar el parámetro \"subject\" en la acción \"SendMail\"";
                return new WorkflowResult(false,
                                               errorMessage);
            }

            if (!bodyParam)
            {
                errorMessage = "Debe indicar el parámetro \"body\" en la acción \"SendMail\"";
                return new WorkflowResult(false, errorMessage);
            }

            return new WorkflowResult(true, errorMessage);
        }

        public string GetDescription()
        {
            return "Envía un correo electrónico utilizando la plantilla por defecto para las notificaciones. El servidor de correo será el que esté configurado en abox.";
        }

        public string GetDisplayName()
        {
            return "Enviar email";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>
                       {
                           new WorkflowArgumentInfo(SendMailActionArguments.From, "Emisor", "Emisor del correo", 1, 1, FieldType.Email, true),
                           new WorkflowArgumentInfo(SendMailActionArguments.To, "Receptor", "Destinatario del correo", 1, 1, FieldType.Email, true),
                           new WorkflowArgumentInfo(SendMailActionArguments.Subject, "Asunto", "Asunto del correo", 1, 1, FieldType.String, true),
                           new WorkflowArgumentInfo(SendMailActionArguments.Body, "Cuerpo", "Contenido del correo", 1, 1, FieldType.String, true)
                       };
        }
    }

    internal class SendMailActionArguments
    {
        public const string From = "from";
        public const string To = "to";
        public const string Subject = "subject";
        public const string Body = "body";
        public const string Certimail = "certimail";
    }
}
