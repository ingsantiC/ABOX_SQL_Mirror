using System;
using System.Web.Mvc;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Core.Web.Binding;

namespace Adapting.Archivo.Binders
{
    public class ContainerTypeListViewModelBinder: IFilteredModelBinder
    {
        public IArchivoService ArchivoService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as ContainerTypeListViewModel ?? new ContainerTypeListViewModel();
            model.Items = helper.BindGuidList("ids_check", x => ArchivoService.GetContainerType(x));
            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ContainerTypeListViewModel));
        }
    }
}
