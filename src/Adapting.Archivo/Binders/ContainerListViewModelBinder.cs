using System;
using System.Web.Mvc;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Core.Web.Binding;
using Adapting.Core.Web.Models.Tasks;

namespace Adapting.Archivo.Binders
{
    public class ContainerListViewModelBinder : IFilteredModelBinder
    {

        public IArchivoService ArchivoService { get; set; }
       
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as ContainerListViewModel ?? new ContainerListViewModel();

            model.Items = helper.BindGuidList("ids_check", x => ArchivoService.GetContainer(x));
            
            var destino = helper.BindText("destinationContainer").Split(',');
            if (destino.Length >= 0)
            {
                Guid idDestino;
                if(Guid.TryParse(destino[0], out idDestino))
                {
                    model.DestinationContainer = ArchivoService.GetContainer(new Guid(destino[0]));
                }
                else
                {
                    model.DestinationContainer = ArchivoService.GetContainer(destino[0]);
                }
            }
            else { model.DestinationContainer = helper.BindEntityByString("destinationContainer", x => ArchivoService.GetContainer(x)); }
            

            model.CurrentContainer = helper.BindEntityByString("currentContainer", x => ArchivoService.GetContainer(x));
            if(model.CurrentContainer==null)
            {
                model.CurrentContainer = helper.BindEntityByString("hContainerId", x => ArchivoService.GetContainer(x));
            }
            model.Index = helper.BindInt("index");
            model.Cantidad = helper.BindInt("cantidad");

            string format = helper.BindText("format");
            if(model.ListInfo!= null) model.ListInfo.Format = format;

            model.ExternalGuids = helper.BindRawGuidList("externalIds");

            model.CodeBorrow = helper.BindText("CodeBorrow");
            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ContainerListViewModel));
        }
    }
}
