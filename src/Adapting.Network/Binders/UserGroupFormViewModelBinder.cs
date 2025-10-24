namespace Adapting.Network.Web.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.Binding;
    using Models.Membership;

    public class UserGroupFormViewModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(UserGroupFormViewModel));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as UserGroupFormViewModel ?? new UserGroupFormViewModel();

            model.Item = new UserGroup();

            model.Id = helper.BindGuid("id");

            model.Item.Name = helper.BindText("name");
            model.Item.Code = helper.BindText("code");
            model.Item.Description = helper.BindText("description");
            model.Item.Users = helper.BindGuidList("hUsers", x => UserService.GetUser(x));

            model.ActionToRedirect = helper.BindText("actionToRedirect");

            return model;
        }
    }
}
