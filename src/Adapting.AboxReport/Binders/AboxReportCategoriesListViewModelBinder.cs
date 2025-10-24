namespace Adapting.AboxReport.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Network.Models.Search;
    using Models;
    using Services;

    public class AboxReportCategoriesListViewModelBinder : IFilteredModelBinder
    {
        public IAboxReportsService AboxReportService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as AboxReportCategoriesListViewModel ?? new AboxReportCategoriesListViewModel();

            model.Items = helper.BindGuidList("Ids_Check", x => AboxReportService.GetAboxReportCategory(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(SavedSearchCategoriesListViewModel));
        }
    }
}
