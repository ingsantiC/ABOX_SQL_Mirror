namespace Adapting.Network.Binders
{
    using Core.Metadata;
    using Core.Web.Binding;
    using System;
    using System.Web.Mvc;
    using Core.Web.Controllers;
    using Core.Web.Helpers;
    using Models.Membership;
    using Core.Membership;
    using System.Collections.Generic;
    using System.Web;

    public class AccountFormViewModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        public ICustomFieldService CustomFieldService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {

            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as AccountFormViewModel ?? new AccountFormViewModel();

            model.Item = new User();

            model.Id = ((UserIdentity) controllerContext.HttpContext.User.Identity).Id;

            model.Item.FirstName = helper.BindText("firstName");
            model.Item.LastName = helper.BindText("lastName");
            model.Item.Email = helper.BindText("email");
            model.Item.Password = helper.BindText("password");
            model.Item.UserName = helper.BindText("userName");
            model.Item.Roles = helper.BindGuidList("roles", x => UserService.GetRole(x));
            model.Item.Organizations = helper.BindGuidList("organizations", x => UserService.GetOrganization(x));
            model.Item.UserType = helper.BindEntityByGuid("userType", x => UserService.GetUserType(x));
            model.Item.DefaultLanguage = helper.BindText("defaultLanguage");
            model.Item.AllowMailing = helper.BindBool("allowMailing");

            model.ConfirmPassword = helper.BindText("confirmPassword");

            try
            {
                HttpPostedFileBase file = controllerContext.HttpContext.Request.Files["photo"];

                if (file != null && file.ContentLength > 0)
                {
                    model.Photo = file;
                }
            }
            catch (KeyNotFoundException)
            {
                // No hacemos nada, no esta la foto
            }

            if (model.Item.UserType != null)
            {
                CustomFieldHelper.BindCustomFields(model.Item.Content,bindingContext.ValueProvider, controllerContext.RequestContext.HttpContext.Request, model.Files, CustomFieldService);
            }

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(AccountFormViewModel));
        }
    }
}
