namespace Adapting.Core.Messaging
{
    using System.Collections.Generic;

    public interface IHasAttachments
    {
        IList<Attachment> Attachments { get; set; }
    }
}
