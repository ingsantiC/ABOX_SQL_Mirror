namespace Adapting.Network.Binders
{
    using System;
    using System.Threading;
    using System.Web.Mvc;

    using Adapting.Common.Culture;

    using Common.Providers;
    using Core.Metadata;
    using Core.Web.Binding;
    using Core.Web.Providers;
    using Core.Web.Settings;
    using Core.Workflow;
    using Microsoft.Practices.ServiceLocation;
    using Models;

    public class MultipleTransitionsViewModelBinder : IFilteredModelBinder
    {
        public IGlobalSettings GlobalSettings { get; set; }
        
        public ICustomFieldService CustomFieldService { get; set; }

        public IWorkflowService WorkflowService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as MultipleTransitionModel ?? new MultipleTransitionModel();

            var entityName = helper.BindText("workflableEntity");
            if (!string.IsNullOrEmpty(entityName))
            {
                model.WorkfableEntity = EntityRegistry.GetType(entityName);
            }
            
            model.InitDate = helper.BindNullableDateTime("InitDate");
            model.EndDate = helper.BindNullableDateTime("EndDate");

            model.EntityType = helper.BindEntityByGuidOrString("entityTypeFilter", x => CustomFieldService.GetEntityType(x), x => CustomFieldService.GetEntityType(x));

            model.MultipleTransitionFilterType = helper.BindEnum<MultipleTransitionFilterType>("filterOption");

            model.Workflow = helper.BindEntityByGuidOrString("hWorkflowId", WorkflowService.GetWorkflow, WorkflowService.GetWorkflow);

            model.AllWorkflows = WorkflowService.FindAllWorkflowsAvailableWorkflowsByEntity(entityName);

            model.WorkflowState = helper.BindText("workflowState");


            model.SelectedIdStrings = helper.BindText("itemsSelected"); // este valor viene del paso del summary
            if (string.IsNullOrEmpty(model.SelectedIdStrings))
            {
                model.SelectedIdStrings = helper.BindText("ids_check");
            }


            model.IsSelection = helper.BindBool("isSelection");
            model.ExecuteTransitions = helper.BindBool("executeTransitions");
            model.OnlyCheckGuards = helper.BindBool("onlyCheckGuards");

            var comments = helper.BindText("comments");
            
            if (!string.IsNullOrEmpty(comments))
            {
                model.Comments = new CultureString(Thread.CurrentThread.CurrentCulture.Name, comments);
            }
            
            if (model.WorkfableEntity != null)
            {
                var filterTagProvider = ServiceLocator.Current.GetInstance<FilterMultipleTransitionProvider>();

                model.FilterMultipleTransition = filterTagProvider.GetMultipleTransitionFilter(model.WorkfableEntity);

                model.FilterMultipleTransition.MultipleTransitionFilterType = model.MultipleTransitionFilterType;                

                model.FilterMultipleTransition.BindModel(controllerContext, bindingContext);

                if (model.EntityType == null)
                {
                    model.EntityType = model.FilterMultipleTransition.EntityType;
                }
                else
                {
                    model.FilterMultipleTransition.EntityType = model.EntityType;
                }
            }
           
            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(MultipleTransitionModel));
        }       
    }
}
