namespace Adapting.Network.Web.Binders
{
    using System;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.Binding;
    using Core.Web.Controllers;
    using Core.Web.Helpers;
    using Models.Membership;

    public class OrganizationViewModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        public ICustomFieldService CustomFieldService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(OrganizationViewModel));
        }

        public object BindModel(System.Web.Mvc.ControllerContext controllerContext, System.Web.Mvc.ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as OrganizationViewModel ?? new OrganizationViewModel();

            Guid id;

            // TODO :: Esto es superfeo... algún día se cambiará
            if (controllerContext.RouteData.Values.ContainsKey("id") && Guid.TryParse(controllerContext.RouteData.Values["id"].ToString(), out id) && id != Guid.Empty)
            {
                model.Item = this.UserService.GetOrganization(id);
            }
            else
            {
                model.Item = new Organization();
            }

            model.Item.Name = helper.BindText("name");
            model.Item.Description = helper.BindText("description");
            model.Item.Users = helper.BindGuidList("hUsers", x => UserService.GetUser(x));
            model.Item.OrganizationGroups = helper.BindGuidList("organizationGroups",
                                                                    x => UserService.GetOrganizationGroup(x));

            if (model.Item.Parent != null)
            {
                // Antes de asignar el nuevo padre, actualizamos sus nodos hijos
                model.Item.Parent.Children.Remove(model.Item);
                this.UserService.UpdateOrganization(model.Item.Parent);
            }


            model.Item.Parent = helper.BindEntityByGuid("parent", x => UserService.GetOrganization(x));

            model.Item.OrganizationType = helper.BindEntityByGuid("organizationType",
                                                                  x => UserService.GetOrganizationType(x));

            if (model.Item.OrganizationType == null && model.OrganizationTypes != null && (model.OrganizationTypes.Count == 1 || !model.HasOrganizationTypes))
            {
                model.Item.OrganizationType = model.OrganizationTypes[0];
            }

            if (model.Item.OrganizationType != null)
            {
                CustomFieldHelper.BindCustomFields(model.Item.Content,
                                                   (CommonController)controllerContext.Controller,
                                                   model.Files,
                                                   this.CustomFieldService);
            }

            return model;
        }
    }
}
