namespace Adapting.Document.Tests.Workflow.Guards
{
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Castle.Windsor.Configuration.Interpreters;
    using Common.Culture;
    using Common.Windsor;
    using Core.Contents;
    using Core.Workflow;
    using Core.Workflow.Actions;
    using Document.Workflow;
    using Document.Workflow.Guards;
    using Document.Domain;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using Rhino.Mocks;
    using System.Collections.Generic;

    [TestFixture]
    public class IsNotADocumentDraftGuardFixture
    {
        private IWindsorContainer Container;

        protected MockRepository Mocks { get; private set; }

        [SetUp]
        public void Init()
        {
            Container = new WindsorContainer(new XmlInterpreter());

            Mocks = new MockRepository();
                  
            Container.Register(Component.For(typeof(IWorkflowAction)).ImplementedBy(typeof(IsNotADocumentDraftGuard)).Named("IsNotADocumentDraftGuard"));

            var locator = new WindsorServiceLocator(Container);

            ServiceLocator.SetLocatorProvider(() => locator);
        }

        [Test]
        public void AssertIsADocumentDraft()
        {
            var document = new Document { Code = "DOC1", MainFile = null };

            var context = new WorkflowContextBase("Pending", "Approve")
            {
                Comments = new CultureString("<string default=\"es\"><value lang=\"es\"></value></string>"),
                Content = document
            };

            var guardParams = new List<WorkflowGuardParam>();

            var guard = new IsNotADocumentDraftGuard();

            using (Mocks.Record())
            {
    
            }
            using (Mocks.Playback())
            {
                var result = guard.Execute(context, guardParams);

                Assert.IsFalse(result.IsSuccess);
            }
        }

        [Test]
        public void AssertIsNotADocumentDraft()
        {
            var document = new Document { Code = "DOC1", MainFile = new File() };

            var context = new WorkflowContextBase("Pending", "Approve")
            {
                Comments = new CultureString("<string default=\"es\"><value lang=\"es\"></value></string>"),
                Content = document
            };

            var guardParams = new List<WorkflowGuardParam>();

            var guard = new IsNotADocumentDraftGuard();

            using (Mocks.Record())
            {

            }
            using (Mocks.Playback())
            {
                var result = guard.Execute(context, guardParams);

                Assert.IsTrue(result.IsSuccess);
            }

        }
    }
    
}