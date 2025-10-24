using System;
using System.Web.Mvc;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Core.Web.Binding;

namespace Adapting.Archivo.Binders
{
    class ServiceWorkflowFormViewModelBinder : IFilteredModelBinder
    {
        public IServiceService ServiceService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as ServiceWorkflowFormViewModel ?? new ServiceWorkflowFormViewModel();

            model.Id = helper.BindGuid("id");

            model.Code = helper.BindText("id");

            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("id") == "undefined" ? string.Empty : helper.BindText("id");
                model.CaseFolderCode = helper.BindText("id");
                model.Item = ServiceService.GetService(model.CaseFolderCode);
            }
            else
            {
                model.Item = ServiceService.GetService(model.Id);
            }

            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ServiceWorkflowFormViewModel));
        }
    }
}
