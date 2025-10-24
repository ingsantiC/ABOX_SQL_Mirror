namespace Adapting.Network.Binders
{
    using System.Web.Mvc;
    using Core.Web.Binding;
    using System;
    using Models.Membership;
    using Core.Membership;

    public class OrganizationTypeFilterModelBinder : IFilteredModelBinder
    {

        public IUserService UserService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (OrganizationTypeFilter));
        }


        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var filter = bindingContext.Model as OrganizationTypeFilter ?? new OrganizationTypeFilter();

            filter.FilterString = helper.BindText("filterString");
            filter.Code = helper.BindText("code");
            filter.Parent = helper.BindEntityByGuid("parentId", x => UserService.GetOrganizationType(x));
            
            return filter;
        }

    }
}
