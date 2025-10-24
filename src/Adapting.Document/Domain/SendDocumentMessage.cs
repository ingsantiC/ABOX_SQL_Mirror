namespace Adapting.Document.Domain
{
    using System.Globalization;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web;

    using Adapting.Core.Web.Helpers;

    using Core.Template;
    using Core.Web.Messaging;
    using Network;
    using Common.Messaging;
    using Core.Contents;
    using Core.Messaging;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;

    public class SendDocumentMessage : IMessageData, IHasAttachments
    {
        private IList<Attachment> attachments;
        private readonly string body;
        public string subject;

        public string Subject
        {
            get { return subject; }
        }

        public string Body
        {
            get { return body; }
        }

        public IList<Attachment> Attachments
        {
            get { return attachments; }
            set { this.attachments = value; }
        }

        /// <summary>
        /// Construye el mensaje a partir de la plantilla de envío y añade los anexos
        /// </summary>
        /// <param name="context"></param>
        /// <param name="subject"></param>
        /// <param name="body"></param>
        /// <param name="documents"></param>
        /// <param name="includeAnnexes"></param>
        /// <param name="language"></param>
        public SendDocumentMessage(HttpContextBase context, string subject, string body, IEnumerable<Document> documents, bool includeAnnexes, string language,Template NotifyTemplate=null)
        {            
            this.subject = subject;

            var url = BaseUrlHelper.GetBaseUrl(context);


            var values = new List<TemplateFieldValue>
                         {
                             new TemplateFieldValue(TemplateFieldType.Text, "Url", url),
                             new TemplateFieldValue(TemplateFieldType.Text, "ClientName", GlobalSettings.Current.Client),                             
                             new TemplateFieldValue(TemplateFieldType.Text, "ClientMail", MailSettings.Current.ContactMail),
                             new TemplateFieldValue(TemplateFieldType.Date, "SendDate", DateTime.Now.ToLocalTime().ToString(CultureInfo.InvariantCulture)),
                             new TemplateFieldValue(TemplateFieldType.Memo, "Body", body)
                         };

            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

            var templateRepository = repositoryService.GetRepository(NetworkModule.TemplateRepository);

            var templateService = ServiceLocator.Current.GetInstance<ITemplateService>();

            
            if (NotifyTemplate==null)
            {
                NotifyTemplate = templateService.GetDefaultTemplateByEntity(TemplateEntity.Notify);
            }
            this.body = MailNotificationFactory.GetMailBody(values, templateRepository, NotifyTemplate, language);

            attachments = new List<Attachment>();

            foreach (var document in documents.Where(x => !x.IsDraft && !x.IsLocked))
            {                
                var repository = repositoryService.GetRepository(document.MainFile.RepositoryName);

                var mainFilePath = repository.GetFullPath(document.MainFile.Path);

                var name = string.IsNullOrEmpty(Path.GetExtension(document.MainFile.Name))
                               ? string.Format("{0}{1}", document.MainFile.Name, Path.GetExtension(mainFilePath))
                               : document.MainFile.Name;

                attachments.Add(new Attachment { Path = mainFilePath, Name = name });

                if (includeAnnexes)
                {
                    foreach (var file in document.Files)
                    {
                        var fileRepository = repositoryService.GetRepository(file.RepositoryName);

                        var filePath = fileRepository.GetFullPath(file.Path);

                        var nameSecondary = string.IsNullOrEmpty(Path.GetExtension(file.Name))? string.Format("{0}{1}", file.Name, Path.GetExtension(filePath)): file.Name;

                        attachments.Add(
                            new Attachment
                                {
                                    Path = filePath,
                                    Name = nameSecondary
                                });
                    }
                }                
            }
        }

        public SendDocumentMessage(string subject, string body, IEnumerable<Document> documents, bool includeAnnexes, string language, Template NotifyTemplate = null, string footerAnnex = "")
        {
            this.subject = subject;

            var values = new List<TemplateFieldValue>
                         {
                             //new TemplateFieldValue(TemplateFieldType.Text, "Url", url),
                             new TemplateFieldValue(TemplateFieldType.Text, "ClientName", GlobalSettings.Current.Client),
                             new TemplateFieldValue(TemplateFieldType.Text, "ClientMail", MailSettings.Current.ContactMail),
                             new TemplateFieldValue(TemplateFieldType.Date, "SendDate", DateTime.Now.ToLocalTime().ToString(CultureInfo.InvariantCulture)),
                             new TemplateFieldValue(TemplateFieldType.Memo, "Body", body),
                             new TemplateFieldValue(TemplateFieldType.Text,"Annex", footerAnnex)
                         };

            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

            var templateRepository = repositoryService.GetRepository(NetworkModule.TemplateRepository);

            var templateService = ServiceLocator.Current.GetInstance<ITemplateService>();


            if (NotifyTemplate == null)
            {
                NotifyTemplate = templateService.GetDefaultTemplateByEntity(TemplateEntity.Notify);
            }
            this.body = MailNotificationFactory.GetMailBody(values, templateRepository, NotifyTemplate, language);

            attachments = new List<Attachment>();

            foreach (var document in documents.Where(x => !x.IsDraft && !x.IsLocked))
            {
                var repository = repositoryService.GetRepository(document.MainFile.RepositoryName);

                var mainFilePath = repository.GetFullPath(document.MainFile.Path);

                var name = string.IsNullOrEmpty(Path.GetExtension(document.MainFile.Name))
                               ? string.Format("{0}{1}", document.MainFile.Name, Path.GetExtension(mainFilePath))
                               : document.MainFile.Name;

                attachments.Add(new Attachment { Path = mainFilePath, Name = name });

                if (includeAnnexes)
                {
                    foreach (var file in document.Files)
                    {
                        var fileRepository = repositoryService.GetRepository(file.RepositoryName);

                        var filePath = fileRepository.GetFullPath(file.Path);

                        var nameSecondary = string.IsNullOrEmpty(Path.GetExtension(file.Name)) ? string.Format("{0}{1}", file.Name, Path.GetExtension(filePath)) : file.Name;

                        attachments.Add(
                            new Attachment
                            {
                                Path = filePath,
                                Name = nameSecondary
                            });
                    }
                }
            }
        }


    }
}
