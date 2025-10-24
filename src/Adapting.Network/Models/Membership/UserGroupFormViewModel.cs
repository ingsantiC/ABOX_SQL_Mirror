namespace Adapting.Network.Web.Models.Membership
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.Models;
    using Core.Web.Extensions;
    using Microsoft.Practices.ServiceLocation;

    public class UserGroupFormViewModel : FormViewModel<UserGroup, Guid>
    {
        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public string UserIds { get; set; }

        public override void UpdateItem(UserGroup item)
        {
            item.Name = this.Item.Name;
            item.Description = this.Item.Description;
            item.Code = this.Item.Code;

            item.Users.Clear();

            foreach (var user in this.Item.Users)
            {
                item.Users.Add(user);
            }
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);
            
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            var usgrp = userService.GetUserGroup(this.Id);
            // Si estoy en el alta compruebo que el código de grupo no existe (no es editable)
            if (this.IsNew() && userService.GetUserGroup(Item.Code) != null)
            {
                controller.ModelState.AddModelError("code", controller.S("CodeGroup", "Messages"));
            }

            if (usgrp != null)
            {
                if (!this.IsNew() && usgrp.Code != Item.Code && userService.GetUserGroup(Item.Code) != null)
                {
                    controller.ModelState.AddModelError("code", controller.S("CodeGroup", "Messages"));
                }
            }


        }
    }
}
