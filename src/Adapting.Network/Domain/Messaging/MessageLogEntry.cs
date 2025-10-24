namespace Adapting.Network.Domain.Messaging
{
    using System;
    using Adapting.Core.Contents;
    using Common;
    using Common.Messaging;
    using System.Collections.Generic;

    public class MessageLogEntry : PersistentObjectWithTypedId<Guid>
    {
        public virtual string Sender { get; set; }
        public virtual string Recipient { get; set; }
        public virtual DateTime SentDate { get; set; }
        public virtual string Transport { get; set; }
        public virtual string Status { get; set; }
        public virtual string Error { get; set; }
        public virtual string Subject { get; set; }
        public virtual string Body { get; set; }
        public virtual Guid IdContent { get; set; }

        protected MessageLogEntry()
        {
        }

        public MessageLogEntry(ISingleAddress sender, ISingleAddress recipient, IMessageData messageData, TransportSendResult status)
        {
            this.Sender = this.FormatMail(sender.Name, sender.Address);
            this.Recipient = this.FormatMail(recipient.Name, recipient.Address);
            this.SentDate = DateTime.Now.ToUniversalTime();
            this.Transport = status.TransportName;
            this.Status = status.IsSuccess ? "Ok" : "Error";
            this.Error = status.Error;
            this.Subject = messageData.Subject.Length > 250 ? string.Format("{0}...",messageData.Subject.Substring(0,250)):messageData.Subject;
            this.Body = messageData.Body;
            
        }
        public MessageLogEntry(ISingleAddress sender, string recipient, IMessageData messageData, TransportSendResult status)
        {
            this.Sender = this.FormatMail(sender.Name, sender.Address);
            this.Recipient = recipient;
            this.SentDate = DateTime.Now.ToUniversalTime();
            this.Transport = status.TransportName;
            this.Status = status.IsSuccess ? "Ok" : "Error";
            this.Error = status.Error;
            this.Subject = messageData.Subject.Length > 250 ? string.Format("{0}...", messageData.Subject.Substring(0, 250)) : messageData.Subject;
            this.Body = messageData.Body;

        }
        public MessageLogEntry(ISingleAddress sender, ISingleAddress recipient, IMessageData messageData, TransportSendResult status, Guid idContent)
        {
            this.Sender = this.FormatMail(sender.Name, sender.Address);
            this.Recipient = this.FormatMail(recipient.Name, recipient.Address);
            this.SentDate = DateTime.Now.ToUniversalTime();
            this.Transport = status.TransportName;
            this.Status = status.IsSuccess ? "Ok" : "Error";
            this.Error = status.Error;
            this.Subject = messageData.Subject.Length > 250 ? string.Format("{0}...", messageData.Subject.Substring(0, 250)) : messageData.Subject;
            this.Body = messageData.Body;
            this.IdContent = idContent;
        }
        public MessageLogEntry(ISingleAddress sender, string recipient, IMessageData messageData, TransportSendResult status, Guid idContent)
        {
            this.Sender = this.FormatMail(sender.Name, sender.Address);
            this.Recipient = recipient;
            this.SentDate = DateTime.Now.ToUniversalTime();
            this.Transport = status.TransportName;
            this.Status = status.IsSuccess ? "Ok" : "Error";
            this.Error = status.Error;
            this.Subject = messageData.Subject.Length > 250 ? string.Format("{0}...", messageData.Subject.Substring(0, 250)) : messageData.Subject;
            this.Body = messageData.Body;
            this.IdContent = idContent;
        }

        private string FormatMail(string name, string address)
        {
            if (string.IsNullOrEmpty(name))
            {
                return "<" + address + ">";
            }

            if (string.IsNullOrEmpty(address))
            {
                return name;
            }

            return name + " <" + address + ">";
        }
    }
}
