namespace Adapting.Network.Models.Membership
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Core.Membership;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;

    public class RoleFormViewModel : FormViewModel<Role, Guid>
    {
        public IList<UserType> UserTypes { get; set; }
        public IList<Role> AllVisibleRoles { get; set; }
        public Role CopyRol { get; set; }
        public int UserCount { get; set; }
        public int ActiveUserCount { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty && (this.Code == Guid.Empty.ToString() || string.IsNullOrEmpty(this.Code));
        }

        public override void UpdateItem(Role item)
        {
            item.Name = Item.Name;
            item.Code = Item.Code;
            item.Description = Item.Description;
            item.Hidden = Item.Hidden;
            item.OrganizationGroups = Item.OrganizationGroups;
            item.Organizations = Item.Organizations;
            item.IsProtected = Item.IsProtected;
            item.UserGroups = Item.UserGroups;
            item.Users = Item.Users;
            item.UserTypes = Item.UserTypes;
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);

            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            var rootUserType = userService.GetUserType(UserType.RootCode);

           var userTypes = userService.FindAllActiveUserTypes().Except(new[] { rootUserType }).ToList();

           if (GlobalSettings.Current.HasUserTypes && userTypes.Count==0)
            {
                if (controller.ModelState.ContainsKey("UserTypes"))
                {
                    controller.ModelState.Remove("UserTypes");
                }

                controller.ModelState.AddModelError("UserTypes", controller.S("NoUserTypes", "Messages"));
            }
            
            
            if (userService.FindRolesByCodeExceptActual(Item.Code, this.Id).Count > 0)
            {
                controller.ModelState.AddModelError("code", controller.S("CodeRol", "Messages"));
            }

            if (Item.Code.Contains("#"))
            {
                controller.ModelState.AddModelError("code", controller.S("InvalidCharacter", "Messages", "#"));
            }
        }

        public override RouteValueDictionary GetFormRouteValues()
        {
            return new RouteValueDictionary { { "Id", this.Item.Code }, { "SelectedTab", SelectedTab } };
        }
    }
}
