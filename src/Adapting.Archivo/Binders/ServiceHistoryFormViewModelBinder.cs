using System;
using System.Web.Mvc;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Core.Web.Binding;

namespace Adapting.Archivo.Binders
{
    public class ServiceHistoryFormViewModelBinder : IFilteredModelBinder
    {
        public IServiceService ServiceService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as ServiceHistoryFormViewModel ?? new ServiceHistoryFormViewModel();

            model.Id = helper.BindGuid("id");

            if (model.Id == Guid.Empty)
            {
                model.ServiceCode = helper.BindText("id");
                model.Item = ServiceService.GetService(model.ServiceCode);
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
            return modelType.IsAssignableFrom(typeof(ServiceHistoryFormViewModel));
        }

    }
}
