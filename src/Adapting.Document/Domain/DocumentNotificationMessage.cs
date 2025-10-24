namespace Adapting.Document.Domain
{
    using System.Globalization;
    using System;
    using System.Collections.Generic;
    using System.Web;

    using Adapting.Core.Web.Helpers;

    using Core.Contents;
    using Core.Template;
    using Core.Web.Messaging;
    using Network;
    using Common.Messaging;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;

    public class DocumentNotificationMessage : IMessageData
    {
        private readonly string subject;
        private readonly string body;

        public string Subject
        {
            get { return subject; }
        }

        public string Body
        {
            get { return body; }
        }

        public DocumentNotificationMessage(HttpContextBase context, string subject, string body, string language)
        {
            this.subject = subject;

            var url = BaseUrlHelper.GetBaseUrl(context);

            var values = new List<TemplateFieldValue>
                         {                             
                             new TemplateFieldValue(TemplateFieldType.Text, "Url", url),
                             new TemplateFieldValue(TemplateFieldType.Text, "ClientName", GlobalSettings.Current.Client), 
                             new TemplateFieldValue(TemplateFieldType.Text, "ClientMail", MailSettings.Current.ContactMail),
                             new TemplateFieldValue(TemplateFieldType.Date, "SendDate", DateTime.Now.ToLocalTime().ToString(CultureInfo.InvariantCulture)),
                             new TemplateFieldValue(TemplateFieldType.Memo, "Body", body),                             
                         };

            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

            var repository = repositoryService.GetRepository(NetworkModule.TemplateRepository);

            var templateService = ServiceLocator.Current.GetInstance<ITemplateService>();

            var notifyTemplate = templateService.GetDefaultTemplateByEntity(TemplateEntity.Notify);

            this.body = MailNotificationFactory.GetMailBody(values,repository, notifyTemplate,language);
        }
    }
}