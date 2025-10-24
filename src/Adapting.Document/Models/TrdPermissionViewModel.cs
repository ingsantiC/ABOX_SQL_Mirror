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

    public class TrdPermissionViewModel : FormViewModel<TrdPermission, Guid>
    {
        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }


        public override void UpdateItem(TrdPermission item)
        {
            item.Code = this.Item.Code;
            item.DateCreated = this.Item.DateCreated;
            item.Entity = this.Item.Entity;
            item.State = this.Item.State;
            item.ContentId = this.Item.ContentId;
            item.RecalculatePermission = this.Item.RecalculatePermission;
        }

    }
}
