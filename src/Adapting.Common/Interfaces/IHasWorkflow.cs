using System;

namespace Adapting.Common.Interfaces
{
    /// <summary>
    /// Este objeto puede ser incluido dentro de un workflow
    /// </summary>
    public interface IHasWorkflow
    {
        /// <summary>
        /// Etiqueta del estado actual. Debe corresponder con la etiqueta interna del workflow
        /// al que corresponde.
        /// </summary>
        /// <value>El estado del workflow.</value>
        string WorkflowState { get; set; }

        /// <summary>
        /// Obtiene o establece la fecha del estado actual del workflow
        /// </summary>
        DateTime WorkflowStateDate { get; set; }
    }
}
