using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using Adapting.Common.Messaging;
using Adapting.Common.Messaging.Impl;
using Adapting.Core.Contents;
using Adapting.Core.Template;
using Adapting.Core.Web.Helpers;
using Adapting.Core.Web.Messaging;
using Adapting.Core.Web.Settings;
using Adapting.Network;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Domain
{
    public class ServiceNotificationMessage: IMessageData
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
        public ServiceNotificationMessage(HttpContextBase context, string subject, string body, string language)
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
        public static string GetMailBody(IList<TemplateFieldValue> values, FileRepository repository, Template template, string language)
        {
            if (values == null)
                throw new ArgumentException("Los Argumentos son nulos");
            if (template != null)
            {
                var file1 = Enumerable.FirstOrDefault<Adapting.Core.Contents.File>(Enumerable.Where<Adapting.Core.Contents.File>((IEnumerable<Adapting.Core.Contents.File>)template.TemplateFiles, (Func<Adapting.Core.Contents.File, bool>)(x => x.Language == language)));
                if (file1 != null)
                    return HtmlTemplateEngine.ApplyTemplate(Path.Combine(repository.RootPath, file1.Path), values);
                string defaultCulture = GlobalSettings.Current.AvailableCultures[0];
                var file2 = Enumerable.FirstOrDefault<Adapting.Core.Contents.File>(Enumerable.Where<Adapting.Core.Contents.File>((IEnumerable<Adapting.Core.Contents.File>)template.TemplateFiles, (Func<Adapting.Core.Contents.File, bool>)(x => x.Language == defaultCulture)));
                if (file2 != null)
                    return HtmlTemplateEngine.ApplyTemplate(Path.Combine(repository.RootPath, file2.Path), values);
            }
            return string.Empty;
        }
    }
}
