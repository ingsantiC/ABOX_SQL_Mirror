using System;

namespace Adapting.Core.ImporterLog
{
    using Common;
    public class RegisterTransitionMassive : PersistentObjectWithTypedId<Guid>
    {
        /// <summary>
        /// Obtiene o establece estado del workflow
        /// </summary>

        public virtual string StateWorkflow { get; set; }

        /// <summary>
        /// Obtiene o establece estado del workflow
        /// </summary>

        public virtual string ImportId { get; set; }

        /// <summary>
        /// Obtiene o establece codigo documento
        /// </summary>

        public virtual string Code { get; set; }

        /// <summary>
        /// Obtiene o establece el la fecha y  hora de importacion.
        /// </summary>
        public virtual DateTime DateCreated{ get; set; }


        /// <summary>
        /// Obtiene o establece la fecha de ejecucion.
        /// </summary>
        public virtual DateTime DateExecution { get; set; }


        /// <summary>
        /// Obtiene o establece el Estado.
        /// </summary>
        public virtual StateApplyTransition State { get; set; }

        /// <summary>
        /// Obtiene o establece el Estado.
        /// </summary>
        public virtual string Author { get; set; }
        /// <summary>
        /// Obtiene o establece el Estado.
        /// </summary>
        public virtual string Transition { get; set; }
        /// <summary>
        /// Obtiene o establece el Estado.
        /// </summary>
        public virtual string MessageError { get; set; }
        public enum StateApplyTransition
        {
            Pending,
            Execute,
            Failed,
        }
    }
}
