namespace Adapting.Core.Tests.Workflow
{
    using System;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Castle.Windsor.Configuration.Interpreters;
    using Common.Interfaces;
    using Common.Logging;
    using Common.Windsor;
    using Core.Workflow;
    using Core.Workflow.Actions;
    using Core.Workflow.Guards;
    using Guards;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public class XmlStateMachineTests
    {
        private Workflowable wfo;

        private IWindsorContainer container;

        [SetUp]
        public void Init()
        {
            container = new WindsorContainer(new XmlInterpreter());
            //container.Kernel.AddComponentInstance<IWorkflowMethod>(typeof(ShowMessageMethod));
            container.Register(Component.For<IWorkflowAction>().ImplementedBy<ShowMessageAction>().Named("ShowMessageAction"));
            container.Register(Component.For<IWorkflowGuard>().ImplementedBy<TestGuard>().Named("TestGuard"));

            var locator = new WindsorServiceLocator(container);

            ServiceLocator.SetLocatorProvider(() => locator);            
        }      

        [Test]
        public void CanPublishPost()
        {
            var sm = InitializeStateMachine("Pending");

            var context = new WorkflowContextBase("Pending", "Publish");

            sm.Send(0, sm.GetParams(context));

            Assert.That(sm.CurrentStateID, Is.EqualTo(0));
            Assert.That(this.wfo.WorkflowState, Is.EqualTo("Pending"));

            sm.Execute();

            Assert.That(sm.CurrentStateID, Is.EqualTo(1));
            Assert.That(this.wfo.WorkflowState, Is.EqualTo("Published"));
        }

        [Test]
        public void CanNotArchivePendingPost()
        {
            var sm = InitializeStateMachine("Pending");

            var context = new WorkflowContextBase("Pending", "Archive");

            sm.Send(1, sm.GetParams(context));

            Assert.That(sm.CurrentStateID, Is.EqualTo(0));
            Assert.That(this.wfo.WorkflowState, Is.EqualTo("Pending"));

            sm.Execute();

            Assert.That(sm.CurrentStateID, Is.EqualTo(0));
            Assert.That(this.wfo.WorkflowState, Is.EqualTo("Pending"));
        }

        [Test]
        public void CanListPossibleTransitions()
        {
            var sm = InitializeStateMachine("Pending");

            var trans = sm.TransitionNames;
            var events = sm.AvailableTransitions;

            Assert.That(trans.Count, Is.EqualTo(3));
            Assert.That(trans[0], Is.EqualTo("Publish"));
            Assert.That(trans[1], Is.EqualTo("Archive"));

            Assert.That(events.Count, Is.EqualTo(1));
            Assert.That(events[0].TransitionId, Is.EqualTo(0));

            sm.Send(events[0].TransitionId, sm.GetParams(new WorkflowContextBase("Pending", "Publish")));
            sm.Execute();

            events = sm.AvailableTransitions;

            Assert.That(events.Count, Is.EqualTo(1));
            Assert.That(events[0].TransitionId, Is.EqualTo(1));

            sm.Send(events[0].TransitionId, sm.GetParams(new WorkflowContextBase("Published", "Archive")));
            sm.Execute();

            events = sm.AvailableTransitions;

            Assert.That(events.Count, Is.EqualTo(1));

            sm.Send(events[0].TransitionId);
            sm.Execute();

            events = sm.AvailableTransitions;

            Assert.That(events.Count, Is.EqualTo(0));
        }  

        private XmlStateMachine InitializeStateMachine(string state)
        {
            var logger = LogService.GetLogger(this.GetType());

            wfo = new Workflowable() { WorkflowState = state };

            var sm = new XmlStateMachine(wfo, "TestItems\\workflow.xml");

            sm.TransitionCompleted += (x, ev) => logger.Debug(string.Format("Evento {0} completado. Resultado: {1}", ev.EventID, ev.ActionResult));

            return sm;
        }

        private class Workflowable : IHasWorkflow
        {                        
            public string WorkflowState { get; set; }            

            public DateTime WorkflowStateDate{ get; set; }
        }
    }
}