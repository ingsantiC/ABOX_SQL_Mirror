namespace Adapting.Core.Workflow
{
    using System;
    using System.Collections.Generic;
    using Common.Interfaces;
    using Interfaces;
    using Sanford.StateMachineToolkit;

    /// <summary>
    /// Máquina de estados de publicación de notícias.
    /// </summary>
    [Obsolete("Se utiliza XmlStateMachine también para el workflow de noticias")]
    public class PostStateMachine : InformativeStateMachine
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PostStateMachine"/> class.
        /// </summary>
        /// <param name="workflow">Una entidad que tiene workflow.</param>
        public PostStateMachine(IHasWorkflow workflow) : base(workflow)
        {                       
            this.SetupStateMachine();

            var stateInfo = GetStateInfo(workflow.WorkflowState);
            this.Initialize(stateInfo == null ? 0 : stateInfo.StateId);
        }

        private enum PostStates
        {
            Pending,
            Published,
            Archived
        }

        private enum PostEvents
        {
            Publish,
            Archive
        }

        /// <summary>
        /// Gets the state names.
        /// </summary>
        /// <returns>A collection of state names.</returns>
        public static string[] GetStateNames()
        {
            return new[] { "Pendiente", "Publicado", "Archivado" };
        }

        /// <summary>
        /// Gets the transition names.
        /// </summary>
        /// <returns>A collection of transition names.</returns>
        public static string[] GetTransitionNames()
        {
            return new[] { "Publicar", "Archivar" };
        }

        /// <summary>
        /// Gets the available events.
        /// </summary>
        /// <returns>A collection of event ids.</returns>
        public override IList<TransitionInfo> AvailableTransitions
        {
            get
            {
                var transitions = this.States[this.CurrentStateID].Transitions;

                var list = new List<TransitionInfo>();

                if (transitions[(int)PostEvents.Publish] != null)
                {
                    list.Add(this.GetTransitionInfo((int)PostEvents.Publish));
                }

                if (transitions[(int)PostEvents.Archive] != null)
                {
                    list.Add(GetTransitionInfo((int)PostEvents.Archive));
                }

                return list;
            }
        }

        private void SetupStateMachine()
        {

            this.StatesInfo.Add(new StateInfo() { StateName = PostStates.Pending.ToString(), StateId = (int)PostStates.Pending });
            this.StatesInfo.Add(new StateInfo() { StateName = PostStates.Published.ToString(), StateId = (int)PostStates.Published });
            this.StatesInfo.Add(new StateInfo() { StateName = PostStates.Archived.ToString(), StateId = (int)PostStates.Archived });

            

            this.AddTransition((int)PostStates.Pending, (int)PostEvents.Publish, (int)PostStates.Published, this.Publish);
            this.AddTransition((int)PostStates.Published, (int)PostEvents.Archive, (int)PostStates.Archived, this.Archive);


            this.TransitionsInfo.Add(new TransitionInfo()
            {
                InitialStateId = (int)PostStates.Pending,
                FinalStateId = (int)PostStates.Published,
                TransitionId = (int)PostEvents.Publish,
                TransitionName = PostEvents.Publish.ToString()
            });

            this.TransitionsInfo.Add(new TransitionInfo()
            {
                InitialStateId = (int)PostStates.Published,
                FinalStateId = (int)PostStates.Archived,
                TransitionId = (int)PostEvents.Archive,
                TransitionName = PostEvents.Archive.ToString()
            });

            this.TransitionCompleted += this.UpdateState;
        }

        private void Publish(object[] args)
        {
            ActionResult = "Noticia publicada correctamente.";
        }

        private void Archive(object[] args)
        {
            ActionResult = "Noticia archivada correctamente.";
        }

        private void UpdateState(object sender, TransitionCompletedEventArgs<int, int> ev)
        {
            this.WorkflowContent.WorkflowState = this.GetStateInfo(ev.TargetStateID).StateName;
        }
    }
}