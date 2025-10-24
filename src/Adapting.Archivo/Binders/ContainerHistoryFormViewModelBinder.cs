using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Core.Web.Binding;

namespace Adapting.Archivo.Binders
{
    public class ContainerHistoryFormViewModelBinder : IFilteredModelBinder
    {
        public IArchivoService ArchiveService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as ContainerHistoryFormViewModel ?? new ContainerHistoryFormViewModel();

            model.Id = helper.BindGuid("id");

            if (model.Id == Guid.Empty)
            {
                model.ContainerCode = helper.BindText("id");
                model.Item = ArchiveService.GetContainer(model.ContainerCode);
            }
            else
            {
                model.Item = ArchiveService.GetContainer(model.Id);
            }


            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ContainerHistoryFormViewModel));
        }

    }
}
