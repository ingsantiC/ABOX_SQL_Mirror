namespace Adapting.Network.Domain.Messaging
{
    using System.Collections.Generic;
    using Core.Messaging;

    public class MailMessageWithAttachments : MailMessageData, IHasAttachments
    {
        public MailMessageWithAttachments(string subject, string body, IList<Attachment> attachements)
            : base(subject, body)
        {
            this.Attachments = attachements;
        }

        public IList<Attachment> Attachments { get; set; }
    }
}
