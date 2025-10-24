namespace Adapting.AboxReport.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models;
    using Services;

    public class AboxReportTypeListViewModelBinder : IFilteredModelBinder
    {
        public IAboxReportsService AboxReportService { get; set; }

        #region IFilteredModelBinder Members

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            AboxReportTypeListViewModel model = bindingContext.Model as AboxReportTypeListViewModel ??
                                                new AboxReportTypeListViewModel();

            model.Items = helper.BindGuidList("Ids_Check", x => AboxReportService.GetAboxReportType(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (AboxReportTypeListViewModel));
        }

        #endregion
    }
}