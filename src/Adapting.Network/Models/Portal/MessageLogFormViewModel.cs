using Adapting.Network.Domain.Messaging;

namespace Adapting.Network.Models.Portal
{
    using System;
    using Adapting.Core.Application;
    using Core.Web.Models;

    public class MessageLogFormViewModel : FormViewModel<MessageLog, Guid>
    {
        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
            
        }

        public override void UpdateItem(MessageLog item)
        {
            
        }
    }
}
