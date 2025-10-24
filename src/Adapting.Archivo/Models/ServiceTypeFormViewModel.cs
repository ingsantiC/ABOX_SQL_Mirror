using System;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Models;
using Adapting.Document.Domain;
using Adapting.Network.Web.Models.Contents;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Models
{
    public class ServiceTypeFormViewModel : FormViewModel<ServiceType, Guid>
    {
        public SelectList AllTypes { get; internal set; }
        public SelectList Workflows { get; set; }
        public SchemaViewModel SchemaViewModel { get; set; }
        public Folder RootFolder { get; set; }
        public string[] Cultures { get; set; }

        public override bool IsNew()
        {
            return (Id == Guid.Empty && (Code == Guid.Empty.ToString() || string.IsNullOrEmpty(Code)));
        }

        public override void UpdateItem(ServiceType item)
        {
            item.Code = this.Item.Code;
            item.Description = this.Item.Description;
            item.Name = this.Item.Name;
            item.Workflow = this.Item.Workflow;
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);
            var serviceService = ServiceLocator.Current.GetInstance<IServiceService>();
            if (serviceService.FindServiceTypeByCodeExceptActual(Item.Code, this.Id).Count > 0)
            {
                controller.ModelState.AddModelError("code", controller.Resource("Archivo, ServiceTypeExist"));
            }
        }
    }
}
