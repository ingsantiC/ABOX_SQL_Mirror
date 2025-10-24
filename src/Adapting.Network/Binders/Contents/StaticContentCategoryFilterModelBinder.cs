namespace Adapting.Network.Binders.Contents
{
    using System;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Web.Binding;
    using Models.Contents;

    public class StaticContentCategoryFilterModelBinder : IFilteredModelBinder
    {
        public ICategoryService CategoryService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as StaticContentCategoryFilter ?? new StaticContentCategoryFilter();

            model.FilterString = helper.BindText("filterString");
            model.Code = helper.BindText("code");
            model.Parent = helper.BindEntityByGuid("parentId", x => CategoryService.GetCategory(x));

            return model;

        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(StaticContentCategoryFilter));
        }
    }
}
