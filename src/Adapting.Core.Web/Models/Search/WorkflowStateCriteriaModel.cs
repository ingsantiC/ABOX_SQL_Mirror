namespace Adapting.Core.Web.Models.Search
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Globalization;
    using System.Linq;
    using System.Web.Mvc;
    using Attributes;
    using Binding;
    using Common.Lucene;
    using Common.Util;
    using Core.Workflow;
    using Core.Metadata;
    using Extensions;
    using Lucene.Net.Search;
    using Microsoft.Practices.ServiceLocation;

    [CriteriaModel(typeof(WorkflowStateCriteriaModel), typeof(WorkflowStateCriteriaModel), Description = "Criterio de búsqueda por estado del workflow.")]
    public class WorkflowStateCriteriaModel : BaseCriteriaModel, ICriteriaModel
    {
        private IDictionary<OperatorSearchType, string> operators;

        private string entity;

        public IList<Workflow> Workflows { get; set; }

        public SelectList States { get; set; }

        public Workflow SelectedWorkflow { get; set; }
        public List<StateInfo> SelectedState { get; set; }
        public ICustomFieldService CustomFieldService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public EntityTypeBase EntityType { get; set; }

        public bool EntityTypeChange { get; set; }

        public string Name
        {
            get { return "WorkflowState"; }
        }

        public string Label
        {
            get { return "Core, WorkflowState"; }
        }

        public Query Query
        {
            get
            {
                if (this.SelectedState != null && this.SelectedWorkflow != null)
                {
                    switch (this.SelectedOperator)
                    {
                        case OperatorSearchType.Equal:
                        case OperatorSearchType.NotEqual:

                            var booleanQuery = new BooleanQuery();
                            
                            foreach(var state in this.SelectedState)
                            {
                                var stateNameTerm = SearchUtils.CreateTermQuery(this.Name, state.StateName);

                                booleanQuery.Add(stateNameTerm, BooleanClause.Occur.SHOULD);
                            }

                            return booleanQuery;
                    }
                }
                return null;
            }
        }

        public string ViewName
        {
            get { return "WorkflowStateCriteria"; }
        }

        [ImportingConstructor]
        public WorkflowStateCriteriaModel()
        {

        }

        public WorkflowStateCriteriaModel(string name)
        {
            this.CustomFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            this.WorkflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();
        }

        public string GetQueryString(HtmlHelper helper)
        {
            var statenames = "";
            foreach (var state in this.SelectedState)
            {
                if (string.IsNullOrWhiteSpace(statenames))
                    statenames = state.StateName;
                else
                    statenames += string.Format(" {0} {1}",helper.Resource("Core, Or").ToLower() + "", state.StateName);
            }

            switch (this.SelectedOperator)
            {
                case OperatorSearchType.Equal:
                    return string.Format("<strong>{0}</strong> <strong>{1}</strong> : {2}", helper.Resource(this.Label), helper.Resource("Core, Equal").ToLower(), statenames);
                case OperatorSearchType.NotEqual:
                    return string.Format("<strong>{0}</strong> <strong>{1}</strong> : {2}", helper.Resource(this.Label), helper.Resource("Core, Different").ToLower(), statenames);
            }
            return string.Empty;
        }

        public override void LoadModel(Controller controller)
        {
            if (!string.IsNullOrWhiteSpace(this.entity))
                this.Workflows = WorkflowService.FindAllWorkflowsAvailableWorkflowsByEntity(this.entity).ToList();
            
            if(this.Workflows == null)
                this.Workflows = WorkflowService.FindAllWorkflows().ToList();

            if (this.EntityTypeChange)
            {
                if (this.EntityType != null)
                {
                    if (this.EntityType.Workflow != null)
                    {

                        this.SelectedWorkflow = this.EntityType.Workflow;

                        controller.ModelState.SetModelValue(string.Format("drw{0}", Name),
                                                            new ValueProviderResult(this.SelectedWorkflow.Id,
                                                                                    this.SelectedWorkflow.Id.ToString(),
                                                                                    CultureInfo.InvariantCulture));

                        controller.ModelState.SetModelValue("value_WorkflowState", new ValueProviderResult(string.Empty, string.Empty, CultureInfo.InvariantCulture));

                    }
                    else
                    {
                        this.SelectedWorkflow = null;
                        controller.ModelState.SetModelValue("drwWorkflowState", new ValueProviderResult(string.Empty, string.Empty, CultureInfo.InvariantCulture));
                        controller.ModelState.SetModelValue("value_WorkflowState", new ValueProviderResult(string.Empty, string.Empty, CultureInfo.InvariantCulture));

                    }


                }
            }


            if (this.SelectedWorkflow != null)
            {
                var statesInfo = WorkflowService.GetAllStates(this.SelectedWorkflow).Where(x => x.StateName != Workflow.BeforeCreateState);

                var stateNames = statesInfo.ToDictionary(stateInfo => stateInfo.StateName, stateInfo => controller.Resource(stateInfo.GetStateName()).SanitizeWorkflow());

                var selectedItems = this.SelectedState.Select(selected => selected.StateName.ToString()).ToList();

                this.States = new SelectList(stateNames, "key", "value", selectedItems);
            }

            operators = new Dictionary<OperatorSearchType, string>
                            {
                                {OperatorSearchType.Equal, controller.Resource("Core, Equal")},
                                {OperatorSearchType.NotEqual, controller.Resource("Core, Different")}
                            };
        }

        public override void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            this.EntityType = helper.BindEntityByGuid("value_EntityType", x => CustomFieldService.GetEntityType(x));

            this.SelectedWorkflow = helper.BindEntityByGuid(string.Format("drw{0}", Name), x => WorkflowService.GetWorkflow(x));

            if (this.SelectedWorkflow != null)
            {
                var selectedState = helper.BindText(string.Format(stringValue, Name));

                var states = this.WorkflowService.GetAllStates(this.SelectedWorkflow);
                
                var selectedStates = selectedState.Split(',');

                if (selectedStates.Any())
                {
                    if (this.SelectedState == null)
                    {
                        this.SelectedState = new List<StateInfo>();
                    }
                    else
                    {
                        this.SelectedState.Clear();
                    }
                    foreach (
                        var stateinfo in
                            selectedStates.Select(state => states.FirstOrDefault(x => x.StateName == state)).Where(stateinf => stateinf != null))
                    {
                        this.SelectedState.Add(stateinfo);
                    }
                }
            }

            this.SelectedOperator = string.IsNullOrEmpty(helper.BindText("operator_" + this.Name)) ? OperatorSearchType.None : (OperatorSearchType)Enum.Parse(typeof(OperatorSearchType), helper.BindText("operator_" + this.Name));

            this.EntityTypeChange = helper.BindBool("EntityType_changed");

            this.entity = helper.BindText("entity");

        }

        public string ModuleName
        {
            get; set;
        }

        public override IDictionary<OperatorSearchType, string> Operators
        {
            get
            {
                return this.operators;
            }
        }
    }
}
