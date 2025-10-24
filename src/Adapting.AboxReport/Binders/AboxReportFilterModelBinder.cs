using Adapting.AboxReport.Services;

namespace Adapting.AboxReport.Binders
{
    using System;
    using System.Web.Mvc;
    using Models;
    using Core.Web.Binding;

    public class AboxReportFilterModelBinder : IFilteredModelBinder
    {
        public IAboxReportsService AboxReportService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as AboxReportFilter ?? new AboxReportFilter();

            model.NameString = helper.BindText("NameString");
            model.TypeString = helper.BindText("TypeString");
            model.CurrentCategory = helper.BindEntityByGuid("category", x => AboxReportService.GetAboxReportCategory(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(AboxReportFilter));
        }
    }
}
