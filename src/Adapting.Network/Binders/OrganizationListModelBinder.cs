namespace Adapting.Network.Web.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.Binding;
    using Common.Util;

    public class OrganizationListModelBinder : IFilteredModelBinder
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

            bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueResult);

            var organizationList = (string[])valueResult.RawValue;

            var model = new List<Organization>();

            foreach (var id in organizationList)
            {                
                if (id.IsGuid())
                {
                    var organization = this.UserService.GetOrganization(Guid.Parse(id));

                    if (organization != null)
                    {
                        model.Add(organization);
                    }
                }
            }

            return model;
        }
    }
}