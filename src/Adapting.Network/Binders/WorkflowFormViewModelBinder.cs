namespace Adapting.Network.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Core.Models.Workflow;
    using Core.Web.Binding;
    using Core.Web.Extensions;
    using Core.Workflow;

    internal class WorkflowFormViewModelBinder : IFilteredModelBinder
    {
        public IWorkflowService WorkflowService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as WorkflowFormViewModel ?? new WorkflowFormViewModel();

            model.Id = helper.BindGuid("id");
            model.IsDMN = helper.BindBool("isDmn");

            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("id") == "undefined" ? string.Empty : helper.BindText("id");
            }

            model.Item = new Workflow
                             {
                                 Name = helper.BindCultureString("Name"),
                                 IsAvailable = helper.BindBool("Available"),
                                 IsFrozen = helper.BindBool("Frozen"),
                                 IsProtected = helper.BindBool("isProtected"),
                                 Code = helper.BindText("code"),
                                 EntityName = helper.BindText("entity"),
                                 ExternalReport= helper.BindText("ExternalReport")
                                 
            };
            
            // Recoge el archivo
            try
            {
                var file = controllerContext.HttpContext.Request.Files["workflowFile"];

                if (file != null && file.ContentLength > 0)
                {
                    model.Item.WorkflowFile = file.ToFile("workflow");
                    model.PostedFile = file;
                }
                else
                {
                    // Recogemos la edición online del xml
                    var xmlContent = bindingContext.ValueProvider.GetValue("xmlContent");

                    if (xmlContent != null)
                    {
                        model.XmlContent = bindingContext.ValueProvider.GetValue("xmlContent").AttemptedValue;
                    }
                }
            }
            catch (KeyNotFoundException)
            {
                // No hacemos nada, no esta el fichero
            }

            //Se carga la imagen si tiene
            var workflowImage = controllerContext.HttpContext.Request.Files["workflowImage"];

            if (workflowImage != null && workflowImage.ContentLength > 0)
            {
                model.WorkflowImage = workflowImage;
            }

            // Si estamos recargando la página tras un fallo de validación, volvemos a cargar el fichero
            if (model.Item.WorkflowFile == null && !model.IsNew())
            {
                var storedXml = WorkflowService.GetWorkflow(model.Id);
                if (storedXml != null)
                {
                    model.Item.WorkflowFile = storedXml.WorkflowFile;
                }                
            }
            model.SelectedTab = helper.BindText("SelectedTab");
            model.ActionToRedirect = helper.BindText("actionToRedirect");
           

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(WorkflowFormViewModel));
        }
    }
}
