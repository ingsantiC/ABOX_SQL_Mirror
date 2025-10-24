namespace Adapting.Network.Models.Membership
{
    using System;

    using Adapting.Core.Web.Extensions;

    using Core.Membership;
    using Core.Web.Models;

    using Microsoft.Practices.ServiceLocation;

    public class OrganizationGroupFormViewModel : FormViewModel<OrganizationGroup, Guid>
    {      
        public override bool IsNew()
        {
            return (this.Id == Guid.Empty && (this.Code == Guid.Empty.ToString() || string.IsNullOrEmpty(this.Code)));
        }

        public override void UpdateItem(OrganizationGroup item)
        {
            item.Code = Item.Code;
            item.Name = Item.Name;
            item.Description = Item.Description;
            item.Organizations = Item.Organizations;
        }

        public override void Validate(System.Web.Mvc.Controller controller)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            var orggrp = userService.GetOrganizationGroup(this.Id);

            // Si estoy en el alta compruebo que el código de grupo no existe (no es editable)
            if (this.IsNew() && userService.GetOrganizationGroup(Item.Code) != null)
            {
                controller.ModelState.AddModelError("code", controller.S("CodeGroup", "Messages"));
            }

            if (orggrp != null)
            {
                if (!this.IsNew() && orggrp.Code != Item.Code && userService.GetOrganizationGroup(Item.Code) != null)
                {
                    controller.ModelState.AddModelError("code", controller.S("CodeGroup", "Messages"));
                }
            }

            base.Validate(controller);
        }
    }
}
