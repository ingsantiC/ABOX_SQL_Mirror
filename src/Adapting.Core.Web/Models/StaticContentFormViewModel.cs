using System;
using Adapting.Core.Contents;

namespace Adapting.Core.Web.Models
{
    public class StaticContentFormViewModel : FormViewModel<StaticContent, Guid>
    {
        public override bool IsNew()
        {
            throw new NotImplementedException();
        }

        public override void UpdateItem(StaticContent item)
        {
            throw new NotImplementedException();
        }
    }
}
