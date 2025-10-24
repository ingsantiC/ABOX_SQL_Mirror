namespace Adapting.Network.Domain.Messaging
{
    using Common.Messaging;
    using System;

    public class MailMessageData : IMessageData
    {
        public string Subject { get; private set; }
        public string Body { get; private set; }


        public MailMessageData(string subject, string body, string IdContent = null)
        {
            this.Subject = subject;
            this.Body = body;
         
        }

        public bool IsHtml()
        {
            return this.Body.Contains("<html>");
        }
    }
}
