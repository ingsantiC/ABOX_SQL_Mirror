using System;

namespace Adapting.Document.Models
{
    using Adapting.Core.Application;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Adapting.Document.Domain;
    using Adapting.Document.Services;
    using Microsoft.Practices.ServiceLocation;
    using System.Collections.Generic;
    using System.IO;
    using System.Web;
    using System.Web.Mvc;

    public class TrdValuesViewModel : FormViewModel<TrdValues, Guid>
    {
        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }


        public override void UpdateItem(TrdValues item)
        {
            item.XmlTrd = this.Item.XmlTrd;
            item.DateModified = this.Item.DateModified;
            item.Entity = this.Item.Entity;
            item.TrdVersion = this.Item.TrdVersion;

        }

    }
}
