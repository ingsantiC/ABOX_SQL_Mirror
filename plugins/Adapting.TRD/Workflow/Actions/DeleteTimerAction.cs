namespace Adapting.TRD.Workflow.Actions
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using Core.Contents;
    using Core.Metadata;
    using Core.Workflow;
    using Core.Workflow.Actions;
    using Services;
    using Microsoft.Practices.ServiceLocation;


    [Export(typeof(IWorkflowAction))]
    public class DeleteTimerAction : IWorkflowAction
    {
        private IContentService contentService;
        private IContentService ContentService { get { return this.contentService ?? (this.contentService = ServiceLocator.Current.GetInstance<IContentService>()); } }
        public ICustomFieldService CustomFieldService { get; set; }

        private string ActionName = "DeleteTimer";


        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> actionParams)
        {
            WorkflowActionParam workflowResultDate = actionParams.Where(x => x.Name.ToLower() == ActionArguments.WorkflowResultDate.ToLower()).FirstOrDefault();
            var staticContent = context.Content as StaticContent;
            StaticContent Static = ContentService.GetContent(staticContent.Id);

            if (workflowResultDate.Value != null)
            {
                if (workflowResultDate.Value.ToLower() == "globaldate")
                {
                    staticContent.GlobalDate = null;
                }
                else if (workflowResultDate.Value.ToLower() == "localdate")
                {
                    staticContent.LocalDate = null;
                }
            }
            else
            {
                return new WorkflowResult(false, "La acción \"" + ActionName + "\" requiere parámetros obligatorios.");
            }

            return new WorkflowResult(true);

        }


        public WorkflowResult Validate(WorkflowAction workflowAction)
        {

            WorkflowActionParam workflowResultDate = workflowAction.WorkflowParams.Where(x => x.Name.ToLower() == ActionArguments.WorkflowResultDate.ToLower()).FirstOrDefault();
    
            var args = GetArgumentsInfo();
            var mandatoryArgs = args.Where(x => x.MinOccurs > 0);

            if (workflowAction.WorkflowParams == null || !mandatoryArgs.All(x => workflowAction.WorkflowParams.Any(y => y.Name == x.Name)))
            {
                return new WorkflowResult(false, "La acción \"" + ActionName + "\" requiere parámetros obligatorios.");
            }

            var fieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

            foreach (var workflowParam in workflowAction.WorkflowParams)
            {
                var arg = args.FirstOrDefault(x => x.Name == workflowParam.Name);
                if (arg != null)
                {

                    if (string.IsNullOrWhiteSpace(workflowParam.Value) && arg.MinOccurs > 0)
                    {
                        if (workflowResultDate.Value == null)
                        {
                            return new WorkflowResult(false, "La acción \"" + ActionName + "\" requiere parámetros obligatorios.");
                        }
                        
                        else
                        {
                            return new WorkflowResult(false, "Debe asignarle un valor al parámetro \"" + workflowParam.Name + "\" de la acción \"" + ActionName + "\".");
                        }

                    }

                    if (workflowResultDate.Value == null )
                    {
                        return new WorkflowResult(false, "La acción \"" + ActionName + "\" requiere parámetros obligatorios.");
                    }
                    else if (workflowParam.Name == "workflowResultDate")
                    {
                        
                        if (workflowParam.Value.ToLower() == "globaldate" || workflowParam.Value.ToLower() == "localdate")
                        {
                        }
                        else
                        {
                            return new WorkflowResult(false, "No existe  el parámetro \"" + workflowParam.Name + "\" de la acción \"" + ActionName + "\".");
                        }
                    }
                    else
                    {
                        if (arg.FieldType.ToLower() == "metadata" && !fieldService.ExistsField(workflowParam.Value))
                        {
                            return new WorkflowResult(false, "No existe el metadato definido en el parámetro \"" + workflowParam.Name + "\" de la acción \"" + ActionName + "\".");
                        }
                    }

                }
            }


            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Calcula la fecha final desde una fecha inicial + plazo + numProrroga*diasPorProrroga, saltandose los días definidos como no validos en un XML situado en Config/Calendars/";
        }

        public string GetDisplayName()
        {
            return "Calcular fecha con festivos";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            var arguments = new List<WorkflowArgumentInfo>
                                {
                                     new WorkflowArgumentInfo(ActionArguments.WorkflowResultDate, "Campo en la base de datos", "GlobalDate -LocalDate", 1, 1, "Metadata"),
                                   
                                };
            return arguments;
        }
        internal class ActionArguments
        {
            
            public const string WorkflowResultDate = "workflowResultDate";
           
        }


    }
}
