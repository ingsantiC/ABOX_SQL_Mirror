namespace Adapting.Network.Web.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;
    using Common.Util;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.Binding;
    using Core.Web.Controllers;
    using Core.Web.Helpers;
    using Core.Web.Settings;
    using Models.Membership;

    public class UserFormViewModelBinder : IFilteredModelBinder
    {
        private const string IntervalDay = "IntervalDay";
        private const string IntervalMonth = "IntervalMonth";
        private const string IntervalYear = "IntervalYear";

        public IUserService UserService { get; set; }

        public ICustomFieldService CustomFieldService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(UserFormViewModel));
        }
        

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as UserFormViewModel ?? new UserFormViewModel();
               
            model.Item = new User();

            model.Id = helper.BindGuid("id");
            
            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("id") == "undefined" ? string.Empty : helper.BindText("id");
            }

            var user = UserService.GetUser(model?.Code);
            if (user != null)
            {
                model.Item.OldDeactivationDate = user.DeactivationDate;
            }
           
            model.Item.FirstName = helper.BindText("firstName");
            model.Item.LastName = helper.BindText("lastName");
            model.Item.UserName = helper.BindText("userName").SanitizeUrlParam();

            model.Item.Email = helper.BindText("email");
            model.Item.Enabled = helper.BindBool("enabled");
            model.PreviousState = helper.BindBool("previousState");

            model.Item.ExpirationOption = helper.BindText("expirationOption");
            model.Item.ExpirationIntervalNumber = GetExpirationTypeAndNumber(helper, model.Item.ExpirationOption);
            model.Item.LogOnExpirationDate = helper.BindNullableDateTime("logOnExpirationDate");

            model.Item.MembershipProviders = helper.BindText("membershipProviders_hide");
            
            model.Item.DeactivationDate = helper.BindNullableDateTime("deactivationDate");

            model.Item.Organizations = helper.BindGuidAndStringList("hOrganizations", x => UserService.GetOrganization(x), x => UserService.GetOrganization(x));
            model.Item.UserGroups = helper.BindGuidList("userGroups", x => UserService.GetUserGroup(x));
            
            model.Item.UserType = helper.BindEntityByGuidOrString("userType", x => UserService.GetUserType(x), x => UserService.GetUserType(x));

            model.Item.DefaultLanguage = helper.BindText("defaultLanguage");

            model.Item.Roles = helper.BindGuidList("roles", x => UserService.GetRole(x));            

            // Recoger la contraseña (si no se toca, no se modifica)
            model.Item.Password = helper.BindText("password");
            
            // Recoger la confirmación de contraseña (si no se toca, no se modifica)
            model.ConfirmPassword = helper.BindText("confirmPassword");

            model.Item.AllowMailing = helper.BindBool("allowMailing");

            model.Item.AllowInfoToUser = helper.BindBool("sendInfoToUser"); 

            model.Item.IsProtected = helper.BindBool("isProtected");

            model.Item.IsEulaConfirmed = helper.BindBool("isEulaAccepted");

            // Recoge la foto)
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

            if (model.Item.UserType == null && model.UserTypes != null && (model.UserTypes.Count() == 1 || !GlobalSettings.Current.HasUserTypes))
            {
                model.Item.UserType = model.UserTypes.SingleOrDefault(x => x.Code == UserType.RootCode);
            }

            if (model.Item.UserType == null)
            {
                model.Item.UserType = UserService.GetUserType(UserType.RootCode);
            }

            if (model.Item.UserType != null)
            {
                CustomFieldHelper.BindCustomFields(model.Item.Content, (CommonController)controllerContext.Controller, model.Files, CustomFieldService);
            }

            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            return model;
        }

        private string GetInterval(string value, string selectedOption)
        {
            switch(selectedOption)
            {
                case IntervalDay:
                case IntervalMonth:
                case IntervalYear:
                    return value;
                default:
                    return null;
            }
        }

        private string GetExpirationTypeAndNumber(ModelBindingHelper helper, string expirationOption)
        {
            var resultDay = GetInterval(helper.BindText(IntervalDay), expirationOption);
            var resultMonth = GetInterval(helper.BindText(IntervalMonth), expirationOption);
            var resultYear = GetInterval(helper.BindText(IntervalYear), expirationOption);

            if (!string.IsNullOrEmpty(resultDay) && expirationOption == IntervalDay)
            {
                return resultDay;
            }

            if (!string.IsNullOrEmpty(resultMonth) && expirationOption == IntervalMonth)
            {
                return resultMonth;
            }

            if (!string.IsNullOrEmpty(resultYear) && expirationOption == IntervalYear)
            {
                return resultYear;
            }

            return null;
        }
    }
}
