namespace Adapting.Network.Binders
{
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.Binding;
    using Models;
    using System;

    public class BaseContactFormViewModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as BaseContactFormViewModel ?? new BaseContactFormViewModel();

            model.Item = new BaseContact();

            model.Id = helper.BindGuid("id");
            model.Item.Code = helper.BindText("code");
            model.Item.Email = helper.BindText("email");
            model.Item.Name = helper.BindText("name");
            model.Item.Phone = helper.BindText("phone");

            model.Item.Type = helper.BindText("contactType");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(BaseContactFormViewModel));
        }
    }
}
