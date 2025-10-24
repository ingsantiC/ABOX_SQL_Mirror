namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Common.Util;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.Binding;
    using Core.Web.Controllers;
    using Core.Web.Helpers;
    using Core.Web.Settings;
    using Models.Membership;

    public class OrganizationFormViewModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        public ICustomFieldService CustomFieldService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as OrganizationFormViewModel ?? new OrganizationFormViewModel();

            model.Item = new Organization();

            model.Id = helper.BindGuid("id");

            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("id") == "undefined" ? string.Empty : helper.BindText("id");
            }

            model.Item.Description = helper.BindText("description");
            model.Item.Name = helper.BindText("name");
            model.Item.Code = helper.BindText("code").SanitizeUrlParam();
            
            model.Item.Parent = helper.BindEntityByGuid("parentId", x => UserService.GetOrganization(x));
            

            model.Item.OrganizationGroups = helper.BindGuidList("organizationGroups", x => UserService.GetOrganizationGroup(x));
            model.Item.OrganizationType = helper.BindEntityByGuid("organizationType", x => UserService.GetOrganizationType(x));
            model.Item.Users = helper.BindGuidList("hUsers", x => UserService.GetUser(x));

            model.Item.Enabled = helper.BindBool("enabled");

            if (model.Item.OrganizationType == null && model.OrganizationTypes != null && (model.OrganizationTypes.Count == 1 || !GlobalSettings.Current.HasOrganizationTypes))
            {
                model.Item.OrganizationType = UserService.GetOrganizationType(OrganizationType.RootCode);
            }

            if (model.Item.OrganizationType != null)
            {
                CustomFieldHelper.BindCustomFields(model.Item.Content, (CommonController)controllerContext.Controller, model.Files, this.CustomFieldService);
            }

            if (!string.IsNullOrEmpty(controllerContext.HttpContext.Request["selectedId"]))
            {
                Guid organizationId;

                if (Guid.TryParse(controllerContext.HttpContext.Request["selectedId"], out organizationId))
                {
                    model.SelectedItem = UserService.GetOrganization(organizationId);
                }
            }

            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            model.GeneratedCode = helper.BindText("generatedCode");


            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(OrganizationFormViewModel));
        }
    }
}
