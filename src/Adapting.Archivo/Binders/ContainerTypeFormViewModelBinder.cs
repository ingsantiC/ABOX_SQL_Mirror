using System;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Models;
using Adapting.Common.Util;
using Adapting.Core.Web.Binding;
using Adapting.Core.Workflow;

namespace Adapting.Archivo.Binders
{
    public class ContainerTypeFormViewModelBinder: IFilteredModelBinder
    {
        public IWorkflowService WorkflowService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as ContainerTypeFormViewModel ?? new ContainerTypeFormViewModel();

            model.Item = new ContainerType();
            model.Id = helper.BindGuid("Id");
            model.Code = helper.BindText("Id");
            
            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("Id") == "undefined" ? string.Empty : helper.BindText("Id");
            }

            model.Item.Code = helper.BindText("code").SanitizeUrlParam();
            model.Item.Name = helper.BindCultureString("name");
            model.Item.Description = helper.BindText("description");
            model.Item.AllowsDocuments = helper.BindBool("allowsDocument");
            model.Item.Workflow = helper.BindEntityByGuid("workflow", x => WorkflowService.GetWorkflow(x));
            model.Item.NoInheritTemplate = false;
            model.Item.NoInheritWorkflow = false;
            model.Item.IsLocked = false;
            model.Item.IsProtected = false;
            model.Item.CapacityContainer = helper.BindInt("capacityContainer");
            model.Item.CapacityDocument = helper.BindInt("capacityDocument");
          
            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.CapacityC = helper.BindText("capacityContainer");
            model.Item.LinearMeters = helper.BindBool("LinearMeters");

            model.Item = new ContainerType();
            model.Id = helper.BindGuid("id");
            model.Item.Code = helper.BindText("code");
            model.Item.Name = helper.BindCultureString("name");
            model.Item.Description = helper.BindText("description");
            model.Item.AllowsDocuments = helper.BindBool("allowsDocument");
            model.Item.Workflow = helper.BindEntityByGuid("workflow", x => WorkflowService.GetWorkflow(x));
            model.Item.NoInheritTemplate = false;
            model.Item.NoInheritWorkflow = false;
            model.Item.IsLocked = false;
            model.Item.IsProtected = false;
            model.CapacityC = helper.BindText("capacityContainer");
            model.Item.CapacityDocument = helper.BindInt("capacityDocument");
            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.Item.LinearMeters = helper.BindBool("LinearMeters");

            var smallFilledContainerImage = controllerContext.HttpContext.Request.Files["smallFilledContainerImage"];

            if (smallFilledContainerImage != null && smallFilledContainerImage.ContentLength > 0)
            {
                model.SmallFilledContainerImage = smallFilledContainerImage;
            }

            var largeFilledContainerImage = controllerContext.HttpContext.Request.Files["largeFilledContainerImage"];

            if (largeFilledContainerImage != null && largeFilledContainerImage.ContentLength > 0)
            {
                model.LargeFilledContainerImage = largeFilledContainerImage;
            }

            var smallEmptyContainerImage = controllerContext.HttpContext.Request.Files["smallEmptyContainerImage"];

            if (smallEmptyContainerImage != null && smallEmptyContainerImage.ContentLength > 0)
            {
                model.SmallEmptyContainerImage = smallEmptyContainerImage;
            }

            var largeEmptyContainerImage = controllerContext.HttpContext.Request.Files["largeEmptyContainerImage"];

            if (largeEmptyContainerImage != null && largeEmptyContainerImage.ContentLength > 0)
            {
                model.LargeEmptyContainerImage = largeEmptyContainerImage;
            }

            
            return model;

        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ContainerTypeFormViewModel));
        }
    }
}
