using System;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Models;
using Adapting.Core.Web.Binding;
using Adapting.Core.Workflow;

namespace Adapting.Archivo.Binders
{
    public class ServiceTypeFormViewModelBinder: IFilteredModelBinder
    {
        public IWorkflowService WorkflowService { get; set; }
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as ServiceTypeFormViewModel ?? new ServiceTypeFormViewModel();

            model.Item = new ServiceType();

            model.Id = helper.BindGuid("id");
            model.Code = helper.BindText("id");

            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("id") == "undefined" ? string.Empty : helper.BindText("id");
            }
           
            model.Item.Code = helper.BindText("code");
            model.Item.Name = helper.BindCultureString("name");
            model.Item.IsProtected = helper.BindBool("isProtected");
            model.Item.Description = helper.BindText("description");
            model.Item.Workflow = helper.BindEntityByGuid("workflow", x => WorkflowService.GetWorkflow(x));
            model.ActionToRedirect = helper.BindText("actionToRedirect");

           
            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ServiceTypeFormViewModel));
        }
    }
}
