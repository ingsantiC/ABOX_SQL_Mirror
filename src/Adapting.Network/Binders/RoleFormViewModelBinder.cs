namespace Adapting.Network.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Common.Util;
    using Core.Membership;
    using Core.Web.Binding;
    using Models.Membership;
    using Core.Web.Settings;

    public class RoleFormViewModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as RoleFormViewModel ?? new RoleFormViewModel();

            model.Item = new Role();

            model.Id = helper.BindGuid("id");

            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("id") == "undefined" ? string.Empty : helper.BindText("id");                
            }

            model.Item.Name = helper.BindText("name");
            model.Item.Code = helper.BindText("code").SanitizeUrlParam();
            model.Item.Description = helper.BindText("description");
            model.Item.Hidden = helper.BindBool("hidden");            
            model.Item.IsProtected = helper.BindBool("isProtected");            
            model.Item.Users = helper.BindGuidList("hUsers", x => UserService.GetUser(x));
            model.CopyRol = helper.BindEntityByGuid("roleCopy", x => UserService.GetRole(x));
                       
            if (!GlobalSettings.Current.HasUserTypes)
            {
                model.Item.UserTypes = new List<UserType> {UserService.GetUserType(UserType.RootCode)};
            }
            else
            {
                model.Item.UserTypes = helper.BindGuidList("userTypes", x => UserService.GetUserType(x));
            }

            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(RoleFormViewModel));
        }
    }
}
