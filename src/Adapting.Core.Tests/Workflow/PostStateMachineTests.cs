namespace Adapting.Core.Tests.Workflow
{
    using System;
    using Common.Interfaces;
    using Common.Logging;
    using Core.Workflow;
    using NUnit.Framework;

    [TestFixture]
    public class PostStateMachineTests
    {
        private PostStateMachine sm;
        private Workflowable wfo;

        [SetUp]
        public void Init()
        {
            var logger = LogService.GetLogger(this.GetType());

            this.wfo = new Workflowable();
            this.sm = new PostStateMachine(this.wfo);

            this.sm.TransitionCompleted += (x, ev) => logger.Debug(string.Format("Evento {0} completado. Resultado: {1}", ev.EventID, ev.ActionResult));
        }

        [Test]
        public void GetStateNames_ReturnsNames()
        {
            Assert.That(PostStateMachine.GetStateNames().Length, Is.GreaterThan(0));
        }

        [Test]
        public void GetTransitionNames_ReturnsNames()
        {
            Assert.That(PostStateMachine.GetTransitionNames().Length, Is.GreaterThan(0));
        }

        [Test]
        public void CanPublishPost()
        {
            this.sm.Send(0);

            Assert.That(this.sm.CurrentStateID, Is.EqualTo(0));
            Assert.That(this.wfo.WorkflowState, Is.EqualTo("Pending"));

            this.sm.Execute();

            Assert.That(this.sm.CurrentStateID, Is.EqualTo(1));
            Assert.That(this.wfo.WorkflowState, Is.EqualTo("Published"));
        }

        [Test]
        public void CanNotArchivePendingPost()
        {
            this.sm.Send(1);

            Assert.That(this.sm.CurrentStateID, Is.EqualTo(0));
            Assert.That(this.wfo.WorkflowState, Is.EqualTo("Pending"));

            this.sm.Execute();

            Assert.That(this.sm.CurrentStateID, Is.EqualTo(0));
            Assert.That(this.wfo.WorkflowState, Is.EqualTo("Pending"));
        }

        [Test]
        public void CanListPossibleTransitions()
        {
            var trans = PostStateMachine.GetTransitionNames();
            var events = this.sm.AvailableTransitions;

            Assert.That(trans.Length, Is.EqualTo(2));
            Assert.That(trans[0], Is.EqualTo("Publicar"));
            Assert.That(trans[1], Is.EqualTo("Archivar"));

            Assert.That(events.Count, Is.EqualTo(1));
            Assert.That(events[0].TransitionId, Is.EqualTo(0));

            this.sm.Send(events[0].TransitionId);
            this.sm.Execute();

            events = this.sm.AvailableTransitions;

            Assert.That(events.Count, Is.EqualTo(1));
            Assert.That(events[0].TransitionId, Is.EqualTo(1));

            this.sm.Send(events[0].TransitionId);
            this.sm.Execute();

            events = this.sm.AvailableTransitions;

            Assert.That(events.Count, Is.EqualTo(0));
        }

        private class Workflowable : IHasWorkflow
        {            
            public string WorkflowState { get; set; }

            public DateTime WorkflowStateDate { get; set; }

            public Workflowable()
            {
                // Estado inicial del workflow
                this.WorkflowState = "Pending";
            }
        }
    }
}