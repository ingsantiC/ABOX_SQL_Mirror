namespace Adapting.Network.Tests.Controllers
{
    using System.Linq;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Adapting.Core.Models.Workflow;
    using Adapting.Core.TestHelpers.Services;
    using Adapting.Core.TestHelpers.Web;
    using Adapting.Core.Web.Models;
    using Adapting.Core.Workflow;
    using Castle.MicroKernel.Registration;
    using Common.Data;
    using Network.Controllers;
    using NUnit.Framework;

    public class WorkflowControllerFixture : NetworkBaseControllerFixture
    {
        private WorkflowController WorkflowController;

        protected IRepository<Workflow> WorkflowRepository { get; set; }
        
        protected IWorkflowService WorkflowService { get; set; }

        protected IContentService ContentsService { get; set; }

        [SetUp]
        public void WorkflowControllerFixtureSetup()
        {
            WorkflowService = new TestWorkflowService();
            Container.Kernel.Register(Component.For<IWorkflowService>().Instance(this.WorkflowService));

            WorkflowRepository = Mocks.DynamicMock<IRepository<Workflow>>();

            Container.Register(Component.For<WorkflowController>());

            WorkflowController = Container.Resolve<WorkflowController>();

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });

            Builder.HttpContext.User = principal;

            Builder.InitializeController(WorkflowController);

            WorkflowController.ValueProvider = new TestValueProvider();
        }

        [Test]
        public void ListWorkflowActionTest()
        {
            using (Mocks.Record())
            {

            }

            using (Mocks.Playback())
            {
                var result = WorkflowController.List(new ListInfo { Page = 1, PageSize = 10 }) as ViewResult;

                Assert.That(result.ViewName, Is.EqualTo("List"));
                Assert.That(result.ViewData.Model, Is.TypeOf(typeof(WorkflowListViewModel)));
                Assert.That((result.ViewData.Model as WorkflowListViewModel).Items.ToList(), Is.EqualTo(WorkflowService.FindAllWorkflows()));
            }
        }
    }
}
