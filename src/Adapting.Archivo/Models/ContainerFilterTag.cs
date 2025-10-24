using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Common.Exceptions;
using Adapting.Common.Util;
using Adapting.Core.Creators;
using Adapting.Core.Metadata;
using Adapting.Core.Web.Attributes;
using Adapting.Core.Web.Binding;
using Adapting.Core.Web.Tags;
using Adapting.Network.Helpers.Parsers;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Models
{
    [FilterTag(typeof(Container))]
    public class ContainerFilterTag : IFilterTag
    {
       
        public ContainerType ContainerType { get; set; }
        public string containerType { get; set; }
        public IList<string> ContainerTypes { get; set; }
        public EntityTypeBase GetEntityType()
        {
            return this.ContainerType;
        }

        public void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
           var helper = new ModelBindingHelper(bindingContext);
           var containerService = ServiceLocator.Current.GetInstance<IArchivoService>();
           this.ContainerTypes = (from p in containerService.FindAllContainerTypes() select p.Name.ToString()).ToList();
           this.containerType = helper.BindText("ContainerTypes");
        }

        public IEnumerable<object> Apply(IEnumerable<object> collection)
        {
            IEnumerable<Container> filterCollection = collection as IEnumerable<Container>;
            if (filterCollection != null)
            {
                if (this.ContainerType != null)
                {
                    filterCollection = filterCollection.Where(x => x.EntityType == this.ContainerType);
                }

                if (!string.IsNullOrEmpty(containerType))
                {
                    filterCollection = filterCollection.Where(x => x.EntityType.Name.SingleString.RemoveAccentsAndLowercase().Contains(containerType.RemoveAccentsAndLowercase()));
                }
                return filterCollection;
            }
            return collection;
        }

        public void CreateLabel(string tempFile, string code)
        {
            var containerService = ServiceLocator.Current.GetInstance<IArchivoService>();
            var container = containerService.GetContainer(code);

            if (container == null)
            {
                throw new ResourceNotFoundException(string.Format("No se ecuentra el documento {0}", code));
            }

            var title = new StringParser().Parse(container.Title.SingleString, 40);
            new BarcodeCreator().CreateBarcodePdf(tempFile, container.Code, title);
            containerService.LabelContainer(container);
        }

        public void CreateLabels(string tempFile, object entities)
        {
            var containerService = ServiceLocator.Current.GetInstance<IArchivoService>();
            IEnumerable<Container> containers = entities as IEnumerable<Container>;
            if (containers == null)
            {
                throw new ArgumentNullException("containers");
            }
            new BarcodeCreator().CreateBarcodePdf(tempFile, containers);
            foreach (var container in containers)
            {
                containerService.LabelContainer(container);
            }
        }

        public void UndoLabel(string code)
        {
        }

        public void UndoLabels(object entities)
        {
        }
    }
}
