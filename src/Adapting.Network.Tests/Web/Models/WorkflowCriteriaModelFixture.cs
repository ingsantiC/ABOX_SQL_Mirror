namespace Adapting.Network.Tests.Web.Models
{
    using System.Collections.Generic;
    using Adapting.Core.Membership;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Workflow;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Network.Models.Search;
    using NUnit.Framework;

    [TestFixture]
    public class WorkflowCriteriaModelFixture : ControllerTestBase
    {

        private WorkflowCriteriaModel model;
        private IWorkflowService workflowService;
        private Workflow workflow;
        private IList<StateInfo> workflowStates;

        [SetUp]
        public void Init()
        {
            model = new WorkflowCriteriaModel();
            CreateTestData();
        }



        protected override void AddLocalServices(IWindsorContainer container)
        {
            workflowService = Mocks.DynamicMock<IWorkflowService>();
            container.Kernel.Register(Component.For(typeof (IWorkflowService)).Named("WorkflowService").Instance(workflowService));
        }

        private void CreateTestData()
        {
            var partRole = new RolePermissions { EntityCode = Role.Partner, Entity = "role"};
            var regRole = new RolePermissions { EntityCode = Role.Registered, Entity = "role"};

            workflow = new Workflow();


            var initialState = new StateInfo
            {
                StateName = "Initial",
                IsInitial = true,
                RolesPermissions = new List<RolePermissions> { partRole }
            };
            var inProcessState = new StateInfo
            {
                StateName = "Process",
                IsInitial = false,
                RolesPermissions = new List<RolePermissions> { regRole }
            };
            var endState = new StateInfo
            {
                StateName = "End",
                IsInitial = false,
                RolesPermissions = new List<RolePermissions> { partRole, regRole }
            };

            workflowStates = new List<StateInfo> { initialState, inProcessState, endState };
        }
    }
}
