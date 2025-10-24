namespace Adapting.Document.Models
{
    using System.Web.Mvc;
    using Common.Messaging;

    public interface IMailNotification
    {
        IMessageData Message { get; }
        string CustomMessage { get; set; }
        string Subject { get; set; }
        IMultipleAddress RecipientsMails { get; }
        void Validate(Controller controller);
    }
}
