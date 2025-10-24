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

    public class ContactFormViewModel : FormViewModel<Contact, Guid>
    {
        public IEnumerable AllOrigenTypes { get; set; }
        public Comment ContactComent { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(Contact item)
        {
            item.Email = Item.Email;
            item.FirstName = Item.FirstName;
            item.LastName = Item.LastName;
            item.Organization = Item.Organization;
            item.Address = Item.Address;
            item.Location = Item.Location;
            item.Province = Item.Province;
            item.Country = Item.Country;
            item.BirthdayDate = Item.BirthdayDate;
            item.LOPD = Item.LOPD;
            item.Origen = Item.Origen;
            item.Code = Item.Code;
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);

            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            
            if (IsNew())
            {
                if (userService.GetContactByEmail(Item.Email) != null)
                {
                    controller.ModelState.AddModelError("email", controller.S("ContactWithSameMail", "Core"));
                }
            }
            else
            {
                var content = userService.GetContactByEmail(Item.Code);

                if (content != null && content.Id != Id)
                {
                    controller.ModelState.AddModelError("email", controller.S("ContactWithSameMail", "Core"));
                }
            }

            if (!string.IsNullOrEmpty(Item.Email) && !ValidationHelpers.IsEmail(Item.Email))
            {
                controller.ModelState.AddModelError("Email", controller.S("NoValidEmail"));
            }
        }

        public void ValidateFormContact(Controller controller)
        {
            base.Validate(controller);

            if (!string.IsNullOrEmpty(Item.Email) && !ValidationHelpers.IsEmail(Item.Email))
            {
                controller.ModelState.AddModelError("Email", controller.S("NoValidEmail"));
            }
        }
    
    }

   
}
