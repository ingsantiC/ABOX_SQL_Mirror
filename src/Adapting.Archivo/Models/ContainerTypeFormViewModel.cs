using System;
using System.Web;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Models;
using Adapting.Network.Web.Models.Contents;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Models
{
    public class ContainerTypeFormViewModel:FormViewModel<ContainerType,Guid>
    {
        public SelectList AllTypes { get; internal set; }
        public SelectList Workflows { get; set; }
        public SchemaViewModel SchemaViewModel { get; set; }
        public string[] Cultures { get; set; }
        public string CapacityC { get; set; }
        /// <summary>
        /// Imagen que representa un contenedor pequeño y vacio.
        /// </summary>
        public HttpPostedFileBase SmallEmptyContainerImage { get; set; }
        /// <summary>
        /// Imagen que representa un contenedor pequeño y lleno.
        /// </summary>
        public HttpPostedFileBase SmallFilledContainerImage { get; set; }
        /// <summary>
        /// Imagen que representa un contenedor grande y vacio.
        /// </summary>
        public HttpPostedFileBase LargeEmptyContainerImage { get; set; }
        /// <summary>
        /// Imagen que representa un contenedor grande y lleno.
        /// </summary>
        public HttpPostedFileBase LargeFilledContainerImage { get; set; }

        public override bool IsNew()
        {
            return (Id == Guid.Empty && (Code == Guid.Empty.ToString() || string.IsNullOrEmpty(Code)));
        }
        public override void UpdateItem(ContainerType item)
        {
            item.Code = this.Item.Code;
            item.Name = this.Item.Name;
            item.Description = this.Item.Description;
            if (IsNew())
            {
                item.AllowsDocuments = this.Item.AllowsDocuments;
            }
            item.CapacityContainer = this.Item.CapacityContainer;
            item.CapacityDocument = this.Item.CapacityDocument;
            item.LinearMeters = this.Item.LinearMeters;
        }
        public override void Validate(Controller controller)
        {
            base.Validate(controller);
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();

            if (Item.CapacityDocument==0 && Item.AllowsDocuments)
            {
                controller.ModelState.AddModelError("capacityDocument", controller.Resource("Archivo, CapacityValue"));
            }

            if(int.TryParse(this.CapacityC,out int x))
            {
                Item.CapacityContainer = x;
            }
            else
            {
                controller.ModelState.AddModelError("capacityContainer", controller.Resource("Archivo, CapacityCValue"));
            }

            if (archivoService.FindContainerTypeByCodeExceptActual(Item.Code, this.Id).Count > 0)
            {
                controller.ModelState.AddModelError("code", controller.Resource("Archivo, ContainerTypeExist"));
            }

            int capacidadMinimaRequerida = archivoService.GetCapacidadMaximaHijos(Item);
            if (Item.CapacityContainer < capacidadMinimaRequerida)
            {
                controller.ModelState.AddModelError("capacityContainer", controller.Resource("Archivo, CapacityCLess", capacidadMinimaRequerida));
            }

            if(!IsNew())
            {
                if (Item.AllowsDocuments)
                {
                    int capacidadMinimaFoliosRequerida = archivoService.GetCapacidadMaximaDocsHijos(Item);
                    if (Item.CapacityDocument < capacidadMinimaFoliosRequerida)
                    {
                        controller.ModelState.AddModelError("capacityDocument", controller.Resource("Archivo, CapacityDocLess", capacidadMinimaFoliosRequerida));
                    }
                }
            }
            
        }
    }
}
