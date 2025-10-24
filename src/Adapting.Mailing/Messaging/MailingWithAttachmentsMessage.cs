namespace Adapting.Mailing.Messaging
{
    using System.Collections.Generic;
    using System.IO;
    using Common.Util;
    using Core.Messaging;
    using Domain;
    using File = Core.Contents.File;

    public class MailingWithAttachmentsMessage : MailingMessage, IHasAttachments
    {
        public MailingWithAttachmentsMessage(Mailing mailing, string baseUrl, string cancelSuscriptionLink, string mailingLink, File atthachment, IDictionary<string, string> areasHtml)
            : base(mailing, baseUrl, cancelSuscriptionLink, mailingLink, areasHtml)
        {
            this.Attachments = new List<Attachment>();

            if (atthachment != null)
            {
                var repository = RepositoryService.GetRepository(atthachment.RepositoryName);

                var filePath = repository.GetFullPath(atthachment.Path);

                var attachmentExtension = Path.GetExtension(atthachment.Path);

                var attachmentName = atthachment.Name;

                if (!string.IsNullOrEmpty(attachmentExtension) && string.IsNullOrEmpty(Path.GetExtension(atthachment.Name)))
                {
                    attachmentName = atthachment.Name.Sanitize() + attachmentExtension;
                }

                this.Attachments.Add(new Attachment { Name = attachmentName, Path = filePath });
            }
        }

        public IList<Attachment> Attachments { get; set; }
    }
}
