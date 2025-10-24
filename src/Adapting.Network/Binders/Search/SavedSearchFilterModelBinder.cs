using Adapting.Network.Services;

namespace Adapting.Network.Binders.Search
{
    using System;
    using System.Web.Mvc;
    using Core.Membership;
    using Core.Web.Binding;
    using Models.Search;

    public class SavedSearchFilterModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }
        public ISearchService SearchService { get; set; }

        /// <summary>
        ///             Binds the model to a value.
        /// </summary>
        /// <param name="controllerContext">The controller context.</param>
        /// <param name="bindingContext">The binding context.</param>
        /// <returns>
        /// The bounded value.
        /// </returns>
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as SavedSearchFilter ?? new SavedSearchFilter();

            model.SearchString = helper.BindText("searchString");
            model.Author = helper.BindEntityByString("author", x => UserService.FindUserByUserName(x));
            model.CurrentCategory = helper.BindEntityByGuid("category", x => SearchService.GetSavedSearchCategory(x));
            
            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(SavedSearchFilter));
        }
    }
}
