namespace Adapting.AboxReport.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models;
    using Services;

    public class AboxReportListViewModelBinder : IFilteredModelBinder
    {
        public IAboxReportsService AboxReportService { get; set; }

        #region IFilteredModelBinder Members

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            AboxReportListViewModel model = bindingContext.Model as AboxReportListViewModel ??
                                            new AboxReportListViewModel();

            model.Items = helper.BindGuidList("Ids_Check", x => AboxReportService.GetAboxReport(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (AboxReportListViewModel));
        }

        #endregion
    }
}