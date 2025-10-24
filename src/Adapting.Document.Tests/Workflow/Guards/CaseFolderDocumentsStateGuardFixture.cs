namespace Adapting.Document.Tests.Workflow.Guards
{
    using System.Collections.Generic;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Castle.Windsor.Configuration.Interpreters;
    using Common.Culture;
    using Common.Windsor;
    using Core.Workflow;
    using Core.Workflow.Guards;
    using Document.Domain;
    using Document.Workflow;
    using Document.Workflow.Guards;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class CaseFolderDocumentsStateGuardFixture
    {
        private IWindsorContainer Container;

        protected MockRepository Mocks { get; private set; }

        private CaseFolderDocumentsStateGuard Guard;

        private IList<WorkflowGuardParam> GuardParams { get; set; }

        [SetUp]
        public void Init()
        {
            Container = new WindsorContainer(new XmlInterpreter());

            Mocks = new MockRepository();

            Container.Register(Component.For(typeof (IWorkflowGuard)).ImplementedBy(typeof (CaseFolderDocumentsStateGuard)).Named("CaseFolderDocumentsStateGuard"));

            var locator = new WindsorServiceLocator(Container);

            ServiceLocator.SetLocatorProvider(() => locator);

            Guard = new CaseFolderDocumentsStateGuard();

            GuardParams = new List<WorkflowGuardParam>();
        }

        [Test]
        public void Execute_CheckDocumentStates_False()
        {
            var caseFolder = new CaseFolder { Code = "expediente01" };

            var document1 = new Document { Code = "doc01", WorkflowState = "Published" };
            var document2 = new Document { Code = "doc02", WorkflowState = "Published" };
            var document3 = new Document { Code = "doc03", WorkflowState = "Published" };
            var document4 = new Document { Code = "doc04", WorkflowState = "Pending" };

            caseFolder.AddChildren(document1);
            caseFolder.AddChildren(document2);
            caseFolder.AddChildren(document3);
            caseFolder.AddChildren(document4);

            var stateNameParam = new WorkflowGuardParam("statename", "Published");

            GuardParams.Add(stateNameParam);

            var context = new WorkflowContextBase
                              {
                                  Content = caseFolder,
                                  Comments = new CultureString("es-ES", string.Empty)
                              };

            var result = Guard.Execute(context, GuardParams);

            Assert.IsFalse(result.IsSuccess);
            Assert.IsNotNullOrEmpty(result.Message);
        }

        [Test]
        public void Execute_CheckDocumentStates_True()
        {
            var caseFolder = new CaseFolder { Code = "expediente01" };

            var document1 = new Document { Code = "doc01", WorkflowState = "Published" };
            var document2 = new Document { Code = "doc02", WorkflowState = "Published" };
            var document3 = new Document { Code = "doc03", WorkflowState = "Published" };
            var document4 = new Document { Code = "doc04", WorkflowState = "Published" };

            caseFolder.AddChildren(document1);
            caseFolder.AddChildren(document2);
            caseFolder.AddChildren(document3);
            caseFolder.AddChildren(document4);

            var stateNameParam = new WorkflowGuardParam("statename", "Published");

            GuardParams.Add(stateNameParam);

            var context = new WorkflowContextBase
            {
                Content = caseFolder,
                InitialState = "Pending",
                Comments = new CultureString("es-ES", string.Empty),
            };

            var result = Guard.Execute(context, GuardParams);

            Assert.IsTrue(result.IsSuccess);
            Assert.IsNullOrEmpty(result.Message);
        }

        [Test]
        public void Validate_CaseFolderDocumentsState_True()
        {
            var action = new CaseFolderDocumentsStateGuard();

            var stateName = new WorkflowGuardParam("stateName", "Approved");

            var workflowGuard = new WorkflowGuard("CaseFolderDocumentsState", null, null,
                                                  new List<WorkflowGuardParam> { stateName });

            var result = action.Validate(workflowGuard);

            Assert.IsTrue(result.IsSuccess);
            Assert.IsNullOrEmpty(result.Message);
        }

        [Test]
        public void Validate_MissingStateNameParam_False()
        {
            var action = new CaseFolderDocumentsStateGuard();

            var workflowGuard = new WorkflowGuard("CaseFolderDocumentsState", null, null,
                                                  new List<WorkflowGuardParam>());

            var result = action.Validate(workflowGuard);

            Assert.IsFalse(result.IsSuccess);
            Assert.IsNotNullOrEmpty(result.Message);
        }

        [Test]
        public void Validate_StateNameValueIsEmpty_False()
        {
            var action = new CaseFolderDocumentsStateGuard();

            var stateName = new WorkflowGuardParam("stateName", string.Empty);

            var workflowGuard = new WorkflowGuard("CaseFolderDocumentsState", null, null,
                                                  new List<WorkflowGuardParam> { stateName });

            var result = action.Validate(workflowGuard);

            Assert.IsFalse(result.IsSuccess);
            Assert.IsNotNullOrEmpty(result.Message);
        }
    }
}