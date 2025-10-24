namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Membership;
    using Core.Web.Binding;
    using Models.Membership;

    public class OrganizationGroupFormViewModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as OrganizationGroupFormViewModel ?? new OrganizationGroupFormViewModel();

            model.Id = helper.BindGuid("id");

            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("id") == "undefined" ? string.Empty : helper.BindText("id");
            }

            model.Item = new OrganizationGroup
                             {
                                 Name = helper.BindText("name"),
                                 Description = helper.BindText("description"),
                                 Organizations = helper.BindGuidList("hOrganizations", x => UserService.GetOrganization(x))
                             };

            model.Item.Code = helper.BindText("code");

            model.ActionToRedirect = helper.BindText("actionToRedirect");

            model.SelectedTab = helper.BindText("selectedTab");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(OrganizationGroupFormViewModel));
        }
    }
}
