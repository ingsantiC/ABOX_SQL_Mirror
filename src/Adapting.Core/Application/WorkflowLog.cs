namespace Adapting.Core.Application
{
    using System;
    using Common;
    using Common.Culture;

    /// <summary>
    /// Representa una entrada del histórico del workflow
    /// </summary>
    public class WorkflowLog : PersistentObjectWithTypedId<Guid>
    {
        /// <summary>
        /// Obtiene o establece el identificador del item que ha ejecutado el workflow
        /// </summary>
        public virtual Guid TargetId { get; set; }

        /// <summary>
        /// Obtiene no establece el estado inicial antes de realizar la transición
        /// </summary>
        public virtual string PreviousState { get; set; }

        /// <summary>
        /// Obtiene o establece el estado del item tras realizar la transición de estados
        /// </summary>
        public virtual string CurrentState { get; set; }

        /// <summary>
        /// Obtiene o establece la fecha del cambio de estado
        /// </summary>
        public virtual DateTime DateState { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre de la transición ejecutada
        /// </summary>
        public virtual string TransitionName { get; set; }

        /// <summary>
        /// Obtiene o establece el código del usuario que inición la transición de estados
        /// </summary>
        public virtual string UserName { get; set; }

        /// <summary>
        /// Obtiene o establece los comentarios del cambio de estado
        /// </summary>
        public virtual CultureString Comments { get; set; }
    }
}
