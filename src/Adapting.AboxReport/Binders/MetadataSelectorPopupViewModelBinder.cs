namespace Adapting.AboxReport.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Core.Metadata;
    using Core.Web.Binding;
    using Models;

    public class MetadataSelectorPopupViewModelBinder : IFilteredModelBinder
    {
        public ICustomFieldService CustomFieldService { get; set; }

        #region IFilteredModelBinder Members

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            MetadataSelectorPopupViewModel model = bindingContext.Model as MetadataSelectorPopupViewModel ??
                                                   new MetadataSelectorPopupViewModel();

            model.EntityCode = helper.BindText("entityCode");
            model.SelectedFields = helper.BindIdList("selectedIds", x => CustomFieldService.GetField(x));
            model.SelectedIds = helper.BindText("selectedIds");

            if (model.Selected == null)
            {
                model.Selected = new List<Field>();
            }

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (MetadataSelectorPopupViewModel));
        }

        #endregion
    }
}