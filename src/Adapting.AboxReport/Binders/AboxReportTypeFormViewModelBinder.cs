namespace Adapting.AboxReport.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Domain;
    using Models;

    public class AboxReportTypeFormViewModelBinder : IFilteredModelBinder
    {
        #region IFilteredModelBinder Members

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            AboxReportTypeFormViewModel model = bindingContext.Model as AboxReportTypeFormViewModel ??
                                                new AboxReportTypeFormViewModel();

            model.Item = new AboxReportType();

            model.Id = helper.BindGuid("Id");
            model.Item.Code = helper.BindText("code");
            model.Item.Name = helper.BindText("name");
            model.Item.Entity = helper.BindText("entity");
            model.Item.Description = helper.BindText("description");

            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (AboxReportTypeFormViewModel));
        }

        #endregion
    }
}