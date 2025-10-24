namespace Adapting.Network.Web.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.Binding;
    using Adapting.Network.Web.Models.Portal;

    public class StaticContentLogFilterModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(StaticContentLogFilter));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var filter = bindingContext.Model as StaticContentLogFilter ?? new StaticContentLogFilter();

            filter.FilterString = helper.BindText("filterString");
            filter.StartDate = helper.BindNullableDateTime("StartDate");
            filter.EndDate = helper.BindNullableDateTime("EndDate");
            filter.Entity = helper.BindText("entity");

            return filter;
        }
    }
}
