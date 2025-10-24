using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using Adapting.Common.Messaging;
using Adapting.Core.Contents;
using Adapting.Core.Messaging;
using Adapting.Core.Template;
using Adapting.Core.Web.Helpers;
using Adapting.Core.Web.Messaging;
using Adapting.Core.Web.Settings;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Domain
{
    public class SendServiceMessage : IMessageData
    {
            private IList<Attachment> attachments;
            private readonly string body;
            public string subject;
            public string Subject
            {
                get
                {
                    return subject;
                }
            }
            public string Body
            {
                get
                {
                    return body;
                }
            }
            public SendServiceMessage(HttpContextBase context, string subject, string body, IEnumerable<Service> services, string language)
            {
                this.subject = subject;
                string baseUrl = BaseUrlHelper.GetBaseUrl(context);
                var list1 = new List<TemplateFieldValue>
                    {
                        new TemplateFieldValue("Text", "Url", baseUrl),
                        new TemplateFieldValue("Text", "ClientName", GlobalSettings.Current.Client),
                        new TemplateFieldValue("Text", "ClientMail", MailSettings.Current.ContactMail)
                    };
                List<TemplateFieldValue> list2 = list1;
                DateTime dateTime = DateTime.Now;
                dateTime = dateTime.ToLocalTime();
                string str = dateTime.ToString((IFormatProvider)CultureInfo.InvariantCulture);
                var templateFieldValue = new TemplateFieldValue("Date", "SendDate", str);
                list2.Add(templateFieldValue);
                list1.Add(new TemplateFieldValue("Memo", "Body", body));
                List<TemplateFieldValue> list3 = list1;
                var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
                FileRepository repository = repositoryService.GetRepository("Templates");
                Template templateByEntity = (ServiceLocator.Current.GetInstance<ITemplateService>()).GetDefaultTemplateByEntity(TemplateEntity.Notify);
                this.body = MailNotificationFactory.GetMailBody(list3, repository, templateByEntity, language);
            }
        }
    
}
