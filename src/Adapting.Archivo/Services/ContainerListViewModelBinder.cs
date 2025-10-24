using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using Adapting.Archivo.Models;
using Adapting.Core.Web.Binding;

namespace Adapting.Archivo.Services
{
    public class ContainerListViewModelBinder : IFilteredModelBinder
    {

        public IArchivoService ArchivoService { get; set; }
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as ContainerListViewModel ?? new ContainerListViewModel();

            model.Items = helper.BindGuidList("ids_check", x => ArchivoService.GetContainer(x));

            model.DestinationContainer = helper.BindEntityByGuid("destinationContainer", x => ArchivoService.GetContainer(x));

            model.CurrentContainer = helper.BindEntityByGuid("currentContainer", x => ArchivoService.GetContainer(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ContainerListViewModel));
        }
    }
}
