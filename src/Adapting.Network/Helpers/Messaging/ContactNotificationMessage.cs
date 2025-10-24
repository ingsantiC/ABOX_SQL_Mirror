namespace Adapting.Network.Helpers.Messaging
{
    using System.Globalization;
    using System.Web;

    using Adapting.Core.Portal;

    using Common.Messaging;
    using System;
    using System.Collections.Generic;
    using Core.Contents;
    using Core.Template;
    using Core.Web.Helpers;
    using Core.Web.Messaging;
    using Core.Web.Settings;
    using Models;
    using Microsoft.Practices.ServiceLocation;

    public class ContactNotificationMessage : IMessageData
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

        public ContactNotificationMessage(HttpContextBase context, string subject, ContactFormViewModel model)
        {
            this.subject = subject;

            var url = BaseUrlHelper.GetBaseUrl(context);

            var values = new List<TemplateFieldValue>
                         {                             
                             new TemplateFieldValue(TemplateFieldType.Text, "Url", url),
                             new TemplateFieldValue(TemplateFieldType.Text, "ClientName", GlobalSettings.Current.Client), 
                             new TemplateFieldValue(TemplateFieldType.Text, "ClientMail", MailSettings.Current.ContactMail),
                             new TemplateFieldValue(TemplateFieldType.Date, "SendDate", DateTime.Now.ToLocalTime().ToString(CultureInfo.InvariantCulture)),
                             new TemplateFieldValue(TemplateFieldType.Text, "FirstName",model.Item.FirstName),
                             new TemplateFieldValue(TemplateFieldType.Text, "LastName", model.Item.LastName),
                             new TemplateFieldValue(TemplateFieldType.Text, "Mail",model.Item.Email),
                             new TemplateFieldValue(TemplateFieldType.Text, "Subject",model.ContactComent.Subject),
                             new TemplateFieldValue(TemplateFieldType.Text,"Description", model.ContactComent.Text),
                             new TemplateFieldValue(TemplateFieldType.Date, "FormCommentDate",model.ContactComent.Date.ToLocalTime().ToString())
                         };

           var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

            var repository = repositoryService.GetRepository(NetworkModule.TemplateRepository);

            var templateService = ServiceLocator.Current.GetInstance<ITemplateService>();

            var contactTemplate = templateService.GetDefaultTemplateByEntity(TemplateEntity.Contact);

            var siteView = HttpContext.Current.Items[HttpContextKeys.SiteView] as SiteView ?? SiteViewHelpers.GetSiteViewFromUrl(context);

            this.body = MailNotificationFactory.GetMailBody(values, repository, contactTemplate, siteView.DefaultLanguage);
        }
    }
}
