namespace Adapting.Network.Binders.Search
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models;
    using Models.Search;
    using Services;

    public class SavedSearchCategoriesListViewModelBinder : IFilteredModelBinder
    {
        public ISearchService SearchService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as SavedSearchCategoriesListViewModel ?? new SavedSearchCategoriesListViewModel();

            model.Items = helper.BindGuidList("Ids_Check", x => SearchService.GetSavedSearchCategory(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(SavedSearchCategoriesListViewModel));
        }
    }
}
