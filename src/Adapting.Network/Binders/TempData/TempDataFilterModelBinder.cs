namespace Adapting.Network.Binders.TempData
{
    using System.Web.Mvc;
    using Models.TempData;
    using System;
    using Core.Web.Binding;
    public class TempDataFilterModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var filter = bindingContext.Model as TempDataFilter ?? new TempDataFilter();

            filter.FilterString = helper.BindText("filterString");
            filter.FilterStringUserName = helper.BindText("filterStringUserName");

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(TempDataFilter));
        }
    }
}
