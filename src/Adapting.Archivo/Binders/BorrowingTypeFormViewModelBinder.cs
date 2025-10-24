using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Models;
using Adapting.Core.Web.Binding;
using Adapting.Core.Workflow;
using Adapting.Document.Services;

namespace Adapting.Archivo.Binders
{
    public class BorrowingTypeFormViewModelBinder: IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }
        public IWorkflowService WorkflowService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as BorrowingTypeFormViewModel ?? new BorrowingTypeFormViewModel();

            model.Item = new BorrowingType();

            model.Id = helper.BindGuid("id");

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
            return modelType.IsAssignableFrom(typeof(BorrowingTypeFormViewModel));
        }
    }
}
