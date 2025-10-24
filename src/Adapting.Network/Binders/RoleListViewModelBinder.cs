namespace Adapting.Network.Web.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.Binding;

    public class RoleListViewModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(IList<Role>));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var valueResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);

            if (valueResult == null)
            {
                return null;
            }

            // Add the value to the model state, without this line, a null reference exception is thrown
            // when redisplaying the form with a not convertible value
            bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueResult);

            var roleList = (string[]) valueResult.RawValue;

            var model = new List<Role>();

            foreach (var id in roleList)
            {
                Guid roleId;

                if (Guid.TryParse(id, out roleId))
                {
                    var role = this.UserService.GetRole(Guid.Parse(id));

                    if (role != null)
                    {
                        model.Add(role);
                    }
                }
            }

            return model;
        }
    }
}
