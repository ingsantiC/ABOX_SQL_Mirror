namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Membership;
    using Core.Web.Binding;
    using Models.Membership;

    public class OrganizationGroupListViewModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as OrganizationGroupListViewModel ?? new OrganizationGroupListViewModel();

            model.Items = helper.BindGuidList("Ids_Check", x => UserService.GetOrganizationGroup(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(OrganizationGroupListViewModel));
        }
    }
}
