using System.Web;
using NHibernate;

namespace Adapting.Core.TestHelpers.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Application;
    using Contents;
    using Interfaces;
    using Workflow;
    using Common.Culture;
    using Common.Interfaces;
    using System.Drawing;

    public class TestWorkflowService : IWorkflowService
    {
        private File WorkflowXml1 { get; set; }
        private File WorkflowXml2 { get; set; }
        private Workflow Workflow1 { get; set; }
        private Workflow Workflow2 { get; set; }

        private IList<Workflow> Workflows { get; set; }

        public TestWorkflowService()
        {
            WorkflowXml1 = new File { Name = "workflow1", MimeType = "text/xml" };
            WorkflowXml2 = new File { Name = "workflow2", MimeType = "text/xml" };

            this.WorkflowXml1.GetType().GetProperty("Id").SetValue(this.WorkflowXml1, new Guid("671DA524-8AC6-4080-976E-E6002967A60E"), null);
            this.WorkflowXml2.GetType().GetProperty("Id").SetValue(this.WorkflowXml2, new Guid("AD92961E-ABE0-4D6B-B6F2-BAF866052382"), null);


            Workflow1 = new Workflow { WorkflowFile = WorkflowXml1, IsAvailable = true};
            Workflow2 = new Workflow { WorkflowFile = WorkflowXml2, IsAvailable = true};

            this.Workflow1.GetType().GetProperty("Id").SetValue(this.Workflow1, new Guid("D3D3B86D-FA4E-487E-AE49-C85238C96582"), null);
            this.Workflow2.GetType().GetProperty("Id").SetValue(this.Workflow2, new Guid("B19ECA49-D6C2-4349-BDCF-2E17F525584B"), null);

            Workflows = new List<Workflow> { Workflow1, Workflow2 };
        }

        public void Initialize()
        {
            
        }

        public IQueryable<WorkflowLog> FindWorkflowLogs(StaticContent document)
        {
            throw new NotImplementedException();
        }

        public IQueryOver<WorkflowLog, WorkflowLog> FindAllWorkflowsLogs()
        {
            throw new NotImplementedException();
        }

        public WorkflowLog SaveWorkflowLog(WorkflowLog workflowLog)
        {
            throw new NotImplementedException();
        }

        public void DeleteWorkflowLog(WorkflowLog workflowLog)
        {
            
        }

        public Workflow GetWorkflow(CultureString name)
        {
            return Workflow1;
        }

        public Workflow GetWorkflow(Guid id)
        {
            return Workflow1;
        }

        public Workflow GetWorkflow(string code)
        {
            return Workflow1;
        }

        public IEnumerable<Workflow> FindAllWorkflows()
        {
            return Workflows;
        }

        public IEnumerable<Workflow> FindAllWorkflowsAvailableWorkflowsByEntity(string entity)
        {
            return Workflows;
        }

        public IEnumerable<Workflow> FindWorkflowByCodeExceptActual(string code, Guid id)
        {
            return Workflows;
        }

        public Workflow SaveWorkflow(Workflow workflow)
        {
            return workflow;
        }

        public Workflow UpdateWorkflow(Workflow workflow)
        {
            return workflow;
        }
        
        public bool DeleteWorkflow(string code)
        {
            return true;
        }
       
        public bool DeleteWorkflow(Guid id)
        {
            var wfs = (from wf in Workflows
                           where wf.Id == id
                           select wf).FirstOrDefault();

            if (wfs != null)
            {
                Workflows.Remove(wfs);

                return true;
            }

            return false;
        }

        public bool DeleteWorkflow(Workflow workflow)
        {
            return true;
        }

        public IDictionary<string, string> GetAllEntitiesWithWorkflows(Controller controller)
        {
            return new Dictionary<string, string>();
        }

       
        public string GenerateWorkflowCode()
        {
            throw new NotImplementedException();
        }

        public bool IsCodeEditable()
        {
            throw new NotImplementedException();
        }

        public XmlStateMachine LoadWorkflow<T>(T document) where T : ITypedNode, IHasWorkflow
        {
            return new XmlStateMachine(document, "workflow.xml");
        }

        public IList<TransitionInfo> GetWorkflowTransitions<T>(IPrincipal user, T item, WorkflowContextBase context) where T : IWorkflableContent
        {
            return new List<TransitionInfo>();
        }

        public WorkflowResult ExecuteWorkflow<T>(T item, WorkflowContextBase context) where T : IContent, ITypedNode, IHasWorkflow
        {            
            return new WorkflowResult(true);
        }

        public IList<StateInfo> GetAllPossibleInitialStates<T>(T item) where T : IHasWorkflow, ITypedNode
        {
            return new List<StateInfo>();
        }

        /// <summary>
        /// Obtiene información de todos los estados de un Workflow
        /// </summary>
        /// <param name="workflow"></param>
        /// <returns></returns>
        public IList<StateInfo> GetAllStates(Workflow workflow)
        {
            return new List<StateInfo>();
        }

        /// <summary>
        /// Obtiene información de todos los estados de un Workflow que puede ver un usuario.
        /// </summary>
        /// <param name="workflow"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public IList<StateInfo> GetAllWorkflowStatesByUser(Workflow workflow, IPrincipal user)
        {
            return  new List<StateInfo>();
        }

        public XmlStateMachine GetStateMachine(Workflow workflow)
        {
            return null;
        }

        public void SetWorkflowPermissions(IContent staticContent, StateInfo stateInfo)
        {
            
        }

        public TransitionInfo GetTransitionWithCheckedGuard<T>(string transition, T item, WorkflowContextBase workflowContext) where T : IWorkflableContent
        {
            throw new NotImplementedException();
        }

        public WorkflowResult ValidateXml(string workflowPath)
        {
            return new WorkflowResult(true);
        }

        public WorkflowResult ValidateXmlContent(string workflowPath)
        {
            return new WorkflowResult(true);
        }

        public WorkflowResult OnCreateItemWithWorkflow<T>(T item, WorkflowContextBase context) where T : IContent, ITypedNode, IHasWorkflow
        {
            return new WorkflowResult(true);
        }

        public bool IsValidState<T>(T item) where T : StaticContent, IHasWorkflow, ITypedNode
        {
            return true;
        }

        public bool IsValidState<T>(T item, XmlStateMachine workflow) where T : StaticContent, IHasWorkflow, ITypedNode
        {
            return true;
        }

        public WorkflowKeyword GetWorkflowKeyword(WorkflowContextBase context, string keyword)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<IWorkflowKeyword> FindAllWorkflowKeywords()
        {
            throw new NotImplementedException();
        }

        public bool IsWorkflowKeyword(string keyword)
        {
            throw new NotImplementedException();
        }

        public void SaveImage(Workflow item, HttpPostedFileBase fileStream, string suffix)
        {
            throw new NotImplementedException();
        }

        public void SaveImage(Workflow item, HttpPostedFileBase fileStream, string suffix, string id, string code)
        {
            throw new NotImplementedException();
        }

        public List<TransitionInfo> GetForwardOrBacKTransitionInfos(StaticContent content, string suffixOfTransition, IPrincipal user)
        {
            throw new NotImplementedException();
        }

        public WorkflowResult ExecuteGoForwardOrBacKToState(StaticContent origen, string suffixOfTransition, IPrincipal user)
        {
            throw new NotImplementedException();
        }

        public bool ValidateXmlContent(Workflow workflow, out string message)
        {
            message = string.Empty;
            return true;
        }

        public string BpmnToXml(string xmlBpmn, string fileName, out Image bpmnImage, Workflow item)
        {
            throw new NotImplementedException();
        }

        public WorkflowResult ExecuteGoForwardOrBacKToStateWithoutValidatingPermission(StaticContent content, string suffixOfTransition, IPrincipal user)
        {
            throw new NotImplementedException();
        }

        public WorkflowResult ValidateTransitionsContent(StaticContent content, string suffixOfTransition, IPrincipal user)
        {
            throw new NotImplementedException();
        }

        public WorkflowResult ExecuteGoForwardOrBacKToStateMasive(StaticContent origen, string suffixOfTransition, IPrincipal user, string massiveUser)
        {
            throw new NotImplementedException();
        }

        public WorkflowResult OnCreateItemWithWorkflowMassive<T>(T item, WorkflowContextBase context) where T : IContent, ITypedNode, IHasWorkflow
        {
            throw new NotImplementedException();
        }
    }
}
