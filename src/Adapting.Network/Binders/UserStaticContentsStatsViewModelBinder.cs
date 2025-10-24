namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Membership;
    using Core.Web.Binding;
    using Models.Contents;

    public class UserStaticContentsStatsViewModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as UserStaticContentsStatsViewModel ?? new UserStaticContentsStatsViewModel();

            model.Item = helper.BindEntityByGuid("id", x => UserService.GetUser(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(UserStaticContentsStatsViewModel));
        }
    }
}
