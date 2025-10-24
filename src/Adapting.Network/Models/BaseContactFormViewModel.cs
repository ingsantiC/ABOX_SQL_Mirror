namespace Adapting.Network.Models
{
    using System;
    using System.Collections;
    using System.Web.Mvc;
    using Common.Validation;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Microsoft.Practices.ServiceLocation;

    public class BaseContactFormViewModel : FormViewModel<BaseContact, Guid>
    {
        public override bool IsNew()
        {
            return Id == Guid.Empty;
        }

        public override void UpdateItem(BaseContact item)
        {
            item.Code = Item.Code;
            item.Name = Item.Name;
            item.Email = Item.Email;
            item.Phone = Item.Phone;
        }

        public SelectList Types { get; set; }

        public string Type { get; set; } 

        public string FieldName { get; set; }

        public bool AllowEdit { get; set; }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);
        }

        public void ValidateFormContact(Controller controller)
        {
            base.Validate(controller);
        }
    
    }

   
}
