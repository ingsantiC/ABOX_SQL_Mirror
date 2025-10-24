using System;
using System.Web.Mvc;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Core.Web.Binding;

namespace Adapting.Archivo.Binders
{
    public class ServiceTypeListViewModelBinder: IFilteredModelBinder
    {
        public IServiceService ServiceService { get; set; }
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as ServiceTypeListViewModel ?? new ServiceTypeListViewModel();

            model.Items = helper.BindGuidList("Ids_Check", x => ServiceService.GetServiceType(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ServiceTypeListViewModel));
        }
    }
}
