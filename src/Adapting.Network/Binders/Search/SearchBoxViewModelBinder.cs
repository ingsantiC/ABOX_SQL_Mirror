namespace Adapting.Network.Binders.Search
{
    using System;
    using System.Web.Mvc;
    using Common.Providers;
    using Core.Web.Binding;
    using Core.Web.Models.Search;
    using Services;

    public class SearchBoxViewModelBinder : IFilteredModelBinder
    {
        public IApplicationService ApplicationService { get; set; }

        /// <summary>
        /// Binds the model to a value by using the specified controller context and binding context.
        /// </summary>
        /// <returns>
        /// The bound value.
        /// </returns>
        /// <param name="controllerContext">The controller context.</param>
        /// <param name="bindingContext">The binding context.</param>
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as SearchBoxViewModel ?? new SearchBoxViewModel();

            var moduleName = helper.BindText("module");

            if (moduleName=="Core")
            {
                moduleName = "Network";
            }

            if (!string.IsNullOrEmpty(moduleName))
            {
                model.Module = ApplicationService.GetModule(moduleName);
            }
            else
            {
                model.Module = ApplicationService.GetModule("Network");
            }

            var entityName = helper.BindText("entity");
            if (!string.IsNullOrEmpty(entityName))
            {
                model.Entity = EntityRegistry.GetType(entityName);
            }

            try
            {
                model.Query = helper.BindText("query");
            }
            catch (Exception)
            {
                model.Query = string.Empty;
            }

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (SearchBoxViewModel));     
        }
    }
}
